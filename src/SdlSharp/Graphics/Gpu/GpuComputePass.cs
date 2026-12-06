using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU compute pass (SDL_GPUComputePass).
/// Compute passes record compute dispatch commands and are ended by calling <see cref="End"/> or disposing.
/// </summary>
public sealed unsafe class GpuComputePass : IDisposable
{
    private readonly GpuCommandBuffer _command;

    internal SDL_GPUComputePass* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            _command.CheckPass(this);
            return _handle;
        }
    }

    private SDL_GPUComputePass* _handle;

    internal GpuComputePass(GpuCommandBuffer command, SDL_GPUComputePass* handle) { _command = command; command.BeginPass(this); _handle = handle; }

    /// <summary>Binds a compute pipeline for subsequent dispatch commands.</summary>
    public void BindPipeline(GpuComputePipeline pipeline)
    {
        var handle = Handle;
        SDL_BindGPUComputePipeline(handle, _command.Use(pipeline));
    }

    /// <summary>Binds texture-sampler pairs to compute shader sampler slots.</summary>
    public void BindSamplers(uint firstSlot, ReadOnlySpan<GpuTextureSamplerBinding> bindings)
    {
        var handle = Handle;
        Span<SDL_GPUTextureSamplerBinding> native = bindings.Length <= 64 ? stackalloc SDL_GPUTextureSamplerBinding[bindings.Length] : new SDL_GPUTextureSamplerBinding[bindings.Length];
        for (var i = 0; i < bindings.Length; i++) native[i] = bindings[i].ToNative(_command);
        fixed (SDL_GPUTextureSamplerBinding* p = native)
            SDL_BindGPUComputeSamplers(handle, firstSlot, p, (uint)bindings.Length);
    }

    /// <summary>Binds storage textures to compute shader storage texture slots.</summary>
    public void BindStorageTextures(uint firstSlot, ReadOnlySpan<GpuTexture> textures)
    {
        var handle = Handle;
        Span<nint> addresses = textures.Length <= 64 ? stackalloc nint[textures.Length] : new nint[textures.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUTexture**)rawPointers;
            for (var i = 0; i < textures.Length; i++) pointers[i] = _command.Use(textures[i]);
            SDL_BindGPUComputeStorageTextures(handle, firstSlot, pointers, (uint)textures.Length);
        }
    }

    /// <summary>Binds storage buffers to compute shader storage buffer slots.</summary>
    public void BindStorageBuffers(uint firstSlot, ReadOnlySpan<GpuBuffer> buffers)
    {
        var handle = Handle;
        Span<nint> addresses = buffers.Length <= 64 ? stackalloc nint[buffers.Length] : new nint[buffers.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUBuffer**)rawPointers;
            for (var i = 0; i < buffers.Length; i++) pointers[i] = _command.Use(buffers[i]);
            SDL_BindGPUComputeStorageBuffers(handle, firstSlot, pointers, (uint)buffers.Length);
        }
    }

    /// <summary>Dispatches compute work groups.</summary>
    public void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ) =>
        SDL_DispatchGPUCompute(Handle, groupCountX, groupCountY, groupCountZ);

    /// <summary>Dispatches compute work using indirect arguments from a buffer.</summary>
    public void DispatchIndirect(GpuBuffer buffer, uint offset)
    {
        var handle = Handle;
        SDL_DispatchGPUComputeIndirect(handle, _command.Use(buffer), offset);
    }

    /// <summary>Ends the compute pass.</summary>
    public void End()
    {
        var handle = Handle;
        _command.EndPass(this);
        _handle = null;
        SDL_EndGPUComputePass(handle);
    }

    /// <summary>Ends this pass once.</summary>
    public void Dispose() { if (_handle != null) End(); }
}
