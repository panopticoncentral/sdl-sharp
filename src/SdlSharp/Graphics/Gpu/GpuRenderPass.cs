using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU render pass (SDL_GPURenderPass).
/// Render passes record draw commands and are ended by calling <see cref="End"/> or disposing.
/// </summary>
public sealed unsafe class GpuRenderPass : IDisposable
{
    private readonly GpuCommandBuffer _command;

    internal void CheckCommand(GpuCommandBuffer command)
    {
        _ = Handle;
        if (!ReferenceEquals(_command, command)) throw new ArgumentException("The render pass belongs to a different command buffer.", nameof(command));
    }

    internal SDL_GPURenderPass* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            _command.CheckPass(this);
            return _handle;
        }
    }

    private SDL_GPURenderPass* _handle;

    internal GpuRenderPass(GpuCommandBuffer command, SDL_GPURenderPass* handle) { _command = command; command.BeginPass(this); _handle = handle; }

    /// <summary>Binds a graphics pipeline for subsequent draw commands.</summary>
    public void BindGraphicsPipeline(GpuGraphicsPipeline pipeline)
    {
        var handle = Handle;
        SDL_BindGPUGraphicsPipeline(handle, _command.Use(pipeline));
    }

    /// <summary>Sets the viewport for the render pass.</summary>
    public void SetViewport(in GpuViewport viewport)
    {
        var handle = Handle;
        var native = viewport.ToNative();
        SDL_SetGPUViewport(handle, &native);
    }

    /// <summary>Sets the scissor rectangle for the render pass.</summary>
    public void SetScissor(Rectangle scissor)
    {
        var handle = Handle;
        var native = scissor.ToNative();
        SDL_SetGPUScissor(handle, &native);
    }

    /// <summary>Sets the blend constant color values.</summary>
    public void SetBlendConstants(FColor constants) =>
        SDL_SetGPUBlendConstants(Handle, constants.ToNative());

    /// <summary>Sets the stencil reference value.</summary>
    public void SetStencilReference(byte reference) =>
        SDL_SetGPUStencilReference(Handle, reference);

    /// <summary>Binds vertex buffers to the render pass.</summary>
    public void BindVertexBuffers(uint firstSlot, ReadOnlySpan<GpuBufferBinding> bindings)
    {
        var handle = Handle;
        Span<SDL_GPUBufferBinding> native = bindings.Length <= 64 ? stackalloc SDL_GPUBufferBinding[bindings.Length] : new SDL_GPUBufferBinding[bindings.Length];
        for (var i = 0; i < bindings.Length; i++) native[i] = bindings[i].ToNative(_command);
        fixed (SDL_GPUBufferBinding* p = native)
            SDL_BindGPUVertexBuffers(handle, firstSlot, p, (uint)bindings.Length);
    }

    /// <summary>Binds an index buffer to the render pass.</summary>
    public void BindIndexBuffer(in GpuBufferBinding binding, GpuIndexElementSize elementSize)
    {
        var handle = Handle;
        var native = binding.ToNative(_command);
        SDL_BindGPUIndexBuffer(handle, &native, (SDL_GPUIndexElementSize)elementSize);
    }

    /// <summary>Binds texture-sampler pairs to vertex shader sampler slots.</summary>
    public void BindVertexSamplers(uint firstSlot, ReadOnlySpan<GpuTextureSamplerBinding> bindings)
    {
        var handle = Handle;
        Span<SDL_GPUTextureSamplerBinding> native = bindings.Length <= 64 ? stackalloc SDL_GPUTextureSamplerBinding[bindings.Length] : new SDL_GPUTextureSamplerBinding[bindings.Length];
        for (var i = 0; i < bindings.Length; i++) native[i] = bindings[i].ToNative(_command);
        fixed (SDL_GPUTextureSamplerBinding* p = native)
            SDL_BindGPUVertexSamplers(handle, firstSlot, p, (uint)bindings.Length);
    }

    /// <summary>Binds texture-sampler pairs to fragment shader sampler slots.</summary>
    public void BindFragmentSamplers(uint firstSlot, ReadOnlySpan<GpuTextureSamplerBinding> bindings)
    {
        var handle = Handle;
        Span<SDL_GPUTextureSamplerBinding> native = bindings.Length <= 64 ? stackalloc SDL_GPUTextureSamplerBinding[bindings.Length] : new SDL_GPUTextureSamplerBinding[bindings.Length];
        for (var i = 0; i < bindings.Length; i++) native[i] = bindings[i].ToNative(_command);
        fixed (SDL_GPUTextureSamplerBinding* p = native)
            SDL_BindGPUFragmentSamplers(handle, firstSlot, p, (uint)bindings.Length);
    }

    /// <summary>Binds storage textures to vertex shader storage texture slots.</summary>
    public void BindVertexStorageTextures(uint firstSlot, ReadOnlySpan<GpuTexture> textures)
    {
        var handle = Handle;
        Span<nint> addresses = textures.Length <= 64 ? stackalloc nint[textures.Length] : new nint[textures.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUTexture**)rawPointers;
            for (var i = 0; i < textures.Length; i++) pointers[i] = _command.Use(textures[i]);
            SDL_BindGPUVertexStorageTextures(handle, firstSlot, pointers, (uint)textures.Length);
        }
    }

    /// <summary>Binds storage textures to fragment shader storage texture slots.</summary>
    public void BindFragmentStorageTextures(uint firstSlot, ReadOnlySpan<GpuTexture> textures)
    {
        var handle = Handle;
        Span<nint> addresses = textures.Length <= 64 ? stackalloc nint[textures.Length] : new nint[textures.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUTexture**)rawPointers;
            for (var i = 0; i < textures.Length; i++) pointers[i] = _command.Use(textures[i]);
            SDL_BindGPUFragmentStorageTextures(handle, firstSlot, pointers, (uint)textures.Length);
        }
    }

    /// <summary>Binds storage buffers to vertex shader storage buffer slots.</summary>
    public void BindVertexStorageBuffers(uint firstSlot, ReadOnlySpan<GpuBuffer> buffers)
    {
        var handle = Handle;
        Span<nint> addresses = buffers.Length <= 64 ? stackalloc nint[buffers.Length] : new nint[buffers.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUBuffer**)rawPointers;
            for (var i = 0; i < buffers.Length; i++) pointers[i] = _command.Use(buffers[i]);
            SDL_BindGPUVertexStorageBuffers(handle, firstSlot, pointers, (uint)buffers.Length);
        }
    }

    /// <summary>Binds storage buffers to fragment shader storage buffer slots.</summary>
    public void BindFragmentStorageBuffers(uint firstSlot, ReadOnlySpan<GpuBuffer> buffers)
    {
        var handle = Handle;
        Span<nint> addresses = buffers.Length <= 64 ? stackalloc nint[buffers.Length] : new nint[buffers.Length];
        fixed (nint* rawPointers = addresses)
        {
            var pointers = (SDL_GPUBuffer**)rawPointers;
            for (var i = 0; i < buffers.Length; i++) pointers[i] = _command.Use(buffers[i]);
            SDL_BindGPUFragmentStorageBuffers(handle, firstSlot, pointers, (uint)buffers.Length);
        }
    }

    /// <summary>Draws non-indexed primitives.</summary>
    public void DrawPrimitives(uint numVertices, uint numInstances = 1, uint firstVertex = 0, uint firstInstance = 0) =>
        SDL_DrawGPUPrimitives(Handle, numVertices, numInstances, firstVertex, firstInstance);

    /// <summary>Draws indexed primitives.</summary>
    public void DrawIndexedPrimitives(uint numIndices, uint numInstances = 1, uint firstIndex = 0, int vertexOffset = 0, uint firstInstance = 0) =>
        SDL_DrawGPUIndexedPrimitives(Handle, numIndices, numInstances, firstIndex, vertexOffset, firstInstance);

    /// <summary>Draws primitives using indirect draw arguments from a buffer.</summary>
    public void DrawPrimitivesIndirect(GpuBuffer buffer, uint offset, uint drawCount)
    {
        var handle = Handle;
        SDL_DrawGPUPrimitivesIndirect(handle, _command.Use(buffer), offset, drawCount);
    }

    /// <summary>Draws indexed primitives using indirect draw arguments from a buffer.</summary>
    public void DrawIndexedPrimitivesIndirect(GpuBuffer buffer, uint offset, uint drawCount)
    {
        var handle = Handle;
        SDL_DrawGPUIndexedPrimitivesIndirect(handle, _command.Use(buffer), offset, drawCount);
    }

    /// <summary>Ends the render pass.</summary>
    public void End()
    {
        var handle = Handle;
        _command.EndPass(this);
        _handle = null;
        SDL_EndGPURenderPass(handle);
    }

    /// <summary>Ends this pass once.</summary>
    public void Dispose() { if (_handle != null) End(); }
}
