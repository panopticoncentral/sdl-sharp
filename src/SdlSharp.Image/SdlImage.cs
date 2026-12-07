using System.Runtime.InteropServices;
using SdlSharp.Graphics;
using SdlSharp.Graphics.Gpu;
using SdlSharp.Input;
using SDL_GPUTexture = SdlSharp.Native.SDL_GPUTexture;
using SDL_IOStream = SdlSharp.Native.SDL_IOStream;
using SDL_Surface = SdlSharp.Native.SDL_Surface;
using SDL_Texture = SdlSharp.Native.SDL_Texture;
using static SdlSharp.Native.Common;
using static SdlSharp.Image.Native.Image;

namespace SdlSharp.Image;

/// <summary>
/// High-level entry points for SDL3_image: version query, format probing, surface/texture/GPU texture
/// loading, image saving, clipboard images, and animated cursors.
/// </summary>
public static unsafe class SdlImage
{
    private static readonly ImageFormat[] ProbeOrder =
    [
        ImageFormat.Png, ImageFormat.Jpg, ImageFormat.Gif, ImageFormat.Webp, ImageFormat.Bmp,
        ImageFormat.Avif, ImageFormat.Jxl, ImageFormat.Qoi, ImageFormat.Tif, ImageFormat.Svg,
        ImageFormat.Ico, ImageFormat.Cur, ImageFormat.Ani, ImageFormat.Pnm, ImageFormat.Pcx,
        ImageFormat.Lbm, ImageFormat.Xcf, ImageFormat.Xpm, ImageFormat.Xv
    ];

    /// <summary>Gets the linked version of SDL3_image.</summary>
    public static System.Version Version
    {
        get
        {
            var v = IMG_Version();
            return new System.Version(v / 1000000, v / 1000 % 1000, v % 1000);
        }
    }

    // --- Surface loading ---

    /// <summary>Loads an image from a file path into a new <see cref="Surface"/>.</summary>
    public static Surface LoadSurface(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new Surface(Check(IMG_Load(pathUtf8.Span)));
    }

    /// <summary>Loads an image from a managed stream into a new <see cref="Surface"/>, leaving the stream open.</summary>
    public static Surface LoadSurface(Stream stream, string? type = null)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        SDL_Surface* result;
        if (type is null)
        {
            result = IMG_Load_IO(bridge.Handle, false);
        }
        else
        {
            using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
            result = IMG_LoadTyped_IO(bridge.Handle, false, typeUtf8.Span);
        }

        try
        {
            bridge.ThrowIfError();
            return new Surface(Check(result));
        }
        catch
        {
            if (result != null) SdlSharp.Native.Surface.SDL_DestroySurface(result);
            throw;
        }
    }

    /// <summary>Loads an image from encoded bytes in memory into a new <see cref="Surface"/>.</summary>
    public static Surface LoadSurface(ReadOnlySpan<byte> encoded, string? type = null)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded image data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return LoadSurface(stream, type);
        }
    }

    /// <summary>Loads an image of an explicit <see cref="ImageFormat"/> from a managed stream, leaving the stream open.</summary>
    public static Surface LoadSurface(Stream stream, ImageFormat format)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = format switch
        {
            ImageFormat.Avif => IMG_LoadAVIF_IO(bridge.Handle),
            ImageFormat.Bmp => IMG_LoadBMP_IO(bridge.Handle),
            ImageFormat.Cur => IMG_LoadCUR_IO(bridge.Handle),
            ImageFormat.Gif => IMG_LoadGIF_IO(bridge.Handle),
            ImageFormat.Ico => IMG_LoadICO_IO(bridge.Handle),
            ImageFormat.Jpg => IMG_LoadJPG_IO(bridge.Handle),
            ImageFormat.Jxl => IMG_LoadJXL_IO(bridge.Handle),
            ImageFormat.Lbm => IMG_LoadLBM_IO(bridge.Handle),
            ImageFormat.Pcx => IMG_LoadPCX_IO(bridge.Handle),
            ImageFormat.Png => IMG_LoadPNG_IO(bridge.Handle),
            ImageFormat.Pnm => IMG_LoadPNM_IO(bridge.Handle),
            ImageFormat.Qoi => IMG_LoadQOI_IO(bridge.Handle),
            ImageFormat.Svg => IMG_LoadSVG_IO(bridge.Handle),
            ImageFormat.Tga => IMG_LoadTGA_IO(bridge.Handle),
            ImageFormat.Tif => IMG_LoadTIF_IO(bridge.Handle),
            ImageFormat.Webp => IMG_LoadWEBP_IO(bridge.Handle),
            ImageFormat.Xcf => IMG_LoadXCF_IO(bridge.Handle),
            ImageFormat.Xpm => IMG_LoadXPM_IO(bridge.Handle),
            ImageFormat.Xv => IMG_LoadXV_IO(bridge.Handle),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Format does not have a single-frame surface loader.")
        };

        try
        {
            bridge.ThrowIfError();
            return new Surface(Check(result));
        }
        catch
        {
            if (result != null) SdlSharp.Native.Surface.SDL_DestroySurface(result);
            throw;
        }
    }

    /// <summary>Loads an image of an explicit <see cref="ImageFormat"/> from encoded bytes in memory.</summary>
    public static Surface LoadSurface(ReadOnlySpan<byte> encoded, ImageFormat format)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded image data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return LoadSurface(stream, format);
        }
    }

    /// <summary>Rasterizes an SVG image from a managed stream at the specified pixel dimensions, leaving the stream open.</summary>
    public static Surface LoadSizedSvg(Stream stream, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = IMG_LoadSizedSVG_IO(bridge.Handle, width, height);
        try
        {
            bridge.ThrowIfError();
            return new Surface(Check(result));
        }
        catch
        {
            if (result != null) SdlSharp.Native.Surface.SDL_DestroySurface(result);
            throw;
        }
    }

    /// <summary>Rasterizes an SVG image from encoded bytes in memory at the specified pixel dimensions.</summary>
    public static Surface LoadSizedSvg(ReadOnlySpan<byte> encoded, int width, int height)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded SVG data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return LoadSizedSvg(stream, width, height);
        }
    }

    /// <summary>Decodes an XPM image directly from an array of XPM source lines.</summary>
    public static Surface ReadXpmFromArray(ReadOnlySpan<string> lines, bool rgb888 = false)
    {
        if (lines.IsEmpty) throw new ArgumentException("XPM array cannot be empty.", nameof(lines));

        var handles = new GCHandle[lines.Length];
        var pointers = new byte*[lines.Length + 1];
        try
        {
            for (var i = 0; i < lines.Length; i++)
            {
                var utf8 = RequireUtf8(lines[i], nameof(lines));
                handles[i] = GCHandle.Alloc(utf8, GCHandleType.Pinned);
                pointers[i] = (byte*)handles[i].AddrOfPinnedObject();
            }

            pointers[lines.Length] = null;
            fixed (byte** ptr = pointers)
            {
                var surface = rgb888 ? IMG_ReadXPMFromArrayToRGB888(ptr) : IMG_ReadXPMFromArray(ptr);
                return new Surface(Check(surface));
            }
        }
        finally
        {
            for (var i = 0; i < handles.Length; i++)
            {
                if (handles[i].IsAllocated) handles[i].Free();
            }
        }
    }

    // --- Format probing ---

    /// <summary>Checks whether the data in <paramref name="stream"/> matches <paramref name="format"/>, leaving the stream open.</summary>
    public static bool IsFormat(Stream stream, ImageFormat format)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = ProbeCore(bridge.Handle, format);
        bridge.ThrowIfError();
        return result;
    }

    /// <summary>Checks whether <paramref name="encoded"/> matches <paramref name="format"/>.</summary>
    public static bool IsFormat(ReadOnlySpan<byte> encoded, ImageFormat format)
    {
        if (encoded.IsEmpty) return false;
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return IsFormat(stream, format);
        }
    }

    /// <summary>Attempts to detect the image format of <paramref name="stream"/> using SDL3_image's format probes, leaving the stream open.</summary>
    public static ImageFormat? DetectFormat(Stream stream)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        foreach (var format in ProbeOrder)
        {
            if (ProbeCore(bridge.Handle, format))
            {
                bridge.ThrowIfError();
                return format;
            }

            bridge.ThrowIfError();
        }

        return null;
    }

    /// <summary>Attempts to detect the image format of <paramref name="encoded"/>.</summary>
    public static ImageFormat? DetectFormat(ReadOnlySpan<byte> encoded)
    {
        if (encoded.IsEmpty) return null;
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return DetectFormat(stream);
        }
    }

    private static bool ProbeCore(SDL_IOStream* io, ImageFormat format) => format switch
    {
        ImageFormat.Ani => IMG_isANI(io),
        ImageFormat.Avif => IMG_isAVIF(io),
        ImageFormat.Bmp => IMG_isBMP(io),
        ImageFormat.Cur => IMG_isCUR(io),
        ImageFormat.Gif => IMG_isGIF(io),
        ImageFormat.Ico => IMG_isICO(io),
        ImageFormat.Jpg => IMG_isJPG(io),
        ImageFormat.Jxl => IMG_isJXL(io),
        ImageFormat.Lbm => IMG_isLBM(io),
        ImageFormat.Pcx => IMG_isPCX(io),
        ImageFormat.Png => IMG_isPNG(io),
        ImageFormat.Pnm => IMG_isPNM(io),
        ImageFormat.Qoi => IMG_isQOI(io),
        ImageFormat.Svg => IMG_isSVG(io),
        ImageFormat.Tif => IMG_isTIF(io),
        ImageFormat.Webp => IMG_isWEBP(io),
        ImageFormat.Xcf => IMG_isXCF(io),
        ImageFormat.Xpm => IMG_isXPM(io),
        ImageFormat.Xv => IMG_isXV(io),
        ImageFormat.Tga => false,
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
    };

    // --- 2D Renderer texture loading ---

    /// <summary>Loads an image from a file path directly into a 2D <see cref="Texture"/> owned by <paramref name="renderer"/>.</summary>
    public static Texture LoadTexture(Renderer renderer, string path)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new Texture(Check(IMG_LoadTexture(renderer.Handle, pathUtf8.Span)), ownsHandle: true, parent: renderer.Lifetime);
    }

    /// <summary>Loads an image from a managed stream directly into a 2D <see cref="Texture"/>, leaving the stream open.</summary>
    public static Texture LoadTexture(Renderer renderer, Stream stream, string? type = null)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        var rendererHandle = renderer.Handle;
        using var bridge = SdlStreamBridge.ForReading(stream);
        SDL_Texture* result;
        if (type is null)
        {
            result = IMG_LoadTexture_IO(rendererHandle, bridge.Handle, false);
        }
        else
        {
            using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
            result = IMG_LoadTextureTyped_IO(rendererHandle, bridge.Handle, false, typeUtf8.Span);
        }

        try
        {
            bridge.ThrowIfError();
            return new Texture(Check(result), ownsHandle: true, parent: renderer.Lifetime);
        }
        catch
        {
            if (result != null) SdlSharp.Native.Render.SDL_DestroyTexture(result);
            throw;
        }
    }

    /// <summary>Loads an image from encoded bytes in memory directly into a 2D <see cref="Texture"/>.</summary>
    public static Texture LoadTexture(Renderer renderer, ReadOnlySpan<byte> encoded, string? type = null)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        if (encoded.IsEmpty) throw new ArgumentException("Encoded image data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return LoadTexture(renderer, stream, type);
        }
    }

    // --- GPU texture loading ---

    /// <summary>Loads an image from a file path directly into a <see cref="GpuTexture"/> via an active <see cref="GpuCopyPass"/>.</summary>
    public static GpuTexture LoadGpuTexture(GpuDevice device, GpuCopyPass copyPass, string path, out int width, out int height)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(copyPass);
        copyPass.CheckDevice(device);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        int w = 0, h = 0;
        var native = Check(IMG_LoadGPUTexture(device.Handle, copyPass.Handle, pathUtf8.Span, &w, &h));
        width = w;
        height = h;
        var texture = new GpuTexture(device, native, ownsHandle: true);
        copyPass.RetainTexture(texture);
        return texture;
    }

    /// <summary>Loads an image from a managed stream directly into a <see cref="GpuTexture"/> via an active <see cref="GpuCopyPass"/>, leaving the stream open.</summary>
    public static GpuTexture LoadGpuTexture(GpuDevice device, GpuCopyPass copyPass, Stream stream, out int width, out int height, string? type = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(copyPass);
        copyPass.CheckDevice(device);
        var deviceHandle = device.Handle;
        var copyPassHandle = copyPass.Handle;
        using var bridge = SdlStreamBridge.ForReading(stream);
        int w = 0, h = 0;
        SDL_GPUTexture* native;
        if (type is null)
        {
            native = IMG_LoadGPUTexture_IO(deviceHandle, copyPassHandle, bridge.Handle, false, &w, &h);
        }
        else
        {
            using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
            native = IMG_LoadGPUTextureTyped_IO(deviceHandle, copyPassHandle, bridge.Handle, false, typeUtf8.Span, &w, &h);
        }

        try
        {
            bridge.ThrowIfError();
            var checkedPtr = Check(native);
            width = w;
            height = h;
            var texture = new GpuTexture(device, checkedPtr, ownsHandle: true);
            copyPass.RetainTexture(texture);
            return texture;
        }
        catch
        {
            if (native != null) SdlSharp.Native.Gpu.SDL_ReleaseGPUTexture(deviceHandle, native);
            throw;
        }
    }

    /// <summary>Loads an image from encoded bytes directly into a <see cref="GpuTexture"/> via an active <see cref="GpuCopyPass"/>.</summary>
    public static GpuTexture LoadGpuTexture(GpuDevice device, GpuCopyPass copyPass, ReadOnlySpan<byte> encoded, out int width, out int height, string? type = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(copyPass);
        if (encoded.IsEmpty) throw new ArgumentException("Encoded image data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return LoadGpuTexture(device, copyPass, stream, out width, out height, type);
        }
    }

    // --- Surface saving ---

    /// <summary>Saves a surface to a file path, inferring the format from the extension.</summary>
    public static void Save(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_Save(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface to a managed stream using the specified format extension (e.g. "PNG", "JPG"), leaving the stream open.</summary>
    public static void Save(Surface surface, Stream stream, string type)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveTyped_IO(surface.Handle, bridge.Handle, false, typeUtf8.Span);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as AVIF to a file path.</summary>
    public static void SaveAvif(Surface surface, string path, int quality = 90)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveAVIF(surface.Handle, pathUtf8.Span, quality));
    }

    /// <summary>Saves a surface as AVIF to a managed stream, leaving the stream open.</summary>
    public static void SaveAvif(Surface surface, Stream stream, int quality = 90)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveAVIF_IO(surface.Handle, bridge.Handle, false, quality);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as BMP to a file path.</summary>
    public static void SaveBmp(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveBMP(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as BMP to a managed stream, leaving the stream open.</summary>
    public static void SaveBmp(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveBMP_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as CUR to a file path.</summary>
    public static void SaveCur(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveCUR(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as CUR to a managed stream, leaving the stream open.</summary>
    public static void SaveCur(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveCUR_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as GIF to a file path.</summary>
    public static void SaveGif(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveGIF(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as GIF to a managed stream, leaving the stream open.</summary>
    public static void SaveGif(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveGIF_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as ICO to a file path.</summary>
    public static void SaveIco(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveICO(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as ICO to a managed stream, leaving the stream open.</summary>
    public static void SaveIco(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveICO_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as JPEG to a file path.</summary>
    public static void SaveJpg(Surface surface, string path, int quality = 90)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveJPG(surface.Handle, pathUtf8.Span, quality));
    }

    /// <summary>Saves a surface as JPEG to a managed stream, leaving the stream open.</summary>
    public static void SaveJpg(Surface surface, Stream stream, int quality = 90)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveJPG_IO(surface.Handle, bridge.Handle, false, quality);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as PNG to a file path.</summary>
    public static void SavePng(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SavePNG(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as PNG to a managed stream, leaving the stream open.</summary>
    public static void SavePng(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SavePNG_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as TGA to a file path.</summary>
    public static void SaveTga(Surface surface, string path)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveTGA(surface.Handle, pathUtf8.Span));
    }

    /// <summary>Saves a surface as TGA to a managed stream, leaving the stream open.</summary>
    public static void SaveTga(Surface surface, Stream stream)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveTGA_IO(surface.Handle, bridge.Handle, false);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves a surface as WebP to a file path.</summary>
    public static void SaveWebp(Surface surface, string path, float quality = 90f)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveWEBP(surface.Handle, pathUtf8.Span, quality));
    }

    /// <summary>Saves a surface as WebP to a managed stream, leaving the stream open.</summary>
    public static void SaveWebp(Surface surface, Stream stream, float quality = 90f)
    {
        ArgumentNullException.ThrowIfNull(surface);
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveWEBP_IO(surface.Handle, bridge.Handle, false, quality);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    // --- Clipboard & Cursor ---

    /// <summary>Gets the image currently in the system clipboard as a new <see cref="Surface"/>, or <c>null</c> if none is available.</summary>
    public static Surface? GetClipboardImage()
    {
        var surface = IMG_GetClipboardImage();
        return surface == null ? null : new Surface(surface);
    }

    /// <summary>Creates an animated cursor from an <see cref="Animation"/>.</summary>
    public static Cursor CreateAnimatedCursor(Animation animation, int hotX, int hotY)
    {
        ArgumentNullException.ThrowIfNull(animation);
        return animation.CreateCursor(hotX, hotY);
    }
}

/// <summary>
/// Convenience extension methods integrating SDL3_image loaders with <see cref="Renderer"/>,
/// <see cref="GpuCopyPass"/>, and <see cref="Surface"/>.
/// </summary>
public static class SdlImageExtensions
{
    /// <summary>Loads an image from a file path directly into a 2D texture for this renderer.</summary>
    public static Texture LoadTexture(this Renderer renderer, string path) =>
        SdlImage.LoadTexture(renderer, path);

    /// <summary>Loads an image from a managed stream directly into a 2D texture for this renderer, leaving the stream open.</summary>
    public static Texture LoadTexture(this Renderer renderer, Stream stream, string? type = null) =>
        SdlImage.LoadTexture(renderer, stream, type);

    /// <summary>Loads an image from encoded bytes directly into a 2D texture for this renderer.</summary>
    public static Texture LoadTexture(this Renderer renderer, ReadOnlySpan<byte> encoded, string? type = null) =>
        SdlImage.LoadTexture(renderer, encoded, type);

    /// <summary>Loads an image from a file path directly into a <see cref="GpuTexture"/> using this copy pass.</summary>
    public static GpuTexture LoadGpuTexture(this GpuCopyPass copyPass, GpuDevice device, string path, out int width, out int height) =>
        SdlImage.LoadGpuTexture(device, copyPass, path, out width, out height);

    /// <summary>Loads an image from a managed stream directly into a <see cref="GpuTexture"/> using this copy pass, leaving the stream open.</summary>
    public static GpuTexture LoadGpuTexture(this GpuCopyPass copyPass, GpuDevice device, Stream stream, out int width, out int height, string? type = null) =>
        SdlImage.LoadGpuTexture(device, copyPass, stream, out width, out height, type);

    /// <summary>Loads an image from encoded bytes directly into a <see cref="GpuTexture"/> using this copy pass.</summary>
    public static GpuTexture LoadGpuTexture(this GpuCopyPass copyPass, GpuDevice device, ReadOnlySpan<byte> encoded, out int width, out int height, string? type = null) =>
        SdlImage.LoadGpuTexture(device, copyPass, encoded, out width, out height, type);

    /// <summary>Saves this surface to a file path via SDL3_image, inferring the format from the extension.</summary>
    public static void SaveImage(this Surface surface, string path) =>
        SdlImage.Save(surface, path);

    /// <summary>Saves this surface to a managed stream via SDL3_image, leaving the stream open.</summary>
    public static void SaveImage(this Surface surface, Stream stream, string type) =>
        SdlImage.Save(surface, stream, type);
}
