using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    // --- Widgets: Tables ---

    /// <summary>Begins a table.</summary>
    public static bool BeginTable(string strId, int columns, TableFlags flags = TableFlags.None, float outerWidth = 0, float outerHeight = 0, float innerWidth = 0)
    {
        var context = Context.Current;
        context.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(strId, stackalloc byte[128], nameof(strId));
        var host = (nint)IGSharp_GetWindowDrawList();
        var visible = IGSharp_BeginTable(utf8.Span, columns, (int)flags, new IGSharp_Vec2(outerWidth, outerHeight), innerWidth);
        if (visible) context.TableHostWindows.Push(host);
        return visible;
    }

    /// <summary>Begins a table with a vector outer size.</summary>
    public static bool BeginTable(string strId, int columns, TableFlags flags, Vec2 outerSize, float innerWidth = 0) =>
        BeginTable(strId, columns, flags, outerSize.X, outerSize.Y, innerWidth);

    /// <summary>Ends a table.</summary>
    public static void EndTable()
    {
        var context = Context.Current;
        context.CheckCurrent();
        if (!context.TableHostWindows.TryPeek(out var host)) throw new InvalidOperationException("No managed table is active.");
        if (host != (nint)IGSharp_GetWindowDrawList()) context.EnsureWindowStorageRestored();
        IGSharp_EndTable();
        context.TableHostWindows.Pop();
    }

    /// <summary>Begins the next table row.</summary>
    public static void TableNextRow(TableRowFlags rowFlags = TableRowFlags.None, float minRowHeight = 0)
        { Context.Current.CheckCurrent(); IGSharp_TableNextRow((int)rowFlags, minRowHeight); }

    /// <summary>Advances to the next table column.</summary>
    public static bool TableNextColumn() { Context.Current.CheckCurrent(); return IGSharp_TableNextColumn(); }

    /// <summary>Moves to the given column in the current row. Returns false if the column is not visible.</summary>
    public static bool TableSetColumnIndex(int columnN) { Context.Current.CheckCurrent(); return IGSharp_TableSetColumnIndex(columnN); }

    /// <summary>Sets up a table column.</summary>
    public static void TableSetupColumn(string label, TableColumnFlags flags = TableColumnFlags.None, float initWidthOrWeight = 0, uint userId = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        IGSharp_TableSetupColumn(utf8.Span, (int)flags, initWidthOrWeight, userId);
    }

    /// <summary>Submits header row for all table columns.</summary>
    public static void TableHeadersRow() { Context.Current.CheckCurrent(); IGSharp_TableHeadersRow(); }

    /// <summary>Submits an angled header row for columns with the AngledHeader flag.</summary>
    public static void TableAngledHeadersRow() { Context.Current.CheckCurrent(); IGSharp_TableAngledHeadersRow(); }

    /// <summary>Submits a single header cell (inside a table row) with the given label.</summary>
    public static void TableHeader(string label)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        IGSharp_TableHeader(utf8.Span);
    }

    /// <summary>Locks the given number of leading columns / rows from scrolling when the table scrolls.</summary>
    public static void TableSetupScrollFreeze(int cols, int rows) { Context.Current.CheckCurrent(); IGSharp_TableSetupScrollFreeze(cols, rows); }

    /// <summary>Overrides the background color of the current row or cell.</summary>
    /// <param name="target">Which background layer to override.</param>
    /// <param name="color">Packed RGBA color (use <see cref="GetColorU32(float, float, float, float)"/> to build).</param>
    /// <param name="columnN">Column index for cell-level targets, or -1 for row-level targets.</param>
    public static void TableSetBgColor(TableBgTarget target, uint color, int columnN = -1)
        { Context.Current.CheckCurrent(); IGSharp_TableSetBgColor((int)target, color, columnN); }

    /// <summary>Number of columns in the current table.</summary>
    public static int TableGetColumnCount() { Context.Current.CheckCurrent(); return IGSharp_TableGetColumnCount(); }

    /// <summary>Index of the column being submitted within the current row.</summary>
    public static int TableGetColumnIndex() { Context.Current.CheckCurrent(); return IGSharp_TableGetColumnIndex(); }

    /// <summary>Index of the current row.</summary>
    public static int TableGetRowIndex() { Context.Current.CheckCurrent(); return IGSharp_TableGetRowIndex(); }

    /// <summary>Returns the user-supplied label for a column (-1 = current column).</summary>
    public static string? TableGetColumnName(int columnN = -1)
        { Context.Current.CheckCurrent(); return Marshal.PtrToStringUTF8((nint)IGSharp_TableGetColumnName(columnN)); }

    /// <summary>Returns the runtime flags (input + status) for the given column.</summary>
    public static TableColumnFlags TableGetColumnFlags(int columnN = -1)
        { Context.Current.CheckCurrent(); return (TableColumnFlags)IGSharp_TableGetColumnFlags(columnN); }

    /// <summary>Enables or disables a column at runtime.</summary>
    public static void TableSetColumnEnabled(int columnN, bool enabled)
        { Context.Current.CheckCurrent(); IGSharp_TableSetColumnEnabled(columnN, enabled); }

    /// <summary>Index of the column currently hovered, or -1 if none.</summary>
    public static int TableGetHoveredColumn() { Context.Current.CheckCurrent(); return IGSharp_TableGetHoveredColumn(); }

    /// <summary>Gets the sort specs for the current sortable table. Returns an invalid handle if the table is not sortable.</summary>
    public static TableSortSpecs TableGetSortSpecs() { Context.Current.CheckCurrent(); return new(IGSharp_TableGetSortSpecs()); }

    // --- Columns (legacy; prefer Tables) ---

    /// <summary>Begins a legacy multi-column layout. Prefer <see cref="BeginTable(string, int, TableFlags, float, float, float)"/> for new code.</summary>
    public static void Columns(int count = 1, string? id = null, bool borders = true)
    {
        Context.Current.CheckCurrent();
        using var utf8 = Utf8Scratch.Optional(id, stackalloc byte[128], nameof(id));
        IGSharp_Columns(count, utf8.Span, borders);
    }

    /// <summary>Moves to the next column (legacy columns API).</summary>
    public static void NextColumn() { Context.Current.CheckCurrent(); IGSharp_NextColumn(); }

    /// <summary>Gets the current column index (legacy columns API).</summary>
    public static int GetColumnIndex() { Context.Current.CheckCurrent(); return IGSharp_GetColumnIndex(); }

    /// <summary>Gets a column's width in pixels (-1 = current column; legacy columns API).</summary>
    public static float GetColumnWidth(int columnIndex = -1) { Context.Current.CheckCurrent(); return IGSharp_GetColumnWidth(columnIndex); }

    /// <summary>Sets a column's width in pixels (-1 = current column; legacy columns API).</summary>
    public static void SetColumnWidth(int columnIndex, float width) { Context.Current.CheckCurrent(); IGSharp_SetColumnWidth(columnIndex, width); }

    /// <summary>Gets a column's left offset in pixels (-1 = current column; legacy columns API).</summary>
    public static float GetColumnOffset(int columnIndex = -1) { Context.Current.CheckCurrent(); return IGSharp_GetColumnOffset(columnIndex); }

    /// <summary>Sets a column's left offset in pixels (-1 = current column; legacy columns API).</summary>
    public static void SetColumnOffset(int columnIndex, float offsetX) { Context.Current.CheckCurrent(); IGSharp_SetColumnOffset(columnIndex, offsetX); }

    /// <summary>Gets the number of columns in the current layout (legacy columns API).</summary>
    public static int GetColumnsCount() { Context.Current.CheckCurrent(); return IGSharp_GetColumnsCount(); }
}
