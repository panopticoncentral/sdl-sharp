using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Native;
// ReSharper disable InconsistentNaming

[assembly: DisableRuntimeMarshalling]

namespace SdlSharp.Ttf.Native;

public struct TTF_Font;
public struct TTF_TextEngine;
public struct TTF_TextData;

public enum TTF_HintingFlags : int
{
    TTF_HINTING_INVALID = -1,
    TTF_HINTING_NORMAL = 0,
    TTF_HINTING_LIGHT = 1,
    TTF_HINTING_MONO = 2,
    TTF_HINTING_NONE = 3,
    TTF_HINTING_LIGHT_SUBPIXEL = 4,
}

public enum TTF_HorizontalAlignment : int
{
    TTF_HORIZONTAL_ALIGN_INVALID = -1,
    TTF_HORIZONTAL_ALIGN_LEFT = 0,
    TTF_HORIZONTAL_ALIGN_CENTER = 1,
    TTF_HORIZONTAL_ALIGN_RIGHT = 2,
}

public enum TTF_Direction : int
{
    TTF_DIRECTION_INVALID = 0,
    TTF_DIRECTION_LTR = 4,
    TTF_DIRECTION_RTL = 5,
    TTF_DIRECTION_TTB = 6,
    TTF_DIRECTION_BTT = 7,
}

public enum TTF_ImageType : int
{
    TTF_IMAGE_INVALID = 0,
    TTF_IMAGE_ALPHA = 1,
    TTF_IMAGE_COLOR = 2,
    TTF_IMAGE_SDF = 3,
}

public enum TTF_GPUTextEngineWinding : int
{
    TTF_GPU_TEXTENGINE_WINDING_INVALID = -1,
    TTF_GPU_TEXTENGINE_WINDING_CLOCKWISE = 0,
    TTF_GPU_TEXTENGINE_WINDING_COUNTER_CLOCKWISE = 1,
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct TTF_Text
{
    public byte* text;
    public int num_lines;
    public int refcount;
    public TTF_TextData* @internal;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct TTF_GPUAtlasDrawSequence
{
    public SDL_GPUTexture* atlas_texture;
    public SDL_FPoint* xy;
    public SDL_FPoint* uv;
    public int num_vertices;
    public int* indices;
    public int num_indices;
    public TTF_ImageType image_type;
    public TTF_GPUAtlasDrawSequence* next;
}

[StructLayout(LayoutKind.Sequential)]
public struct TTF_SubString
{
    public uint flags;
    public int offset;
    public int length;
    public int line_index;
    public int cluster_index;
    public SDL_Rect rect;
}

public static unsafe partial class Ttf
{
    public const string Sdl3Ttf = "SDL3_ttf";

    public const string TTF_PROP_FONT_CREATE_FILENAME_STRING = "SDL_ttf.font.create.filename";
    public const string TTF_PROP_FONT_CREATE_IOSTREAM_POINTER = "SDL_ttf.font.create.iostream";
    public const string TTF_PROP_FONT_CREATE_IOSTREAM_OFFSET_NUMBER = "SDL_ttf.font.create.iostream.offset";
    public const string TTF_PROP_FONT_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN = "SDL_ttf.font.create.iostream.autoclose";
    public const string TTF_PROP_FONT_CREATE_SIZE_FLOAT = "SDL_ttf.font.create.size";
    public const string TTF_PROP_FONT_CREATE_FACE_NUMBER = "SDL_ttf.font.create.face";
    public const string TTF_PROP_FONT_CREATE_HORIZONTAL_DPI_NUMBER = "SDL_ttf.font.create.hdpi";
    public const string TTF_PROP_FONT_CREATE_VERTICAL_DPI_NUMBER = "SDL_ttf.font.create.vdpi";
    public const string TTF_PROP_FONT_CREATE_EXISTING_FONT = "SDL_ttf.font.create.existing_font";

    public const string TTF_PROP_FONT_OUTLINE_LINE_CAP_NUMBER = "SDL_ttf.font.outline.line_cap";
    public const string TTF_PROP_FONT_OUTLINE_LINE_JOIN_NUMBER = "SDL_ttf.font.outline.line_join";
    public const string TTF_PROP_FONT_OUTLINE_MITER_LIMIT_NUMBER = "SDL_ttf.font.outline.miter_limit";

    public const uint TTF_STYLE_NORMAL = 0x00;
    public const uint TTF_STYLE_BOLD = 0x01;
    public const uint TTF_STYLE_ITALIC = 0x02;
    public const uint TTF_STYLE_UNDERLINE = 0x04;
    public const uint TTF_STYLE_STRIKETHROUGH = 0x08;

    public const int TTF_FONT_WEIGHT_THIN = 100;
    public const int TTF_FONT_WEIGHT_EXTRA_LIGHT = 200;
    public const int TTF_FONT_WEIGHT_LIGHT = 300;
    public const int TTF_FONT_WEIGHT_NORMAL = 400;
    public const int TTF_FONT_WEIGHT_MEDIUM = 500;
    public const int TTF_FONT_WEIGHT_SEMI_BOLD = 600;
    public const int TTF_FONT_WEIGHT_BOLD = 700;
    public const int TTF_FONT_WEIGHT_EXTRA_BOLD = 800;
    public const int TTF_FONT_WEIGHT_BLACK = 900;
    public const int TTF_FONT_WEIGHT_EXTRA_BLACK = 950;

    public const string TTF_PROP_RENDERER_TEXT_ENGINE_RENDERER = "SDL_ttf.renderer_text_engine.create.renderer";
    public const string TTF_PROP_RENDERER_TEXT_ENGINE_ATLAS_TEXTURE_SIZE = "SDL_ttf.renderer_text_engine.create.atlas_texture_size";

    public const string TTF_PROP_GPU_TEXT_ENGINE_DEVICE = "SDL_ttf.gpu_text_engine.create.device";
    public const string TTF_PROP_GPU_TEXT_ENGINE_ATLAS_TEXTURE_SIZE = "SDL_ttf.gpu_text_engine.create.atlas_texture_size";

    public const uint TTF_SUBSTRING_DIRECTION_MASK = 0x000000FF;
    public const uint TTF_SUBSTRING_TEXT_START = 0x00000100;
    public const uint TTF_SUBSTRING_LINE_START = 0x00000200;
    public const uint TTF_SUBSTRING_LINE_END = 0x00000400;
    public const uint TTF_SUBSTRING_TEXT_END = 0x00000800;

    // Version & initialization

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_Version")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_Version();

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFreeTypeVersion")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_GetFreeTypeVersion(int* major, int* minor, int* patch);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetHarfBuzzVersion")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_GetHarfBuzzVersion(int* major, int* minor, int* patch);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_Init")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_Init();

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_Quit")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_Quit();

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_WasInit")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_WasInit();

    // Font lifecycle & configuration

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_OpenFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Font* TTF_OpenFont(ReadOnlySpan<byte> file, float ptsize);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_OpenFontIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Font* TTF_OpenFontIO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, float ptsize);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_OpenFontWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Font* TTF_OpenFontWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CopyFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Font* TTF_CopyFont(TTF_Font* existing_font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CloseFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_CloseFont(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID TTF_GetFontProperties(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontGeneration")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_GetFontGeneration(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_AddFallbackFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_AddFallbackFont(TTF_Font* font, TTF_Font* fallback);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RemoveFallbackFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_RemoveFallbackFont(TTF_Font* font, TTF_Font* fallback);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_ClearFallbackFonts")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_ClearFallbackFonts(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontSize(TTF_Font* font, float ptsize);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontSizeDPI")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontSizeDPI(TTF_Font* font, float ptsize, int hdpi, int vdpi);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float TTF_GetFontSize(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontDPI")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetFontDPI(TTF_Font* font, int* hdpi, int* vdpi);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontStyle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetFontStyle(TTF_Font* font, uint style);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontStyle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_GetFontStyle(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontOutline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontOutline(TTF_Font* font, int outline);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontOutline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontOutline(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontHinting")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetFontHinting(TTF_Font* font, TTF_HintingFlags hinting);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetNumFontFaces")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetNumFontFaces(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontHinting")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_HintingFlags TTF_GetFontHinting(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontSDF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontSDF(TTF_Font* font, [MarshalAs(UnmanagedType.U1)] bool enabled);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontSDF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetFontSDF(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontWeight")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontWeight(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontWrapAlignment")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetFontWrapAlignment(TTF_Font* font, TTF_HorizontalAlignment align);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontWrapAlignment")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_HorizontalAlignment TTF_GetFontWrapAlignment(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontHeight")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontHeight(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontAscent")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontAscent(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontDescent")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontDescent(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontLineSkip")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetFontLineSkip(TTF_Font* font, int lineskip);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontLineSkip")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int TTF_GetFontLineSkip(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontKerning")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetFontKerning(TTF_Font* font, [MarshalAs(UnmanagedType.U1)] bool enabled);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontKerning")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetFontKerning(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_FontIsFixedWidth")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_FontIsFixedWidth(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_FontIsScalable")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_FontIsScalable(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontFamilyName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* TTF_GetFontFamilyName(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontStyleName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* TTF_GetFontStyleName(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontDirection")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontDirection(TTF_Font* font, TTF_Direction direction);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontDirection")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Direction TTF_GetFontDirection(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_StringToTag")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_StringToTag(ReadOnlySpan<byte> @string);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_TagToString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_TagToString(uint tag, byte* @string, nuint size);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontScript")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontScript(TTF_Font* font, uint script);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetFontScript")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_GetFontScript(TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGlyphScript")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_GetGlyphScript(uint ch);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetFontLanguage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetFontLanguage(TTF_Font* font, ReadOnlySpan<byte> language_bcp47);

    // Glyphs & measurement

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_FontHasGlyph")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_FontHasGlyph(TTF_Font* font, uint ch);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGlyphImage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_GetGlyphImage(TTF_Font* font, uint ch, TTF_ImageType* image_type);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGlyphImageForIndex")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_GetGlyphImageForIndex(TTF_Font* font, uint glyph_index, TTF_ImageType* image_type);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGlyphMetrics")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetGlyphMetrics(TTF_Font* font, uint ch, int* minx, int* maxx, int* miny, int* maxy, int* advance);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGlyphKerning")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetGlyphKerning(TTF_Font* font, uint previous_ch, uint ch, int* kerning);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetStringSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetStringSize(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, int* w, int* h);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetStringSizeWrapped")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetStringSizeWrapped(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, int wrap_width, int* w, int* h);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_MeasureString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_MeasureString(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, int max_width, int* measured_width, nuint* measured_length);

    // Direct surface rendering

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Solid")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Solid(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Solid_Wrapped")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Solid_Wrapped(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, int wrapLength);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderGlyph_Solid")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderGlyph_Solid(TTF_Font* font, uint ch, SDL_Color fg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Shaded")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Shaded(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, SDL_Color bg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Shaded_Wrapped")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Shaded_Wrapped(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, SDL_Color bg, int wrap_width);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderGlyph_Shaded")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderGlyph_Shaded(TTF_Font* font, uint ch, SDL_Color fg, SDL_Color bg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Blended")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Blended(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_Blended_Wrapped")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_Blended_Wrapped(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, int wrap_width);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderGlyph_Blended")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderGlyph_Blended(TTF_Font* font, uint ch, SDL_Color fg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_LCD")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_LCD(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, SDL_Color bg);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderText_LCD_Wrapped")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderText_LCD_Wrapped(TTF_Font* font, ReadOnlySpan<byte> text, nuint length, SDL_Color fg, SDL_Color bg, int wrap_width);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_RenderGlyph_LCD")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* TTF_RenderGlyph_LCD(TTF_Font* font, uint ch, SDL_Color fg, SDL_Color bg);

    // Text engines

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateSurfaceTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_CreateSurfaceTextEngine();

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DrawSurfaceText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_DrawSurfaceText(TTF_Text* text, int x, int y, SDL_Surface* surface);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DestroySurfaceTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_DestroySurfaceTextEngine(TTF_TextEngine* engine);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateRendererTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_CreateRendererTextEngine(SDL_Renderer* renderer);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateRendererTextEngineWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_CreateRendererTextEngineWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DrawRendererText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_DrawRendererText(TTF_Text* text, float x, float y);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DestroyRendererTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_DestroyRendererTextEngine(TTF_TextEngine* engine);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateGPUTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_CreateGPUTextEngine(SDL_GPUDevice* device);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateGPUTextEngineWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_CreateGPUTextEngineWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGPUTextDrawData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_GPUAtlasDrawSequence* TTF_GetGPUTextDrawData(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DestroyGPUTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_DestroyGPUTextEngine(TTF_TextEngine* engine);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetGPUTextEngineWinding")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_SetGPUTextEngineWinding(TTF_TextEngine* engine, TTF_GPUTextEngineWinding winding);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetGPUTextEngineWinding")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_GPUTextEngineWinding TTF_GetGPUTextEngineWinding(TTF_TextEngine* engine);

    // Editable text layout (TTF_Text)

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_CreateText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Text* TTF_CreateText(TTF_TextEngine* engine, TTF_Font* font, ReadOnlySpan<byte> text, nuint length);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID TTF_GetTextProperties(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextEngine(TTF_Text* text, TTF_TextEngine* engine);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextEngine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_TextEngine* TTF_GetTextEngine(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextFont(TTF_Text* text, TTF_Font* font);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextFont")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Font* TTF_GetTextFont(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextDirection")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextDirection(TTF_Text* text, TTF_Direction direction);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextDirection")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_Direction TTF_GetTextDirection(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextScript")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextScript(TTF_Text* text, uint script);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextScript")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint TTF_GetTextScript(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextColor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextColor(TTF_Text* text, byte r, byte g, byte b, byte a);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextColorFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextColorFloat(TTF_Text* text, float r, float g, float b, float a);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextColor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextColor(TTF_Text* text, byte* r, byte* g, byte* b, byte* a);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextColorFloat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextColorFloat(TTF_Text* text, float* r, float* g, float* b, float* a);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextPosition(TTF_Text* text, int x, int y);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextPosition(TTF_Text* text, int* x, int* y);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextWrapWidth")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextWrapWidth(TTF_Text* text, int wrap_width);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextWrapWidth")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextWrapWidth(TTF_Text* text, int* wrap_width);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextWrapWhitespaceVisible")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextWrapWhitespaceVisible(TTF_Text* text, [MarshalAs(UnmanagedType.U1)] bool visible);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_TextWrapWhitespaceVisible")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_TextWrapWhitespaceVisible(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_SetTextString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_SetTextString(TTF_Text* text, ReadOnlySpan<byte> @string, nuint length);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_InsertTextString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_InsertTextString(TTF_Text* text, int offset, ReadOnlySpan<byte> @string, nuint length);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_AppendTextString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_AppendTextString(TTF_Text* text, ReadOnlySpan<byte> @string, nuint length);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DeleteTextString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_DeleteTextString(TTF_Text* text, int offset, int length);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextSize(TTF_Text* text, int* w, int* h);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextSubString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextSubString(TTF_Text* text, int offset, TTF_SubString* substring);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextSubStringForLine")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextSubStringForLine(TTF_Text* text, int line, TTF_SubString* substring);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextSubStringsForRange")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial TTF_SubString** TTF_GetTextSubStringsForRange(TTF_Text* text, int offset, int length, int* count);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetTextSubStringForPoint")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetTextSubStringForPoint(TTF_Text* text, int x, int y, TTF_SubString* substring);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetPreviousTextSubString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetPreviousTextSubString(TTF_Text* text, TTF_SubString* substring, TTF_SubString* previous);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_GetNextTextSubString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_GetNextTextSubString(TTF_Text* text, TTF_SubString* substring, TTF_SubString* next);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_UpdateText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TTF_UpdateText(TTF_Text* text);

    [LibraryImport(Sdl3Ttf, EntryPoint = "TTF_DestroyText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void TTF_DestroyText(TTF_Text* text);
}
