using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU transfer buffer (SDL_GPUTransferBuffer).
/// Transfer buffers are used to move data between the CPU and GPU.
/// </summary>
public sealed unsafe class GpuTransferBuffer : IDisposable, IEquatable<GpuTransferBuffer>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUTransferBuffer* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUTransferBuffer* _handle;

    /// <summary>
    /// The size of the transfer buffer in bytes, as specified at creation.
    /// </summary>
    public uint Size { get; }

    internal GpuTransferBuffer(GpuDevice device, SDL_GPUTransferBuffer* handle, uint size)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuTransferBuffer), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
        Size = size;
    }

    /// <summary>Maps this buffer until the returned lease is disposed.</summary>
    public GpuBufferMap Map(bool cycle = false)
    {
        var handle = Handle;
        var device = DeviceHandle;
        var size = checked((int)Size);
        Lifetime.AcquireExclusive();
        try
        {
            var pixels = Check((byte*)SDL_MapGPUTransferBuffer(device, handle, cycle));
            return new GpuBufferMap((nint)pixels, size, () => { SDL_UnmapGPUTransferBuffer(device, handle); Lifetime.ReleaseExclusive(); });
        }
        catch { Lifetime.ReleaseExclusive(); throw; }
    }

    /// <summary>
    /// Copies data into the transfer buffer, mapping and unmapping it in one zero-allocation call.
    /// </summary>
    /// <param name="data">The bytes to write.</param>
    /// <param name="offset">The byte offset into the transfer buffer to write at.</param>
    /// <param name="cycle">Whether to cycle the buffer to avoid GPU stalls.</param>
    /// <exception cref="ArgumentOutOfRangeException">The data does not fit at the given offset.</exception>
    public void Write(ReadOnlySpan<byte> data, uint offset = 0, bool cycle = false)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset + (ulong)data.Length, Size, nameof(data));
        var handle = Handle;
        var device = DeviceHandle;
        Lifetime.AcquireExclusive();
        byte* mapped = null;
        try
        {
            mapped = Check((byte*)SDL_MapGPUTransferBuffer(device, handle, cycle));
            data.CopyTo(new Span<byte>(mapped + offset, data.Length));
        }
        finally
        {
            if (mapped != null) SDL_UnmapGPUTransferBuffer(device, handle);
            Lifetime.ReleaseExclusive();
        }
    }

    /// <summary>
    /// Copies a span of unmanaged values into the transfer buffer, mapping and unmapping it in one zero-allocation call.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="data">The values to write.</param>
    /// <param name="offset">The byte offset into the transfer buffer to write at.</param>
    /// <param name="cycle">Whether to cycle the buffer to avoid GPU stalls.</param>
    /// <exception cref="ArgumentOutOfRangeException">The data does not fit at the given offset.</exception>
    public void Write<T>(ReadOnlySpan<T> data, uint offset = 0, bool cycle = false) where T : unmanaged =>
        Write(MemoryMarshal.AsBytes(data), offset, cycle);

    /// <summary>
    /// Copies data out of the transfer buffer, mapping and unmapping it in one zero-allocation call.
    /// </summary>
    /// <param name="destination">The span to fill with bytes from the transfer buffer.</param>
    /// <param name="offset">The byte offset into the transfer buffer to read from.</param>
    /// <exception cref="ArgumentOutOfRangeException">The requested range does not fit within the buffer.</exception>
    public void Read(Span<byte> destination, uint offset = 0)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset + (ulong)destination.Length, Size, nameof(destination));
        var handle = Handle;
        var device = DeviceHandle;
        Lifetime.AcquireExclusive();
        byte* mapped = null;
        try
        {
            mapped = Check((byte*)SDL_MapGPUTransferBuffer(device, handle, false));
            new ReadOnlySpan<byte>(mapped + offset, destination.Length).CopyTo(destination);
        }
        finally
        {
            if (mapped != null) SDL_UnmapGPUTransferBuffer(device, handle);
            Lifetime.ReleaseExclusive();
        }
    }

    /// <summary>
    /// Copies unmanaged values out of the transfer buffer, mapping and unmapping it in one zero-allocation call.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="destination">The span to fill with values from the transfer buffer.</param>
    /// <param name="offset">The byte offset into the transfer buffer to read from.</param>
    /// <exception cref="ArgumentOutOfRangeException">The requested range does not fit within the buffer.</exception>
    public void Read<T>(Span<T> destination, uint offset = 0) where T : unmanaged =>
        Read(MemoryMarshal.AsBytes(destination), offset);

    /// <inheritdoc/>
    public bool Equals(GpuTransferBuffer? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuTransferBuffer other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU transfer buffer wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuTransferBuffer? left, GpuTransferBuffer? right) => Equals(left, right);
    /// <summary>Compares two GPU transfer buffer wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuTransferBuffer? left, GpuTransferBuffer? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUTransferBuffer(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
