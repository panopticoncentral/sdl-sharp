using System.Runtime.InteropServices;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    // --- Style Stack ---

    /// <summary>Pushes a color onto the style stack (RGBA floats).</summary>
    public static void PushStyleColor(Col idx, float r, float g, float b, float a)
    {
        Context.Current.CheckCurrent();
        IGSharp_PushStyleColorVec4(ValidateColorIndex(idx), new IGSharp_Vec4(r, g, b, a));
    }

    /// <summary>Pushes a color onto the style stack (RGBA vector).</summary>
    public static void PushStyleColor(Col idx, Vec4 col) =>
        PushStyleColor(idx, col.X, col.Y, col.Z, col.W);

    /// <summary>Pushes a color onto the style stack (packed 0xAABBGGRR).</summary>
    public static void PushStyleColor(Col idx, uint col)
    {
        Context.Current.CheckCurrent();
        IGSharp_PushStyleColorU32(ValidateColorIndex(idx), col);
    }

    /// <summary>Pops style colors.</summary>
    public static void PopStyleColor(int count = 1) { Context.Current.CheckCurrent(); IGSharp_PopStyleColor(count); }

    /// <summary>Pushes a float style variable.</summary>
    public static void PushStyleVar(StyleVar idx, float val) { Context.Current.CheckCurrent(); IGSharp_PushStyleVarFloat((int)idx, val); }

    /// <summary>Pushes a Vec2 style variable.</summary>
    public static void PushStyleVar(StyleVar idx, float x, float y) { Context.Current.CheckCurrent(); IGSharp_PushStyleVarVec2((int)idx, new IGSharp_Vec2(x, y)); }

    /// <summary>Pushes a Vec2 style variable.</summary>
    public static void PushStyleVar(StyleVar idx, Vec2 val) { Context.Current.CheckCurrent(); IGSharp_PushStyleVarVec2((int)idx, new IGSharp_Vec2(val.X, val.Y)); }

    /// <summary>Pushes only the X component of a Vec2 style variable, keeping the current Y.</summary>
    public static void PushStyleVarX(StyleVar idx, float x) { Context.Current.CheckCurrent(); IGSharp_PushStyleVarX((int)idx, x); }

    /// <summary>Pushes only the Y component of a Vec2 style variable, keeping the current X.</summary>
    public static void PushStyleVarY(StyleVar idx, float y) { Context.Current.CheckCurrent(); IGSharp_PushStyleVarY((int)idx, y); }

    /// <summary>Pops style variables.</summary>
    public static void PopStyleVar(int count = 1) { Context.Current.CheckCurrent(); IGSharp_PopStyleVar(count); }

    /// <summary>Gets a style color as RGBA floats (unmodified by the current alpha; use <see cref="GetColorU32(Col, float)"/> for a render-ready color).</summary>
    public static Vec4 GetStyleColorVec4(Col idx)
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetStyleColorVec4(ValidateColorIndex(idx));
        return new Vec4(v.X, v.Y, v.Z, v.W);
    }

    /// <summary>Gets the name of a style color (for display/debugging).</summary>
    public static string? GetStyleColorName(Col idx) =>
        Marshal.PtrToStringUTF8((nint)IGSharp_GetStyleColorName(ValidateColorIndex(idx)));

    /// <summary>Pushes an item width (0 = default, negative = relative to right edge).</summary>
    public static void PushItemWidth(float itemWidth) { Context.Current.CheckCurrent(); IGSharp_PushItemWidth(itemWidth); }

    /// <summary>Pops an item width.</summary>
    public static void PopItemWidth() { Context.Current.CheckCurrent(); IGSharp_PopItemWidth(); }

    /// <summary>Sets the width of the next item.</summary>
    public static void SetNextItemWidth(float itemWidth) { Context.Current.CheckCurrent(); IGSharp_SetNextItemWidth(itemWidth); }

    /// <summary>Returns the width available to the current item (taking into account PushItemWidth/SetNextItemWidth).</summary>
    public static float CalcItemWidth() { Context.Current.CheckCurrent(); return IGSharp_CalcItemWidth(); }

    /// <summary>Pushes a word-wrap position for text. A value &lt; 0 disables wrapping; 0 uses the content region edge.</summary>
    public static void PushTextWrapPos(float wrapLocalPosX = 0f) { Context.Current.CheckCurrent(); IGSharp_PushTextWrapPos(wrapLocalPosX); }

    /// <summary>Pops the text wrap position.</summary>
    public static void PopTextWrapPos() { Context.Current.CheckCurrent(); IGSharp_PopTextWrapPos(); }

    // --- Color Utilities ---

    /// <summary>Gets a packed 32-bit color from the style color palette, scaled by <paramref name="alphaMul"/>.</summary>
    public static uint GetColorU32(Col idx, float alphaMul = 1f)
    {
        Context.Current.CheckCurrent();
        return IGSharp_GetColorU32(ValidateColorIndex(idx), alphaMul);
    }

    /// <summary>Gets a packed 32-bit color from four floats (RGBA).</summary>
    public static uint GetColorU32(float r, float g, float b, float a)
        { Context.Current.CheckCurrent(); return IGSharp_GetColorU32Vec4(new IGSharp_Vec4(r, g, b, a)); }

    /// <summary>Gets a packed 32-bit color from an RGBA vector.</summary>
    public static uint GetColorU32(Vec4 col)
        { Context.Current.CheckCurrent(); return IGSharp_GetColorU32Vec4(new IGSharp_Vec4(col.X, col.Y, col.Z, col.W)); }

    /// <summary>Re-multiplies a packed 32-bit color by <paramref name="alphaMul"/>.</summary>
    public static uint GetColorU32(uint col, float alphaMul = 1f)
        { Context.Current.CheckCurrent(); return IGSharp_GetColorU32Packed(col, alphaMul); }

    /// <summary>Converts a packed 32-bit color into RGBA floats.</summary>
    public static Vec4 ColorConvertU32ToFloat4(uint col)
    {
        var v = IGSharp_ColorConvertU32ToFloat4(col);
        return new Vec4(v.X, v.Y, v.Z, v.W);
    }

    /// <summary>Converts RGBA floats into a packed 32-bit color.</summary>
    public static uint ColorConvertFloat4ToU32(float r, float g, float b, float a)
        => IGSharp_ColorConvertFloat4ToU32(new IGSharp_Vec4(r, g, b, a));

    /// <summary>Converts an RGBA vector into a packed 32-bit color.</summary>
    public static uint ColorConvertFloat4ToU32(Vec4 col)
        => IGSharp_ColorConvertFloat4ToU32(new IGSharp_Vec4(col.X, col.Y, col.Z, col.W));

    /// <summary>Converts an RGB color to HSV.</summary>
    public static (float H, float S, float V) ColorConvertRGBtoHSV(float r, float g, float b)
    {
        float h, s, v;
        IGSharp_ColorConvertRGBtoHSV(r, g, b, &h, &s, &v);
        return (h, s, v);
    }

    /// <summary>Converts an HSV color to RGB.</summary>
    public static (float R, float G, float B) ColorConvertHSVtoRGB(float h, float s, float v)
    {
        float r, g, b;
        IGSharp_ColorConvertHSVtoRGB(h, s, v, &r, &g, &b);
        return (r, g, b);
    }
}
