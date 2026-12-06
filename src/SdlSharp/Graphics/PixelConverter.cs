using static SdlSharp.Native.Common;
using static SdlSharp.Native.Surface;

namespace SdlSharp.Graphics;

/// <summary>Bounds-checked conversion of packed pixel buffers.</summary>
public static unsafe class PixelConverter
{
    internal static bool IsPackedSinglePlane(PixelFormat format) =>
        ((uint)format >> 28) == 1 || format is PixelFormat.Yuy2 or PixelFormat.Uyvy or PixelFormat.Yvyu;

    internal static int PackedRowBytes(PixelFormat format, int width) => format switch
    {
        PixelFormat.Yuy2 or PixelFormat.Uyvy or PixelFormat.Yvyu => checked(((width + 1) / 2) * 4),
        _ => PixelFormatDetails.Get(format).GetRowByteCount(width),
    };

    private static void Validate(int width, int height, PixelFormat sourceFormat, int sourceLength, int sourcePitch, PixelFormat destinationFormat, int destinationLength, int destinationPitch)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        if (!IsPackedSinglePlane(sourceFormat) || !IsPackedSinglePlane(destinationFormat))
            throw new ArgumentException("Use surfaces for planar or compressed formats.");
        var sourceRowBytes = sourceFormat is PixelFormat.Yuy2 or PixelFormat.Uyvy or PixelFormat.Yvyu
            ? PackedRowBytes(sourceFormat, width)
            : CheckedWholeByteRow(sourceFormat, width);
        var destinationRowBytes = destinationFormat is PixelFormat.Yuy2 or PixelFormat.Uyvy or PixelFormat.Yvyu
            ? PackedRowBytes(destinationFormat, width)
            : CheckedWholeByteRow(destinationFormat, width);
        BufferBounds.Check(sourceLength, height, sourceRowBytes, sourcePitch, "source");
        BufferBounds.Check(destinationLength, height, destinationRowBytes, destinationPitch, "destination");
    }

    private static int CheckedWholeByteRow(PixelFormat format, int width)
    {
        var bytes = PixelFormatDetails.Get(format).BytesPerPixel;
        if (bytes == 0) throw new ArgumentException("Sub-byte formats require a surface conversion.");
        return checked(width * bytes);
    }

    /// <summary>Converts packed pixels. Buffers may include inter-row padding; the final row need only contain its pixel bytes.</summary>
    public static void Convert(int width, int height, PixelFormat sourceFormat, ReadOnlySpan<byte> source, int sourcePitch, PixelFormat destinationFormat, Span<byte> destination, int destinationPitch)
    {
        Validate(width, height, sourceFormat, source.Length, sourcePitch, destinationFormat, destination.Length, destinationPitch);
        if (source.Overlaps(destination)) throw new ArgumentException("Source and destination must not overlap.");
        fixed (byte* src = source) fixed (byte* dst = destination)
            Check(SDL_ConvertPixels(width, height, (Native.SDL_PixelFormat)sourceFormat, src, sourcePitch, (Native.SDL_PixelFormat)destinationFormat, dst, destinationPitch));
    }

    /// <summary>Converts packed pixel format and colorspace, using optional SDL color-conversion properties.</summary>
    public static void Convert(int width, int height, PixelFormat sourceFormat, Colorspace sourceColorspace, ReadOnlySpan<byte> source, int sourcePitch,
        PixelFormat destinationFormat, Colorspace destinationColorspace, Span<byte> destination, int destinationPitch, PropertyGroup? sourceProperties = null, PropertyGroup? destinationProperties = null)
    {
        Validate(width, height, sourceFormat, source.Length, sourcePitch, destinationFormat, destination.Length, destinationPitch);
        if (source.Overlaps(destination)) throw new ArgumentException("Source and destination must not overlap.");
        fixed (byte* src = source) fixed (byte* dst = destination)
            Check(SDL_ConvertPixelsAndColorspace(width, height, (Native.SDL_PixelFormat)sourceFormat, (Native.SDL_Colorspace)sourceColorspace, sourceProperties?.Id ?? default, src, sourcePitch,
                (Native.SDL_PixelFormat)destinationFormat, (Native.SDL_Colorspace)destinationColorspace, destinationProperties?.Id ?? default, dst, destinationPitch));
    }

    /// <summary>Premultiplies alpha in packed pixels. Buffers may be identical for in-place conversion when formats and pitches match.</summary>
    public static void PremultiplyAlpha(int width, int height, PixelFormat sourceFormat, ReadOnlySpan<byte> source, int sourcePitch, PixelFormat destinationFormat, Span<byte> destination, int destinationPitch, bool linear = false)
    {
        Validate(width, height, sourceFormat, source.Length, sourcePitch, destinationFormat, destination.Length, destinationPitch);
        if (source.Overlaps(destination, out var offset) && (offset != 0 || sourceFormat != destinationFormat || sourcePitch != destinationPitch)) throw new ArgumentException("Overlapping buffers must have identical layout and start address.");
        fixed (byte* src = source) fixed (byte* dst = destination)
            Check(SDL_PremultiplyAlpha(width, height, (Native.SDL_PixelFormat)sourceFormat, src, sourcePitch, (Native.SDL_PixelFormat)destinationFormat, dst, destinationPitch, linear));
    }
}
