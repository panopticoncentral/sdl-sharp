using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

/// <summary>Builds immutable pairs of inclusive BMP glyph ranges for FontConfig.</summary>
public sealed unsafe class GlyphRangesBuilder : IDisposable
{
    private readonly IGSharp_FontGlyphRangesBuilder* _handle;
    private readonly Lifetime _lifetime;
    private IGSharp_FontGlyphRangesBuilder* Handle { get { _lifetime.Check(); return _handle; } }

    /// <summary>Creates an empty builder.</summary>
    public GlyphRangesBuilder()
    {
        _handle = IGSharp_FontGlyphRangesBuilder_Create(); var pointer = (nint)_handle;
        _lifetime = Lifetime.Own(_handle, () => IGSharp_FontGlyphRangesBuilder_Destroy((IGSharp_FontGlyphRangesBuilder*)pointer), threadIndependent: true);
    }

    /// <summary>Adds one BMP character.</summary>
    public void Add(char character) { using var lease = _lifetime.Borrow(); IGSharp_FontGlyphRangesBuilder_AddChar(Handle, character); }

    /// <summary>Adds all characters in UTF-8 text.</summary>
    public void AddText(ReadOnlySpan<byte> utf8)
    {
        using var lease = _lifetime.Borrow();
        fixed (byte* pointer = utf8) IGSharp_FontGlyphRangesBuilder_AddText(Handle, pointer, (nuint)utf8.Length);
    }

    /// <summary>Adds all characters in a string.</summary>
    public void AddText(string text)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        AddText(utf8.Span);
    }

    /// <summary>Tests whether the builder includes a character.</summary>
    public bool Contains(char character) { using var lease = _lifetime.Borrow(); return IGSharp_FontGlyphRangesBuilder_GetBit(Handle, character); }

    /// <summary>Adds pairs of inclusive, nonzero BMP codepoints.</summary>
    public void AddRanges(ReadOnlySpan<ushort> ranges)
    {
        using var lease = _lifetime.Borrow();
        if (ranges.IsEmpty) return;
        var pointer = FontConfig.CopyRanges(ranges);
        try { IGSharp_FontGlyphRangesBuilder_AddRanges(Handle, pointer); } finally { IGSharp_MemFree(pointer); }
    }

    /// <summary>Copies sorted range pairs; the native terminator is omitted.</summary>
    public ushort[] Build()
    {
        using var lease = _lifetime.Borrow();
        var count = IGSharp_FontGlyphRangesBuilder_BuildRanges(Handle, null, 0);
        var ranges = new ushort[count];
        fixed (ushort* pointer = ranges) IGSharp_FontGlyphRangesBuilder_BuildRanges(Handle, pointer, count);
        return count == 0 ? [] : ranges[..^1];
    }

    /// <summary>Clears all characters.</summary>
    public void Clear() { using var lease = _lifetime.Borrow(); IGSharp_FontGlyphRangesBuilder_Clear(Handle); }

    /// <summary>Releases the builder.</summary>
    public void Dispose() => _lifetime.Dispose();
}

internal enum UiScopeKind : byte
{
    None,
    Window,
    Child,
    Table,
    Id,
    Font,
    StyleColor,
    StyleVar,
    ClipRect,
    TreeNode,
    Group,
    Disabled,
    Popup,
    Combo,
    ListBox,
    TabBar,
    TabItem,
    MenuBar,
    MainMenuBar,
    Menu,
    Tooltip,
    ItemWidth,
    TextWrapPos,
    ItemFlag,
}

/// <summary>A zero-allocation frame-bound scope that balances an ImGui Begin/End or Push/Pop pair.</summary>
public ref struct UiScope : IDisposable
{
    private readonly Context? _context;
    private readonly int _frame;
    private UiScopeKind _kind;

    internal UiScope(bool visible, UiScopeKind kind)
    {
        Visible = visible;
        _kind = kind;
        if (kind != UiScopeKind.None)
        {
            _context = Context.Current;
            _frame = ImGui.GetFrameCount();
        }
        else
        {
            _context = null;
            _frame = 0;
        }
    }

    /// <summary>Whether contents should be submitted.</summary>
    public bool Visible { get; }

    /// <summary>Balances the scope once. Dispose on the same context and frame.</summary>
    public void Dispose()
    {
        var kind = _kind;
        if (kind == UiScopeKind.None) return;
        _context!.CheckCurrent();
        if (ImGui.GetFrameCount() != _frame) throw new InvalidOperationException("The UI scope outlived its frame.");
        _kind = UiScopeKind.None;
        switch (kind)
        {
            case UiScopeKind.Window: ImGui.End(); break;
            case UiScopeKind.Child: ImGui.EndChild(); break;
            case UiScopeKind.Table: ImGui.EndTable(); break;
            case UiScopeKind.Id: ImGui.PopID(); break;
            case UiScopeKind.Font: ImGui.PopFont(); break;
            case UiScopeKind.StyleColor: ImGui.PopStyleColor(); break;
            case UiScopeKind.StyleVar: ImGui.PopStyleVar(); break;
            case UiScopeKind.ClipRect: ImGui.PopClipRect(); break;
            case UiScopeKind.TreeNode: ImGui.TreePop(); break;
            case UiScopeKind.Group: ImGui.EndGroup(); break;
            case UiScopeKind.Disabled: ImGui.EndDisabled(); break;
            case UiScopeKind.Popup: ImGui.EndPopup(); break;
            case UiScopeKind.Combo: ImGui.EndCombo(); break;
            case UiScopeKind.ListBox: ImGui.EndListBox(); break;
            case UiScopeKind.TabBar: ImGui.EndTabBar(); break;
            case UiScopeKind.TabItem: ImGui.EndTabItem(); break;
            case UiScopeKind.MenuBar: ImGui.EndMenuBar(); break;
            case UiScopeKind.MainMenuBar: ImGui.EndMainMenuBar(); break;
            case UiScopeKind.Menu: ImGui.EndMenu(); break;
            case UiScopeKind.Tooltip: ImGui.EndTooltip(); break;
            case UiScopeKind.ItemWidth: ImGui.PopItemWidth(); break;
            case UiScopeKind.TextWrapPos: ImGui.PopTextWrapPos(); break;
            case UiScopeKind.ItemFlag: ImGui.PopItemFlag(); break;
        }
    }
}

public static unsafe partial class ImGui
{
    /// <summary>Begins a window. Always dispose the scope, even when Visible is false.</summary>
    public static UiScope Window(string title, WindowFlags flags = WindowFlags.None) => new(Begin(title, flags), UiScopeKind.Window);

    /// <summary>Begins a closeable window. Always dispose the scope, even when Visible is false.</summary>
    public static UiScope Window(string title, ref bool open, WindowFlags flags = WindowFlags.None) => new(Begin(title, ref open, flags), UiScopeKind.Window);

    /// <summary>Begins a child. Always dispose the scope, even when Visible is false.</summary>
    public static UiScope Child(string id, Vec2 size = default, ChildFlags flags = ChildFlags.None, WindowFlags windowFlags = WindowFlags.None) =>
        new(BeginChild(id, size.X, size.Y, flags, windowFlags), UiScopeKind.Child);

    /// <summary>Begins a table; disposal calls EndTable only when BeginTable succeeded.</summary>
    public static UiScope Table(string id, int columns, TableFlags flags = TableFlags.None, Vec2 outerSize = default, float innerWidth = 0f)
    {
        var visible = BeginTable(id, columns, flags, outerSize.X, outerSize.Y, innerWidth);
        return new(visible, visible ? UiScopeKind.Table : UiScopeKind.None);
    }

    /// <summary>Pushes a string ID until scope disposal.</summary>
    public static UiScope IdScope(string id) { PushID(id); return new(true, UiScopeKind.Id); }

    /// <summary>Pushes an integer ID until scope disposal.</summary>
    public static UiScope IdScope(int id) { PushID(id); return new(true, UiScopeKind.Id); }

    /// <summary>Pushes a UTF-8 ID range until scope disposal.</summary>
    public static UiScope IdScope(ReadOnlySpan<byte> utf8) { PushID(utf8); return new(true, UiScopeKind.Id); }

    /// <summary>Pushes a font until scope disposal.</summary>
    public static UiScope FontScope(Font font, float size = 0) { PushFont(font, size); return new(true, UiScopeKind.Font); }

    /// <summary>Overrides a style color (packed ABGR) until scope disposal.</summary>
    public static UiScope ColorScope(Col color, uint value) { PushStyleColor(color, value); return new(true, UiScopeKind.StyleColor); }

    /// <summary>Overrides a style color (RGBA) until scope disposal.</summary>
    public static UiScope ColorScope(Col color, Vec4 value) { PushStyleColor(color, value.X, value.Y, value.Z, value.W); return new(true, UiScopeKind.StyleColor); }

    /// <summary>Overrides a scalar style variable until scope disposal.</summary>
    public static UiScope StyleScope(StyleVar variable, float value) { PushStyleVar(variable, value); return new(true, UiScopeKind.StyleVar); }

    /// <summary>Overrides a vector style variable until scope disposal.</summary>
    public static UiScope StyleScope(StyleVar variable, Vec2 value) { PushStyleVar(variable, value.X, value.Y); return new(true, UiScopeKind.StyleVar); }

    /// <summary>Pushes a clip rectangle until scope disposal.</summary>
    public static UiScope ClipScope(Vec2 min, Vec2 max, bool intersect = true) { PushClipRect(min, max, intersect); return new(true, UiScopeKind.ClipRect); }

    /// <summary>Begins a tree node; disposal calls TreePop only when open (and <see cref="TreeNodeFlags.NoTreePushOnOpen"/> is not set).</summary>
    public static UiScope TreeNodeScope(string label, TreeNodeFlags flags = TreeNodeFlags.None)
    {
        var open = TreeNodeEx(label, flags);
        var shouldPop = open && (flags & TreeNodeFlags.NoTreePushOnOpen) == 0;
        return new(open, shouldPop ? UiScopeKind.TreeNode : UiScopeKind.None);
    }

    /// <summary>Begins a layout group until scope disposal.</summary>
    public static UiScope GroupScope() { BeginGroup(); return new(true, UiScopeKind.Group); }

    /// <summary>Disables enclosed widgets until scope disposal.</summary>
    public static UiScope DisabledScope(bool disabled = true) { BeginDisabled(disabled); return new(true, UiScopeKind.Disabled); }

    /// <summary>Begins a popup; disposal calls EndPopup only when visible.</summary>
    public static UiScope PopupScope(string id, WindowFlags flags = WindowFlags.None)
    {
        var visible = BeginPopup(id, flags);
        return new(visible, visible ? UiScopeKind.Popup : UiScopeKind.None);
    }

    /// <summary>Begins a modal popup; disposal calls EndPopup only when visible.</summary>
    public static UiScope PopupModalScope(string name, WindowFlags flags = WindowFlags.None)
    {
        var visible = BeginPopupModal(name, flags);
        return new(visible, visible ? UiScopeKind.Popup : UiScopeKind.None);
    }

    /// <summary>Begins a closeable modal popup; disposal calls EndPopup only when visible.</summary>
    public static UiScope PopupModalScope(string name, ref bool open, WindowFlags flags = WindowFlags.None)
    {
        var visible = BeginPopupModal(name, ref open, flags);
        return new(visible, visible ? UiScopeKind.Popup : UiScopeKind.None);
    }

    /// <summary>Begins a combo box; disposal calls EndCombo only when visible.</summary>
    public static UiScope ComboScope(string label, string previewValue, ComboFlags flags = ComboFlags.None)
    {
        var visible = BeginCombo(label, previewValue, flags);
        return new(visible, visible ? UiScopeKind.Combo : UiScopeKind.None);
    }

    /// <summary>Begins a list box; disposal calls EndListBox only when visible.</summary>
    public static UiScope ListBoxScope(string label, Vec2 size = default)
    {
        var visible = BeginListBox(label, size.X, size.Y);
        return new(visible, visible ? UiScopeKind.ListBox : UiScopeKind.None);
    }

    /// <summary>Begins a tab bar; disposal calls EndTabBar only when visible.</summary>
    public static UiScope TabBarScope(string id, TabBarFlags flags = TabBarFlags.None)
    {
        var visible = BeginTabBar(id, flags);
        return new(visible, visible ? UiScopeKind.TabBar : UiScopeKind.None);
    }

    /// <summary>Begins a tab item; disposal calls EndTabItem only when visible.</summary>
    public static UiScope TabItemScope(string label, TabItemFlags flags = TabItemFlags.None)
    {
        var visible = BeginTabItem(label, flags);
        return new(visible, visible ? UiScopeKind.TabItem : UiScopeKind.None);
    }

    /// <summary>Begins a closeable tab item; disposal calls EndTabItem only when visible.</summary>
    public static UiScope TabItemScope(string label, ref bool open, TabItemFlags flags = TabItemFlags.None)
    {
        var visible = BeginTabItem(label, ref open, flags);
        return new(visible, visible ? UiScopeKind.TabItem : UiScopeKind.None);
    }

    /// <summary>Begins a window menu bar; disposal calls EndMenuBar only when visible.</summary>
    public static UiScope MenuBarScope()
    {
        var visible = BeginMenuBar();
        return new(visible, visible ? UiScopeKind.MenuBar : UiScopeKind.None);
    }

    /// <summary>Begins the main viewport menu bar; disposal calls EndMainMenuBar only when visible.</summary>
    public static UiScope MainMenuBarScope()
    {
        var visible = BeginMainMenuBar();
        return new(visible, visible ? UiScopeKind.MainMenuBar : UiScopeKind.None);
    }

    /// <summary>Begins a menu; disposal calls EndMenu only when visible.</summary>
    public static UiScope MenuScope(string label, bool enabled = true)
    {
        var visible = BeginMenu(label, enabled);
        return new(visible, visible ? UiScopeKind.Menu : UiScopeKind.None);
    }

    /// <summary>Begins a tooltip; disposal calls EndTooltip only when visible.</summary>
    public static UiScope TooltipScope()
    {
        var visible = BeginTooltip();
        return new(visible, visible ? UiScopeKind.Tooltip : UiScopeKind.None);
    }

    /// <summary>Begins a tooltip when the previous item is hovered; disposal calls EndTooltip only when visible.</summary>
    public static UiScope ItemTooltipScope()
    {
        var visible = BeginItemTooltip();
        return new(visible, visible ? UiScopeKind.Tooltip : UiScopeKind.None);
    }

    /// <summary>Pushes an item width until scope disposal.</summary>
    public static UiScope ItemWidthScope(float itemWidth) { PushItemWidth(itemWidth); return new(true, UiScopeKind.ItemWidth); }

    /// <summary>Pushes a text wrap position until scope disposal.</summary>
    public static UiScope TextWrapPosScope(float wrapLocalPosX = 0f) { PushTextWrapPos(wrapLocalPosX); return new(true, UiScopeKind.TextWrapPos); }

    /// <summary>Pushes an item flag until scope disposal.</summary>
    public static UiScope ItemFlagScope(ItemFlags option, bool enabled) { PushItemFlag(option, enabled); return new(true, UiScopeKind.ItemFlag); }

    /// <summary>Hashes an exact UTF-8 range without allocating or requiring a terminator.</summary>
    public static uint GetID(ReadOnlySpan<byte> utf8) { Context.Current.CheckCurrent(); fixed (byte* p = utf8) return IGSharp_GetIDStrRange(p, (nuint)utf8.Length); }

    /// <summary>Pushes an exact UTF-8 ID range.</summary>
    public static void PushID(ReadOnlySpan<byte> utf8) { Context.Current.CheckCurrent(); fixed (byte* p = utf8) IGSharp_PushIDStrRange(p, (nuint)utf8.Length); }
}

/// <summary>Allows an action to run once per frame of its creating context without a native allocation.</summary>
public sealed class FrameGate
{
    private readonly Context _context = Context.Current;
    private int _frame = -1;
    /// <summary>The last frame admitted by TryEnter, or -1 before first use.</summary>
    public int LastFrame => _frame;
    /// <summary>Returns true once per frame; validates the owning context and thread.</summary>
    public bool TryEnter()
    {
        _context.CheckCurrent(); var frame = ImGui.GetFrameCount();
        if (_frame == frame) return false;
        _frame = frame; return true;
    }
}
