using SdlSharp.Graphics.Gpu;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Render;

namespace SdlSharp.Graphics;

/// <summary>Custom fragment shading for the SDL GPU renderer. Dispose before its renderer and all referenced GPU resources.</summary>
public sealed unsafe class GpuRenderState : IDisposable
{
    private Native.SDL_GPURenderState* _handle;
    internal readonly Renderer Renderer;
    private readonly NativeLifetime _lifetime;
    private readonly List<NativeLifetime> _retained;

    internal Native.SDL_GPURenderState* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            _lifetime.Check();
            return _handle;
        }
    }

    private GpuRenderState(Renderer renderer, Native.SDL_GPURenderState* handle, List<NativeLifetime> retained)
    {
        Renderer = new Renderer(renderer.Handle, ownsHandle: false);
        _handle = handle;
        _retained = retained;
        _lifetime = NativeLifetime.Get(typeof(GpuRenderState), (nint)handle, true, threadAffine: true);
    }

    /// <summary>Creates custom render state and retains the shader and additional resources until disposal.</summary>
    public static GpuRenderState Create(Renderer renderer, GpuShader fragmentShader, ReadOnlySpan<GpuTextureSamplerBinding> samplers = default,
        ReadOnlySpan<GpuTexture> storageTextures = default, ReadOnlySpan<GpuBuffer> storageBuffers = default, PropertyGroup? properties = null)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(fragmentShader);
        using var device = renderer.GetGpuDevice();
        var retained = new List<NativeLifetime>(2 + samplers.Length * 2 + storageTextures.Length + storageBuffers.Length);

        void Retain(NativeLifetime lifetime, NativeLifetime resourceDeviceLifetime)
        {
            if (!ReferenceEquals(device.Lifetime, resourceDeviceLifetime))
                throw new ArgumentException("All render-state resources must belong to the renderer's GPU device.");
            lifetime.AddLease();
            retained.Add(lifetime);
        }

        try
        {
            renderer.Lifetime.AddLease();
            retained.Add(renderer.Lifetime);
            Retain(fragmentShader.Lifetime, fragmentShader.DeviceLifetime);

            Span<Native.SDL_GPUTextureSamplerBinding> bindings = samplers.Length <= 64
                ? stackalloc Native.SDL_GPUTextureSamplerBinding[samplers.Length]
                : new Native.SDL_GPUTextureSamplerBinding[samplers.Length];
            for (var i = 0; i < samplers.Length; i++)
            {
                ArgumentNullException.ThrowIfNull(samplers[i].Texture, nameof(samplers));
                ArgumentNullException.ThrowIfNull(samplers[i].Sampler, nameof(samplers));
                if (samplers[i].Texture.OwnerCommand != null) throw new ArgumentException("Swapchain textures cannot be retained by render state.");
                Retain(samplers[i].Texture.Lifetime, samplers[i].Texture.DeviceLifetime);
                Retain(samplers[i].Sampler.Lifetime, samplers[i].Sampler.DeviceLifetime);
                bindings[i] = new() { texture = samplers[i].Texture.Handle, sampler = samplers[i].Sampler.Handle };
            }

            Span<nint> textures = storageTextures.Length <= 64
                ? stackalloc nint[storageTextures.Length]
                : new nint[storageTextures.Length];
            for (var i = 0; i < storageTextures.Length; i++)
            {
                ArgumentNullException.ThrowIfNull(storageTextures[i], nameof(storageTextures));
                if (storageTextures[i].OwnerCommand != null) throw new ArgumentException("Swapchain textures cannot be retained by render state.");
                Retain(storageTextures[i].Lifetime, storageTextures[i].DeviceLifetime);
                textures[i] = (nint)storageTextures[i].Handle;
            }

            Span<nint> buffers = storageBuffers.Length <= 64
                ? stackalloc nint[storageBuffers.Length]
                : new nint[storageBuffers.Length];
            for (var i = 0; i < storageBuffers.Length; i++)
            {
                ArgumentNullException.ThrowIfNull(storageBuffers[i], nameof(storageBuffers));
                Retain(storageBuffers[i].Lifetime, storageBuffers[i].DeviceLifetime);
                buffers[i] = (nint)storageBuffers[i].Handle;
            }

            fixed (Native.SDL_GPUTextureSamplerBinding* b = bindings)
            fixed (nint* t = textures)
            fixed (nint* p = buffers)
            {
                var info = new Native.SDL_GPURenderStateCreateInfo
                {
                    fragment_shader = fragmentShader.Handle,
                    num_sampler_bindings = bindings.Length,
                    sampler_bindings = b,
                    num_storage_textures = textures.Length,
                    storage_textures = (Native.SDL_GPUTexture**)t,
                    num_storage_buffers = buffers.Length,
                    storage_buffers = (Native.SDL_GPUBuffer**)p,
                    props = properties?.Id ?? default
                };
                return new(renderer, Check(SDL_CreateGPURenderState(renderer.Handle, &info)), retained);
            }
        }
        catch
        {
            foreach (var lease in retained) lease.RemoveLease();
            throw;
        }
    }

    /// <summary>Copies fragment uniform data for a slot.</summary>
    public void SetFragmentUniforms(uint slot, ReadOnlySpan<byte> data)
    {
        fixed (byte* p = data) Check(SDL_SetGPURenderStateFragmentUniforms(Handle, slot, p, (uint)data.Length));
    }

    /// <summary>Copies a typed fragment uniform structure for a slot.</summary>
    public void SetFragmentUniforms<T>(uint slot, in T data) where T : unmanaged
    {
        fixed (T* p = &data) Check(SDL_SetGPURenderStateFragmentUniforms(Handle, slot, p, (uint)sizeof(T)));
    }

    /// <summary>Copies a typed span of fragment uniform values for a slot.</summary>
    public void SetFragmentUniforms<T>(uint slot, ReadOnlySpan<T> data) where T : unmanaged
    {
        var byteLength = checked((uint)((ulong)data.Length * (uint)sizeof(T)));
        fixed (T* p = data) Check(SDL_SetGPURenderStateFragmentUniforms(Handle, slot, p, byteLength));
    }

    /// <summary>Flushes queued draws, clears this state if active, and releases it and its dependencies.</summary>
    public void Dispose()
    {
        if (_handle == null) return;
        _lifetime.EnsureCanDestroy();
        Renderer.Flush();
        if (ReferenceEquals(Renderer.Lifetime.Attachment, this)) Renderer.SetGpuRenderState(null);
        _lifetime.Release(() => SDL_DestroyGPURenderState(_handle));
        _handle = null;
        foreach (var lease in _retained) lease.RemoveLease();
        _retained.Clear();
        Renderer.Dispose();
    }
}
