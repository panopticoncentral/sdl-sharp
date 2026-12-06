using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    // --- Item Utilities ---

    /// <summary>Returns true if the last item is hovered.</summary>
    public static bool IsItemHovered(HoveredFlags flags = HoveredFlags.None) { Context.Current.CheckCurrent(); return IGSharp_IsItemHovered((int)flags); }

    /// <summary>Returns true if the last item was clicked.</summary>
    public static bool IsItemClicked(MouseButton mouseButton = MouseButton.Left)
    {
        Context.Current.CheckCurrent();
        return IGSharp_IsItemClicked(ValidateMouseButton(mouseButton));
    }

    /// <summary>Returns a delayed single click (1), repeated click count (2+), or zero.</summary>
    public static int GetItemClickedCountWithSingleClickDelay(MouseButton button = MouseButton.Left, float delay = -1)
    {
        Context.Current.CheckCurrent();
        return IGSharp_GetItemClickedCountWithSingleClickDelay(ValidateMouseButton(button), delay);
    }

    /// <summary>Returns true if the last item is active (e.g. held, edited).</summary>
    public static bool IsItemActive() { Context.Current.CheckCurrent(); return IGSharp_IsItemActive(); }

    /// <summary>Returns true if the last item is focused for keyboard/gamepad navigation.</summary>
    public static bool IsItemFocused() { Context.Current.CheckCurrent(); return IGSharp_IsItemFocused(); }

    /// <summary>Returns true if the last item is visible (not clipped).</summary>
    public static bool IsItemVisible() { Context.Current.CheckCurrent(); return IGSharp_IsItemVisible(); }

    /// <summary>Returns true if the last item's value was modified this frame.</summary>
    public static bool IsItemEdited() { Context.Current.CheckCurrent(); return IGSharp_IsItemEdited(); }

    /// <summary>Returns true if the last item just became active this frame.</summary>
    public static bool IsItemActivated() { Context.Current.CheckCurrent(); return IGSharp_IsItemActivated(); }

    /// <summary>Returns true if the last item just became inactive this frame.</summary>
    public static bool IsItemDeactivated() { Context.Current.CheckCurrent(); return IGSharp_IsItemDeactivated(); }

    /// <summary>Returns true if the last item just became inactive after an edit this frame.</summary>
    public static bool IsItemDeactivatedAfterEdit() { Context.Current.CheckCurrent(); return IGSharp_IsItemDeactivatedAfterEdit(); }

    /// <summary>Returns true if the last item's open state was toggled this frame (tree nodes, collapsing headers).</summary>
    public static bool IsItemToggledOpen() { Context.Current.CheckCurrent(); return IGSharp_IsItemToggledOpen(); }

    /// <summary>Gets the top-left of the last item's bounding rectangle in screen coordinates.</summary>
    public static Vec2 GetItemRectMin()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetItemRectMin();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Gets the bottom-right of the last item's bounding rectangle in screen coordinates.</summary>
    public static Vec2 GetItemRectMax()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetItemRectMax();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Gets the size of the last item's bounding rectangle.</summary>
    public static Vec2 GetItemRectSize()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetItemRectSize();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Marks the last item as the default focus target when the current window opens.</summary>
    public static void SetItemDefaultFocus() { Context.Current.CheckCurrent(); IGSharp_SetItemDefaultFocus(); }

    /// <summary>Gets the unique ID of the last submitted item.</summary>
    public static uint GetItemId() { Context.Current.CheckCurrent(); return IGSharp_GetItemID(); }

    /// <summary>True if any item is currently hovered.</summary>
    public static bool IsAnyItemHovered() { Context.Current.CheckCurrent(); return IGSharp_IsAnyItemHovered(); }

    /// <summary>True if any item is currently active (held / edited).</summary>
    public static bool IsAnyItemActive() { Context.Current.CheckCurrent(); return IGSharp_IsAnyItemActive(); }

    /// <summary>True if any item currently has keyboard/gamepad focus.</summary>
    public static bool IsAnyItemFocused() { Context.Current.CheckCurrent(); return IGSharp_IsAnyItemFocused(); }

    // --- Item Flags & Focus ---

    /// <summary>Pushes an item flag for all subsequently submitted items in the current scope.</summary>
    public static void PushItemFlag(ItemFlags option, bool enabled) { Context.Current.CheckCurrent(); IGSharp_PushItemFlag((int)option, enabled); }

    /// <summary>Pops the last pushed item flag.</summary>
    public static void PopItemFlag() { Context.Current.CheckCurrent(); IGSharp_PopItemFlag(); }

    /// <summary>Gets the item flags currently in effect (combination of pushed flags).</summary>
    public static ItemFlags GetItemFlags() { Context.Current.CheckCurrent(); return (ItemFlags)IGSharp_GetItemFlags(); }

    /// <summary>Requests keyboard focus on the next or previously submitted item. <paramref name="offset"/> 0 = next, -1 = previous.</summary>
    public static void SetKeyboardFocusHere(int offset = 0) { Context.Current.CheckCurrent(); IGSharp_SetKeyboardFocusHere(offset); }

    /// <summary>Allows the next item to be overlapped by following items (e.g. invisible button over a tree node).</summary>
    public static void SetNextItemAllowOverlap() { Context.Current.CheckCurrent(); IGSharp_SetNextItemAllowOverlap(); }

    /// <summary>Shows or hides the keyboard/gamepad navigation cursor (highlight).</summary>
    public static void SetNavCursorVisible(bool visible) { Context.Current.CheckCurrent(); IGSharp_SetNavCursorVisible(visible); }

    // --- Mouse Cursor ---

    /// <summary>Gets the desired mouse cursor shape for this frame (set by ImGui based on hovered widgets).</summary>
    public static MouseCursor GetMouseCursor() { Context.Current.CheckCurrent(); return (MouseCursor)IGSharp_GetMouseCursor(); }

    /// <summary>Sets the desired mouse cursor shape for this frame.</summary>
    public static void SetMouseCursor(MouseCursor cursor) { Context.Current.CheckCurrent(); IGSharp_SetMouseCursor((int)cursor); }

    // --- Input Queries: Keyboard ---

    /// <summary>Returns true while the given key is held down.</summary>
    public static bool IsKeyDown(Key key) { Context.Current.CheckCurrent(); return IGSharp_IsKeyDown((int)key); }

    /// <summary>Returns true if the key was pressed this frame. With <paramref name="repeat"/> true, also returns true on key-repeat.</summary>
    public static bool IsKeyPressed(Key key, bool repeat = true) { Context.Current.CheckCurrent(); return IGSharp_IsKeyPressed((int)key, repeat); }

    /// <summary>Returns true if the key was released this frame.</summary>
    public static bool IsKeyReleased(Key key) { Context.Current.CheckCurrent(); return IGSharp_IsKeyReleased((int)key); }

    /// <summary>Returns true if the given key chord (a key bitwise-or'd with mod flags) was pressed this frame.</summary>
    public static bool IsKeyChordPressed(Key keyChord) { Context.Current.CheckCurrent(); return IGSharp_IsKeyChordPressed((int)keyChord); }

    /// <summary>Gets the number of times the key was virtually pressed in the current frame, using the given repeat delay and rate.</summary>
    public static int GetKeyPressedAmount(Key key, float repeatDelay, float rate) { Context.Current.CheckCurrent(); return IGSharp_GetKeyPressedAmount((int)key, repeatDelay, rate); }

    /// <summary>Gets a human-readable name for the key ("A", "Enter", ...).</summary>
    public static string? GetKeyName(Key key) { Context.Current.CheckCurrent(); return Marshal.PtrToStringUTF8((nint)IGSharp_GetKeyName((int)key)); }

    /// <summary>Overrides io.WantCaptureKeyboard for the next frame (e.g. to force capture or force pass-through).</summary>
    public static void SetNextFrameWantCaptureKeyboard(bool wantCaptureKeyboard) { Context.Current.CheckCurrent(); IGSharp_SetNextFrameWantCaptureKeyboard(wantCaptureKeyboard); }

    /// <summary>
    /// Returns true if the key chord was pressed this frame and is routed to the current window/item.
    /// <paramref name="flags"/> takes raw ImGuiInputFlags bits (0 = default routing).
    /// </summary>
    public static bool Shortcut(Key keyChord, InputFlags flags = InputFlags.None) { Context.Current.CheckCurrent(); return IGSharp_Shortcut((int)keyChord, (int)flags); }

    /// <summary>
    /// Assigns a shortcut that activates the next item when pressed (also shown in tooltips).
    /// <paramref name="flags"/> takes raw ImGuiInputFlags bits (0 = default routing).
    /// </summary>
    public static void SetNextItemShortcut(Key keyChord, InputFlags flags = InputFlags.None) { Context.Current.CheckCurrent(); IGSharp_SetNextItemShortcut((int)keyChord, (int)flags); }

    /// <summary>Makes the last item the owner of the given key, preventing other code from reading it this frame.</summary>
    public static bool SetItemKeyOwner(Key key) { Context.Current.CheckCurrent(); return IGSharp_SetItemKeyOwner((int)key); }

    // --- Input Queries: Mouse ---

    /// <summary>Returns true while the given mouse button is held down.</summary>
    public static bool IsMouseDown(MouseButton button) { Context.Current.CheckCurrent(); return IGSharp_IsMouseDown(ValidateMouseButton(button)); }

    /// <summary>Returns true if the mouse button was clicked this frame. With <paramref name="repeat"/>, also returns true on click-repeat.</summary>
    public static bool IsMouseClicked(MouseButton button, bool repeat = false) { Context.Current.CheckCurrent(); return IGSharp_IsMouseClicked(ValidateMouseButton(button), repeat); }

    /// <summary>Returns true if the mouse button was released this frame.</summary>
    public static bool IsMouseReleased(MouseButton button) { Context.Current.CheckCurrent(); return IGSharp_IsMouseReleased(ValidateMouseButton(button)); }

    /// <summary>Returns true if the mouse button was double-clicked this frame.</summary>
    public static bool IsMouseDoubleClicked(MouseButton button) { Context.Current.CheckCurrent(); return IGSharp_IsMouseDoubleClicked(ValidateMouseButton(button)); }

    /// <summary>Returns true if the mouse button was released this frame after being held for at least <paramref name="delay"/> seconds.</summary>
    public static bool IsMouseReleasedWithDelay(MouseButton button, float delay) { Context.Current.CheckCurrent(); return IGSharp_IsMouseReleasedWithDelay(ValidateMouseButton(button), delay); }

    /// <summary>Gets the number of successive clicks of the mouse button this frame (1 = single, 2 = double, ...).</summary>
    public static int GetMouseClickedCount(MouseButton button) { Context.Current.CheckCurrent(); return IGSharp_GetMouseClickedCount(ValidateMouseButton(button)); }

    /// <summary>Returns true while any mouse button is held down.</summary>
    public static bool IsAnyMouseDown() { Context.Current.CheckCurrent(); return IGSharp_IsAnyMouseDown(); }

    /// <summary>Returns true if the mouse position is inside the given rectangle (optionally clipped against the current clip rect).</summary>
    public static bool IsMouseHoveringRect(Vec2 min, Vec2 max, bool clip = true)
        { Context.Current.CheckCurrent(); return IGSharp_IsMouseHoveringRect(new IGSharp_Vec2(min.X, min.Y), new IGSharp_Vec2(max.X, max.Y), clip); }

    /// <summary>Returns true if the current mouse position is valid (inside the viewport and available).</summary>
    public static bool IsMousePosValid() { Context.Current.CheckCurrent(); return IGSharp_IsMousePosValid(null); }

    /// <summary>Returns true if the given mouse position is valid.</summary>
    public static bool IsMousePosValid(Vec2 mousePos)
    {
        Context.Current.CheckCurrent();
        var v = new IGSharp_Vec2(mousePos.X, mousePos.Y);
        return IGSharp_IsMousePosValid(&v);
    }

    /// <summary>Gets the current mouse position in screen coordinates.</summary>
    public static Vec2 GetMousePos()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetMousePos();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Returns true if the mouse is being dragged with the given button. <paramref name="lockThreshold"/> of -1 uses io.MouseDragThreshold.</summary>
    public static bool IsMouseDragging(MouseButton button, float lockThreshold = -1f)
        { Context.Current.CheckCurrent(); return IGSharp_IsMouseDragging(ValidateMouseButton(button), lockThreshold); }

    /// <summary>Gets the mouse drag delta since the drag started with the given button.</summary>
    public static Vec2 GetMouseDragDelta(MouseButton button = MouseButton.Left, float lockThreshold = -1f)
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetMouseDragDelta(ValidateMouseButton(button), lockThreshold);
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Resets the mouse drag delta for the given button (so <see cref="GetMouseDragDelta"/> measures from the current position).</summary>
    public static void ResetMouseDragDelta(MouseButton button = MouseButton.Left) { Context.Current.CheckCurrent(); IGSharp_ResetMouseDragDelta(ValidateMouseButton(button)); }

    /// <summary>Gets the mouse position captured when the current popup was opened (useful for context-menu placement).</summary>
    public static Vec2 GetMousePosOnOpeningCurrentPopup()
    {
        Context.Current.CheckCurrent();
        var v = IGSharp_GetMousePosOnOpeningCurrentPopup();
        return new Vec2(v.X, v.Y);
    }

    /// <summary>Overrides io.WantCaptureMouse for the next frame (e.g. to force capture or force pass-through).</summary>
    public static void SetNextFrameWantCaptureMouse(bool wantCaptureMouse) { Context.Current.CheckCurrent(); IGSharp_SetNextFrameWantCaptureMouse(wantCaptureMouse); }

    // --- Drag and Drop ---

    /// <summary>Starts a drag-and-drop source on the previously submitted item. Pair with <see cref="EndDragDropSource"/>.</summary>
    public static bool BeginDragDropSource(DragDropFlags flags = DragDropFlags.None)
    {
        var context = Context.Current;
        context.CheckCurrent();
        var host = (nint)IGSharp_GetWindowDrawList();
        var active = IGSharp_BeginDragDropSource((int)flags);
        if (active) context.DragSourceHostWindow = host;
        return active;
    }

    /// <summary>Sets the payload bytes for the current drag-and-drop source. Call between <see cref="BeginDragDropSource"/> and <see cref="EndDragDropSource"/>.</summary>
    public static bool SetDragDropPayload(string type, ReadOnlySpan<byte> data, Cond cond = Cond.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Type = Utf8Scratch.Require(type, stackalloc byte[128], nameof(type));
        fixed (byte* p = data)
            return IGSharp_SetDragDropPayload(utf8Type.Span, p, (nuint)data.Length, (int)cond);
    }

    /// <summary>Sets a typed payload for the current drag-and-drop source. <typeparamref name="T"/> must be an unmanaged blittable type.</summary>
    public static bool SetDragDropPayload<T>(string type, T value, Cond cond = Cond.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        using var utf8Type = Utf8Scratch.Require(type, stackalloc byte[128], nameof(type));
        return IGSharp_SetDragDropPayload(utf8Type.Span, &value, (nuint)sizeof(T), (int)cond);
    }

    /// <summary>Ends the current drag-and-drop source.</summary>
    public static void EndDragDropSource()
    {
        var context = Context.Current;
        context.CheckCurrent();
        if (context.DragSourceHostWindow is not { } host) throw new InvalidOperationException("No managed drag source is active.");
        if (host != (nint)IGSharp_GetWindowDrawList()) context.EnsureWindowStorageRestored();
        IGSharp_EndDragDropSource();
        context.DragSourceHostWindow = null;
    }

    /// <summary>Starts a drag-and-drop target on the previously submitted item. Pair with <see cref="EndDragDropTarget"/>.</summary>
    public static bool BeginDragDropTarget() { Context.Current.CheckCurrent(); return IGSharp_BeginDragDropTarget(); }

    /// <summary>Accepts a drop of the given type. Returns a valid payload on delivery (or earlier with <see cref="DragDropFlags.AcceptBeforeDelivery"/>).</summary>
    public static DragDropPayload AcceptDragDropPayload(string type, DragDropFlags flags = DragDropFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Type = Utf8Scratch.Require(type, stackalloc byte[128], nameof(type));
        return new(IGSharp_AcceptDragDropPayload(utf8Type.Span, (int)flags));
    }

    /// <summary>Accepts a drop and reinterprets it as <typeparamref name="T"/>. Returns true on successful delivery.</summary>
    public static bool AcceptDragDropPayload<T>(string type, out T value, DragDropFlags flags = DragDropFlags.None) where T : unmanaged
    {
        var payload = AcceptDragDropPayload(type, flags);
        return payload.TryGetValue(out value);
    }

    /// <summary>Ends the current drag-and-drop target.</summary>
    public static void EndDragDropTarget() { Context.Current.CheckCurrent(); IGSharp_EndDragDropTarget(); }

    /// <summary>Gets the payload currently being dragged (or an invalid handle if none).</summary>
    public static DragDropPayload GetDragDropPayload() { Context.Current.CheckCurrent(); return new(IGSharp_GetDragDropPayload()); }
}
