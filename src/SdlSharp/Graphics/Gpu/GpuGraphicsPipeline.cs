using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU graphics pipeline (SDL_GPUGraphicsPipeline).
/// Graphics pipelines define the full rendering state for draw calls.
/// </summary>
public sealed unsafe class GpuGraphicsPipeline : IDisposable, IEquatable<GpuGraphicsPipeline>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUGraphicsPipeline* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUGraphicsPipeline* _handle;

    internal GpuGraphicsPipeline(GpuDevice device, SDL_GPUGraphicsPipeline* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuGraphicsPipeline), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <inheritdoc/>
    public bool Equals(GpuGraphicsPipeline? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuGraphicsPipeline other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU graphics pipeline wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuGraphicsPipeline? left, GpuGraphicsPipeline? right) => Equals(left, right);
    /// <summary>Compares two GPU graphics pipeline wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuGraphicsPipeline? left, GpuGraphicsPipeline? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUGraphicsPipeline(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
