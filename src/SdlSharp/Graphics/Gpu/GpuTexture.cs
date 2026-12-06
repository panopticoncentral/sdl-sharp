using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU texture (SDL_GPUTexture).
/// GPU textures hold image data on the GPU for sampling, rendering, or storage.
/// </summary>
public sealed unsafe class GpuTexture : IDisposable, IEquatable<GpuTexture>
{
    internal readonly NativeLifetime DeviceLifetime;
    private readonly SDL_GPUDevice* _devicePointer;
    private SDL_GPUDevice* DeviceHandle { get { DeviceLifetime.Check(); return _devicePointer; } }
    internal GpuCommandBuffer? OwnerCommand { get; set; }
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal SDL_GPUTexture* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private SDL_GPUTexture* _handle;

    /// <summary>
    /// Native handle value (pointer to the underlying SDL_GPUTexture).
    /// Use this when passing the texture to a backend-aware API (for example ImGui image primitives,
    /// which accept the SDL_GPU texture pointer as an <see cref="ulong"/> <c>ImTextureID</c>).
    /// </summary>
    public nuint NativeHandle => (nuint)Handle;

    internal GpuTexture(GpuDevice device, SDL_GPUTexture* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        DeviceLifetime = device.Lifetime;
        _devicePointer = device.Handle;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuTexture), (nint)handle, ownsHandle, threadAffine: false, parent: parent ?? DeviceLifetime);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
        if (ownsHandle)
        {
            DeviceLifetime.AddLease();
            Lifetime.AddCleanup(DeviceLifetime.RemoveLease);
        }
    }

    /// <summary>
    /// Sets a debug name for this texture, visible in GPU debugging tools.
    /// </summary>
    /// <param name="name">The debug name.</param>
    public void SetName(string name)
    {
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        SDL_SetGPUTextureName(DeviceHandle, Handle, utf8.Span);
    }

    /// <inheritdoc/>
    public bool Equals(GpuTexture? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GpuTexture other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two GPU texture wrappers by underlying native identity.</summary>
    public static bool operator ==(GpuTexture? left, GpuTexture? right) => Equals(left, right);
    /// <summary>Compares two GPU texture wrappers by underlying native identity.</summary>
    public static bool operator !=(GpuTexture? left, GpuTexture? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null && DeviceLifetime.IsAlive)
        {
            Lifetime.Release(() => SDL_ReleaseGPUTexture(DeviceHandle, _handle));
        }
        _handle = null;
    }
}
