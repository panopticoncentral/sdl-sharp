using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Audio;
using static SdlSharp.Native.Common;

namespace SdlSharp.Audio;

/// <summary>
/// A callback invoked when an audio stream needs more data (get) or has received
/// data (put). It runs on SDL's audio thread — keep it fast, avoid allocation and
/// blocking, and use <see cref="AudioStream.Lock"/> to guard shared state.
/// Callback exceptions are captured by Application.ThrowPendingCallbackException.
/// </summary>
/// <param name="stream">The stream that triggered the callback.</param>
/// <param name="additionalAmount">The amount, in bytes, of additional data the stream wants (get) or received (put); may be zero.</param>
/// <param name="totalAmount">The total amount, in bytes, currently queued/requested.</param>
public delegate void AudioStreamDataCallback(AudioStream stream, int additionalAmount, int totalAmount);

/// <summary>
/// A managed wrapper around an SDL audio stream (SDL_AudioStream).
/// Audio streams handle format conversion, resampling, and buffering.
/// </summary>
public sealed unsafe class AudioStream : IDisposable, IEquatable<AudioStream>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    private bool _ownsDevice;

    private sealed record CallbackHolder(AudioStream Stream, AudioStreamDataCallback Callback);

    private sealed class CallbackSlots
    {
        internal readonly Lock Sync = new();
        internal CallbackHandle GetHandle;
        internal CallbackHandle PutHandle;

        internal void Free()
        {
            CallbackHandle getHandle, putHandle;
            lock (Sync)
            {
                getHandle = GetHandle;
                putHandle = PutHandle;
                GetHandle = default;
                PutHandle = default;
            }
            getHandle.Free();
            putHandle.Free();
        }
    }

    internal Native.SDL_AudioStream* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private Native.SDL_AudioStream* _handle;

    internal AudioStream(Native.SDL_AudioStream* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(AudioStream), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates a new audio stream that converts between two formats.</summary>
    public static AudioStream Create(AudioSpec srcSpec, AudioSpec dstSpec)
    {
        var src = srcSpec.ToNative();
        var dst = dstSpec.ToNative();
        return new AudioStream(Check(SDL_CreateAudioStream(&src, &dst)));
    }

    /// <summary>
    /// Convenience: opens the default playback or recording device, creates a stream, and binds them together.
    /// The device starts paused — call <see cref="ResumeDevice"/> to begin playback.
    /// Destroying this stream also closes the associated device.
    /// </summary>
    public static AudioStream OpenDevice(bool playback = true, AudioSpec? spec = null) =>
        OpenDeviceCore(playback ? SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK : SDL_AUDIO_DEVICE_DEFAULT_RECORDING, spec);

    /// <summary>
    /// Convenience: opens a specific audio device, creates a stream, and binds them together.
    /// The device starts paused — call <see cref="ResumeDevice"/> to begin playback.
    /// Destroying this stream also closes the associated device.
    /// </summary>
    public static AudioStream OpenDevice(uint deviceId, AudioSpec? spec = null) =>
        OpenDeviceCore(new Native.SDL_AudioDeviceID(deviceId), spec);

    private static AudioStream OpenDeviceCore(Native.SDL_AudioDeviceID devid, AudioSpec? spec)
    {
        Native.SDL_AudioSpec nativeSpec;
        Native.SDL_AudioSpec* specPtr = null;
        if (spec is { } s)
        {
            nativeSpec = s.ToNative();
            specPtr = &nativeSpec;
        }

        return new AudioStream(Check(SDL_OpenAudioDeviceStream(devid, specPtr, null, null))) { _ownsDevice = true };
    }

    /// <summary>Gets the properties associated with this stream.</summary>
    public PropertyGroup Properties =>
        new(CheckId(SDL_GetAudioStreamProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the current input and output formats of this stream.</summary>
    public void GetFormat(out AudioSpec srcSpec, out AudioSpec dstSpec)
    {
        Native.SDL_AudioSpec src, dst;
        Check(SDL_GetAudioStreamFormat(Handle, &src, &dst));
        srcSpec = AudioSpec.FromNative(src);
        dstSpec = AudioSpec.FromNative(dst);
    }

    /// <summary>Changes the input and/or output format of this stream.</summary>
    public void SetFormat(AudioSpec? srcSpec = null, AudioSpec? dstSpec = null)
    {
        Native.SDL_AudioSpec src, dst;
        Native.SDL_AudioSpec* srcPtr = null, dstPtr = null;

        if (srcSpec is { } s) { src = s.ToNative(); srcPtr = &src; }
        if (dstSpec is { } d) { dst = d.ToNative(); dstPtr = &dst; }

        Check(SDL_SetAudioStreamFormat(Handle, srcPtr, dstPtr));
    }

    /// <summary>Gets or sets the frequency ratio of this stream (0.01 to 100).</summary>
    public float FrequencyRatio
    {
        get
        {
            var ratio = SDL_GetAudioStreamFrequencyRatio(Handle);
            return ratio <= 0f ? throw new SdlException() : ratio;
        }
        set => Check(SDL_SetAudioStreamFrequencyRatio(Handle, value));
    }

    /// <summary>Gets or sets the gain (volume) of this stream. 1.0 is no change, 0.0 is silence.</summary>
    public float Gain
    {
        get
        {
            var gain = SDL_GetAudioStreamGain(Handle);
            return gain < 0f ? throw new SdlException() : gain;
        }
        set => Check(SDL_SetAudioStreamGain(Handle, value));
    }

    /// <summary>Adds audio bytes to the stream.</summary>
    public void PutData(ReadOnlySpan<byte> data)
    {
        var handle = Handle;
        if (data.IsEmpty) return;
        fixed (byte* ptr = data)
            Check(SDL_PutAudioStreamData(handle, ptr, data.Length));
    }

    /// <summary>Adds typed audio samples (for example <see cref="float"/> or <see cref="short"/>) to the stream.</summary>
    public void PutData<T>(ReadOnlySpan<T> samples) where T : unmanaged =>
        PutData(MemoryMarshal.AsBytes(samples));

    /// <summary>Gets converted/resampled bytes from the stream. Returns bytes read.</summary>
    public int GetData(Span<byte> buffer)
    {
        var handle = Handle;
        if (buffer.IsEmpty) return 0;
        fixed (byte* ptr = buffer)
        {
            var result = SDL_GetAudioStreamData(handle, ptr, buffer.Length);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Gets converted/resampled typed samples from the stream. Returns the number of elements read.</summary>
    public int GetData<T>(Span<T> buffer) where T : unmanaged
    {
        var bytesRead = GetData(MemoryMarshal.AsBytes(buffer));
        return bytesRead / sizeof(T);
    }

    /// <summary>Gets the number of converted/resampled bytes available for reading.</summary>
    public int Available
    {
        get
        {
            var result = SDL_GetAudioStreamAvailable(Handle);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Gets the number of bytes currently queued as input.</summary>
    public int Queued
    {
        get
        {
            var result = SDL_GetAudioStreamQueued(Handle);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Flushes the stream — converts/resamples all buffered data immediately.</summary>
    public void Flush() => Check(SDL_FlushAudioStream(Handle));

    /// <summary>Clears any pending data in the stream.</summary>
    public void Clear() => Check(SDL_ClearAudioStream(Handle));

    /// <summary>Unbinds this stream from its audio device.</summary>
    public void Unbind() => SDL_UnbindAudioStream(Handle);

    /// <summary>Pauses the audio device associated with this stream.</summary>
    public void PauseDevice() => Check(SDL_PauseAudioStreamDevice(Handle));

    /// <summary>Resumes the audio device associated with this stream.</summary>
    public void ResumeDevice() => Check(SDL_ResumeAudioStreamDevice(Handle));

    /// <summary>Gets whether the audio device associated with this stream is paused.</summary>
    public bool IsDevicePaused => SDL_AudioStreamDevicePaused(Handle);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void DataCallback(void* userdata, Native.SDL_AudioStream* stream, int additionalAmount, int totalAmount)
    {
        try
        {
            using var callbackScope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is CallbackHolder holder)
                holder.Callback(holder.Stream, additionalAmount, totalAmount);
        }
        catch (Exception error)
        {
            CallbackErrors.Capture(error);
            // Must not cross the native boundary on the audio thread.
        }
    }

    /// <summary>Sets or clears (<c>null</c>) a callback invoked when the stream needs more data.</summary>
    public void SetGetCallback(AudioStreamDataCallback? callback) => SetCallback(callback, isGet: true);

    /// <summary>Sets or clears (<c>null</c>) a callback invoked after data has been added to the stream.</summary>
    public void SetPutCallback(AudioStreamDataCallback? callback) => SetCallback(callback, isGet: false);

    private void SetCallback(AudioStreamDataCallback? callback, bool isGet)
    {
        CallbackErrors.EnsureOutsideCallback();
        var stream = Handle;
        var createdSlots = false;
        var slots = Lifetime.GetOrCreateAttachment(() => { createdSlots = true; return new CallbackSlots(); });
        if (createdSlots) Lifetime.AddCleanup(slots.Free);

        CallbackHandle previous;
        lock (slots.Sync)
        {
            previous = isGet ? slots.GetHandle : slots.PutHandle;
            if (callback == null)
            {
                Check(isGet
                    ? SDL_SetAudioStreamGetCallback(stream, null, null)
                    : SDL_SetAudioStreamPutCallback(stream, null, null));
                if (isGet) slots.GetHandle = default;
                else slots.PutHandle = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new CallbackHolder(this, callback));
                var ok = isGet
                    ? SDL_SetAudioStreamGetCallback(stream, &DataCallback, (void*)CallbackHandle.ToIntPtr(next))
                    : SDL_SetAudioStreamPutCallback(stream, &DataCallback, (void*)CallbackHandle.ToIntPtr(next));
                if (!ok)
                {
                    next.Free();
                    throw new SdlException();
                }

                if (isGet) slots.GetHandle = next;
                else slots.PutHandle = next;
            }
        }

        previous.Free();
    }

    /// <summary>Locks the stream against its audio-thread callbacks until the returned scope is disposed.</summary>
    public AudioStreamLock Lock() => new(this);

    /// <summary>Gets the audio device this stream is currently bound to, or <c>null</c> if unbound.</summary>
    public AudioDevice? Device
    {
        get
        {
            var id = SDL_GetAudioStreamDevice(Handle);
            return id.Value == 0 ? null : new AudioDevice(id, ownsHandle: false, parent: _ownsDevice ? Lifetime : null);
        }
    }

    /// <summary>Adds one buffer per channel of non-interleaved (planar) audio to the stream.</summary>
    public void PutPlanarData(byte[][] channels, int numSamples)
    {
        ArgumentNullException.ThrowIfNull(channels);
        ArgumentOutOfRangeException.ThrowIfNegative(numSamples);
        using var streamLock = Lock();
        GetFormat(out var input, out _);
        if (channels.Length != input.Channels) throw new ArgumentException("Provide one buffer per input channel.", nameof(channels));
        var bytes = checked(numSamples * input.Format.GetByteSize());
        foreach (var channel in channels)
            if (channel == null || channel.Length < bytes) throw new ArgumentException("A channel buffer is too short.", nameof(channels));
        if (numSamples == 0) return;

        var handles = new GCHandle[channels.Length];
        Span<nint> addresses = channels.Length <= 64 ? stackalloc nint[channels.Length] : new nint[channels.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (void**)rawPointers;
            try
            {
                for (var i = 0; i < channels.Length; i++)
                {
                    handles[i] = GCHandle.Alloc(channels[i], GCHandleType.Pinned);
                    pointers[i] = (void*)handles[i].AddrOfPinnedObject();
                }

                Check(SDL_PutAudioStreamPlanarData(Handle, pointers, channels.Length, numSamples));
            }
            finally
            {
                foreach (var h in handles)
                {
                    if (h.IsAllocated) h.Free();
                }
            }
        }
    }

    /// <summary>Gets the current input channel map, or <c>null</c> for the default order.</summary>
    public int[]? GetInputChannelMap() =>
        AudioSpec.ReadChannelMap(SDL_GetAudioStreamInputChannelMap(Handle, out var count), count);

    /// <summary>Gets the current output channel map, or <c>null</c> for the default order.</summary>
    public int[]? GetOutputChannelMap() =>
        AudioSpec.ReadChannelMap(SDL_GetAudioStreamOutputChannelMap(Handle, out var count), count);

    /// <summary>Sets the input channel map, or passes <c>null</c> to reset to the default order.</summary>
    public void SetInputChannelMap(int[]? map)
    {
        if (map is { Length: 0 }) throw new ArgumentException("Channel map cannot be empty; pass null to reset.", nameof(map));
        SetChannelMap(map, map is null, input: true);
    }

    /// <summary>Sets the input channel map from a non-empty span.</summary>
    public void SetInputChannelMap(ReadOnlySpan<int> map)
    {
        if (map.IsEmpty) throw new ArgumentException("Channel map cannot be empty; call ResetInputChannelMap() to reset.", nameof(map));
        SetChannelMap(map, reset: false, input: true);
    }

    /// <summary>Resets the input channel map to the default channel order.</summary>
    public void ResetInputChannelMap() => SetChannelMap(default, reset: true, input: true);

    /// <summary>Sets the output channel map, or passes <c>null</c> to reset to the default order.</summary>
    public void SetOutputChannelMap(int[]? map)
    {
        if (map is { Length: 0 }) throw new ArgumentException("Channel map cannot be empty; pass null to reset.", nameof(map));
        SetChannelMap(map, map is null, input: false);
    }

    /// <summary>Sets the output channel map from a non-empty span.</summary>
    public void SetOutputChannelMap(ReadOnlySpan<int> map)
    {
        if (map.IsEmpty) throw new ArgumentException("Channel map cannot be empty; call ResetOutputChannelMap() to reset.", nameof(map));
        SetChannelMap(map, reset: false, input: false);
    }

    /// <summary>Resets the output channel map to the default channel order.</summary>
    public void ResetOutputChannelMap() => SetChannelMap(default, reset: true, input: false);

    private void SetChannelMap(ReadOnlySpan<int> map, bool reset, bool input)
    {
        if (reset)
        {
            var handle = Handle;
            Native.SDL_AudioSpec src, dst;
            var count = SDL_GetAudioStreamFormat(handle, &src, &dst)
                ? (input ? src.channels : dst.channels)
                : 0;
            Check(input
                ? SDL_SetAudioStreamInputChannelMap(handle, null, count)
                : SDL_SetAudioStreamOutputChannelMap(handle, null, count));
            return;
        }

        fixed (int* ptr = map)
        {
            Check(input
                ? SDL_SetAudioStreamInputChannelMap(Handle, ptr, map.Length)
                : SDL_SetAudioStreamOutputChannelMap(Handle, ptr, map.Length));
        }
    }

    private sealed class PendingAudio
    {
        internal System.Buffers.MemoryHandle Pin;
        internal readonly TaskCompletionSource Completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _released;
        internal void Release()
        {
            if (Interlocked.Exchange(ref _released, 1) != 0) return;
            try { Pin.Dispose(); Completion.TrySetResult(); }
            catch (Exception error) { Completion.TrySetException(error); }
        }
    }

    /// <summary>Queues memory without copying it. Do not modify or dispose the memory until the returned task completes.</summary>
    public Task PutDataAsync(ReadOnlyMemory<byte> data)
    {
        var stream = Handle;
        if (data.IsEmpty) return Task.CompletedTask;
        var state = new PendingAudio { Pin = data.Pin() };
        var registration = CallbackHandle.Alloc(state);
        try
        {
            Check(SDL_PutAudioStreamDataNoCopy(stream, state.Pin.Pointer, data.Length, &AudioDataComplete, (void*)(nint)registration));
            return state.Completion.Task;
        }
        catch { state.Release(); registration.Free(); throw; }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void AudioDataComplete(void* data, void* buffer, int length)
    {
        var registration = CallbackHandle.FromIntPtr((nint)data);
        try { using var scope = CallbackErrors.Enter(); if (registration.Target is PendingAudio state) state.Release(); }
        catch (Exception error) { CallbackErrors.Capture(error); }
        finally { registration.Free(); }
    }

    /// <inheritdoc/>
    public bool Equals(AudioStream? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AudioStream other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two audio stream wrappers by underlying native identity.</summary>
    public static bool operator ==(AudioStream? left, AudioStream? right) => Equals(left, right);
    /// <summary>Compares two audio stream wrappers by underlying native identity.</summary>
    public static bool operator !=(AudioStream? left, AudioStream? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => SDL_DestroyAudioStream(_handle));
        }
        _handle = null;
    }
}
