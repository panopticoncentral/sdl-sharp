using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU command buffer (SDL_GPUCommandBuffer).
/// Command buffers record GPU commands that are submitted for execution.
/// </summary>
public sealed unsafe class GpuCommandBuffer : IDisposable
{
    private readonly GpuDevice _device;
    internal readonly NativeLifetime Lifetime;
    private HashSet<NativeLifetime>? _resources;
    private Dictionary<object, IDisposable>? _dependencies;
    private List<NativeLifetime>? _swapchainWindows;
    private object? _activePass;
    private bool _hasSwapchain;

    internal void CheckDevice(GpuDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        _ = Handle;
        device.Lifetime.Check();
        if (!ReferenceEquals(device.Lifetime, _device.Lifetime)) throw new ArgumentException("The command buffer belongs to a different GPU device.", nameof(device));
    }

    internal void RetainResource(NativeLifetime resource, NativeLifetime deviceLifetime)
    {
        _ = Handle;
        if (!ReferenceEquals(deviceLifetime, _device.Lifetime)) throw new ArgumentException("GPU resources must belong to this command buffer's device.");
        _resources ??= [];
        if (_resources.Add(resource)) resource.AddLease();
    }

    internal void RetainDependency(object key, Func<IDisposable> retain)
    {
        _ = Handle;
        _dependencies ??= [];
        if (!_dependencies.ContainsKey(key)) _dependencies[key] = retain();
    }

    internal void CheckIdle()
    {
        _ = Handle;
        if (_activePass != null) throw new InvalidOperationException("End the current GPU pass first.");
    }

    internal void BeginPass(object pass) { CheckIdle(); _activePass = pass; }

    internal void CheckPass(object pass)
    {
        _ = Handle;
        if (!ReferenceEquals(_activePass, pass)) throw new InvalidOperationException("This GPU pass is no longer active.");
    }

    internal void EndPass(object pass) { CheckPass(pass); _activePass = null; }

    private void UseLifetime(NativeLifetime lifetime, NativeLifetime deviceLifetime)
    {
        _ = Handle;
        if (!ReferenceEquals(deviceLifetime, _device.Lifetime)) throw new ArgumentException("GPU resources must belong to this command buffer's device.");
        _resources ??= [];
        if (_resources.Add(lifetime)) lifetime.AddLease();
    }

    internal SDL_GPUBuffer* Use(GpuBuffer resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUTexture* Use(GpuTexture resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        if (resource.OwnerCommand != null && resource.OwnerCommand != this) throw new ArgumentException("A swapchain texture can only be used by its acquiring command buffer.");
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUSampler* Use(GpuSampler resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUShader* Use(GpuShader resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUGraphicsPipeline* Use(GpuGraphicsPipeline resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUComputePipeline* Use(GpuComputePipeline resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUTransferBuffer* Use(GpuTransferBuffer resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal SDL_GPUFence* Use(GpuFence resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        UseLifetime(resource.Lifetime, resource.DeviceLifetime);
        return resource.Handle;
    }

    internal void Complete()
    {
        _handle = null;
        _activePass = null;
        if (_swapchainWindows != null)
        {
            foreach (var windowLifetime in _swapchainWindows)
                _device.ReleaseSwapchainClaim(windowLifetime);
            _swapchainWindows.Clear();
        }
        if (_resources != null)
        {
            foreach (var resource in _resources) resource.RemoveLease();
            _resources.Clear();
        }
        if (_dependencies != null)
        {
            foreach (var lease in _dependencies.Values) lease.Dispose();
            _dependencies.Clear();
        }
        Lifetime.Invalidate();
        _device.Lifetime.RemoveLease();
    }

    /// <summary>
    /// Completes an unsubmitted command buffer safely (ending any active pass, then submitting
    /// if a swapchain texture was acquired or canceling otherwise) so stack unwinding never
    /// masks exceptions or leaks device/window leases.
    /// </summary>
    public void Dispose()
    {
        if (_handle == null) return;
        try
        {
            if (_activePass is IDisposable pass) pass.Dispose();
            else _activePass = null;

            var handle = _handle;
            if (handle == null) return;
            if (_hasSwapchain) _ = SDL_SubmitGPUCommandBuffer(handle);
            else _ = SDL_CancelGPUCommandBuffer(handle);
        }
        finally
        {
            if (_handle != null || Lifetime.IsAlive) Complete();
        }
    }

    internal SDL_GPUCommandBuffer* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private SDL_GPUCommandBuffer* _handle;
    private SDL_GPUCommandBuffer* IdleHandle { get { CheckIdle(); return Handle; } }

    internal GpuCommandBuffer(GpuDevice device, SDL_GPUCommandBuffer* handle)
    {
        _device = device;
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GpuCommandBuffer), (nint)handle, true, threadAffine: true, parent: device.Lifetime);
        device.Lifetime.AddLease();
    }

    /// <summary>Begins a render pass with a single color target and no depth/stencil target.</summary>
    public GpuRenderPass BeginRenderPass(in GpuColorTargetInfo colorTarget)
    {
        CheckIdle();
        var native = colorTarget.ToNative(this);
        return new(this, Check(SDL_BeginGPURenderPass(Handle, &native, 1, null)));
    }

    /// <summary>Begins a render pass with the specified color targets and no depth/stencil target.</summary>
    public GpuRenderPass BeginRenderPass(ReadOnlySpan<GpuColorTargetInfo> colorTargets)
    {
        CheckIdle();
        Span<SDL_GPUColorTargetInfo> native = colorTargets.Length <= 64 ? stackalloc SDL_GPUColorTargetInfo[colorTargets.Length] : new SDL_GPUColorTargetInfo[colorTargets.Length];
        for (var i = 0; i < colorTargets.Length; i++) native[i] = colorTargets[i].ToNative(this);
        fixed (SDL_GPUColorTargetInfo* p = native)
            return new(this, Check(SDL_BeginGPURenderPass(Handle, p, (uint)colorTargets.Length, null)));
    }

    /// <summary>Begins a render pass with the specified color targets and a depth/stencil target.</summary>
    public GpuRenderPass BeginRenderPass(ReadOnlySpan<GpuColorTargetInfo> colorTargets, in GpuDepthStencilTargetInfo depthStencilTarget)
    {
        CheckIdle();
        Span<SDL_GPUColorTargetInfo> native = colorTargets.Length <= 64 ? stackalloc SDL_GPUColorTargetInfo[colorTargets.Length] : new SDL_GPUColorTargetInfo[colorTargets.Length];
        for (var i = 0; i < colorTargets.Length; i++) native[i] = colorTargets[i].ToNative(this);
        var nativeDepth = depthStencilTarget.ToNative(this);
        fixed (SDL_GPUColorTargetInfo* p = native)
            return new(this, Check(SDL_BeginGPURenderPass(Handle, p, (uint)colorTargets.Length, &nativeDepth)));
    }

    /// <summary>Begins a compute pass with the specified read-write storage bindings.</summary>
    public GpuComputePass BeginComputePass(ReadOnlySpan<GpuStorageTextureReadWriteBinding> storageTextures, ReadOnlySpan<GpuStorageBufferReadWriteBinding> storageBuffers)
    {
        CheckIdle();
        Span<SDL_GPUStorageTextureReadWriteBinding> nativeTextures = storageTextures.Length <= 64 ? stackalloc SDL_GPUStorageTextureReadWriteBinding[storageTextures.Length] : new SDL_GPUStorageTextureReadWriteBinding[storageTextures.Length];
        for (var i = 0; i < storageTextures.Length; i++) nativeTextures[i] = storageTextures[i].ToNative(this);
        Span<SDL_GPUStorageBufferReadWriteBinding> nativeBuffers = storageBuffers.Length <= 64 ? stackalloc SDL_GPUStorageBufferReadWriteBinding[storageBuffers.Length] : new SDL_GPUStorageBufferReadWriteBinding[storageBuffers.Length];
        for (var i = 0; i < storageBuffers.Length; i++) nativeBuffers[i] = storageBuffers[i].ToNative(this);
        fixed (SDL_GPUStorageTextureReadWriteBinding* pt = nativeTextures)
        fixed (SDL_GPUStorageBufferReadWriteBinding* pb = nativeBuffers)
            return new(this, Check(SDL_BeginGPUComputePass(Handle, pt, (uint)storageTextures.Length, pb, (uint)storageBuffers.Length)));
    }

    /// <summary>Begins a copy pass for transferring data between CPU and GPU resources.</summary>
    public GpuCopyPass BeginCopyPass() { CheckIdle(); return new(this, Check(SDL_BeginGPUCopyPass(Handle))); }

    /// <summary>Pushes uniform data for a vertex shader slot.</summary>
    public void PushVertexUniformData<T>(uint slot, in T data) where T : unmanaged
    {
        fixed (T* p = &data)
            SDL_PushGPUVertexUniformData(Handle, slot, p, (uint)sizeof(T));
    }

    /// <summary>Pushes uniform data for a vertex shader slot.</summary>
    public void PushVertexUniformData(uint slot, ReadOnlySpan<byte> data)
    {
        fixed (byte* p = data)
            SDL_PushGPUVertexUniformData(Handle, slot, p, (uint)data.Length);
    }

    /// <summary>Pushes uniform data for a vertex shader slot.</summary>
    public void PushVertexUniformData<T>(uint slot, ReadOnlySpan<T> data) where T : unmanaged
    {
        var byteLength = checked((uint)((ulong)data.Length * (uint)sizeof(T)));
        fixed (T* p = data)
            SDL_PushGPUVertexUniformData(Handle, slot, p, byteLength);
    }

    /// <summary>Pushes uniform data for a fragment shader slot.</summary>
    public void PushFragmentUniformData<T>(uint slot, in T data) where T : unmanaged
    {
        fixed (T* p = &data)
            SDL_PushGPUFragmentUniformData(Handle, slot, p, (uint)sizeof(T));
    }

    /// <summary>Pushes uniform data for a fragment shader slot.</summary>
    public void PushFragmentUniformData(uint slot, ReadOnlySpan<byte> data)
    {
        fixed (byte* p = data)
            SDL_PushGPUFragmentUniformData(Handle, slot, p, (uint)data.Length);
    }

    /// <summary>Pushes uniform data for a fragment shader slot.</summary>
    public void PushFragmentUniformData<T>(uint slot, ReadOnlySpan<T> data) where T : unmanaged
    {
        var byteLength = checked((uint)((ulong)data.Length * (uint)sizeof(T)));
        fixed (T* p = data)
            SDL_PushGPUFragmentUniformData(Handle, slot, p, byteLength);
    }

    /// <summary>Pushes uniform data for a compute shader slot.</summary>
    public void PushComputeUniformData<T>(uint slot, in T data) where T : unmanaged
    {
        fixed (T* p = &data)
            SDL_PushGPUComputeUniformData(Handle, slot, p, (uint)sizeof(T));
    }

    /// <summary>Pushes uniform data for a compute shader slot.</summary>
    public void PushComputeUniformData(uint slot, ReadOnlySpan<byte> data)
    {
        fixed (byte* p = data)
            SDL_PushGPUComputeUniformData(Handle, slot, p, (uint)data.Length);
    }

    /// <summary>Pushes uniform data for a compute shader slot.</summary>
    public void PushComputeUniformData<T>(uint slot, ReadOnlySpan<T> data) where T : unmanaged
    {
        var byteLength = checked((uint)((ulong)data.Length * (uint)sizeof(T)));
        fixed (T* p = data)
            SDL_PushGPUComputeUniformData(Handle, slot, p, byteLength);
    }

    /// <summary>Generates mipmaps for the specified texture.</summary>
    public void GenerateMipmaps(GpuTexture texture) =>
        SDL_GenerateMipmapsForGPUTexture(IdleHandle, Use(texture));

    /// <summary>Blits (copies with potential scaling/filtering) between texture regions.</summary>
    public void Blit(in GpuBlitInfo info)
    {
        CheckIdle();
        var native = info.ToNative(this);
        SDL_BlitGPUTexture(Handle, &native);
    }

    /// <summary>
    /// Acquires a swapchain texture for rendering to a window.
    /// Returns null when no texture is available this frame (too many frames in flight) — skip rendering.
    /// </summary>
    public GpuTexture? AcquireSwapchainTexture(Window window, out Size size)
    {
        CheckIdle();
        _device.CheckClaim(window);
        SDL_GPUTexture* tex;
        uint w, h;
        Check(SDL_AcquireGPUSwapchainTexture(Handle, window.Handle, &tex, &w, &h));
        size = new Size((int)w, (int)h);
        if (tex == null) return null;
        return TrackSwapchainTexture(window, tex);
    }

    /// <summary>
    /// Waits for and acquires a swapchain texture for rendering to a window.
    /// Returns null when no texture is available (e.g. the window is minimized) — skip rendering.
    /// </summary>
    public GpuTexture? WaitAndAcquireSwapchainTexture(Window window, out Size size)
    {
        CheckIdle();
        _device.CheckClaim(window);
        SDL_GPUTexture* tex;
        uint w, h;
        Check(SDL_WaitAndAcquireGPUSwapchainTexture(Handle, window.Handle, &tex, &w, &h));
        size = new Size((int)w, (int)h);
        if (tex == null) return null;
        return TrackSwapchainTexture(window, tex);
    }

    private GpuTexture TrackSwapchainTexture(Window window, SDL_GPUTexture* tex)
    {
        _hasSwapchain = true;
        UseLifetime(window.Lifetime, _device.Lifetime);
        _device.RetainSwapchainClaim(window);
        _swapchainWindows ??= [];
        _swapchainWindows.Add(window.Lifetime);
        return new GpuTexture(_device, tex, ownsHandle: false, parent: Lifetime) { OwnerCommand = this };
    }

    /// <summary>Submits the command buffer for execution by the GPU.</summary>
    public void Submit()
    {
        CheckIdle();
        var handle = Handle;
        try { Check(SDL_SubmitGPUCommandBuffer(handle)); }
        finally { Complete(); }
    }

    /// <summary>Submits the command buffer and acquires a fence that is signaled when execution completes.</summary>
    public GpuFence SubmitAndAcquireFence()
    {
        CheckIdle();
        var handle = Handle;
        try { return new(_device, Check(SDL_SubmitGPUCommandBufferAndAcquireFence(handle))); }
        finally { Complete(); }
    }

    /// <summary>Cancels the command buffer, discarding all recorded commands.</summary>
    public void Cancel()
    {
        CheckIdle();
        if (_hasSwapchain) throw new InvalidOperationException("Submit a command buffer after acquiring a swapchain texture; SDL does not permit cancellation.");
        var handle = Handle;
        try { Check(SDL_CancelGPUCommandBuffer(handle)); }
        finally { Complete(); }
    }

    /// <summary>Inserts a debug label into the command buffer for GPU debugging tools.</summary>
    public void InsertDebugLabel(string text)
    {
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[128], nameof(text));
        SDL_InsertGPUDebugLabel(Handle, utf8.Span);
    }

    /// <summary>Pushes a named debug group onto the command buffer for GPU debugging tools.</summary>
    public void PushDebugGroup(string name)
    {
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        SDL_PushGPUDebugGroup(Handle, utf8.Span);
    }

    /// <summary>Pops the most recent debug group from the command buffer.</summary>
    public void PopDebugGroup() => SDL_PopGPUDebugGroup(Handle);
}
