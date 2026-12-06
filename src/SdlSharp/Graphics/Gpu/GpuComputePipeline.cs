using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU compute pipeline (SDL_GPUComputePipeline).
/// Compute pipelines define the state for compute dispatch calls.
/// </summary>
public sealed unsafe class GpuComputePipeline : IDisposable, IEquatable<GpuComputePipeline>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUComputePipeline* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUComputePipeline* _handle;

    internal GpuComputePipeline(GpuDevice device, SDL_GPUComputePipeline* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuComputePipeline), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <inheritdoc/>
    public bool Equals(GpuComputePipeline? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuComputePipeline other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU compute pipeline wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuComputePipeline? left, GpuComputePipeline? right) => Equals(left, right);
    /// <summary>Compares two GPU compute pipeline wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuComputePipeline? left, GpuComputePipeline? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUComputePipeline(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
