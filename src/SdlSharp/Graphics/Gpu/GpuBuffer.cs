using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU buffer (SDL_GPUBuffer).
/// GPU buffers hold vertex, index, indirect, or storage data on the GPU.
/// </summary>
public sealed unsafe class GpuBuffer : IDisposable, IEquatable<GpuBuffer>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUBuffer* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUBuffer* _handle;

    internal GpuBuffer(GpuDevice device, SDL_GPUBuffer* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuBuffer), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <summary>
    /// Sets a debug name for this buffer, visible in GPU debugging tools.
    /// </summary>
    /// <param name="name">The debug name.</param>
    public void SetName(string name)
    {
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        SDL_SetGPUBufferName(DeviceHandle, Handle, utf8.Span);
    }

    /// <inheritdoc/>
    public bool Equals(GpuBuffer? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuBuffer other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU buffer wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuBuffer? left, GpuBuffer? right) => Equals(left, right);
    /// <summary>Compares two GPU buffer wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuBuffer? left, GpuBuffer? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUBuffer(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
