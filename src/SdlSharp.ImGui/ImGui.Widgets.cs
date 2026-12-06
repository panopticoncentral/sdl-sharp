using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using SdlSharp.Graphics.Gpu;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    private const float NegativeFltMin = -1.175494351e-38f;

    // --- Widgets: Text ---

    /// <summary>Displays text (no formatting).</summary>
    public static void Text(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_Text(utf8.Span);
    }

    /// <summary>Displays raw text without format processing (faster; text is never treated as a format string).</summary>
    public static void TextUnformatted(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        IGSharp_TextUnformatted(utf8.Span);
    }

    /// <summary>Displays colored text.</summary>
    public static void TextColored(float r, float g, float b, float a, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_TextColored(new IGSharp_Vec4(r, g, b, a), utf8.Span);
    }

    /// <summary>Displays colored text.</summary>
    public static void TextColored(Vec4 col, string text) =>
        TextColored(col.X, col.Y, col.Z, col.W, text);

    /// <summary>Displays grayed-out text.</summary>
    public static void TextDisabled(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_TextDisabled(utf8.Span);
    }

    /// <summary>Displays word-wrapped text.</summary>
    public static void TextWrapped(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_TextWrapped(utf8.Span);
    }

    /// <summary>Displays a bullet point followed by text.</summary>
    public static void BulletText(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_BulletText(utf8.Span);
    }

    /// <summary>Displays a separator with centered text.</summary>
    public static void SeparatorText(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        IGSharp_SeparatorText(utf8.Span);
    }

    /// <summary>Displays text aligned with a right-justified label (for key:value displays).</summary>
    public static void LabelText(string label, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Text = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_LabelText(utf8Label.Span, utf8Text.Span);
    }

    /// <summary>Displays a clickable text link. Returns true when clicked.</summary>
    public static bool TextLink(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_TextLink(utf8.Span);
    }

    /// <summary>Displays a clickable text link that opens a URL when clicked.</summary>
    public static void TextLinkOpenURL(string label, string url)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Url = Utf8Scratch.Require(url, stackalloc byte[256], nameof(url));
        IGSharp_TextLinkOpenURL(utf8Label.Span, utf8Url.Span);
    }

    /// <summary>Displays "prefix: value" (shorthand debug helper).</summary>
    public static void Value(string prefix, bool value)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(prefix, stackalloc byte[128], nameof(prefix));
        IGSharp_ValueBool(utf8.Span, value);
    }

    /// <summary>Displays "prefix: value" (shorthand debug helper).</summary>
    public static void Value(string prefix, int value)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(prefix, stackalloc byte[128], nameof(prefix));
        IGSharp_ValueInt(utf8.Span, value);
    }

    /// <summary>Displays "prefix: value" (shorthand debug helper).</summary>
    public static void Value(string prefix, uint value)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(prefix, stackalloc byte[128], nameof(prefix));
        IGSharp_ValueUInt(utf8.Span, value);
    }

    /// <summary>Displays "prefix: value" (shorthand debug helper). <paramref name="floatFormat"/> is a printf-style format (e.g. "%.2f").</summary>
    public static void Value(string prefix, float value, string? floatFormat = null)
    {
        Context.Current.CheckCurrent();
        using var utf8Prefix = Utf8Scratch.Require(prefix, stackalloc byte[128], nameof(prefix));
        using var utf8Format = Utf8Scratch.Optional(floatFormat, stackalloc byte[64], nameof(floatFormat));
        IGSharp_ValueFloat(utf8Prefix.Span, value, utf8Format.Span);
    }

    // --- Widgets: Buttons & Checkboxes ---

    /// <summary>Creates a button. Returns true when clicked.</summary>
    public static bool Button(string label, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_Button(utf8.Span, new IGSharp_Vec2(width, height));
    }

    /// <summary>Creates a button with a vector size. Returns true when clicked.</summary>
    public static bool Button(string label, Vec2 size) => Button(label, size.X, size.Y);

    /// <summary>Creates a small button (with minimal padding).</summary>
    public static bool SmallButton(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_SmallButton(utf8.Span);
    }

    /// <summary>Creates an invisible button that fills the given size, useful for custom behaviors.</summary>
    public static bool InvisibleButton(string strId, float width, float height, ButtonFlags flags = ButtonFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_InvisibleButton(utf8.Span, new IGSharp_Vec2(width, height), (int)flags);
    }

    /// <summary>Creates an invisible button with a vector size.</summary>
    public static bool InvisibleButton(string strId, Vec2 size, ButtonFlags flags = ButtonFlags.None) =>
        InvisibleButton(strId, size.X, size.Y, flags);

    /// <summary>Creates a small arrow button pointing in the given direction.</summary>
    public static bool ArrowButton(string strId, Dir dir)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_ArrowButton(utf8.Span, (int)dir);
    }

    /// <summary>Draws a small bullet (without following text).</summary>
    public static void Bullet() { Context.Current.CheckCurrent(); IGSharp_Bullet(); }

    /// <summary>Creates a checkbox. Returns true when the value changes.</summary>
    public static bool Checkbox(string label, ref bool v)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (bool* p = &v) return IGSharp_Checkbox(utf8.Span, p);
    }

    /// <summary>Creates a checkbox that toggles the given bit(s) in an int flags value. Returns true when the value changes.</summary>
    public static bool CheckboxFlags(string label, ref int flags, int flagsValue)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = &flags) return IGSharp_CheckboxFlags(utf8.Span, p, flagsValue);
    }

    /// <summary>Creates a checkbox that toggles the given bit(s) in a uint flags value. Returns true when the value changes.</summary>
    public static bool CheckboxFlags(string label, ref uint flags, uint flagsValue)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (uint* p = &flags) return IGSharp_CheckboxFlagsUInt(utf8.Span, p, flagsValue);
    }

    /// <summary>Creates a checkbox that toggles the given bit(s) in an enum flags value. Returns true when the value changes.</summary>
    public static bool CheckboxFlags<TEnum>(string label, ref TEnum flags, TEnum flagValue) where TEnum : unmanaged, Enum
    {
        switch (sizeof(TEnum))
        {
            case 4:
            {
                var current = Unsafe.As<TEnum, uint>(ref flags);
                var mask = Unsafe.As<TEnum, uint>(ref flagValue);
                var changed = CheckboxFlags(label, ref current, mask);
                flags = Unsafe.As<uint, TEnum>(ref current);
                return changed;
            }
            case 1:
            {
                uint current = Unsafe.As<TEnum, byte>(ref flags);
                uint mask = Unsafe.As<TEnum, byte>(ref flagValue);
                var changed = CheckboxFlags(label, ref current, mask);
                var narrow = (byte)current;
                flags = Unsafe.As<byte, TEnum>(ref narrow);
                return changed;
            }
            case 2:
            {
                uint current = Unsafe.As<TEnum, ushort>(ref flags);
                uint mask = Unsafe.As<TEnum, ushort>(ref flagValue);
                var changed = CheckboxFlags(label, ref current, mask);
                var narrow = (ushort)current;
                flags = Unsafe.As<ushort, TEnum>(ref narrow);
                return changed;
            }
            case 8:
            {
                Context.Current.CheckCurrent();
                var current = Unsafe.As<TEnum, ulong>(ref flags);
                var mask = Unsafe.As<TEnum, ulong>(ref flagValue);
                var allOn = (current & mask) == mask;
                var anyOn = (current & mask) != 0;
                var mixed = !allOn && anyOn;
                if (mixed) PushItemFlag(ItemFlags.MixedValue, true);
                bool pressed;
                try { pressed = Checkbox(label, ref allOn); }
                finally { if (mixed) PopItemFlag(); }
                if (pressed)
                {
                    current = allOn ? (current | mask) : (current & ~mask);
                    flags = Unsafe.As<ulong, TEnum>(ref current);
                }
                return pressed;
            }
            default:
                throw new NotSupportedException($"Enum type {typeof(TEnum).Name} has unsupported size {sizeof(TEnum)}.");
        }
    }

    /// <summary>Creates a radio button. Returns true when clicked.</summary>
    public static bool RadioButton(string label, bool active)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_RadioButton(utf8.Span, active);
    }

    /// <summary>Creates a radio button bound to an int value. Sets <paramref name="v"/> to <paramref name="vButton"/> when clicked.</summary>
    public static bool RadioButton(string label, ref int v, int vButton)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = &v) return IGSharp_RadioButtonInt(utf8.Span, p, vButton);
    }

    // --- Widgets: Images ---

    /// <summary>
    /// Draws an image. <paramref name="textureId"/> is interpreted by the active backend
    /// (SDL_GPU backend: the value must be a <c>SDL_GPUTexture*</c> cast to <see cref="ulong"/>).
    /// </summary>
    public static void Image(TextureReference textureId, float width, float height)
        { Context.Current.CheckCurrent(); IGSharp_Image(GetWindowDrawList().KeepTexture(textureId), new IGSharp_Vec2(width, height), default, new IGSharp_Vec2(1, 1)); }

    /// <summary>Draws an image with a vector size.</summary>
    public static void Image(TextureReference textureId, Vec2 size) => Image(textureId, size.X, size.Y);

    /// <summary>Draws an image with custom UV coordinates, tint, and border.</summary>
    public static void Image(TextureReference textureId, float width, float height, Vec2 uv0, Vec2 uv1, float tintR = 1, float tintG = 1, float tintB = 1, float tintA = 1, float borderR = 0, float borderG = 0, float borderB = 0, float borderA = 0)
        => IGSharp_ImageWithBg(GetWindowDrawList().KeepTexture(textureId), new IGSharp_Vec2(width, height), new IGSharp_Vec2(uv0.X, uv0.Y), new IGSharp_Vec2(uv1.X, uv1.Y), new IGSharp_Vec4(borderR, borderG, borderB, borderA), new IGSharp_Vec4(tintR, tintG, tintB, tintA));

    /// <summary>Draws an image with vector size, UV coordinates, tint, and background/border color.</summary>
    public static void Image(TextureReference textureId, Vec2 size, Vec2 uv0, Vec2 uv1, Vec4? tint = null, Vec4? background = null)
    {
        var t = tint ?? Vec4.One;
        var b = background ?? Vec4.Zero;
        Image(textureId, size.X, size.Y, uv0, uv1, t.X, t.Y, t.Z, t.W, b.X, b.Y, b.Z, b.W);
    }

    /// <summary>
    /// Creates a clickable image button. <paramref name="textureId"/> is backend-specific
    /// (SDL_GPU: <c>SDL_GPUTexture*</c>). Returns true when clicked.
    /// </summary>
    public static bool ImageButton(string strId, TextureReference textureId, float width, float height)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_ImageButton(utf8.Span, GetWindowDrawList().KeepTexture(textureId), new IGSharp_Vec2(width, height), default, new IGSharp_Vec2(1, 1), default, new IGSharp_Vec4(1, 1, 1, 1));
    }

    /// <summary>Creates a clickable image button with a vector size.</summary>
    public static bool ImageButton(string strId, TextureReference textureId, Vec2 size) => ImageButton(strId, textureId, size.X, size.Y);

    /// <summary>Creates an image button with custom UV coordinates, background, and tint.</summary>
    public static bool ImageButton(string strId, TextureReference textureId, float width, float height, Vec2 uv0, Vec2 uv1, float bgR = 0, float bgG = 0, float bgB = 0, float bgA = 0, float tintR = 1, float tintG = 1, float tintB = 1, float tintA = 1)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_ImageButton(utf8.Span, GetWindowDrawList().KeepTexture(textureId), new IGSharp_Vec2(width, height), new IGSharp_Vec2(uv0.X, uv0.Y), new IGSharp_Vec2(uv1.X, uv1.Y), new IGSharp_Vec4(bgR, bgG, bgB, bgA), new IGSharp_Vec4(tintR, tintG, tintB, tintA));
    }

    /// <summary>Creates an image button with vector size, UV coordinates, background, and tint.</summary>
    public static bool ImageButton(string strId, TextureReference textureId, Vec2 size, Vec2 uv0, Vec2 uv1, Vec4? background = null, Vec4? tint = null)
    {
        var b = background ?? Vec4.Zero;
        var t = tint ?? Vec4.One;
        return ImageButton(strId, textureId, size.X, size.Y, uv0, uv1, b.X, b.Y, b.Z, b.W, t.X, t.Y, t.Z, t.W);
    }

    /// <summary>Draws an SDL_GPU texture as an image.</summary>
    public static void Image(GpuTexture texture, float width, float height)
        { Context.Current.CheckCurrent(); Image((TextureReference)texture, width, height); }

    /// <summary>Draws an SDL_GPU texture as an image with a vector size.</summary>
    public static void Image(GpuTexture texture, Vec2 size) => Image(texture, size.X, size.Y);

    /// <summary>Draws an SDL_GPU texture as an image with custom UV, tint, and border.</summary>
    public static void Image(GpuTexture texture, float width, float height, Vec2 uv0, Vec2 uv1, float tintR = 1, float tintG = 1, float tintB = 1, float tintA = 1, float borderR = 0, float borderG = 0, float borderB = 0, float borderA = 0)
        { Context.Current.CheckCurrent(); Image((TextureReference)texture, width, height, uv0, uv1, tintR, tintG, tintB, tintA, borderR, borderG, borderB, borderA); }

    /// <summary>Draws an SDL_GPU texture as an image with vector size, UV coordinates, tint, and background/border color.</summary>
    public static void Image(GpuTexture texture, Vec2 size, Vec2 uv0, Vec2 uv1, Vec4? tint = null, Vec4? background = null) =>
        Image((TextureReference)texture, size, uv0, uv1, tint, background);

    /// <summary>Creates a clickable image button from an SDL_GPU texture.</summary>
    public static bool ImageButton(string strId, GpuTexture texture, float width, float height)
        { Context.Current.CheckCurrent(); return ImageButton(strId, (TextureReference)texture, width, height); }

    /// <summary>Creates a clickable image button from an SDL_GPU texture with a vector size.</summary>
    public static bool ImageButton(string strId, GpuTexture texture, Vec2 size) => ImageButton(strId, texture, size.X, size.Y);

    /// <summary>Creates a clickable image button from an SDL_GPU texture with custom UV, background, and tint.</summary>
    public static bool ImageButton(string strId, GpuTexture texture, float width, float height, Vec2 uv0, Vec2 uv1, float bgR = 0, float bgG = 0, float bgB = 0, float bgA = 0, float tintR = 1, float tintG = 1, float tintB = 1, float tintA = 1)
        { Context.Current.CheckCurrent(); return ImageButton(strId, (TextureReference)texture, width, height, uv0, uv1, bgR, bgG, bgB, bgA, tintR, tintG, tintB, tintA); }

    /// <summary>Creates a clickable image button from an SDL_GPU texture with vector size, UV coordinates, background, and tint.</summary>
    public static bool ImageButton(string strId, GpuTexture texture, Vec2 size, Vec2 uv0, Vec2 uv1, Vec4? background = null, Vec4? tint = null) =>
        ImageButton(strId, (TextureReference)texture, size, uv0, uv1, background, tint);

    // --- Widgets: Plot ---

    /// <summary>Plots a line graph of the given values. Pass <see cref="float.MaxValue"/> for min/max to auto-fit.</summary>
    public static void PlotLines(string label, ReadOnlySpan<float> values, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        ValidatePlotRange(values.Length, valuesOffset);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Overlay = Utf8Scratch.Optional(overlay, stackalloc byte[128], nameof(overlay));
        fixed (float* p = values)
            IGSharp_PlotLines(utf8Label.Span, p, values.Length, valuesOffset, utf8Overlay.Span, scaleMin, scaleMax, new IGSharp_Vec2(width, height), sizeof(float));
    }

    /// <summary>Plots a line graph with a vector graph size.</summary>
    public static void PlotLines(string label, ReadOnlySpan<float> values, Vec2 graphSize, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue) =>
        PlotLines(label, values, valuesOffset, overlay, scaleMin, scaleMax, graphSize.X, graphSize.Y);

    /// <summary>Plots a histogram of the given values. Pass <see cref="float.MaxValue"/> for min/max to auto-fit.</summary>
    public static void PlotHistogram(string label, ReadOnlySpan<float> values, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        ValidatePlotRange(values.Length, valuesOffset);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Overlay = Utf8Scratch.Optional(overlay, stackalloc byte[128], nameof(overlay));
        fixed (float* p = values)
            IGSharp_PlotHistogram(utf8Label.Span, p, values.Length, valuesOffset, utf8Overlay.Span, scaleMin, scaleMax, new IGSharp_Vec2(width, height), sizeof(float));
    }

    /// <summary>Plots a histogram with a vector graph size.</summary>
    public static void PlotHistogram(string label, ReadOnlySpan<float> values, Vec2 graphSize, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue) =>
        PlotHistogram(label, values, valuesOffset, overlay, scaleMin, scaleMax, graphSize.X, graphSize.Y);

    /// <summary>Plots a line graph with values supplied by a callback (useful for sparse or computed data).</summary>
    public static void PlotLines(string label, PlotValuesGetter getter, int valuesCount, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        ValidatePlotRange(valuesCount, valuesOffset);
        ArgumentNullException.ThrowIfNull(getter);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Overlay = Utf8Scratch.Optional(overlay, stackalloc byte[128], nameof(overlay));
        var state = new CallbackState<PlotValuesGetter>(getter);
        var handle = GCHandle.Alloc(state);
        try
        {
            IGSharp_PlotLinesCallback(utf8Label.Span, &PlotValuesGetterThunk, (void*)GCHandle.ToIntPtr(handle), valuesCount, valuesOffset, utf8Overlay.Span, scaleMin, scaleMax, new IGSharp_Vec2(width, height));
            state.ThrowIfFailed();
        }
        finally { handle.Free(); }
    }

    /// <summary>Plots a histogram with values supplied by a callback.</summary>
    public static void PlotHistogram(string label, PlotValuesGetter getter, int valuesCount, int valuesOffset = 0, string? overlay = null, float scaleMin = float.MaxValue, float scaleMax = float.MaxValue, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        ValidatePlotRange(valuesCount, valuesOffset);
        ArgumentNullException.ThrowIfNull(getter);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Overlay = Utf8Scratch.Optional(overlay, stackalloc byte[128], nameof(overlay));
        var state = new CallbackState<PlotValuesGetter>(getter);
        var handle = GCHandle.Alloc(state);
        try
        {
            IGSharp_PlotHistogramCallback(utf8Label.Span, &PlotValuesGetterThunk, (void*)GCHandle.ToIntPtr(handle), valuesCount, valuesOffset, utf8Overlay.Span, scaleMin, scaleMax, new IGSharp_Vec2(width, height));
            state.ThrowIfFailed();
        }
        finally { handle.Free(); }
    }

    private static void ValidatePlotRange(int count, int offset)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        if (offset != 0 && offset >= count) throw new ArgumentOutOfRangeException(nameof(offset));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static float PlotValuesGetterThunk(void* data, int idx)
    {
        var handle = GCHandle.FromIntPtr((nint)data);
        var state = (CallbackState<PlotValuesGetter>)handle.Target!;
        try { using var guard = Context.Current.EnterCallback(); return state.Callback(idx); }
        catch (Exception ex)
        {
            state.Capture(ex);
            return 0;
        }
    }

    // --- Widgets: Progress ---

    /// <summary>
    /// Draws a progress bar. <paramref name="fraction"/> is in [0, 1] (negative = animated indeterminate).
    /// <paramref name="overlay"/> is optional centered text; when null, the percentage is shown.
    /// </summary>
    public static void ProgressBar(float fraction, float width = NegativeFltMin, float height = 0f, string? overlay = null)
    {
        Context.Current.CheckCurrent();
        using var utf8Overlay = Utf8Scratch.Optional(overlay, stackalloc byte[128], nameof(overlay));
        IGSharp_ProgressBar(fraction, new IGSharp_Vec2(width, height), utf8Overlay.Span);
    }

    /// <summary>Draws a progress bar with a vector size.</summary>
    public static void ProgressBar(float fraction, Vec2 size, string? overlay = null) =>
        ProgressBar(fraction, size.X, size.Y, overlay);

    // --- Widgets: Trees ---

    /// <summary>Creates a tree node. Returns true if the node is open.</summary>
    public static bool TreeNode(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_TreeNode(utf8.Span);
    }

    /// <summary>Creates a tree node with flags. Returns true if the node is open.</summary>
    public static bool TreeNodeEx(string label, TreeNodeFlags flags = TreeNodeFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_TreeNodeEx(utf8.Span, (int)flags);
    }

    /// <summary>Creates a tree node whose ID (<paramref name="strId"/>) is decoupled from the displayed <paramref name="text"/>.</summary>
    public static bool TreeNode(string strId, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8Id = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        using var utf8Text = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        return IGSharp_TreeNodeStr(utf8Id.Span, utf8Text.Span);
    }

    /// <summary>Creates a tree node identified by a pointer value, displaying <paramref name="text"/>.</summary>
    public static bool TreeNode(nint ptrId, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8Text = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        return IGSharp_TreeNodePtr((void*)ptrId, utf8Text.Span);
    }

    /// <summary>Creates a tree node with flags whose ID (<paramref name="strId"/>) is decoupled from the displayed <paramref name="text"/>.</summary>
    public static bool TreeNodeEx(string strId, TreeNodeFlags flags, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8Id = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        using var utf8Text = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        return IGSharp_TreeNodeExStr(utf8Id.Span, (int)flags, utf8Text.Span);
    }

    /// <summary>Creates a tree node with flags identified by a pointer value, displaying <paramref name="text"/>.</summary>
    public static bool TreeNodeEx(nint ptrId, TreeNodeFlags flags, string text)
    {
        Context.Current.CheckCurrent();
        using var utf8Text = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        return IGSharp_TreeNodeExPtr((void*)ptrId, (int)flags, utf8Text.Span);
    }

    /// <summary>Pushes onto the ID stack and indents, as if entering an open tree node. Pair with <see cref="TreePop"/>.</summary>
    public static void TreePush(string strId)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        IGSharp_TreePushStr(utf8.Span);
    }

    /// <summary>Pushes a pointer-derived ID onto the ID stack and indents. Pair with <see cref="TreePop"/>.</summary>
    public static void TreePush(nint ptrId) { Context.Current.CheckCurrent(); IGSharp_TreePushPtr((void*)ptrId); }

    /// <summary>Pops the tree node.</summary>
    public static void TreePop() { Context.Current.CheckCurrent(); IGSharp_TreePop(); }

    /// <summary>Gets horizontal distance preceding the label when using tree nodes.</summary>
    public static float GetTreeNodeToLabelSpacing() { Context.Current.CheckCurrent(); return IGSharp_GetTreeNodeToLabelSpacing(); }

    /// <summary>Queries whether a tree node with the given storage ID is currently open.</summary>
    public static bool TreeNodeGetOpen(uint storageId) { Context.Current.CheckCurrent(); return IGSharp_TreeNodeGetOpen(storageId); }

    /// <summary>Sets a tree node's open state in the current window storage.</summary>
    public static void TreeNodeSetOpen(uint storageId, bool open)
    {
        Context.Current.CheckCurrent();
        IGSharp_Storage_SetBool(IGSharp_GetStateStorage(), storageId, open);
    }

    /// <summary>Sets whether the next tree node or collapsing header will be open.</summary>
    public static void SetNextItemOpen(bool isOpen, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetNextItemOpen(isOpen, (int)cond); }

    /// <summary>Overrides the storage ID used to remember the next tree node's open state (default is the item ID).</summary>
    public static void SetNextItemStorageID(uint storageId) { Context.Current.CheckCurrent(); IGSharp_SetNextItemStorageID(storageId); }

    /// <summary>Creates a collapsing header.</summary>
    public static bool CollapsingHeader(string label, TreeNodeFlags flags = TreeNodeFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_CollapsingHeader(utf8.Span, (int)flags);
    }

    /// <summary>Creates a collapsing header with a close button that toggles <paramref name="visible"/>.</summary>
    public static bool CollapsingHeader(string label, ref bool visible, TreeNodeFlags flags = TreeNodeFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (bool* p = &visible)
            return IGSharp_CollapsingHeaderClosable(utf8.Span, p, (int)flags);
    }

    // --- Widgets: Selectable ---

    /// <summary>Creates a selectable item.</summary>
    public static bool Selectable(string label, bool selected = false, SelectableFlags flags = SelectableFlags.None, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_Selectable(utf8.Span, selected, (int)flags, new IGSharp_Vec2(width, height));
    }

    /// <summary>Creates a selectable item with a vector size.</summary>
    public static bool Selectable(string label, bool selected, SelectableFlags flags, Vec2 size) =>
        Selectable(label, selected, flags, size.X, size.Y);

    /// <summary>Creates a selectable item bound to a bool.</summary>
    public static bool Selectable(string label, ref bool selected, SelectableFlags flags = SelectableFlags.None, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (bool* p = &selected)
            return IGSharp_SelectablePtr(utf8.Span, p, (int)flags, new IGSharp_Vec2(width, height));
    }

    /// <summary>Creates a selectable item bound to a bool with a vector size.</summary>
    public static bool Selectable(string label, ref bool selected, SelectableFlags flags, Vec2 size) =>
        Selectable(label, ref selected, flags, size.X, size.Y);

    // --- Widgets: List Box ---

    /// <summary>Begins a list box (scrollable region holding selectables). Pair with <see cref="EndListBox"/>.</summary>
    public static bool BeginListBox(string label, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_BeginListBox(utf8.Span, new IGSharp_Vec2(width, height));
    }

    /// <summary>Begins a list box with a vector size.</summary>
    public static bool BeginListBox(string label, Vec2 size) => BeginListBox(label, size.X, size.Y);

    /// <summary>Ends the current list box.</summary>
    public static void EndListBox() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndListBox(); }

    /// <summary>Creates a list box from an array of items. Returns true when the selection changes.</summary>
    public static bool ListBox(string label, ref int currentItem, string[] items, int heightInItems = -1)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ListBox(label, ref currentItem, items.AsSpan(), heightInItems);
    }

    /// <summary>Creates a list box from a span of items. Returns true when the selection changes.</summary>
    public static bool ListBox(string label, ref int currentItem, ReadOnlySpan<string> items, int heightInItems = -1)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        Span<byte> byteStack = stackalloc byte[1024];
        Span<int> offsetStack = stackalloc int[64];
        using var list = Utf8StringList.Encode(items, byteStack, offsetStack, out var rentedBytes, out var usesStack, nameof(items));

        Span<nint> ptrStack = stackalloc nint[64];
        nint[]? rentedPtrs = null;
        Span<nint> ptrs = list.Count <= ptrStack.Length
            ? ptrStack[..list.Count]
            : (rentedPtrs = ArrayPool<nint>.Shared.Rent(list.Count)).AsSpan(0, list.Count);
        try
        {
            fixed (byte* stackBase = byteStack)
            fixed (byte* heapBase = rentedBytes)
            {
                var basePtr = usesStack ? stackBase : heapBase;
                for (var i = 0; i < list.Count; i++) ptrs[i] = (nint)(basePtr + list.Offsets[i]);
                fixed (int* p = &currentItem)
                fixed (nint* pp = ptrs)
                    return IGSharp_ListBox(utf8Label.Span, p, (byte**)pp, list.Count, heightInItems);
            }
        }
        finally
        {
            if (rentedPtrs != null) ArrayPool<nint>.Shared.Return(rentedPtrs);
        }
    }

    /// <summary>Creates a list box with item text supplied by a callback (useful for large or computed lists).</summary>
    public static bool ListBox(string label, ref int currentItem, Func<int, string> itemGetter, int itemsCount, int heightInItems = -1)
    {
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(itemGetter);
        ArgumentOutOfRangeException.ThrowIfNegative(itemsCount);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var state = new ItemsGetterState(itemGetter);
        var handle = GCHandle.Alloc(state);
        try
        {
            fixed (int* p = &currentItem)
            {
                var result = IGSharp_ListBoxCallback(utf8Label.Span, p, &ItemsGetterThunk, (void*)GCHandle.ToIntPtr(handle), itemsCount, heightInItems);
                state.ThrowIfFailed();
                return result;
            }
        }
        finally { handle.Free(); }
    }

    // --- Widgets: Combo ---

    /// <summary>Begins a combo box.</summary>
    public static bool BeginCombo(string label, string? previewValue, ComboFlags flags = ComboFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Preview = Utf8Scratch.Optional(previewValue, stackalloc byte[128], nameof(previewValue));
        return IGSharp_BeginCombo(utf8Label.Span, utf8Preview.Span, (int)flags);
    }

    /// <summary>Ends a combo box.</summary>
    public static void EndCombo() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndCombo(); }

    /// <summary>Creates a combo box from an array of items. Returns true when the selection changes.</summary>
    public static bool Combo(string label, ref int currentItem, string[] items, int popupMaxHeightInItems = -1)
    {
        ArgumentNullException.ThrowIfNull(items);
        return Combo(label, ref currentItem, items.AsSpan(), popupMaxHeightInItems);
    }

    /// <summary>Creates a combo box from a span of items. Returns true when the selection changes.</summary>
    public static bool Combo(string label, ref int currentItem, ReadOnlySpan<string> items, int popupMaxHeightInItems = -1)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        Span<byte> byteStack = stackalloc byte[1024];
        Span<int> offsetStack = stackalloc int[64];
        using var list = Utf8StringList.Encode(items, byteStack, offsetStack, out var rentedBytes, out var usesStack, nameof(items));

        Span<nint> ptrStack = stackalloc nint[64];
        nint[]? rentedPtrs = null;
        Span<nint> ptrs = list.Count <= ptrStack.Length
            ? ptrStack[..list.Count]
            : (rentedPtrs = ArrayPool<nint>.Shared.Rent(list.Count)).AsSpan(0, list.Count);
        try
        {
            fixed (byte* stackBase = byteStack)
            fixed (byte* heapBase = rentedBytes)
            {
                var basePtr = usesStack ? stackBase : heapBase;
                for (var i = 0; i < list.Count; i++) ptrs[i] = (nint)(basePtr + list.Offsets[i]);
                fixed (int* p = &currentItem)
                fixed (nint* pp = ptrs)
                    return IGSharp_Combo(utf8Label.Span, p, (byte**)pp, list.Count, popupMaxHeightInItems);
            }
        }
        finally
        {
            if (rentedPtrs != null) ArrayPool<nint>.Shared.Return(rentedPtrs);
        }
    }

    /// <summary>Creates a combo box with item text supplied by a callback (useful for large or computed lists).</summary>
    public static bool Combo(string label, ref int currentItem, Func<int, string> itemGetter, int itemsCount, int popupMaxHeightInItems = -1)
    {
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(itemGetter);
        ArgumentOutOfRangeException.ThrowIfNegative(itemsCount);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var state = new ItemsGetterState(itemGetter);
        var handle = GCHandle.Alloc(state);
        try
        {
            fixed (int* p = &currentItem)
            {
                var result = IGSharp_ComboCallback(utf8Label.Span, p, &ItemsGetterThunk, (void*)GCHandle.ToIntPtr(handle), itemsCount, popupMaxHeightInItems);
                state.ThrowIfFailed();
                return result;
            }
        }
        finally { handle.Free(); }
    }

    // Shared state for Combo/ListBox callback overloads: item strings returned to native code
    // must stay valid for the duration of the widget call, so the UTF-8 copies are kept
    // alive here and freed when the wrapper returns.
    private sealed class ItemsGetterState(Func<int, string> getter) : IDisposable
    {
        private readonly List<nint> _allocations = [];
        private ExceptionDispatchInfo? _exception;

        public byte* GetItemText(int index)
        {
            var ptr = Marshal.StringToCoTaskMemUTF8(getter(index));
            _allocations.Add(ptr);
            return (byte*)ptr;
        }

        public void Capture(Exception exception) => _exception ??= ExceptionDispatchInfo.Capture(exception);
        public void ThrowIfFailed() => _exception?.Throw();

        public void Dispose()
        {
            foreach (var ptr in _allocations)
                Marshal.FreeCoTaskMem(ptr);
            _allocations.Clear();
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* ItemsGetterThunk(void* data, int idx)
    {
        var handle = GCHandle.FromIntPtr((nint)data);
        var state = (ItemsGetterState)handle.Target!;
        try
        {
            using var guard = Context.Current.EnterCallback();
            return state.GetItemText(idx);
        }
        catch (Exception ex)
        {
            state.Capture(ex);
            return null;
        }
    }

    // --- Widgets: Menus ---

    /// <summary>Begins a menu bar (inside a window with the MenuBar flag).</summary>
    public static bool BeginMenuBar() { Context.Current.CheckCurrent(); return IGSharp_BeginMenuBar(); }

    /// <summary>Ends a menu bar.</summary>
    public static void EndMenuBar() { Context.Current.CheckCurrent(); IGSharp_EndMenuBar(); }

    /// <summary>Begins the main menu bar.</summary>
    public static bool BeginMainMenuBar() { Context.Current.CheckCurrent(); return IGSharp_BeginMainMenuBar(); }

    /// <summary>Ends the main menu bar.</summary>
    public static void EndMainMenuBar() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndMainMenuBar(); }

    /// <summary>Begins a menu.</summary>
    public static bool BeginMenu(string label, bool enabled = true)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_BeginMenu(utf8.Span, enabled);
    }

    /// <summary>Ends a menu.</summary>
    public static void EndMenu() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndMenu(); }

    /// <summary>Creates a menu item. Returns true when activated.</summary>
    public static bool MenuItem(string label, string? shortcut = null, bool selected = false, bool enabled = true)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Shortcut = Utf8Scratch.Optional(shortcut, stackalloc byte[64], nameof(shortcut));
        return IGSharp_MenuItem(utf8Label.Span, utf8Shortcut.Span, selected, enabled);
    }

    /// <summary>Creates a menu item bound to a bool. Returns true when activated.</summary>
    public static bool MenuItem(string label, string? shortcut, ref bool selected, bool enabled = true)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Shortcut = Utf8Scratch.Optional(shortcut, stackalloc byte[64], nameof(shortcut));
        fixed (bool* p = &selected)
            return IGSharp_MenuItemPtr(utf8Label.Span, utf8Shortcut.Span, p, enabled);
    }

    // --- Widgets: Tooltips ---

    /// <summary>Begins a tooltip.</summary>
    public static bool BeginTooltip() { Context.Current.CheckCurrent(); return IGSharp_BeginTooltip(); }

    /// <summary>Ends a tooltip.</summary>
    public static void EndTooltip() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndTooltip(); }

    /// <summary>Sets a text tooltip (shorthand).</summary>
    public static void SetTooltip(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_SetTooltip(utf8.Span);
    }

    /// <summary>Sets a text tooltip shown only when the last item is hovered (shorthand for BeginItemTooltip + Text + EndTooltip).</summary>
    public static void SetItemTooltip(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_SetItemTooltip(utf8.Span);
    }

    /// <summary>Begins a tooltip that is shown only when the last item is hovered.</summary>
    public static bool BeginItemTooltip() { Context.Current.CheckCurrent(); return IGSharp_BeginItemTooltip(); }

    // --- Widgets: Popups ---

    /// <summary>Opens a popup by string ID.</summary>
    public static bool OpenPopup(string strId, PopupFlags flags = PopupFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_OpenPopup(utf8.Span, (int)flags);
    }

    /// <summary>Opens a popup by ID obtained from <see cref="GetID(string)"/>.</summary>
    public static bool OpenPopup(uint id, PopupFlags flags = PopupFlags.None)
        { Context.Current.CheckCurrent(); return IGSharp_OpenPopupID(id, (int)flags); }

    /// <summary>Opens a popup when the last item is clicked (helper for context menus).</summary>
    public static bool OpenPopupOnItemClick(string? strId = null, PopupFlags flags = PopupFlags.MouseButtonRight)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_OpenPopupOnItemClick(utf8.Span, (int)flags);
    }

    /// <summary>Begins a popup.</summary>
    public static bool BeginPopup(string strId, WindowFlags flags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginPopup(utf8.Span, (int)flags);
    }

    /// <summary>Begins a modal popup (blocks interaction with the rest of the UI until closed).</summary>
    public static bool BeginPopupModal(string name, WindowFlags flags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return IGSharp_BeginPopupModal(utf8.Span, null, (int)flags);
    }

    /// <summary>Begins a modal popup with a close button.</summary>
    public static bool BeginPopupModal(string name, ref bool open, WindowFlags flags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        fixed (bool* p = &open) return IGSharp_BeginPopupModal(utf8.Span, p, (int)flags);
    }

    /// <summary>Begins a context-menu popup attached to the previous item. Call inside an if().</summary>
    public static bool BeginPopupContextItem(string? strId = null, PopupFlags flags = PopupFlags.MouseButtonRight)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginPopupContextItem(utf8.Span, (int)flags);
    }

    /// <summary>Begins a context-menu popup attached to the current window. Call inside an if().</summary>
    public static bool BeginPopupContextWindow(string? strId = null, PopupFlags flags = PopupFlags.MouseButtonRight)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginPopupContextWindow(utf8.Span, (int)flags);
    }

    /// <summary>Begins a context-menu popup opened by clicking in the void (where there are no windows). Call inside an if().</summary>
    public static bool BeginPopupContextVoid(string? strId = null, PopupFlags flags = PopupFlags.MouseButtonRight)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginPopupContextVoid(utf8.Span, (int)flags);
    }

    /// <summary>Returns true if the popup with the given ID is currently open.</summary>
    public static bool IsPopupOpen(string strId, PopupFlags flags = PopupFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_IsPopupOpen(utf8.Span, (int)flags);
    }

    /// <summary>Ends a popup.</summary>
    public static void EndPopup() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndPopup(); }

    /// <summary>Closes the current popup.</summary>
    public static void CloseCurrentPopup() { Context.Current.CheckCurrent(); IGSharp_CloseCurrentPopup(); }

    // --- Widgets: Tabs ---

    /// <summary>Begins a tab bar.</summary>
    public static bool BeginTabBar(string strId, TabBarFlags flags = TabBarFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginTabBar(utf8.Span, (int)flags);
    }

    /// <summary>Ends a tab bar.</summary>
    public static void EndTabBar() { Context.Current.CheckCurrent(); IGSharp_EndTabBar(); }

    /// <summary>Begins a tab item.</summary>
    public static bool BeginTabItem(string label, TabItemFlags flags = TabItemFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_BeginTabItem(utf8.Span, null, (int)flags);
    }

    /// <summary>Begins a tab item with a close button.</summary>
    public static bool BeginTabItem(string label, ref bool open, TabItemFlags flags = TabItemFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (bool* p = &open) return IGSharp_BeginTabItem(utf8.Span, p, (int)flags);
    }

    /// <summary>Ends a tab item.</summary>
    public static void EndTabItem() { Context.Current.CheckCurrent(); IGSharp_EndTabItem(); }

    /// <summary>Creates a tab that behaves as a button (no state, does not display contents).</summary>
    public static bool TabItemButton(string label, TabItemFlags flags = TabItemFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_TabItemButton(utf8.Span, (int)flags);
    }

    /// <summary>Notifies the tab bar that a tab was closed externally.</summary>
    public static void SetTabItemClosed(string tabOrDockedWindowLabel)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(tabOrDockedWindowLabel, stackalloc byte[128], nameof(tabOrDockedWindowLabel));
        IGSharp_SetTabItemClosed(utf8.Span);
    }
}
