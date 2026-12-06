using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU fence (SDL_GPUFence).
/// Fences are signaled when submitted GPU work has completed.
/// </summary>
public sealed unsafe class GpuFence : IDisposable, IEquatable<GpuFence>
{
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }

    internal SDL_GPUFence* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUFence* _handle;

    internal GpuFence(GpuDevice device, SDL_GPUFence* handle)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuFence), (nint)handle, true, parent: DeviceLifetime);
        DeviceLifetime.AddLease();
        Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
    }

    /// <summary>
    /// Gets whether this fence has been signaled by the GPU.
    /// </summary>
    public bool IsSignaled => SDL_QueryGPUFence(DeviceHandle, Handle);

    /// <summary>
    /// Blocks until this fence is signaled by the GPU.
    /// </summary>
    public void Wait()
    {
        var device = DeviceHandle;
        var fence = Handle;
        DeviceLifetime.AddLease();
        Lifetime.AddLease();
        try
        {
            Check(SDL_WaitForGPUFences(device, true, &fence, 1));
        }
        finally
        {
            Lifetime.RemoveLease();
            DeviceLifetime.RemoveLease();
        }
    }

    /// <summary>
    /// Blocks until all of the given fences are signaled.
    /// All fences must belong to the given device.
    /// </summary>
    /// <param name="device">The device the fences belong to.</param>
    /// <param name="fences">The fences to wait for; all must have been created by <paramref name="device"/>.</param>
    public static void WaitAll(GpuDevice device, ReadOnlySpan<GpuFence> fences) => Wait(device, waitAll: true, fences);

    /// <summary>
    /// Blocks until at least one of the given fences is signaled.
    /// All fences must belong to the given device.
    /// </summary>
    /// <param name="device">The device the fences belong to.</param>
    /// <param name="fences">The fences to wait for; all must have been created by <paramref name="device"/>.</param>
    public static void WaitAny(GpuDevice device, ReadOnlySpan<GpuFence> fences) => Wait(device, waitAll: false, fences);

    private static void Wait(GpuDevice device, bool waitAll, ReadOnlySpan<GpuFence> fences)
    {
        ArgumentNullException.ThrowIfNull(device);
        var deviceHandle = device.Handle;
        if (fences.IsEmpty) return;

        Span<nint> addresses = fences.Length <= 64 ? stackalloc nint[fences.Length] : new nint[fences.Length];
        device.Lifetime.AddLease();
        var retained = 0;
        try
        {
            fixed (nint* rawPointers = addresses)
            {
                var pointers = (SDL_GPUFence**)rawPointers;
                for (var i = 0; i < fences.Length; i++)
                {
                    var fence = fences[i];
                    ArgumentNullException.ThrowIfNull(fence, nameof(fences));
                    if (!ReferenceEquals(fence.DeviceLifetime, device.Lifetime))
                        throw new ArgumentException("Fences must belong to the same GPU device.", nameof(fences));
                    pointers[i] = fence.Handle;
                    fence.Lifetime.AddLease();
                    retained++;
                }
                Check(SDL_WaitForGPUFences(deviceHandle, waitAll, pointers, (uint)fences.Length));
            }
        }
        finally
        {
            for (var i = 0; i < retained; i++) fences[i].Lifetime.RemoveLease();
            device.Lifetime.RemoveLease();
        }
    }

    /// <inheritdoc/>
    public bool Equals(GpuFence? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuFence other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU fence wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuFence? left, GpuFence? right) => Equals(left, right);
    /// <summary>Compares two GPU fence wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuFence? left, GpuFence? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUFence(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
