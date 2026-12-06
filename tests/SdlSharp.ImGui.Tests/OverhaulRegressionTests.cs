using SdlSharp;
using SdlSharp.Graphics;
using SdlSharp.ImGui;
using static SdlSharp.ImGui.Native;

internal static unsafe class OverhaulRegressionTests
{
    [Flags] private enum Flags8 : byte { None = 0, A = 1, B = 2 }
    [Flags] private enum Flags16 : ushort { None = 0, A = 1, B = 2 }
    [Flags] private enum Flags32 : uint { None = 0, A = 1, B = 2 }
    [Flags] private enum Flags64 : ulong { None = 0, A = 1, B = 1UL << 40 }

    private static int _checks;

    public static void Run()
    {
        _checks = 0;
        VectorMathAndConversions();
        NullStringAndBoundsGuards();
        CallbackAndDrawListSafety();
        OwnedAtlasAndCpuHelperLifetimes();
        PlatformIoPostBackendDisposal();
        UiScopesAndGeometrySpans();
        Console.WriteLine($"PASS: {_checks} overhaul regression checks");
    }

    private static Context Create()
    {
        var context = Context.Create();
        Io.DisplaySize = new(800, 600);
        Io.DeltaTime = 1f / 60f;
        Io.BackendFlags = BackendFlags.RendererHasTextures;
        return context;
    }

    private static void VectorMathAndConversions()
    {
        var a = new Vec2(3f, 4f);
        var b = new Vec2(1f, 2f);
        Check(a + b == new Vec2(4f, 6f) && a - b == new Vec2(2f, 2f) && -b == new Vec2(-1f, -2f), "Vec2 +/-/neg");
        Check(b * 3f == new Vec2(3f, 6f) && 3f * b == new Vec2(3f, 6f) && a / 2f == new Vec2(1.5f, 2f), "Vec2 scalar * and /");
        Check(Vec2.Zero == new Vec2(0, 0) && Vec2.One == new Vec2(1, 1), "Vec2 Zero/One");
        FPoint fp = a;
        Vec2 fromFp = fp;
        Check(fromFp == a, "Vec2 <-> FPoint implicit conversion");

        var c1 = new Vec4(1f, 2f, 3f, 4f);
        var c2 = new Vec4(0.5f, 0.5f, 0.5f, 0.5f);
        Check(c1 + c2 == new Vec4(1.5f, 2.5f, 3.5f, 4.5f) && c1 * 2f == new Vec4(2f, 4f, 6f, 8f), "Vec4 arithmetic");
        FColor fc = c1;
        Vec4 fromFc = fc;
        Check(fromFc == c1, "Vec4 <-> FColor implicit conversion");

        var rgba = ImGui.ColorConvertU32ToFloat4(0xFFFFFFFFu);
        Check(rgba == Vec4.One, "ColorConvertU32ToFloat4 returns Vec4");
    }

    private static void NullStringAndBoundsGuards()
    {
        using var context = Create();
        Io.IniFilename = "custom.ini";
        Check(Io.IniFilename == "custom.ini", "Io.IniFilename round-trip");
        Io.IniFilename = null;
        Check(Io.IniFilename == null, "Io.IniFilename reset to null");

        Io.LogFilename = "custom.log";
        Check(Io.LogFilename == "custom.log", "Io.LogFilename round-trip");
        Io.LogFilename = null;
        Check(Io.LogFilename == null, "Io.LogFilename reset to null");

        context.NewFrame();
        ImGui.ShowMetricsWindow();
        using (ImGui.Window("guards"))
        {
            // Non-nullable string parameters reject null cleanly with ArgumentNullException.
            Throws<ArgumentNullException>(() => ImGui.Text(null!));
            Throws<ArgumentNullException>(() => ImGui.TextUnformatted(null!));
            Throws<ArgumentNullException>(() => ImGui.Button(null!));
            Throws<ArgumentNullException>(() => ImGui.Begin(null!));
            Throws<ArgumentNullException>(() => ImGui.BeginTable(null!, 1));
            Throws<ArgumentNullException>(() => Io.AddInputCharactersUTF8(null!));
            Throws<ArgumentNullException>(() => ImGui.GetWindowDrawList().AddText(Vec2.Zero, 0xFFFFFFFFu, null!));
            Throws<ArgumentNullException>(() => ImGui.GetFont().CalcTextSize(13f, null!));

            int idx = 0;
            Throws<ArgumentNullException>(() => ImGui.Combo("c", ref idx, (string[])null!));
            Throws<ArgumentNullException>(() => ImGui.Combo("c", ref idx, new string[] { "a", null! }));
            Throws<ArgumentNullException>(() => ImGui.ListBox("l", ref idx, (string[])null!));
            Throws<ArgumentNullException>(() => ImGui.ListBox("l", ref idx, new string[] { "a", null! }));
            Throws<ArgumentNullException>(() => ImGui.Combo("c", ref idx, (Func<int, string>)null!, 1));
            Throws<ArgumentOutOfRangeException>(() => ImGui.Combo("c", ref idx, _ => "x", -1));
            Throws<ArgumentNullException>(() => ImGui.ListBox("l", ref idx, (Func<int, string>)null!, 1));
            Throws<ArgumentOutOfRangeException>(() => ImGui.ListBox("l", ref idx, _ => "x", -1));

            // Valid span Combo / ListBox work cleanly with zero unmanaged per-item allocs.
            string[] items = ["Alpha", "Beta", "Gamma"];
            ImGui.Combo("combo-arr", ref idx, items);
            ImGui.Combo("combo-span", ref idx, items.AsSpan());
            ImGui.ListBox("list-arr", ref idx, items);
            ImGui.ListBox("list-span", ref idx, items.AsSpan());

            // Col bounds validation.
            foreach (var badCol in new[] { (Col)(-1), Col.COUNT })
            {
                Throws<ArgumentOutOfRangeException>(() => ImGui.PushStyleColor(badCol, 0xFFFFFFFFu));
                Throws<ArgumentOutOfRangeException>(() => ImGui.PushStyleColor(badCol, Vec4.One));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetStyleColorVec4(badCol));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetStyleColorName(badCol));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetColorU32(badCol));
                Throws<ArgumentOutOfRangeException>(() => ImGui.DebugFlashStyleColor(badCol));
                Throws<ArgumentOutOfRangeException>(() => _ = Style.GetColor(badCol));
                Throws<ArgumentOutOfRangeException>(() => Style.SetColor(badCol, Vec4.One));
            }

            // MouseButton bounds validation.
            foreach (var badBtn in new[] { (MouseButton)(-1), (MouseButton)5 })
            {
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseDown(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseClicked(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseReleased(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseDoubleClicked(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseReleasedWithDelay(badBtn, 0.1f));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetMouseClickedCount(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsMouseDragging(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetMouseDragDelta(badBtn));
                Throws<ArgumentOutOfRangeException>(() => ImGui.ResetMouseDragDelta(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.IsItemClicked(badBtn));
                Throws<ArgumentOutOfRangeException>(() => _ = ImGui.GetItemClickedCountWithSingleClickDelay(badBtn));
                Throws<ArgumentOutOfRangeException>(() => Io.AddMouseButtonEvent(badBtn, true));
            }

            // Generic Drag/Slider/Input empty span rejection & nullable Drag bounds.
            Throws<ArgumentException>(() => ImGui.Drag("d", Span<float>.Empty));
            Throws<ArgumentException>(() => ImGui.Slider("s", Span<float>.Empty, 0f, 1f));
            Throws<ArgumentException>(() => ImGui.Input("i", Span<int>.Empty));
            float unbounded = 5f;
            ImGui.Drag("unbounded", ref unbounded);

            // Generic CheckboxFlags<TEnum> for 1-, 2-, 4-, 8-byte enums.
            var f8 = Flags8.A; ImGui.CheckboxFlags("f8", ref f8, Flags8.B);
            var f16 = Flags16.A; ImGui.CheckboxFlags("f16", ref f16, Flags16.B);
            var f32 = Flags32.A; ImGui.CheckboxFlags("f32", ref f32, Flags32.B);
            var f64 = Flags64.A; ImGui.CheckboxFlags("f64", ref f64, Flags64.B);

            // CalcTextSize returns Vec2 and ProgressBar uses full-width default (-FLT_MIN).
            Vec2 measured = ImGui.CalcTextSize("Hello");
            Check(measured.X > 0 && measured.Y > 0 && measured.Width == measured.X && measured.Height == measured.Y, "CalcTextSize returns Vec2");
            ImGui.ProgressBar(0.5f);
            Check(ImGui.GetItemRectSize().X > 10f, "ProgressBar default width fills available width (-FLT_MIN)");

            // InputText(ref string) scratch buffer reuse + validation.
            string editable = "hello";
            ImGui.InputText("edit", ref editable);
            Check(editable == "hello", "InputText preserves unmodified string");
            string nullStr = null!;
            Throws<ArgumentNullException>(() => ImGui.InputText("null", ref nullStr));
            string nulStr = "a\0b";
            Throws<ArgumentException>(() => ImGui.InputText("nul", ref nulStr));
            Throws<ArgumentOutOfRangeException>(() => ImGui.InputText("badsize", ref editable, initialBufferSize: 0));
        }
        ImGui.EndFrame();
    }

    private static void CallbackAndDrawListSafety()
    {
        using var context = Create();
        context.NewFrame();
        DrawList escaped = default;
        using (ImGui.Window("callbacks"))
        {
            // ItemsGetterThunk must guard against context disposal inside Combo/ListBox getter!
            int sel = 0;
            Throws<InvalidOperationException>(() =>
                ImGui.ListBox("bad-getter", ref sel, _ => { context.Dispose(); return "x"; }, 1));
            Check(!context.IsDisposed, "ItemsGetterThunk blocked context disposal inside callback");

            var list = ImGui.GetWindowDrawList();
            list.AddCallback((cbList, _) => escaped = cbList);
            for (var i = 0; i < list.CmdBufferSize; i++) list.TryInvokeCallback(i);

            // Escaped DrawList must remain read-only even AFTER the callback returns in the same frame!
            Throws<InvalidOperationException>(() => escaped.AddLine(Vec2.Zero, new(10, 10), 0xFFFFFFFFu));

            // Borrowed window storage expires on the next frame.
            var borrowedStorage = ImGui.GetStateStorage();
            _ = borrowedStorage.GetInt(1);

            // EndFrame must surface pending callback exceptions.
            list.AddCallback((_, _) => throw new InvalidDataException("deferred"));
            for (var i = list.CmdBufferSize - 1; i >= 0; i--)
            {
                var cmd = IGSharp_DrawList_GetCmd(list.Handle, i);
                if (new DrawCmd(cmd).CallbackKind == DrawCallbackKind.User)
                {
                    IGSharp_DrawCmd_GetUserCallback(cmd)(list.Handle, cmd);
                    break;
                }
            }
        }
        Throws<AggregateException>(ImGui.EndFrame);

        context.NewFrame();
        // Escaped DrawList from previous frame callback must now be expired!
        Check(!escaped.IsValid, "Escaped frame callback DrawList expired on NewFrame");
        Throws<InvalidOperationException>(() => _ = escaped.VtxBufferSize);
        ImGui.EndFrame();
    }

    private static void OwnedAtlasAndCpuHelperLifetimes()
    {
        // OwnedFontAtlas allows between-frame mutation while attached to a Context,
        // while still blocking OwnedFontAtlas.Dispose() until Context is disposed.
        using var ownedAtlas = new OwnedFontAtlas();
        var f1 = ownedAtlas.Atlas.AddDefaultBitmapFont();
        using (var context = Context.Create(ownedAtlas))
        {
            Throws<InvalidOperationException>(ownedAtlas.Dispose);
            var f2 = ownedAtlas.Atlas.AddDefaultVectorFont();
            ownedAtlas.Atlas.RemoveFont(f2);
            ownedAtlas.Atlas.CompactCache();
            Check(!ownedAtlas.Atlas.TryAddFontFromMemoryTTF(ReadOnlySpan<byte>.Empty, 14f, out _), "Empty font data returns false cleanly");
            Check(ownedAtlas.Atlas.FontCount == 1, "OwnedFontAtlas supports between-frame mutation while attached to a context");

            // CPU helpers (Storage, TextFilter, GlyphRangesBuilder) created while a context is current
            // must survive that context's disposal!
            using var storage = new Storage();
            using var filter = new TextFilter("abc");
            using var builder = new GlyphRangesBuilder();
            storage.SetInt(7, 99);
            builder.Add('Z');
            context.Dispose();
            Check(storage.GetInt(7) == 99, "Owned Storage survives ambient context disposal");
            Check(filter.PassFilter("xxabcyy"), "Owned TextFilter survives ambient context disposal");
            Check(builder.Contains('Z'), "Owned GlyphRangesBuilder survives ambient context disposal");
        }
        ownedAtlas.Atlas.RemoveFont(f1);
        ownedAtlas.Dispose();
    }

    private static void PlatformIoPostBackendDisposal()
    {
        SdlHints.Set(HintNames.VideoDriver, "dummy");
        using var app = new Application(InitFlags.Video);
        using var window = Window.Create("pio-regression", 32, 32, SdlSharp.Graphics.WindowFlags.Hidden);
        using var context = Create();
        var backend = SdlPlatformBackend.Init(window, PlatformRenderer.Other);
        var pio = IGSharp_GetPlatformIO();
        var backendClipboardFn = (nint)IGSharp_PlatformIO_GetPlatformGetClipboardTextFn(pio);
        Check(backendClipboardFn != 0, "SDL platform backend installed clipboard callback");

        var clipOverride = PlatformIO.SetClipboardHandlers(() => "override", _ => { });
        // Shut down the backend BEFORE disposing the PlatformIO override!
        backend.Dispose();
        clipOverride.Dispose();

        var afterFn = (nint)IGSharp_PlatformIO_GetPlatformGetClipboardTextFn(pio);
        var afterUserData = (nint)IGSharp_PlatformIO_GetPlatformClipboardUserData(pio);
        Check(afterFn != backendClipboardFn && afterUserData == 0, "Disposing PlatformIO override after backend shutdown must not restore freed backend pointers");
    }

    private static void UiScopesAndGeometrySpans()
    {
        using var context = Create();
        context.NewFrame();
        bool open = true;
        using (var win = ImGui.Window("scopes", ref open))
        {
            if (win.Visible)
            {
                using (ImGui.GroupScope())
                using (ImGui.ColorScope(Col.Text, Vec4.One))
                using (ImGui.ItemWidthScope(100f))
                using (ImGui.TextWrapPosScope(200f))
                using (ImGui.ItemFlagScope(ItemFlags.NoTabStop, true))
                using (ImGui.DisabledScope(false))
                using (var tree = ImGui.TreeNodeScope("node"))
                {
                    if (tree.Visible) ImGui.Text("inside");
                }
                using (var tabs = ImGui.TabBarScope("tabs"))
                {
                    if (tabs.Visible)
                    {
                        using var tab = ImGui.TabItemScope("tab1");
                        if (tab.Visible) ImGui.Text("tab content");
                    }
                }
                var list = ImGui.GetWindowDrawList();
                list.AddRectFilled(new(0, 0), new(20, 20), 0xFFFFFFFFu);
                var vtxCount = list.VtxBufferSize;
                var idxCount = list.IdxBufferSize;
                Check(vtxCount > 0 && idxCount > 0, "Window draw list generated geometry");

                var vtxBuf = new DrawVertex[vtxCount];
                var idxBuf = new ushort[idxCount];
                Check(list.CopyVertices(vtxBuf) == vtxCount, "DrawList.CopyVertices(Span) copied exact count");
                Check(list.CopyIndices(idxBuf) == idxCount, "DrawList.CopyIndices(Span) copied exact count");
                Throws<ArgumentException>(() => list.CopyVertices(new DrawVertex[vtxCount - 1]));
                Throws<ArgumentException>(() => list.CopyIndices(new ushort[idxCount - 1]));

                using var clone = list.CloneOutput();
                Check(clone.CopyVertices(new DrawVertex[clone.VertexCount]) == clone.VertexCount, "ClonedDrawList.CopyVertices(Span)");
                Check(clone.CopyIndices(new ushort[clone.IndexCount]) == clone.IndexCount, "ClonedDrawList.CopyIndices(Span)");
            }
        }
        ImGui.EndFrame();
    }

    private static void Check(bool ok, string message)
    {
        _checks++;
        if (!ok) throw new InvalidOperationException(message);
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        _checks++;
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }
}
