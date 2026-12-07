using SdlSharp.Image.Native;

namespace SdlSharp.Image;

/// <summary>
/// Image formats supported by SDL3_image for probing and format-specific loading.
/// </summary>
public enum ImageFormat
{
    /// <summary>Windows animated cursor (ANI).</summary>
    Ani,
    /// <summary>AV1 Image File Format (AVIF).</summary>
    Avif,
    /// <summary>Windows Bitmap (BMP).</summary>
    Bmp,
    /// <summary>Windows Cursor (CUR).</summary>
    Cur,
    /// <summary>Graphics Interchange Format (GIF).</summary>
    Gif,
    /// <summary>Windows Icon (ICO).</summary>
    Ico,
    /// <summary>JPEG (JPG).</summary>
    Jpg,
    /// <summary>JPEG XL (JXL).</summary>
    Jxl,
    /// <summary>Interleaved Bitmap (LBM).</summary>
    Lbm,
    /// <summary>PC Paintbrush (PCX).</summary>
    Pcx,
    /// <summary>Portable Network Graphics (PNG).</summary>
    Png,
    /// <summary>Portable Anymap (PNM/PBM/PGM/PPM).</summary>
    Pnm,
    /// <summary>Quite OK Image (QOI).</summary>
    Qoi,
    /// <summary>Scalable Vector Graphics (SVG).</summary>
    Svg,
    /// <summary>Truevision TGA (TGA; cannot be probed via <c>IMG_is*</c>).</summary>
    Tga,
    /// <summary>Tagged Image File Format (TIFF).</summary>
    Tif,
    /// <summary>WebP (WEBP).</summary>
    Webp,
    /// <summary>GIMP XCF (XCF).</summary>
    Xcf,
    /// <summary>X PixMap (XPM).</summary>
    Xpm,
    /// <summary>XV Thumbnail (XV).</summary>
    Xv,
}

/// <summary>
/// Animated image container formats supported by SDL3_image.
/// </summary>
public enum AnimationFormat
{
    /// <summary>Windows animated cursor (ANI).</summary>
    Ani,
    /// <summary>Animated PNG (APNG).</summary>
    Apng,
    /// <summary>Animated AVIF (AVIF/AVIFS).</summary>
    Avif,
    /// <summary>Animated GIF (GIF).</summary>
    Gif,
    /// <summary>Animated WebP (WEBP).</summary>
    Webp,
}

/// <summary>
/// Status reported by an <see cref="AnimationDecoder"/>.
/// </summary>
public enum AnimationDecoderStatus
{
    /// <summary>The decoder is invalid.</summary>
    Invalid = (int)IMG_AnimationDecoderStatus.IMG_DECODER_STATUS_INVALID,
    /// <summary>The decoder is ready to decode the next frame.</summary>
    Ok = (int)IMG_AnimationDecoderStatus.IMG_DECODER_STATUS_OK,
    /// <summary>The decoder failed to decode a frame.</summary>
    Failed = (int)IMG_AnimationDecoderStatus.IMG_DECODER_STATUS_FAILED,
    /// <summary>No more frames remain in the animation.</summary>
    Complete = (int)IMG_AnimationDecoderStatus.IMG_DECODER_STATUS_COMPLETE,
}
