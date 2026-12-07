using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SdlSharp.Graphics;
using SdlSharp.Ttf.Native;
using SDL_Color = SdlSharp.Native.SDL_Color;
using SDL_Surface = SdlSharp.Native.SDL_Surface;
using static SdlSharp.Native.Common;
using static SdlSharp.Ttf.Native.Ttf;

namespace SdlSharp.Ttf;

/// <summary>
/// A managed wrapper around an SDL3_ttf font (<c>TTF_Font</c>).
/// </summary>
public sealed unsafe class Font : IDisposable, IEquatable<Font>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;
    private readonly List<NativeLifetime> _fallbackLeases = [];

    /// <summary>Property: path to font file (string).</summary>
    public const string PropCreateFilename = TTF_PROP_FONT_CREATE_FILENAME_STRING;
    /// <summary>Property: native <c>SDL_IOStream*</c> pointer (pointer).</summary>
    public const string PropCreateIoStream = TTF_PROP_FONT_CREATE_IOSTREAM_POINTER;
    /// <summary>Property: byte offset into the IOStream (number).</summary>
    public const string PropCreateIoStreamOffset = TTF_PROP_FONT_CREATE_IOSTREAM_OFFSET_NUMBER;
    /// <summary>Property: whether to automatically close the IOStream (boolean).</summary>
    public const string PropCreateIoStreamAutoClose = TTF_PROP_FONT_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN;
    /// <summary>Property: font point size (float).</summary>
    public const string PropCreateSize = TTF_PROP_FONT_CREATE_SIZE_FLOAT;
    /// <summary>Property: font face index in a collection (number).</summary>
    public const string PropCreateFace = TTF_PROP_FONT_CREATE_FACE_NUMBER;
    /// <summary>Property: horizontal DPI (number).</summary>
    public const string PropCreateHorizontalDpi = TTF_PROP_FONT_CREATE_HORIZONTAL_DPI_NUMBER;
    /// <summary>Property: vertical DPI (number).</summary>
    public const string PropCreateVerticalDpi = TTF_PROP_FONT_CREATE_VERTICAL_DPI_NUMBER;
    /// <summary>Property: existing <c>TTF_Font*</c> to share face data with (pointer).</summary>
    public const string PropCreateExistingFont = TTF_PROP_FONT_CREATE_EXISTING_FONT;

    /// <summary>Property: outline line cap style (number).</summary>
    public const string PropOutlineLineCap = TTF_PROP_FONT_OUTLINE_LINE_CAP_NUMBER;
    /// <summary>Property: outline line join style (number).</summary>
    public const string PropOutlineLineJoin = TTF_PROP_FONT_OUTLINE_LINE_JOIN_NUMBER;
    /// <summary>Property: outline miter limit (number).</summary>
    public const string PropOutlineMiterLimit = TTF_PROP_FONT_OUTLINE_MITER_LIMIT_NUMBER;

    internal TTF_Font* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private TTF_Font* _handle;

    internal Font(TTF_Font* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Font), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Opens a font from a file path at the specified point size.</summary>
    public static Font Open(string path, float pointSize)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new Font(Check(TTF_OpenFont(pathUtf8.Span, pointSize)));
    }

    /// <summary>
    /// Opens a font from a managed stream at the specified point size.
    /// FreeType reads from the stream lazily for the lifetime of the font; when <paramref name="leaveOpen"/> is <c>false</c>,
    /// the stream is disposed when the font closes. Non-seekable streams are buffered in memory.
    /// </summary>
    public static Font Open(Stream stream, float pointSize, bool leaveOpen = true)
    {
        var bridge = RetainedStreamBridge.ForReading(stream, leaveOpen: leaveOpen, requireSeekable: true);
        TTF_Font* handle = null;
        try
        {
            handle = TTF_OpenFontIO(bridge.Handle, true, pointSize);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new Font(handle);
        }
        catch
        {
            if (handle != null) TTF_CloseFont(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Opens a font from font file bytes held in memory, pinning the memory for the lifetime of the font.</summary>
    public static Font Open(ReadOnlyMemory<byte> data, float pointSize)
    {
        var bridge = RetainedStreamBridge.ForMemory(data);
        TTF_Font* handle = null;
        try
        {
            handle = TTF_OpenFontIO(bridge.Handle, true, pointSize);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new Font(handle);
        }
        catch
        {
            if (handle != null) TTF_CloseFont(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Opens a font configured via SDL properties.</summary>
    public static Font Open(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return new Font(Check(TTF_OpenFontWithProperties(properties.Id)));
    }

    /// <summary>Creates an independent copy of this font sharing underlying face data.</summary>
    public Font Copy() => new(Check(TTF_CopyFont(Handle)));

    /// <summary>Gets the properties associated with this font (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(TTF_GetFontProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the generation counter that increments whenever the font is modified.</summary>
    public uint Generation => TTF_GetFontGeneration(Handle);

    /// <summary>Gets the font family name, or <c>null</c> if unavailable.</summary>
    public string? FamilyName => Marshal.PtrToStringUTF8((nint)TTF_GetFontFamilyName(Handle));

    /// <summary>Gets the font style name (e.g. "Regular", "Bold"), or <c>null</c> if unavailable.</summary>
    public string? StyleName => Marshal.PtrToStringUTF8((nint)TTF_GetFontStyleName(Handle));

    /// <summary>Gets the number of faces in the font file.</summary>
    public int FaceCount => TTF_GetNumFontFaces(Handle);

    /// <summary>Gets whether the font is fixed-width (monospace).</summary>
    public bool IsFixedWidth => TTF_FontIsFixedWidth(Handle);

    /// <summary>Gets whether the font is scalable (outline font).</summary>
    public bool IsScalable => TTF_FontIsScalable(Handle);

    /// <summary>Gets the weight of the font (see <see cref="FontWeights"/>).</summary>
    public int Weight => TTF_GetFontWeight(Handle);

    /// <summary>Gets or sets the point size of the font.</summary>
    public float Size
    {
        get => TTF_GetFontSize(Handle);
        set => Check(TTF_SetFontSize(Handle, value));
    }

    /// <summary>Sets the point size and DPI of the font.</summary>
    public void SetSize(float pointSize, int horizontalDpi, int verticalDpi) =>
        Check(TTF_SetFontSizeDPI(Handle, pointSize, horizontalDpi, verticalDpi));

    /// <summary>Gets the horizontal and vertical DPI of the font.</summary>
    public void GetDpi(out int horizontalDpi, out int verticalDpi)
    {
        int h = 0, v = 0;
        Check(TTF_GetFontDPI(Handle, &h, &v));
        horizontalDpi = h;
        verticalDpi = v;
    }

    /// <summary>Gets the total height of the font in pixels.</summary>
    public int Height => TTF_GetFontHeight(Handle);

    /// <summary>Gets the ascent (offset from baseline to top) in pixels.</summary>
    public int Ascent => TTF_GetFontAscent(Handle);

    /// <summary>Gets the descent (offset from baseline to bottom, typically negative) in pixels.</summary>
    public int Descent => TTF_GetFontDescent(Handle);

    /// <summary>Gets or sets the recommended line spacing in pixels.</summary>
    public int LineSkip
    {
        get => TTF_GetFontLineSkip(Handle);
        set => TTF_SetFontLineSkip(Handle, value);
    }

    /// <summary>Gets or sets the font rendering style flags.</summary>
    public FontStyleFlags Style
    {
        get => (FontStyleFlags)TTF_GetFontStyle(Handle);
        set => TTF_SetFontStyle(Handle, (uint)value);
    }

    /// <summary>Gets or sets the font outline thickness in pixels (0 disables outline).</summary>
    public int Outline
    {
        get => TTF_GetFontOutline(Handle);
        set => Check(TTF_SetFontOutline(Handle, value));
    }

    /// <summary>Gets or sets the FreeType hinting mode.</summary>
    public FontHinting Hinting
    {
        get => (FontHinting)TTF_GetFontHinting(Handle);
        set => TTF_SetFontHinting(Handle, (TTF_HintingFlags)value);
    }

    /// <summary>Gets or sets whether signed distance field (SDF) rendering is enabled.</summary>
    public bool Sdf
    {
        get => TTF_GetFontSDF(Handle);
        set => Check(TTF_SetFontSDF(Handle, value));
    }

    /// <summary>Gets or sets the horizontal alignment for wrapped text.</summary>
    public HorizontalAlignment WrapAlignment
    {
        get => (HorizontalAlignment)TTF_GetFontWrapAlignment(Handle);
        set => TTF_SetFontWrapAlignment(Handle, (TTF_HorizontalAlignment)value);
    }

    /// <summary>Gets or sets whether kerning is enabled.</summary>
    public bool Kerning
    {
        get => TTF_GetFontKerning(Handle);
        set => TTF_SetFontKerning(Handle, value);
    }

    /// <summary>Gets or sets the text layout direction used for shaping.</summary>
    public TextDirection Direction
    {
        get => (TextDirection)TTF_GetFontDirection(Handle);
        set => Check(TTF_SetFontDirection(Handle, (TTF_Direction)value));
    }

    /// <summary>Gets or sets the ISO 15924 script tag used for shaping (see <see cref="SdlTtf.StringToTag"/>).</summary>
    public uint Script
    {
        get => TTF_GetFontScript(Handle);
        set => Check(TTF_SetFontScript(Handle, value));
    }

    /// <summary>Sets the BCP 47 language tag (e.g. "en-US") used for shaping, or <c>null</c> to clear.</summary>
    public void SetLanguage(string? bcp47)
    {
        using var utf8 = Utf8Scratch.Optional(bcp47, stackalloc byte[32], nameof(bcp47));
        Check(TTF_SetFontLanguage(Handle, utf8.Span));
    }

    // --- Fallback fonts ---

    /// <summary>
    /// Adds a fallback font used when a glyph is missing from this font.
    /// Retains a lifetime lease on <paramref name="fallback"/> until removed, cleared, or this font is disposed.
    /// </summary>
    public void AddFallbackFont(Font fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);
        var handle = Handle;
        var fbHandle = fallback.Handle;
        if (ReferenceEquals(Lifetime, fallback.Lifetime))
            throw new ArgumentException("A font cannot be added as a fallback to itself.", nameof(fallback));
        fallback.Lifetime.AddLease();
        try
        {
            Check(TTF_AddFallbackFont(handle, fbHandle));
            _fallbackLeases.Add(fallback.Lifetime);
        }
        catch
        {
            fallback.Lifetime.RemoveLease();
            throw;
        }
    }

    /// <summary>Removes a previously added fallback font and releases its lifetime lease.</summary>
    public void RemoveFallbackFont(Font fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);
        var handle = Handle;
        var fbHandle = fallback.Handle;
        TTF_RemoveFallbackFont(handle, fbHandle);
        for (var i = _fallbackLeases.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(_fallbackLeases[i], fallback.Lifetime))
            {
                _fallbackLeases.RemoveAt(i);
                fallback.Lifetime.RemoveLease();
            }
        }
    }

    /// <summary>Clears all fallback fonts and releases their lifetime leases.</summary>
    public void ClearFallbackFonts()
    {
        TTF_ClearFallbackFonts(Handle);
        ReleaseFallbackLeases();
    }

    private void ReleaseFallbackLeases()
    {
        foreach (var lease in _fallbackLeases) lease.RemoveLease();
        _fallbackLeases.Clear();
    }

    // --- Glyphs ---

    /// <summary>Checks whether this font (or its fallbacks) provides a glyph for the given Unicode codepoint.</summary>
    public bool HasGlyph(uint codepoint) => TTF_FontHasGlyph(Handle, codepoint);

    /// <summary>Checks whether this font (or its fallbacks) provides a glyph for the given Unicode scalar value.</summary>
    public bool HasGlyph(Rune rune) => TTF_FontHasGlyph(Handle, (uint)rune.Value);

    /// <summary>Gets metrics for a Unicode codepoint.</summary>
    public GlyphMetrics GetGlyphMetrics(uint codepoint)
    {
        int minx = 0, maxx = 0, miny = 0, maxy = 0, advance = 0;
        Check(TTF_GetGlyphMetrics(Handle, codepoint, &minx, &maxx, &miny, &maxy, &advance));
        return new GlyphMetrics(minx, maxx, miny, maxy, advance);
    }

    /// <summary>Gets the kerning adjustment in pixels between two consecutive Unicode codepoints.</summary>
    public int GetGlyphKerning(uint previousCodepoint, uint codepoint)
    {
        int kerning = 0;
        Check(TTF_GetGlyphKerning(Handle, previousCodepoint, codepoint, &kerning));
        return kerning;
    }

    /// <summary>Gets the pixel image for a Unicode codepoint as an owned <see cref="Surface"/>.</summary>
    public Surface GetGlyphImage(uint codepoint, out GlyphImageType imageType)
    {
        TTF_ImageType nativeType = default;
        var surface = Check(TTF_GetGlyphImage(Handle, codepoint, &nativeType));
        imageType = (GlyphImageType)nativeType;
        return new Surface(surface);
    }

    /// <summary>Gets the pixel image for a font glyph index as an owned <see cref="Surface"/>.</summary>
    public Surface GetGlyphImageForIndex(uint glyphIndex, out GlyphImageType imageType)
    {
        TTF_ImageType nativeType = default;
        var surface = Check(TTF_GetGlyphImageForIndex(Handle, glyphIndex, &nativeType));
        imageType = (GlyphImageType)nativeType;
        return new Surface(surface);
    }

    // --- Measurement ---

    /// <summary>Measures the pixel dimensions of <paramref name="text"/> rendered on a single line.</summary>
    public Size GetStringSize(string text)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return GetStringSize(utf8.Span);
    }

    /// <summary>Measures the pixel dimensions of UTF-8 <paramref name="utf8Text"/> rendered on a single line.</summary>
    public Size GetStringSize(ReadOnlySpan<byte> utf8Text)
    {
        int w = 0, h = 0;
        if (utf8Text.IsEmpty)
        {
            Check(TTF_GetStringSize(Handle, "\0"u8, 0, &w, &h));
            return new Size(w, h);
        }

        Check(TTF_GetStringSize(Handle, utf8Text, (nuint)utf8Text.Length, &w, &h));
        return new Size(w, h);
    }

    /// <summary>Measures the pixel dimensions of <paramref name="text"/> wrapped to <paramref name="wrapWidth"/> pixels (0 wraps on newlines only).</summary>
    public Size GetStringSizeWrapped(string text, int wrapWidth)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return GetStringSizeWrapped(utf8.Span, wrapWidth);
    }

    /// <summary>Measures the pixel dimensions of UTF-8 <paramref name="utf8Text"/> wrapped to <paramref name="wrapWidth"/> pixels.</summary>
    public Size GetStringSizeWrapped(ReadOnlySpan<byte> utf8Text, int wrapWidth)
    {
        int w = 0, h = 0;
        if (utf8Text.IsEmpty)
        {
            Check(TTF_GetStringSizeWrapped(Handle, "\0"u8, 0, wrapWidth, &w, &h));
            return new Size(w, h);
        }

        Check(TTF_GetStringSizeWrapped(Handle, utf8Text, (nuint)utf8Text.Length, wrapWidth, &w, &h));
        return new Size(w, h);
    }

    /// <summary>
    /// Measures how much of <paramref name="text"/> fits within <paramref name="maxWidth"/> pixels (0 means no limit),
    /// returning the measured pixel width and UTF-8 byte count.
    /// </summary>
    public void MeasureString(string text, int maxWidth, out int measuredWidth, out int measuredUtf8Length)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        MeasureString(utf8.Span, maxWidth, out measuredWidth, out measuredUtf8Length);
    }

    /// <summary>Measures how many UTF-8 bytes of <paramref name="utf8Text"/> fit within <paramref name="maxWidth"/> pixels.</summary>
    public void MeasureString(ReadOnlySpan<byte> utf8Text, int maxWidth, out int measuredWidth, out int measuredUtf8Length)
    {
        int w = 0;
        nuint len = 0;
        if (utf8Text.IsEmpty)
        {
            Check(TTF_MeasureString(Handle, "\0"u8, 0, maxWidth, &w, &len));
        }
        else
        {
            Check(TTF_MeasureString(Handle, utf8Text, (nuint)utf8Text.Length, maxWidth, &w, &len));
        }

        measuredWidth = w;
        measuredUtf8Length = checked((int)len);
    }

    // --- Direct surface rendering ---

    /// <summary>Renders <paramref name="text"/> as a fast 8-bit palettized solid surface.</summary>
    public Surface RenderSolid(string text, Color foreground)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderSolid(utf8.Span, foreground);
    }

    /// <summary>Renders UTF-8 <paramref name="utf8Text"/> as a fast 8-bit palettized solid surface.</summary>
    public Surface RenderSolid(ReadOnlySpan<byte> utf8Text, Color foreground)
    {
        var fg = ToNativeColor(foreground);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Solid(Handle, "\0"u8, 0, fg)
            : TTF_RenderText_Solid(Handle, utf8Text, (nuint)utf8Text.Length, fg);
        return new Surface(Check(surf));
    }

    /// <summary>Renders wrapped <paramref name="text"/> as a solid surface.</summary>
    public Surface RenderSolidWrapped(string text, Color foreground, int wrapLength)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderSolidWrapped(utf8.Span, foreground, wrapLength);
    }

    /// <summary>Renders wrapped UTF-8 <paramref name="utf8Text"/> as a solid surface.</summary>
    public Surface RenderSolidWrapped(ReadOnlySpan<byte> utf8Text, Color foreground, int wrapLength)
    {
        var fg = ToNativeColor(foreground);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Solid_Wrapped(Handle, "\0"u8, 0, fg, wrapLength)
            : TTF_RenderText_Solid_Wrapped(Handle, utf8Text, (nuint)utf8Text.Length, fg, wrapLength);
        return new Surface(Check(surf));
    }

    /// <summary>Renders a single Unicode codepoint as a solid surface.</summary>
    public Surface RenderGlyphSolid(uint codepoint, Color foreground) =>
        new(Check(TTF_RenderGlyph_Solid(Handle, codepoint, ToNativeColor(foreground))));

    /// <summary>Renders <paramref name="text"/> antialiased against a solid background color.</summary>
    public Surface RenderShaded(string text, Color foreground, Color background)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderShaded(utf8.Span, foreground, background);
    }

    /// <summary>Renders UTF-8 <paramref name="utf8Text"/> antialiased against a solid background color.</summary>
    public Surface RenderShaded(ReadOnlySpan<byte> utf8Text, Color foreground, Color background)
    {
        var fg = ToNativeColor(foreground);
        var bg = ToNativeColor(background);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Shaded(Handle, "\0"u8, 0, fg, bg)
            : TTF_RenderText_Shaded(Handle, utf8Text, (nuint)utf8Text.Length, fg, bg);
        return new Surface(Check(surf));
    }

    /// <summary>Renders wrapped <paramref name="text"/> antialiased against a solid background color.</summary>
    public Surface RenderShadedWrapped(string text, Color foreground, Color background, int wrapWidth)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderShadedWrapped(utf8.Span, foreground, background, wrapWidth);
    }

    /// <summary>Renders wrapped UTF-8 <paramref name="utf8Text"/> antialiased against a solid background color.</summary>
    public Surface RenderShadedWrapped(ReadOnlySpan<byte> utf8Text, Color foreground, Color background, int wrapWidth)
    {
        var fg = ToNativeColor(foreground);
        var bg = ToNativeColor(background);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Shaded_Wrapped(Handle, "\0"u8, 0, fg, bg, wrapWidth)
            : TTF_RenderText_Shaded_Wrapped(Handle, utf8Text, (nuint)utf8Text.Length, fg, bg, wrapWidth);
        return new Surface(Check(surf));
    }

    /// <summary>Renders a single Unicode codepoint antialiased against a solid background color.</summary>
    public Surface RenderGlyphShaded(uint codepoint, Color foreground, Color background) =>
        new(Check(TTF_RenderGlyph_Shaded(Handle, codepoint, ToNativeColor(foreground), ToNativeColor(background))));

    /// <summary>Renders <paramref name="text"/> as a high-quality alpha-blended 32-bit RGBA surface.</summary>
    public Surface RenderBlended(string text, Color foreground)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderBlended(utf8.Span, foreground);
    }

    /// <summary>Renders UTF-8 <paramref name="utf8Text"/> as a high-quality alpha-blended 32-bit RGBA surface.</summary>
    public Surface RenderBlended(ReadOnlySpan<byte> utf8Text, Color foreground)
    {
        var fg = ToNativeColor(foreground);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Blended(Handle, "\0"u8, 0, fg)
            : TTF_RenderText_Blended(Handle, utf8Text, (nuint)utf8Text.Length, fg);
        return new Surface(Check(surf));
    }

    /// <summary>Renders wrapped <paramref name="text"/> as a high-quality alpha-blended surface.</summary>
    public Surface RenderBlendedWrapped(string text, Color foreground, int wrapWidth)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderBlendedWrapped(utf8.Span, foreground, wrapWidth);
    }

    /// <summary>Renders wrapped UTF-8 <paramref name="utf8Text"/> as a high-quality alpha-blended surface.</summary>
    public Surface RenderBlendedWrapped(ReadOnlySpan<byte> utf8Text, Color foreground, int wrapWidth)
    {
        var fg = ToNativeColor(foreground);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_Blended_Wrapped(Handle, "\0"u8, 0, fg, wrapWidth)
            : TTF_RenderText_Blended_Wrapped(Handle, utf8Text, (nuint)utf8Text.Length, fg, wrapWidth);
        return new Surface(Check(surf));
    }

    /// <summary>Renders a single Unicode codepoint as an alpha-blended 32-bit surface.</summary>
    public Surface RenderGlyphBlended(uint codepoint, Color foreground) =>
        new(Check(TTF_RenderGlyph_Blended(Handle, codepoint, ToNativeColor(foreground))));

    /// <summary>Renders <paramref name="text"/> using LCD subpixel rendering.</summary>
    public Surface RenderLcd(string text, Color foreground, Color background)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderLcd(utf8.Span, foreground, background);
    }

    /// <summary>Renders UTF-8 <paramref name="utf8Text"/> using LCD subpixel rendering.</summary>
    public Surface RenderLcd(ReadOnlySpan<byte> utf8Text, Color foreground, Color background)
    {
        var fg = ToNativeColor(foreground);
        var bg = ToNativeColor(background);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_LCD(Handle, "\0"u8, 0, fg, bg)
            : TTF_RenderText_LCD(Handle, utf8Text, (nuint)utf8Text.Length, fg, bg);
        return new Surface(Check(surf));
    }

    /// <summary>Renders wrapped <paramref name="text"/> using LCD subpixel rendering.</summary>
    public Surface RenderLcdWrapped(string text, Color foreground, Color background, int wrapWidth)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        return RenderLcdWrapped(utf8.Span, foreground, background, wrapWidth);
    }

    /// <summary>Renders wrapped UTF-8 <paramref name="utf8Text"/> using LCD subpixel rendering.</summary>
    public Surface RenderLcdWrapped(ReadOnlySpan<byte> utf8Text, Color foreground, Color background, int wrapWidth)
    {
        var fg = ToNativeColor(foreground);
        var bg = ToNativeColor(background);
        var surf = utf8Text.IsEmpty
            ? TTF_RenderText_LCD_Wrapped(Handle, "\0"u8, 0, fg, bg, wrapWidth)
            : TTF_RenderText_LCD_Wrapped(Handle, utf8Text, (nuint)utf8Text.Length, fg, bg, wrapWidth);
        return new Surface(Check(surf));
    }

    /// <summary>Renders a single Unicode codepoint using LCD subpixel rendering.</summary>
    public Surface RenderGlyphLcd(uint codepoint, Color foreground, Color background) =>
        new(Check(TTF_RenderGlyph_LCD(Handle, codepoint, ToNativeColor(foreground), ToNativeColor(background))));

    private static SDL_Color ToNativeColor(Color c) => new() { r = c.R, g = c.G, b = c.B, a = c.A };

    /// <inheritdoc/>
    public bool Equals(Font? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Font other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two font wrappers by underlying native identity.</summary>
    public static bool operator ==(Font? left, Font? right) => Equals(left, right);
    /// <summary>Compares two font wrappers by underlying native identity.</summary>
    public static bool operator !=(Font? left, Font? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                TTF_CloseFont(_handle);
                ReleaseFallbackLeases();
            });
        }

        _handle = null;
    }
}
