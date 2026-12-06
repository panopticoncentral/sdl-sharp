using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU sampler (SDL_GPUSampler).
/// Samplers define how textures are filtered and addressed during sampling.
/// </summary>
public sealed unsafe class GpuSampler : IDisposable, IEquatable<GpuSampler>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUSampler* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUSampler* _handle;

    internal GpuSampler(GpuDevice device, SDL_GPUSampler* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuSampler), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <inheritdoc/>
    public bool Equals(GpuSampler? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuSampler other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU sampler wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuSampler? left, GpuSampler? right) => Equals(left, right);
    /// <summary>Compares two GPU sampler wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuSampler? left, GpuSampler? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUSampler(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
