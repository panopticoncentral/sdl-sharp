using SdlSharp.Native;
using static SdlSharp.Native.Gpu;

namespace SdlSharp.Graphics.Gpu;

/// <summary>
/// A managed wrapper around an SDL GPU copy pass (SDL_GPUCopyPass).
/// Copy passes record data transfer operations and are ended by calling <see cref="End"/> or disposing.
/// </summary>
public sealed unsafe class GpuCopyPass : IDisposable
{
    private readonly GpuCommandBuffer _command;

    internal SDL_GPUCopyPass* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            _command.CheckPass(this);
            return _handle;
        }
    }

    private SDL_GPUCopyPass* _handle;

    internal GpuCopyPass(GpuCommandBuffer command, SDL_GPUCopyPass* handle) { _command = command; command.BeginPass(this); _handle = handle; }

    internal void CheckDevice(GpuDevice device) => _command.CheckDevice(device);

    internal void RetainTexture(GpuTexture texture) => _command.RetainResource(texture.Lifetime, texture.DeviceLifetime);

    /// <summary>Uploads data from a transfer buffer to a GPU texture.</summary>
    public void UploadToTexture(in GpuTextureTransferInfo source, in GpuTextureRegion destination, bool cycle = false)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var d = destination.ToNative(_command);
        SDL_UploadToGPUTexture(handle, &s, &d, cycle);
    }

    /// <summary>Uploads data from a transfer buffer to a GPU buffer.</summary>
    public void UploadToBuffer(in GpuTransferBufferLocation source, in GpuBufferRegion destination, bool cycle = false)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var d = destination.ToNative(_command);
        SDL_UploadToGPUBuffer(handle, &s, &d, cycle);
    }

    /// <summary>Copies data from one GPU texture to another.</summary>
    public void CopyTextureToTexture(in GpuTextureLocation source, in GpuTextureLocation destination, uint w, uint h, uint d, bool cycle = false)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var dst = destination.ToNative(_command);
        SDL_CopyGPUTextureToTexture(handle, &s, &dst, w, h, d, cycle);
    }

    /// <summary>Copies data from one GPU buffer to another.</summary>
    public void CopyBufferToBuffer(in GpuBufferLocation source, in GpuBufferLocation destination, uint size, bool cycle = false)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var dst = destination.ToNative(_command);
        SDL_CopyGPUBufferToBuffer(handle, &s, &dst, size, cycle);
    }

    /// <summary>Downloads data from a GPU texture to a transfer buffer.</summary>
    public void DownloadFromTexture(in GpuTextureRegion source, in GpuTextureTransferInfo destination)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var d = destination.ToNative(_command);
        SDL_DownloadFromGPUTexture(handle, &s, &d);
    }

    /// <summary>Downloads data from a GPU buffer to a transfer buffer.</summary>
    public void DownloadFromBuffer(in GpuBufferRegion source, in GpuTransferBufferLocation destination)
    {
        var handle = Handle;
        var s = source.ToNative(_command);
        var d = destination.ToNative(_command);
        SDL_DownloadFromGPUBuffer(handle, &s, &d);
    }

    /// <summary>Ends the copy pass.</summary>
    public void End()
    {
        var handle = Handle;
        _command.EndPass(this);
        _handle = null;
        SDL_EndGPUCopyPass(handle);
    }

    /// <summary>Ends this pass once.</summary>
    public void Dispose() { if (_handle != null) End(); }
}
