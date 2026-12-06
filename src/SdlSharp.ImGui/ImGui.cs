using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

/// <summary>
/// Static class providing Dear ImGui widget and layout functions.
/// Mirrors the ImGui:: C++ namespace.
/// </summary>
public static unsafe partial class ImGui
{
    private static readonly Lazy<int> VersionNumber = new(LoadVersionNumber);

    /// <summary>Raised when a persistent native callback catches an exception that cannot be rethrown at its call site.</summary>
    public static event Action<Exception>? UnhandledCallbackException;

    // --- Lifecycle ---

    /// <summary>Finalizes the frame and generates draw data.</summary>
    public static void Render()
    {
        var context = Context.Current;
        context.CheckCurrent();
        context.CheckOutsideCallback();
        context.EnsureStorageRestored();
        IGSharp_Render();
        ThrowPendingCallbackExceptions();
    }

    /// <summary>Ends the frame without rendering. Called automatically by <see cref="Render"/>; call this yourself only if you skip rendering for a frame.</summary>
    public static void EndFrame()
    {
        var context = Context.Current;
        context.CheckCurrent();
        context.CheckOutsideCallback();
        context.EnsureStorageRestored();
        IGSharp_EndFrame();
        ThrowPendingCallbackExceptions();
    }

    /// <summary>Gets the draw data for the current frame. Valid after <see cref="Render"/>.</summary>
    public static DrawData GetDrawData() { Context.Current.CheckCurrent(); return new(IGSharp_GetDrawData()); }

    /// <summary>Gets the ImGui version string.</summary>
    public static string? GetVersion() => Marshal.PtrToStringUTF8((nint)IGSharp_GetVersion());

    /// <summary>Gets the ImGui numeric version used to compile the native shim.</summary>
    public static int GetVersionNumber() => VersionNumber.Value;

    private static int LoadVersionNumber()
    {
        try
        {
            return IGSharp_GetVersionNumber();
        }
        catch (EntryPointNotFoundException)
        {
            var text = GetVersion();
            var suffix = text?.IndexOf(' ') ?? -1;
            if (suffix >= 0)
                text = text![..suffix];
            if (Version.TryParse(text, out var version))
                return checked(version.Major * 10_000 + version.Minor * 100 + Math.Max(version.Build, 0));
            throw new InvalidOperationException($"Could not parse the native ImGui version '{text ?? "<null>"}'.");
        }
    }

    // --- IO ---

    /// <summary>Returns true if ImGui wants to capture mouse input.</summary>
    public static bool WantCaptureMouse { get { Context.Current.CheckCurrent(); return IGSharp_GetIO()->WantCaptureMouse; } }

    /// <summary>Returns true if ImGui wants to capture keyboard input.</summary>
    public static bool WantCaptureKeyboard { get { Context.Current.CheckCurrent(); return IGSharp_GetIO()->WantCaptureKeyboard; } }

    /// <summary>Gets the current frame rate as computed by ImGui.</summary>
    public static float Framerate { get { Context.Current.CheckCurrent(); return IGSharp_GetIO()->Framerate; } }

    // --- Demo / Styles ---

    /// <summary>Shows the ImGui demo window.</summary>
    public static void ShowDemoWindow(ref bool open)
    {
        Context.Current.CheckCurrent();
        fixed (bool* p = &open) IGSharp_ShowDemoWindow(p);
    }

    /// <summary>Shows the ImGui demo window (no close button).</summary>
    public static void ShowDemoWindow() { Context.Current.CheckCurrent(); IGSharp_ShowDemoWindow(null); }

    /// <summary>Shows the ImGui metrics/debugger window (no close button).</summary>
    public static void ShowMetricsWindow() { Context.Current.CheckCurrent(); IGSharp_ShowMetricsWindow(null); }

    /// <summary>Shows the ImGui metrics/debugger window.</summary>
    public static void ShowMetricsWindow(ref bool open)
    {
        Context.Current.CheckCurrent();
        fixed (bool* p = &open) IGSharp_ShowMetricsWindow(p);
    }

    /// <summary>Shows the debug log window.</summary>
    public static void ShowDebugLogWindow() { Context.Current.CheckCurrent(); IGSharp_ShowDebugLogWindow(null); }

    /// <summary>Shows the debug log window with a close button.</summary>
    public static void ShowDebugLogWindow(ref bool open)
    {
        Context.Current.CheckCurrent();
        fixed (bool* p = &open) IGSharp_ShowDebugLogWindow(p);
    }

    /// <summary>Shows the ID stack tool window for inspecting widget IDs.</summary>
    public static void ShowIDStackToolWindow() { Context.Current.CheckCurrent(); IGSharp_ShowIDStackToolWindow(null); }

    /// <summary>Shows the ID stack tool window with a close button.</summary>
    public static void ShowIDStackToolWindow(ref bool open)
    {
        Context.Current.CheckCurrent();
        fixed (bool* p = &open) IGSharp_ShowIDStackToolWindow(p);
    }

    /// <summary>Shows the ImGui about window (version, contributors, license).</summary>
    public static void ShowAboutWindow() { Context.Current.CheckCurrent(); IGSharp_ShowAboutWindow(null); }

    /// <summary>Shows the about window with a close button.</summary>
    public static void ShowAboutWindow(ref bool open)
    {
        Context.Current.CheckCurrent();
        fixed (bool* p = &open) IGSharp_ShowAboutWindow(p);
    }

    /// <summary>Shows the style editor (an inline form for tweaking the global ImGui style).</summary>
    public static void ShowStyleEditor() { Context.Current.CheckCurrent(); IGSharp_ShowStyleEditor(null); }

    /// <summary>Shows a combo to select a built-in style preset (Dark / Light / Classic). Returns true on selection change.</summary>
    public static bool ShowStyleSelector(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        return IGSharp_ShowStyleSelector(utf8.Span);
    }

    /// <summary>Shows a combo to select among the loaded fonts.</summary>
    public static void ShowFontSelector(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        IGSharp_ShowFontSelector(utf8.Span);
    }

    /// <summary>Renders the user guide (default keyboard/mouse cheatsheet).</summary>
    public static void ShowUserGuide() { Context.Current.CheckCurrent(); IGSharp_ShowUserGuide(); }

    /// <summary>Applies the dark color theme.</summary>
    public static void StyleColorsDark() { Context.Current.CheckCurrent(); IGSharp_StyleColorsDark(null); }

    /// <summary>Applies the light color theme.</summary>
    public static void StyleColorsLight() { Context.Current.CheckCurrent(); IGSharp_StyleColorsLight(null); }

    /// <summary>Applies the classic color theme.</summary>
    public static void StyleColorsClassic() { Context.Current.CheckCurrent(); IGSharp_StyleColorsClassic(null); }

    /// <summary>Scales all style sizes by the given factor.</summary>
    public static void ScaleAllSizes(float scale) { Context.Current.CheckCurrent(); IGSharp_Style_ScaleAllSizes(IGSharp_GetStyle(), scale); }

    /// <summary>Sets the DPI font scale.</summary>
    public static void SetFontScaleDpi(float scale) { Context.Current.CheckCurrent(); IGSharp_GetStyle()->FontScaleDpi = scale; }

    // --- DrawList Accessors ---

    /// <summary>Gets the current window's draw list — drawing happens between UI widgets and the window's background.</summary>
    public static DrawList GetWindowDrawList() { Context.Current.CheckCurrent(); return new(IGSharp_GetWindowDrawList()); }

    /// <summary>Gets the background draw list — drawing happens behind all windows, covering the full viewport.</summary>
    public static DrawList GetBackgroundDrawList() { Context.Current.CheckCurrent(); return new(IGSharp_GetBackgroundDrawList()); }

    /// <summary>Gets the foreground draw list — drawing happens in front of all windows, covering the full viewport.</summary>
    public static DrawList GetForegroundDrawList() { Context.Current.CheckCurrent(); return new(IGSharp_GetForegroundDrawList()); }

    // --- Fonts ---

    /// <summary>Gets the shared font atlas. Use this to load custom fonts before the first frame.</summary>
    public static FontAtlas GetFontAtlas() { Context.Current.CheckCurrent(); return new(IGSharp_GetIO()->Fonts); }

    /// <summary>Sets the default font used when no <see cref="PushFont"/> is active.</summary>
    public static void SetDefaultFont(Font? font)
    {
        Context.Current.CheckCurrent();
        var pointer = font.HasValue ? font.Value.Handle : null;
        if (pointer != null && IGSharp_Font_GetOwnerAtlas(pointer) != IGSharp_GetIO()->Fonts)
            throw new ArgumentException("The default font must belong to this context's atlas.", nameof(font));
        IGSharp_GetIO()->FontDefault = pointer;
    }

    /// <summary>Gets the current default font.</summary>
    public static Font GetDefaultFont() { Context.Current.CheckCurrent(); return new(IGSharp_GetIO()->FontDefault); }

    /// <summary>Pushes a font onto the font stack. Pair with <see cref="PopFont"/>.</summary>
    /// <param name="font">Font to activate.</param>
    /// <param name="sizeBaseUnscaled">Override base size in pixels (0 = use the font's declared size).</param>
    public static void PushFont(Font font, float sizeBaseUnscaled = 0f) { Context.Current.CheckCurrent(); IGSharp_PushFont(font.Handle, sizeBaseUnscaled); }

    /// <summary>Pops the last pushed font.</summary>
    public static void PopFont() { Context.Current.CheckCurrent(); IGSharp_PopFont(); }

    /// <summary>Gets the currently active font.</summary>
    public static Font GetFont() { Context.Current.CheckCurrent(); return new(IGSharp_GetFont()); }

    /// <summary>Gets the active font's pixel size (including DPI scale).</summary>
    public static float GetFontSize() { Context.Current.CheckCurrent(); return IGSharp_GetFontSize(); }

    /// <summary>Gets the current font's baked data at the current size (frame-transient view).</summary>
    public static FontBaked GetFontBaked()
    {
        Context.Current.CheckCurrent();
        var pointer = IGSharp_GetFontBaked();
        return new(pointer, Lifetime.Capture(pointer, GetFont().Lifetime));
    }

    /// <summary>Gets the UV coordinate of a white pixel in the font atlas texture (useful for custom drawing).</summary>
    public static Vec2 GetFontTexUvWhitePixel()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetFontTexUvWhitePixel();
        return new Vec2(v.X, v.Y);
    }

    // --- Miscellaneous Utilities ---

    /// <summary>Returns true if a rectangle of the given size, starting at the cursor position, is visible (not clipped).</summary>
    public static bool IsRectVisible(Vec2 size) { Context.Current.CheckCurrent(); return IGSharp_IsRectVisible(new IGSharp_Vec2(size.X, size.Y)); }

    /// <summary>Returns true if the rectangle (in screen coordinates) is visible (not clipped).</summary>
    public static bool IsRectVisible(Vec2 rectMin, Vec2 rectMax)
        { Context.Current.CheckCurrent(); return IGSharp_IsRectVisibleRange(new IGSharp_Vec2(rectMin.X, rectMin.Y), new IGSharp_Vec2(rectMax.X, rectMax.Y)); }

    /// <summary>Gets the global ImGui time in seconds (incremented by io.DeltaTime every frame).</summary>
    public static double GetTime() { Context.Current.CheckCurrent(); return IGSharp_GetTime(); }

    /// <summary>Gets the global frame counter (incremented every frame).</summary>
    public static int GetFrameCount() { Context.Current.CheckCurrent(); return IGSharp_GetFrameCount(); }

    /// <summary>Gets the current window's state storage (per-window key/value store used for widget state).</summary>
    public static Storage GetStateStorage() { Context.Current.CheckCurrent(); return new(IGSharp_GetStateStorage()); }

    /// <summary>Temporarily replaces the current window's state storage. Dispose the returned scope before ending the window.</summary>
    public static StateStorageScope UseStateStorage(Storage storage) => new(storage);

    // --- Multi-Select ---

    /// <summary>
    /// Begins a multi-selection scope. Apply the returned <see cref="MultiSelectIO"/>'s requests to your
    /// selection state before submitting items, and re-apply the one returned by <see cref="EndMultiSelect"/>
    /// after. <paramref name="selectionSize"/> is the current selection count (for shortcut handling);
    /// <paramref name="itemsCount"/> is the total number of items (-1 if unknown).
    /// </summary>
    public static MultiSelectIO BeginMultiSelect(MultiSelectFlags flags, int selectionSize, int itemsCount)
        { Context.Current.CheckCurrent(); return new(IGSharp_BeginMultiSelect((int)flags, selectionSize, itemsCount)); }

    /// <summary>Ends a multi-selection scope. Apply the returned <see cref="MultiSelectIO"/>'s requests to your selection state.</summary>
    public static MultiSelectIO EndMultiSelect() { Context.Current.CheckCurrent(); return new(IGSharp_EndMultiSelect()); }

    /// <summary>Associates a user-data value with the next submitted item, used by multi-select to identify items.</summary>
    public static void SetNextItemSelectionUserData(long selectionUserData)
        { Context.Current.CheckCurrent(); IGSharp_SetNextItemSelectionUserData(selectionUserData); }

    /// <summary>Returns true if the last item's selection was toggled this frame (within a multi-select scope).</summary>
    public static bool IsItemToggledSelection() { Context.Current.CheckCurrent(); return IGSharp_IsItemToggledSelection(); }

    // --- Clipboard ---

    /// <summary>Gets the clipboard text (via the platform backend).</summary>
    public static string? GetClipboardText() { Context.Current.CheckCurrent(); return Marshal.PtrToStringUTF8((nint)IGSharp_GetClipboardText()); }

    /// <summary>Sets the clipboard text (via the platform backend).</summary>
    public static void SetClipboardText(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_SetClipboardText(utf8.Span);
    }

    // --- Settings / .Ini Utilities ---

    /// <summary>Loads window layout and settings from an .ini file. Call after <see cref="Context.Create()"/> and before the first frame.</summary>
    public static void LoadIniSettingsFromDisk(string iniFilename)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(iniFilename, stackalloc byte[256], nameof(iniFilename));
        IGSharp_LoadIniSettingsFromDisk(utf8.Span);
    }

    /// <summary>Loads window layout and settings from an in-memory .ini string.</summary>
    public static void LoadIniSettingsFromMemory(string iniData)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.RequireRange(iniData, stackalloc byte[512], nameof(iniData));
        IGSharp_LoadIniSettingsFromMemory(utf8.Span);
    }

    /// <summary>Saves window layout and settings to an .ini file.</summary>
    public static void SaveIniSettingsToDisk(string iniFilename)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(iniFilename, stackalloc byte[256], nameof(iniFilename));
        IGSharp_SaveIniSettingsToDisk(utf8.Span);
    }

    /// <summary>Serializes window layout and settings to an .ini-format string.</summary>
    public static string? SaveIniSettingsToMemory()
    {
        Context.Current.CheckCurrent();
        nuint size;
        var ptr = IGSharp_SaveIniSettingsToMemory(&size);
        return ptr == null ? null : System.Text.Encoding.UTF8.GetString(ptr, checked((int)size));
    }

    // --- Debug Utilities ---

    /// <summary>Helper to diagnose text encoding problems: draws a breakdown of each byte/codepoint in the given text.</summary>
    public static void DebugTextEncoding(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_DebugTextEncoding(utf8.Span);
    }

    /// <summary>Briefly flashes widgets using the given style color, to help locate where it is used.</summary>
    public static void DebugFlashStyleColor(Col idx)
    {
        Context.Current.CheckCurrent();
        IGSharp_DebugFlashStyleColor(ValidateColorIndex(idx));
    }

    /// <summary>Starts the item picker: the next click on any item breaks into the debugger at its submission site.</summary>
    public static void DebugStartItemPicker() { Context.Current.CheckCurrent(); IGSharp_DebugStartItemPicker(); }

    /// <summary>Writes a line to the ImGui debug log (visible in <see cref="ShowDebugLogWindow()"/>).</summary>
    public static void DebugLog(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_DebugLog(utf8.Span);
    }

    // --- Validation & Callback Exception Infrastructure ---

    internal static int ValidateColorIndex(Col idx)
    {
        var index = (int)idx;
        if ((uint)index >= (uint)Col.COUNT) throw new ArgumentOutOfRangeException(nameof(idx));
        return index;
    }

    internal static int ValidateMouseButton(MouseButton button)
    {
        var index = (int)button;
        if ((uint)index >= 5) throw new ArgumentOutOfRangeException(nameof(button));
        return index;
    }

    private static void RequireLength<T>(ReadOnlySpan<T> values, int required, string paramName)
    {
        if (values.Length < required)
            throw new ArgumentException($"The span must contain at least {required} elements.", paramName);
    }

    private static readonly ConcurrentDictionary<nint, ConcurrentQueue<Exception>> PendingCallbackExceptions = new();

    /// <summary>Throws an aggregate of deferred callback failures on a safe managed boundary.</summary>
    public static void ThrowPendingCallbackExceptions()
    {
        var context = (nint)Context.Current.Handle;
        Context.Current.CheckCurrent();
        if (!PendingCallbackExceptions.TryRemove(context, out var errors) || errors.IsEmpty) return;
        throw new AggregateException("ImGui callbacks failed.", errors);
    }

    internal static void ReportUnhandledCallbackException(Exception exception)
    {
        var contextKey = (nint)IGSharp_GetCurrentContext();
        if (contextKey != 0)
            PendingCallbackExceptions.GetOrAdd(contextKey, _ => new()).Enqueue(exception);
        using var guard = Context.TryEnterCallback();
        var handlers = UnhandledCallbackException;
        if (handlers == null) return;
        foreach (Action<Exception> handler in handlers.GetInvocationList())
        {
            try { handler(exception); }
            catch { }
        }
    }

    private sealed class CallbackState<T>(T callback)
    {
        private ExceptionDispatchInfo? _exception;
        public T Callback { get; } = callback;
        public void Capture(Exception exception) => _exception ??= ExceptionDispatchInfo.Capture(exception);
        public void ThrowIfFailed() => _exception?.Throw();
    }
}
