using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU shader (SDL_GPUShader).
/// Shaders are compiled shader programs used in graphics or compute pipelines.
/// </summary>
public sealed unsafe class GpuShader : IDisposable, IEquatable<GpuShader>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUShader* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUShader* _handle;

    internal GpuShader(GpuDevice device, SDL_GPUShader* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuShader), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <inheritdoc/>
    public bool Equals(GpuShader? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuShader other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU shader wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuShader? left, GpuShader? right) => Equals(left, right);
    /// <summary>Compares two GPU shader wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuShader? left, GpuShader? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUShader(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
