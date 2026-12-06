using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    // --- Windows ---

    /// <summary>Begins a new window. Returns false if the window is collapsed.</summary>
    public static bool Begin(string name, WindowFlags flags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return IGSharp_Begin(utf8.Span, null, (int)flags);
    }

    /// <summary>Begins a new window with a close button.</summary>
    public static bool Begin(string name, ref bool open, WindowFlags flags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        fixed (bool* p = &open) return IGSharp_Begin(utf8.Span, p, (int)flags);
    }

    /// <summary>Ends the current window.</summary>
    public static void End() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_End(); }

    // --- Child Windows ---

    /// <summary>Begins a child region. Returns false if the region is clipped.</summary>
    public static bool BeginChild(string strId, float width = 0, float height = 0, ChildFlags childFlags = ChildFlags.None, WindowFlags windowFlags = WindowFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_BeginChild(utf8.Span, new IGSharp_Vec2(width, height), (int)childFlags, (int)windowFlags);
    }

    /// <summary>Begins a child region with a vector size. Returns false if the region is clipped.</summary>
    public static bool BeginChild(string strId, Vec2 size, ChildFlags childFlags = ChildFlags.None, WindowFlags windowFlags = WindowFlags.None) =>
        BeginChild(strId, size.X, size.Y, childFlags, windowFlags);

    /// <summary>Begins a child region identified by an ID obtained from <see cref="GetID(string)"/>.</summary>
    public static bool BeginChild(uint id, float width = 0, float height = 0, ChildFlags childFlags = ChildFlags.None, WindowFlags windowFlags = WindowFlags.None)
        { Context.Current.CheckCurrent(); return IGSharp_BeginChildID(id, new IGSharp_Vec2(width, height), (int)childFlags, (int)windowFlags); }

    /// <summary>Begins a child region identified by an ID with a vector size.</summary>
    public static bool BeginChild(uint id, Vec2 size, ChildFlags childFlags = ChildFlags.None, WindowFlags windowFlags = WindowFlags.None) =>
        BeginChild(id, size.X, size.Y, childFlags, windowFlags);

    /// <summary>Ends the current child region.</summary>
    public static void EndChild() { Context.Current.CheckCurrent(); Context.Current.EnsureWindowStorageRestored(); IGSharp_EndChild(); }

    // --- Window Queries ---

    /// <summary>Returns true if the current window is appearing this frame (just became visible).</summary>
    public static bool IsWindowAppearing() { Context.Current.CheckCurrent(); return IGSharp_IsWindowAppearing(); }

    /// <summary>Returns true if the current window is collapsed.</summary>
    public static bool IsWindowCollapsed() { Context.Current.CheckCurrent(); return IGSharp_IsWindowCollapsed(); }

    /// <summary>Returns true if the current window is focused.</summary>
    public static bool IsWindowFocused(FocusedFlags flags = FocusedFlags.None) { Context.Current.CheckCurrent(); return IGSharp_IsWindowFocused((int)flags); }

    /// <summary>Returns true if the current window is hovered.</summary>
    public static bool IsWindowHovered(HoveredFlags flags = HoveredFlags.None) { Context.Current.CheckCurrent(); return IGSharp_IsWindowHovered((int)flags); }

    /// <summary>Gets the current window position in screen coordinates.</summary>
    public static Vec2 GetWindowPos()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetWindowPos();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Gets the current window size.</summary>
    public static Vec2 GetWindowSize()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetWindowSize();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Gets the current window width.</summary>
    public static float GetWindowWidth() { Context.Current.CheckCurrent(); return IGSharp_GetWindowWidth(); }

    /// <summary>Gets the current window height.</summary>
    public static float GetWindowHeight() { Context.Current.CheckCurrent(); return IGSharp_GetWindowHeight(); }

    /// <summary>Sets the position of the next window.</summary>
    public static void SetNextWindowPos(float x, float y, Cond cond = Cond.None, float pivotX = 0, float pivotY = 0)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowPos(new IGSharp_Vec2(x, y), (int)cond, new IGSharp_Vec2(pivotX, pivotY)); }

    /// <summary>Sets the position of the next window.</summary>
    public static void SetNextWindowPos(Vec2 position, Cond cond = Cond.None, Vec2 pivot = default)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowPos(new IGSharp_Vec2(position.X, position.Y), (int)cond, new IGSharp_Vec2(pivot.X, pivot.Y)); }

    /// <summary>Sets the size of the next window.</summary>
    public static void SetNextWindowSize(float width, float height, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowSize(new IGSharp_Vec2(width, height), (int)cond); }

    /// <summary>Sets the size of the next window.</summary>
    public static void SetNextWindowSize(Vec2 size, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowSize(new IGSharp_Vec2(size.X, size.Y), (int)cond); }

    /// <summary>Sets the collapsed state of the next window.</summary>
    public static void SetNextWindowCollapsed(bool collapsed, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowCollapsed(collapsed, (int)cond); }

    /// <summary>Brings the next window to the front and activates it.</summary>
    public static void SetNextWindowFocus() { Context.Current.CheckCurrent(); IGSharp_SetNextWindowFocus(); }

    /// <summary>Overrides the background alpha for the next window.</summary>
    public static void SetNextWindowBgAlpha(float alpha) { Context.Current.CheckCurrent(); IGSharp_SetNextWindowBgAlpha(alpha); }

    /// <summary>Sets minimum and maximum size for the next window.</summary>
    public static void SetNextWindowSizeConstraints(float minWidth, float minHeight, float maxWidth, float maxHeight)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowSizeConstraints(new IGSharp_Vec2(minWidth, minHeight), new IGSharp_Vec2(maxWidth, maxHeight), null, null); }

    /// <summary>Sets minimum and maximum size for the next window.</summary>
    public static void SetNextWindowSizeConstraints(Vec2 min, Vec2 max)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowSizeConstraints(new IGSharp_Vec2(min.X, min.Y), new IGSharp_Vec2(max.X, max.Y), null, null); }

    /// <summary>Custom size-constraint callback: receives the window position and current size, and may adjust the desired size.</summary>
    public delegate void SizeConstraintCallback(Vec2 pos, Vec2 currentSize, ref Vec2 desiredSize);

    private static readonly ConcurrentDictionary<nint, (nint Context, SizeConstraintCallback Callback)> SizeConstraintCallbacks = new();
    private static long _nextSizeCallback;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void SizeConstraintThunk(IGSharp_SizeCallbackData* data)
    {
        var token = (nint)IGSharp_SizeCallbackData_GetUserData(data);
        if (!SizeConstraintCallbacks.TryGetValue(token, out var registration)) return;
        var cb = registration.Callback;
        try
        {
            var p = IGSharp_SizeCallbackData_GetPos(data);
            var c = IGSharp_SizeCallbackData_GetCurrentSize(data);
            var d = IGSharp_SizeCallbackData_GetDesiredSize(data);
            var desired = new Vec2(d.X, d.Y);
            using var guard = Context.Current.EnterCallback();
            cb(new Vec2(p.X, p.Y), new Vec2(c.X, c.Y), ref desired);
            IGSharp_SizeCallbackData_SetDesiredSize(data, new IGSharp_Vec2(desired.X, desired.Y));
        }
        catch (Exception ex)
        {
            ReportUnhandledCallbackException(ex);
        }
    }

    /// <summary>Sets a custom size constraint for the next window (e.g. fixed aspect ratio or stepped sizes).</summary>
    public static void SetNextWindowSizeConstraints(Vec2 min, Vec2 max, SizeConstraintCallback callback)
    {
        var context = (nint)Context.Current.Handle;
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(callback);
        nint token;
        do { token = unchecked((nint)Interlocked.Increment(ref _nextSizeCallback)); } while (token == 0 || !SizeConstraintCallbacks.TryAdd(token, (context, callback)));
        IGSharp_SetNextWindowSizeConstraints(new IGSharp_Vec2(min.X, min.Y), new IGSharp_Vec2(max.X, max.Y), &SizeConstraintThunk, (void*)token);
    }

    internal static void ReleaseFrameCallbacks()
    {
        var context = (nint)Context.Current.Handle;
        ReleaseSizeCallbacks(context);
        DrawList.ReleaseFrame(context);
    }

    internal static void ReleaseContext(nint context)
    {
        ReleaseSizeCallbacks(context);
        PendingCallbackExceptions.TryRemove(context, out _);
    }

    private static void ReleaseSizeCallbacks(nint context)
    {
        if (SizeConstraintCallbacks.IsEmpty) return;
        foreach (var pair in SizeConstraintCallbacks)
            if (pair.Value.Context == context) SizeConstraintCallbacks.TryRemove(pair.Key, out _);
    }

    /// <summary>Sets the content size used to compute scrollbar ranges for the next window.</summary>
    public static void SetNextWindowContentSize(float width, float height)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowContentSize(new IGSharp_Vec2(width, height)); }

    /// <summary>Sets the content size used to compute scrollbar ranges for the next window.</summary>
    public static void SetNextWindowContentSize(Vec2 size)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowContentSize(new IGSharp_Vec2(size.X, size.Y)); }

    /// <summary>Sets the scrolling position for the next window. Negative components keep the existing value.</summary>
    public static void SetNextWindowScroll(float scrollX, float scrollY)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowScroll(new IGSharp_Vec2(scrollX, scrollY)); }

    /// <summary>Sets the scrolling position for the next window. Negative components keep the existing value.</summary>
    public static void SetNextWindowScroll(Vec2 scroll)
        { Context.Current.CheckCurrent(); IGSharp_SetNextWindowScroll(new IGSharp_Vec2(scroll.X, scroll.Y)); }

    /// <summary>Sets the current window's position. Prefer <see cref="SetNextWindowPos(Vec2, Cond, Vec2)"/> — calling this inside Begin/End causes a one-frame lag.</summary>
    public static void SetWindowPos(float x, float y, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetWindowPos(new IGSharp_Vec2(x, y), (int)cond); }

    /// <summary>Sets the current window's position.</summary>
    public static void SetWindowPos(Vec2 position, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetWindowPos(new IGSharp_Vec2(position.X, position.Y), (int)cond); }

    /// <summary>Sets a named window's position.</summary>
    public static void SetWindowPos(string name, float x, float y, Cond cond = Cond.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        IGSharp_SetWindowPosNamed(utf8.Span, new IGSharp_Vec2(x, y), (int)cond);
    }

    /// <summary>Sets a named window's position.</summary>
    public static void SetWindowPos(string name, Vec2 position, Cond cond = Cond.None) =>
        SetWindowPos(name, position.X, position.Y, cond);

    /// <summary>Sets the current window's size. Prefer <see cref="SetNextWindowSize(Vec2, Cond)"/> — calling this inside Begin/End causes a one-frame lag.</summary>
    public static void SetWindowSize(float width, float height, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetWindowSize(new IGSharp_Vec2(width, height), (int)cond); }

    /// <summary>Sets the current window's size.</summary>
    public static void SetWindowSize(Vec2 size, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetWindowSize(new IGSharp_Vec2(size.X, size.Y), (int)cond); }

    /// <summary>Sets a named window's size.</summary>
    public static void SetWindowSize(string name, float width, float height, Cond cond = Cond.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        IGSharp_SetWindowSizeNamed(utf8.Span, new IGSharp_Vec2(width, height), (int)cond);
    }

    /// <summary>Sets a named window's size.</summary>
    public static void SetWindowSize(string name, Vec2 size, Cond cond = Cond.None) =>
        SetWindowSize(name, size.X, size.Y, cond);

    /// <summary>Sets the current window's collapsed state. Prefer <see cref="SetNextWindowCollapsed"/>.</summary>
    public static void SetWindowCollapsed(bool collapsed, Cond cond = Cond.None)
        { Context.Current.CheckCurrent(); IGSharp_SetWindowCollapsed(collapsed, (int)cond); }

    /// <summary>Sets a named window's collapsed state.</summary>
    public static void SetWindowCollapsed(string name, bool collapsed, Cond cond = Cond.None)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        IGSharp_SetWindowCollapsedNamed(utf8.Span, collapsed, (int)cond);
    }

    /// <summary>Focuses the current window. Prefer <see cref="SetNextWindowFocus"/>.</summary>
    public static void SetWindowFocus() { Context.Current.CheckCurrent(); IGSharp_SetWindowFocus(); }

    /// <summary>Focuses a named window.</summary>
    public static void SetWindowFocus(string name)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        IGSharp_SetWindowFocusNamed(utf8.Span);
    }

    // --- Viewport ---

    /// <summary>Gets the main viewport — covers the OS window client area.</summary>
    public static Viewport GetMainViewport() { Context.Current.CheckCurrent(); return new(IGSharp_GetMainViewport()); }

    // --- Layout ---

    /// <summary>Inserts a horizontal separator.</summary>
    public static void Separator() { Context.Current.CheckCurrent(); IGSharp_Separator(); }

    /// <summary>Puts the next widget on the same line as the previous.</summary>
    public static void SameLine(float offsetFromStartX = 0, float spacing = -1)
        { Context.Current.CheckCurrent(); IGSharp_SameLine(offsetFromStartX, spacing); }

    /// <summary>Starts a new line.</summary>
    public static void NewLine() { Context.Current.CheckCurrent(); IGSharp_NewLine(); }

    /// <summary>Adds vertical spacing.</summary>
    public static void Spacing() { Context.Current.CheckCurrent(); IGSharp_Spacing(); }

    /// <summary>Adds an invisible dummy item of the given size (useful for spacing and layout).</summary>
    public static void Dummy(float width, float height) { Context.Current.CheckCurrent(); IGSharp_Dummy(new IGSharp_Vec2(width, height)); }

    /// <summary>Adds an invisible dummy item of the given size.</summary>
    public static void Dummy(Vec2 size) { Context.Current.CheckCurrent(); IGSharp_Dummy(new IGSharp_Vec2(size.X, size.Y)); }

    /// <summary>Begins a group.</summary>
    public static void BeginGroup() { Context.Current.CheckCurrent(); IGSharp_BeginGroup(); }

    /// <summary>Ends a group.</summary>
    public static void EndGroup() { Context.Current.CheckCurrent(); IGSharp_EndGroup(); }

    /// <summary>Gets the cursor position in local window coordinates.</summary>
    public static Vec2 GetCursorPos()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetCursorPos();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Sets the cursor position in local window coordinates.</summary>
    public static void SetCursorPos(float x, float y) { Context.Current.CheckCurrent(); IGSharp_SetCursorPos(new IGSharp_Vec2(x, y)); }

    /// <summary>Sets the cursor position in local window coordinates.</summary>
    public static void SetCursorPos(Vec2 position) { Context.Current.CheckCurrent(); IGSharp_SetCursorPos(new IGSharp_Vec2(position.X, position.Y)); }

    /// <summary>Gets the cursor X position in local window coordinates.</summary>
    public static float GetCursorPosX() { Context.Current.CheckCurrent(); return IGSharp_GetCursorPosX(); }

    /// <summary>Gets the cursor Y position in local window coordinates.</summary>
    public static float GetCursorPosY() { Context.Current.CheckCurrent(); return IGSharp_GetCursorPosY(); }

    /// <summary>Sets the cursor X position in local window coordinates.</summary>
    public static void SetCursorPosX(float localX) { Context.Current.CheckCurrent(); IGSharp_SetCursorPosX(localX); }

    /// <summary>Sets the cursor Y position in local window coordinates.</summary>
    public static void SetCursorPosY(float localY) { Context.Current.CheckCurrent(); IGSharp_SetCursorPosY(localY); }

    /// <summary>Gets the initial cursor position in local window coordinates (top-left of the content region).</summary>
    public static Vec2 GetCursorStartPos()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetCursorStartPos();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Gets the cursor position in screen coordinates.</summary>
    public static Vec2 GetCursorScreenPos()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetCursorScreenPos();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Sets the cursor position in screen coordinates.</summary>
    public static void SetCursorScreenPos(float x, float y) { Context.Current.CheckCurrent(); IGSharp_SetCursorScreenPos(new IGSharp_Vec2(x, y)); }

    /// <summary>Sets the cursor position in screen coordinates.</summary>
    public static void SetCursorScreenPos(Vec2 position) { Context.Current.CheckCurrent(); IGSharp_SetCursorScreenPos(new IGSharp_Vec2(position.X, position.Y)); }

    /// <summary>Gets the available content region size for the current layout.</summary>
    public static Vec2 GetContentRegionAvail()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetContentRegionAvail();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Aligns text so its baseline matches framed-widget baselines on the current line.</summary>
    public static void AlignTextToFramePadding() { Context.Current.CheckCurrent(); IGSharp_AlignTextToFramePadding(); }

    /// <summary>Indents subsequent items by <paramref name="indentWidth"/> pixels (0 = use default).</summary>
    public static void Indent(float indentWidth = 0f) { Context.Current.CheckCurrent(); IGSharp_Indent(indentWidth); }

    /// <summary>Cancels a previous <see cref="Indent"/>.</summary>
    public static void Unindent(float indentWidth = 0f) { Context.Current.CheckCurrent(); IGSharp_Unindent(indentWidth); }

    // --- ID Stack ---

    /// <summary>Pushes a string ID onto the ID stack (used to disambiguate widgets with identical labels).</summary>
    public static void PushID(string strId)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        IGSharp_PushIDStr(utf8.Span);
    }

    /// <summary>Pushes an integer ID onto the ID stack.</summary>
    public static void PushID(int intId) { Context.Current.CheckCurrent(); IGSharp_PushIDInt(intId); }

    /// <summary>Pushes a pointer-derived ID onto the ID stack (identity-based, e.g. from <see cref="GCHandle.ToIntPtr"/>).</summary>
    public static void PushID(nint ptrId) { Context.Current.CheckCurrent(); IGSharp_PushIDPtr((void*)ptrId); }

    /// <summary>Pops the last pushed ID.</summary>
    public static void PopID() { Context.Current.CheckCurrent(); IGSharp_PopID(); }

    /// <summary>Computes the unique ID for the given string within the current ID stack.</summary>
    public static uint GetID(string strId)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        return IGSharp_GetIDStr(utf8.Span);
    }

    /// <summary>Computes the unique ID for the given integer within the current ID stack.</summary>
    public static uint GetID(int intId) { Context.Current.CheckCurrent(); return IGSharp_GetIDInt(intId); }

    /// <summary>Computes the unique ID for the given pointer value within the current ID stack.</summary>
    public static uint GetID(nint ptrId) { Context.Current.CheckCurrent(); return IGSharp_GetIDPtr((void*)ptrId); }

    /// <summary>Gets the text line height (font size).</summary>
    public static float GetTextLineHeight() { Context.Current.CheckCurrent(); return IGSharp_GetTextLineHeight(); }

    /// <summary>Gets the text line height + item spacing (distance in pixels between two consecutive lines).</summary>
    public static float GetTextLineHeightWithSpacing() { Context.Current.CheckCurrent(); return IGSharp_GetTextLineHeightWithSpacing(); }

    /// <summary>Gets the default framed widget height (font size + frame padding * 2).</summary>
    public static float GetFrameHeight() { Context.Current.CheckCurrent(); return IGSharp_GetFrameHeight(); }

    /// <summary>Gets the framed widget height + item spacing (distance between consecutive framed widgets).</summary>
    public static float GetFrameHeightWithSpacing() { Context.Current.CheckCurrent(); return IGSharp_GetFrameHeightWithSpacing(); }

    /// <summary>Computes the pixel size of the given text using the current font.</summary>
    public static Vec2 CalcTextSize(string text, bool hideTextAfterDoubleHash = false, float wrapWidth = -1f)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        var v = IGSharp_CalcTextSize(utf8.Span, hideTextAfterDoubleHash, wrapWidth);
        return new Vec2(v.X, v.Y);
    }

    // --- Scrolling ---

    /// <summary>Gets the current horizontal scroll position.</summary>
    public static float GetScrollX() { Context.Current.CheckCurrent(); return IGSharp_GetScrollX(); }

    /// <summary>Gets the current vertical scroll position.</summary>
    public static float GetScrollY() { Context.Current.CheckCurrent(); return IGSharp_GetScrollY(); }

    /// <summary>Sets the horizontal scroll position.</summary>
    public static void SetScrollX(float scrollX) { Context.Current.CheckCurrent(); IGSharp_SetScrollX(scrollX); }

    /// <summary>Sets the vertical scroll position.</summary>
    public static void SetScrollY(float scrollY) { Context.Current.CheckCurrent(); IGSharp_SetScrollY(scrollY); }

    /// <summary>Gets the maximum horizontal scroll position.</summary>
    public static float GetScrollMaxX() { Context.Current.CheckCurrent(); return IGSharp_GetScrollMaxX(); }

    /// <summary>Gets the maximum vertical scroll position.</summary>
    public static float GetScrollMaxY() { Context.Current.CheckCurrent(); return IGSharp_GetScrollMaxY(); }

    /// <summary>Adjusts horizontal scrolling so the cursor X position is centered (0.0 = left edge, 1.0 = right edge, 0.5 = center).</summary>
    public static void SetScrollHereX(float centerXRatio = 0.5f) { Context.Current.CheckCurrent(); IGSharp_SetScrollHereX(centerXRatio); }

    /// <summary>Adjusts vertical scrolling so the cursor Y position is centered.</summary>
    public static void SetScrollHereY(float centerYRatio = 0.5f) { Context.Current.CheckCurrent(); IGSharp_SetScrollHereY(centerYRatio); }

    /// <summary>Adjusts horizontal scrolling so the given local X position is centered.</summary>
    public static void SetScrollFromPosX(float localX, float centerXRatio = 0.5f) { Context.Current.CheckCurrent(); IGSharp_SetScrollFromPosX(localX, centerXRatio); }

    /// <summary>Adjusts vertical scrolling so the given local Y position is centered.</summary>
    public static void SetScrollFromPosY(float localY, float centerYRatio = 0.5f) { Context.Current.CheckCurrent(); IGSharp_SetScrollFromPosY(localY, centerYRatio); }

    // --- Disabling & Clipping ---

    /// <summary>Begins a disabled section.</summary>
    public static void BeginDisabled(bool disabled = true) { Context.Current.CheckCurrent(); IGSharp_BeginDisabled(disabled); }

    /// <summary>Ends a disabled section.</summary>
    public static void EndDisabled() { Context.Current.CheckCurrent(); IGSharp_EndDisabled(); }

    /// <summary>Pushes a clip rectangle in screen coordinates. Affects hit-testing and widget clipping. Pair with <see cref="PopClipRect"/>.</summary>
    public static void PushClipRect(Vec2 clipRectMin, Vec2 clipRectMax, bool intersectWithCurrentClipRect)
        { Context.Current.CheckCurrent(); IGSharp_PushClipRect(new IGSharp_Vec2(clipRectMin.X, clipRectMin.Y), new IGSharp_Vec2(clipRectMax.X, clipRectMax.Y), intersectWithCurrentClipRect); }

    /// <summary>Pops the last pushed clip rectangle.</summary>
    public static void PopClipRect() { Context.Current.CheckCurrent(); IGSharp_PopClipRect(); }

    // --- Logging / Capture ---

    /// <summary>Starts logging all rendered text to the terminal (stdout). <paramref name="autoOpenDepth"/> auto-opens tree nodes up to that depth (-1 = unlimited).</summary>
    public static void LogToTTY(int autoOpenDepth = -1) { Context.Current.CheckCurrent(); IGSharp_LogToTTY(autoOpenDepth); }

    /// <summary>Starts logging all rendered text to a file (null uses io.LogFilename).</summary>
    public static void LogToFile(int autoOpenDepth = -1, string? filename = null)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(filename, stackalloc byte[256], nameof(filename));
        IGSharp_LogToFile(autoOpenDepth, utf8.Span);
    }

    /// <summary>Starts logging all rendered text to the clipboard.</summary>
    public static void LogToClipboard(int autoOpenDepth = -1) { Context.Current.CheckCurrent(); IGSharp_LogToClipboard(autoOpenDepth); }

    /// <summary>Stops logging and closes the file/clipboard capture.</summary>
    public static void LogFinish() { Context.Current.CheckCurrent(); IGSharp_LogFinish(); }

    /// <summary>Displays buttons for starting text capture to TTY, file, or clipboard.</summary>
    public static void LogButtons() { Context.Current.CheckCurrent(); IGSharp_LogButtons(); }

    /// <summary>Writes text directly into the current log output.</summary>
    public static void LogText(string text)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(text, stackalloc byte[256], nameof(text));
        IGSharp_LogText(utf8.Span);
    }
}
