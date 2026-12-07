using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using SdlSharp.Native;

namespace SdlSharp;

// Long-lived SDL_IOStream bridge for native objects that retain and read/write
// the stream past the initial creation call (e.g., TTF_Font, IMG_AnimationDecoder,
// IMG_AnimationEncoder, MIX_Track, MIX_Audio, MIX_AudioDecoder).
//
// Designed for ownership transfer via SDL's `closeio: true`: when SDL closes the
// SDL_IOStream, the native Close callback idempotently flushes/disposes owned
// buffers and frees the CallbackHandle. Call DisposeIfNotClosed() on failure paths
// where SDL may not have closed the stream.
internal sealed unsafe class RetainedStreamBridge
{
    private readonly Lock _sync = new();
    private readonly Stream _stream;
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2213", Justification = "Disposed conditionally based on ownership and leaveOpen in native Close.")]
    private readonly Stream? _userStream;
    private readonly bool _ownsStream;
    private readonly bool _writing;
    private readonly bool _leaveOpen;
    private MemoryHandle _pinnedMemory;
    private bool _hasPinnedMemory;
    private readonly CallbackHandle _registration;
    private ExceptionDispatchInfo? _error;
    private int _asyncMode;
    private int _closed;

    internal SDL_IOStream* Handle { get; private set; }

    internal static RetainedStreamBridge ForReading(Stream stream, bool leaveOpen = true, bool requireSeekable = true) =>
        new(stream, writing: false, leaveOpen: leaveOpen, requireSeekable: requireSeekable);

    internal static RetainedStreamBridge ForWriting(Stream stream, bool leaveOpen = true, bool requireSeekable = true) =>
        new(stream, writing: true, leaveOpen: leaveOpen, requireSeekable: requireSeekable);

    internal static RetainedStreamBridge ForMemory(ReadOnlyMemory<byte> memory)
    {
        if (memory.IsEmpty) throw new ArgumentException("Memory buffer is empty.", nameof(memory));
        var pin = memory.Pin();
        try
        {
            var stream = new UnmanagedMemoryStream((byte*)pin.Pointer, memory.Length, memory.Length, FileAccess.Read);
            try
            {
                return new RetainedStreamBridge(stream, pin);
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }
        catch
        {
            pin.Dispose();
            throw;
        }
    }

    private RetainedStreamBridge(Stream stream, bool writing, bool leaveOpen, bool requireSeekable)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (writing && !stream.CanWrite) throw new ArgumentException("Stream must be writable.", nameof(stream));
        if (!writing && !stream.CanRead) throw new ArgumentException("Stream must be readable.", nameof(stream));

        _writing = writing;
        _leaveOpen = leaveOpen;

        if (requireSeekable && !stream.CanSeek)
        {
            var buffer = new MemoryStream();
            try
            {
                if (!writing)
                {
                    stream.CopyTo(buffer);
                    buffer.Position = 0;
                }
            }
            catch
            {
                buffer.Dispose();
                throw;
            }

            _stream = buffer;
            _ownsStream = true;
            _userStream = stream;
        }
        else
        {
            _stream = stream;
            _ownsStream = !leaveOpen;
            _userStream = null;
        }

        _registration = CallbackHandle.Alloc(this);
        OpenNativeStream();
    }

    private RetainedStreamBridge(UnmanagedMemoryStream stream, MemoryHandle pin)
    {
        _stream = stream;
        _ownsStream = true;
        _writing = false;
        _leaveOpen = true;
        _pinnedMemory = pin;
        _hasPinnedMemory = true;
        _registration = CallbackHandle.Alloc(this);
        OpenNativeStream();
    }

    private void OpenNativeStream()
    {
        var callbacks = new SDL_IOStreamInterface
        {
            version = (uint)sizeof(SDL_IOStreamInterface),
            size = &Size,
            seek = &Seek,
            read = &Read,
            write = &Write,
            flush = &Flush,
            close = &Close
        };

        Handle = Native.IOStream.SDL_OpenIO(&callbacks, (void*)(nint)_registration);
        if (Handle == null)
        {
            _registration.Free();
            CleanupManagedResources();
            throw new SdlException();
        }
    }

    internal void MarkAsync() => Volatile.Write(ref _asyncMode, 1);

    internal void ThrowIfError() => Volatile.Read(ref _error)?.Throw();

    internal void DisposeIfNotClosed()
    {
        if (Volatile.Read(ref _closed) == 0 && Handle != null)
        {
            var io = Handle;
            Handle = null;
            Native.IOStream.SDL_CloseIO(io);
        }
    }

    private void RecordError(Exception error)
    {
        var edi = ExceptionDispatchInfo.Capture(error);
        Interlocked.CompareExchange(ref _error, edi, null);
        if (Volatile.Read(ref _asyncMode) != 0)
        {
            CallbackErrors.Capture(error);
        }
    }

    private void CleanupManagedResources()
    {
        if (_ownsStream)
        {
            _stream.Dispose();
        }

        if (_userStream != null && !_leaveOpen)
        {
            _userStream.Dispose();
        }

        if (_hasPinnedMemory)
        {
            _hasPinnedMemory = false;
            _pinnedMemory.Dispose();
        }
    }

    private static RetainedStreamBridge? TryGetState(void* data) =>
        CallbackHandle.FromIntPtr((nint)data).Target as RetainedStreamBridge;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static long Size(void* data)
    {
        var state = TryGetState(data);
        if (state is null) return -1;
        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                if (Volatile.Read(ref state._closed) != 0) return -1;
                return state._stream.CanSeek ? state._stream.Length : -1;
            }
        }
        catch (Exception error)
        {
            state.RecordError(error);
            return -1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static long Seek(void* data, long offset, SDL_IOWhence origin)
    {
        var state = TryGetState(data);
        if (state is null) return -1;
        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                if (Volatile.Read(ref state._closed) != 0) return -1;
                return state._stream.CanSeek ? state._stream.Seek(offset, (SeekOrigin)origin) : -1;
            }
        }
        catch (Exception error)
        {
            state.RecordError(error);
            return -1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nuint Read(void* data, void* target, nuint size, SDL_IOStatus* status)
    {
        var state = TryGetState(data);
        if (state is null)
        {
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return 0;
        }

        nuint total = 0;
        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                if (Volatile.Read(ref state._closed) != 0)
                {
                    *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
                    return 0;
                }

                while (total < size)
                {
                    var count = state._stream.Read(new Span<byte>((byte*)target + total, (int)Math.Min(size - total, int.MaxValue)));
                    if (count == 0)
                    {
                        *status = SDL_IOStatus.SDL_IO_STATUS_EOF;
                        break;
                    }

                    total += (nuint)count;
                }
            }

            return total;
        }
        catch (Exception error)
        {
            state.RecordError(error);
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return total;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nuint Write(void* data, void* source, nuint size, SDL_IOStatus* status)
    {
        var state = TryGetState(data);
        if (state is null)
        {
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return 0;
        }

        nuint total = 0;
        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                if (Volatile.Read(ref state._closed) != 0)
                {
                    *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
                    return 0;
                }

                while (total < size)
                {
                    var count = (int)Math.Min(size - total, int.MaxValue);
                    state._stream.Write(new ReadOnlySpan<byte>((byte*)source + total, count));
                    total += (nuint)count;
                }
            }

            return total;
        }
        catch (Exception error)
        {
            state.RecordError(error);
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return total;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte Flush(void* data, SDL_IOStatus* status)
    {
        var state = TryGetState(data);
        if (state is null)
        {
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return 0;
        }

        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                if (Volatile.Read(ref state._closed) != 0)
                {
                    *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
                    return 0;
                }

                state._stream.Flush();
            }

            return 1;
        }
        catch (Exception error)
        {
            state.RecordError(error);
            *status = SDL_IOStatus.SDL_IO_STATUS_ERROR;
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte Close(void* data)
    {
        var state = TryGetState(data);
        if (state is null) return 1;
        if (Interlocked.Exchange(ref state._closed, 1) != 0) return 1;

        byte result = 1;
        try
        {
            using var scope = CallbackErrors.Enter();
            lock (state._sync)
            {
                state.Handle = null;
                if (state._writing && state._userStream != null && Volatile.Read(ref state._error) == null)
                {
                    state._stream.Position = 0;
                    state._stream.CopyTo(state._userStream);
                    state._userStream.Flush();
                }

                state.CleanupManagedResources();
            }
        }
        catch (Exception error)
        {
            state.RecordError(error);
            result = 0;
        }
        finally
        {
            state._registration.Free();
        }

        return result;
    }
}
