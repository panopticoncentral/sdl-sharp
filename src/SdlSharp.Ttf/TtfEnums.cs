using SdlSharp.Graphics;
using SdlSharp.Ttf.Native;
using static SdlSharp.Ttf.Native.Ttf;

namespace SdlSharp.Ttf;

/// <summary>Font rendering style flags (<c>TTF_FontStyleFlags</c>).</summary>
[Flags]
public enum FontStyleFlags : uint
{
    /// <summary>No special style.</summary>
    Normal = TTF_STYLE_NORMAL,
    /// <summary>Bold text.</summary>
    Bold = TTF_STYLE_BOLD,
    /// <summary>Italicized text.</summary>
    Italic = TTF_STYLE_ITALIC,
    /// <summary>Underlined text.</summary>
    Underline = TTF_STYLE_UNDERLINE,
    /// <summary>Strikethrough text.</summary>
    Strikethrough = TTF_STYLE_STRIKETHROUGH,
}

/// <summary>FreeType hinting mode (<c>TTF_HintingFlags</c>).</summary>
public enum FontHinting
{
    /// <summary>Invalid hinting value.</summary>
    Invalid = (int)TTF_HintingFlags.TTF_HINTING_INVALID,
    /// <summary>Standard FreeType hinter.</summary>
    Normal = (int)TTF_HintingFlags.TTF_HINTING_NORMAL,
    /// <summary>Lighter hinting preserving glyph shapes.</summary>
    Light = (int)TTF_HintingFlags.TTF_HINTING_LIGHT,
    /// <summary>Monochrome hinting for 1-bit rendering.</summary>
    Mono = (int)TTF_HintingFlags.TTF_HINTING_MONO,
    /// <summary>Disable hinting.</summary>
    None = (int)TTF_HintingFlags.TTF_HINTING_NONE,
    /// <summary>Light hinting with subpixel positioning.</summary>
    LightSubpixel = (int)TTF_HintingFlags.TTF_HINTING_LIGHT_SUBPIXEL,
}

/// <summary>Horizontal alignment for wrapped text (<c>TTF_HorizontalAlignment</c>).</summary>
public enum HorizontalAlignment
{
    /// <summary>Invalid alignment.</summary>
    Invalid = (int)TTF_HorizontalAlignment.TTF_HORIZONTAL_ALIGN_INVALID,
    /// <summary>Align lines to the left.</summary>
    Left = (int)TTF_HorizontalAlignment.TTF_HORIZONTAL_ALIGN_LEFT,
    /// <summary>Center lines horizontally.</summary>
    Center = (int)TTF_HorizontalAlignment.TTF_HORIZONTAL_ALIGN_CENTER,
    /// <summary>Align lines to the right.</summary>
    Right = (int)TTF_HorizontalAlignment.TTF_HORIZONTAL_ALIGN_RIGHT,
}

/// <summary>Text layout direction (<c>TTF_Direction</c>).</summary>
public enum TextDirection
{
    /// <summary>Invalid or unspecified direction.</summary>
    Invalid = (int)TTF_Direction.TTF_DIRECTION_INVALID,
    /// <summary>Left-to-right.</summary>
    LeftToRight = (int)TTF_Direction.TTF_DIRECTION_LTR,
    /// <summary>Right-to-left.</summary>
    RightToLeft = (int)TTF_Direction.TTF_DIRECTION_RTL,
    /// <summary>Top-to-bottom.</summary>
    TopToBottom = (int)TTF_Direction.TTF_DIRECTION_TTB,
    /// <summary>Bottom-to-top.</summary>
    BottomToTop = (int)TTF_Direction.TTF_DIRECTION_BTT,
}

/// <summary>Type of glyph image stored in a surface or atlas (<c>TTF_ImageType</c>).</summary>
public enum GlyphImageType
{
    /// <summary>Invalid image type.</summary>
    Invalid = (int)TTF_ImageType.TTF_IMAGE_INVALID,
    /// <summary>Alpha-only grayscale glyph mask.</summary>
    Alpha = (int)TTF_ImageType.TTF_IMAGE_ALPHA,
    /// <summary>Color glyph (such as color emoji).</summary>
    Color = (int)TTF_ImageType.TTF_IMAGE_COLOR,
    /// <summary>Signed distance field glyph.</summary>
    Sdf = (int)TTF_ImageType.TTF_IMAGE_SDF,
}

/// <summary>Triangle winding order for GPU text engine geometry (<c>TTF_GPUTextEngineWinding</c>).</summary>
public enum GpuTextEngineWinding
{
    /// <summary>Invalid winding order.</summary>
    Invalid = (int)TTF_GPUTextEngineWinding.TTF_GPU_TEXTENGINE_WINDING_INVALID,
    /// <summary>Clockwise vertex winding.</summary>
    Clockwise = (int)TTF_GPUTextEngineWinding.TTF_GPU_TEXTENGINE_WINDING_CLOCKWISE,
    /// <summary>Counter-clockwise vertex winding.</summary>
    CounterClockwise = (int)TTF_GPUTextEngineWinding.TTF_GPU_TEXTENGINE_WINDING_COUNTER_CLOCKWISE,
}

/// <summary>Flags describing a <see cref="TextSubString"/> cluster (<c>TTF_SubStringFlags</c>).</summary>
[Flags]
public enum TextSubStringFlags : uint
{
    /// <summary>No flags set.</summary>
    None = 0,
    /// <summary>Mask for the embedded <see cref="TextDirection"/> bits.</summary>
    DirectionMask = TTF_SUBSTRING_DIRECTION_MASK,
    /// <summary>Marks the start of the entire text string.</summary>
    TextStart = TTF_SUBSTRING_TEXT_START,
    /// <summary>Marks the start of a line.</summary>
    LineStart = TTF_SUBSTRING_LINE_START,
    /// <summary>Marks the end of a line.</summary>
    LineEnd = TTF_SUBSTRING_LINE_END,
    /// <summary>Marks the end of the entire text string.</summary>
    TextEnd = TTF_SUBSTRING_TEXT_END,
}

/// <summary>Standard font weight constants matching <c>TTF_FONT_WEIGHT_*</c>.</summary>
public static class FontWeights
{
    /// <summary>Thin weight (100).</summary>
    public const int Thin = TTF_FONT_WEIGHT_THIN;
    /// <summary>Extra-light weight (200).</summary>
    public const int ExtraLight = TTF_FONT_WEIGHT_EXTRA_LIGHT;
    /// <summary>Light weight (300).</summary>
    public const int Light = TTF_FONT_WEIGHT_LIGHT;
    /// <summary>Normal/regular weight (400).</summary>
    public const int Normal = TTF_FONT_WEIGHT_NORMAL;
    /// <summary>Medium weight (500).</summary>
    public const int Medium = TTF_FONT_WEIGHT_MEDIUM;
    /// <summary>Semi-bold weight (600).</summary>
    public const int SemiBold = TTF_FONT_WEIGHT_SEMI_BOLD;
    /// <summary>Bold weight (700).</summary>
    public const int Bold = TTF_FONT_WEIGHT_BOLD;
    /// <summary>Extra-bold weight (800).</summary>
    public const int ExtraBold = TTF_FONT_WEIGHT_EXTRA_BOLD;
    /// <summary>Black weight (900).</summary>
    public const int Black = TTF_FONT_WEIGHT_BLACK;
    /// <summary>Extra-black weight (950).</summary>
    public const int ExtraBlack = TTF_FONT_WEIGHT_EXTRA_BLACK;
}

/// <summary>Glyph bounding box and advance metrics returned by <see cref="Font.GetGlyphMetrics(uint)"/>.</summary>
/// <param name="MinX">Minimum X offset from the origin.</param>
/// <param name="MaxX">Maximum X offset from the origin.</param>
/// <param name="MinY">Minimum Y offset from the baseline.</param>
/// <param name="MaxY">Maximum Y offset from the baseline.</param>
/// <param name="Advance">Horizontal advance width in pixels.</param>
public readonly record struct GlyphMetrics(int MinX, int MaxX, int MinY, int MaxY, int Advance);

/// <summary>A shaped cluster/substring within a <see cref="TtfText"/> layout (<c>TTF_SubString</c>).</summary>
/// <param name="Flags">Direction and boundary flags.</param>
/// <param name="Offset">UTF-8 byte offset within the text string.</param>
/// <param name="Length">UTF-8 byte length of the substring.</param>
/// <param name="LineIndex">Zero-based line index.</param>
/// <param name="ClusterIndex">Zero-based cluster index.</param>
/// <param name="Rect">Bounding rectangle relative to the text origin.</param>
public readonly record struct TextSubString(
    TextSubStringFlags Flags,
    int Offset,
    int Length,
    int LineIndex,
    int ClusterIndex,
    Rectangle Rect)
{
    /// <summary>Extracts the <see cref="TextDirection"/> encoded in <see cref="Flags"/>.</summary>
    public TextDirection Direction => (TextDirection)((uint)Flags & TTF_SUBSTRING_DIRECTION_MASK);

    internal static TextSubString FromNative(in TTF_SubString native) =>
        new((TextSubStringFlags)native.flags, native.offset, native.length, native.line_index, native.cluster_index, Rectangle.FromNative(native.rect));

    internal TTF_SubString ToNative() => new()
    {
        flags = (uint)Flags,
        offset = Offset,
        length = Length,
        line_index = LineIndex,
        cluster_index = ClusterIndex,
        rect = Rect.ToNative(),
    };
}
