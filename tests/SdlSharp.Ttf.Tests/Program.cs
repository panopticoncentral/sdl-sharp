using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using SdlSharp;
using SdlSharp.Graphics;
using SdlSharp.Ttf;

if (args is ["--abi", var abiOutput])
{
    WriteAbiMetadata(abiOutput);
    return 0;
}

SdlHints.Set(HintNames.VideoDriver, "dummy");
SdlHints.Set(HintNames.AudioDriver, "dummy");

int checks = 0, failures = 0;
void Check(bool condition, string message)
{
    Interlocked.Increment(ref checks);
    if (!condition)
    {
        Console.Error.WriteLine($"FAIL: {message}");
        Interlocked.Increment(ref failures);
    }
}

void CheckThrows<TException>(Action action, string message) where TException : Exception
{
    Interlocked.Increment(ref checks);
    try
    {
        action();
        Console.Error.WriteLine($"FAIL (no exception): {message}");
        Interlocked.Increment(ref failures);
    }
    catch (TException)
    {
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"FAIL (wrong exception {ex.GetType().Name}: {ex.Message}): {message}");
        Interlocked.Increment(ref failures);
    }
}

try
{
    // 1. Export & P/Invoke attribute verification
    var assembly = typeof(SdlTtf).Assembly;
    var arch = RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();
    var nativePath = OperatingSystem.IsLinux()
        ? "libSDL3_ttf.so.0"
        : Path.Combine(AppContext.BaseDirectory, "runtimes", $"{(OperatingSystem.IsMacOS() ? "osx" : "win")}-{arch}", "native", OperatingSystem.IsMacOS() ? "libSDL3_ttf.dylib" : "SDL3_ttf.dll");
    var library = NativeLibrary.Load(nativePath);
    var exports = new HashSet<string>();
    foreach (var type in assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Ttf.Native"))
    {
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            var import = method.GetCustomAttribute<LibraryImportAttribute>();
            if (import is null) continue;
            Check(method.GetCustomAttribute<UnmanagedCallConvAttribute>()?.CallConvs?.Contains(typeof(CallConvCdecl)) == true, $"Missing Cdecl on {method.Name}");
            foreach (var param in method.GetParameters().Append(method.ReturnParameter))
            {
                if (param.ParameterType == typeof(bool))
                    Check(param.GetCustomAttribute<MarshalAsAttribute>()?.Value == UnmanagedType.U1, $"Incorrect bool width on {method.Name}");
            }
            var entry = import.EntryPoint ?? method.Name;
            if (exports.Add(entry))
                Check(NativeLibrary.TryGetExport(library, entry, out _), $"Missing export {entry}");
        }
    }
    Check(exports.Count == 117, $"Expected 117 TTF_* exports, bound {exports.Count}");
    Check(SdlTtf.Version == new Version(3, 2, 2), $"Expected SDL3_ttf 3.2.2, got {SdlTtf.Version}");

    // Script tag round-trip
    var latn = SdlTtf.StringToTag("Latn");
    Check(latn != 0 && SdlTtf.TagToString(latn) == "Latn", $"Tag round-trip Latn: {SdlTtf.TagToString(latn)}");
    Check(SdlTtf.GetGlyphScript('A') != 0, "GetGlyphScript('A') non-zero");

    // 2. Session reference counting
    Check(!SdlTtf.IsInitialized && SdlTtf.InitCount == 0, "TTF initially uninitialized");
    using var app = new Application(InitFlags.Video);
    using var ttf = SdlTtf.Init();
    Check(SdlTtf.FreeTypeVersion.Major >= 2, $"FreeType version >= 2.x, got {SdlTtf.FreeTypeVersion}");
    Check(SdlTtf.HarfBuzzVersion.Major >= 0, $"HarfBuzz version queried: {SdlTtf.HarfBuzzVersion}");
    Check(SdlTtf.IsInitialized && SdlTtf.InitCount == 1, "TTF InitCount == 1");
    using (var nested = SdlTtf.Init())
    {
        Check(SdlTtf.InitCount == 2, "Nested TTF InitCount == 2");
        nested.Dispose();
        nested.Dispose(); // idempotent
        Check(SdlTtf.InitCount == 1, "Nested Dispose decrements once");
    }

    // Load embedded ProggyClean.ttf fixture
    byte[] fontBytes;
    using (var res = typeof(Program).Assembly.GetManifestResourceStream("SdlSharp.Ttf.Tests.Fixtures.ProggyClean.ttf")!)
    using (var ms = new MemoryStream())
    {
        res.CopyTo(ms);
        fontBytes = ms.ToArray();
    }
    Check(fontBytes.Length == 41208, $"Loaded ProggyClean.ttf fixture ({fontBytes.Length} bytes)");

    var tempDir = Path.Combine(Path.GetTempPath(), $"sdlsharp-ttf-tests-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);
    try
    {
        var fontPath = Path.Combine(tempDir, "ProggyClean.ttf");
        File.WriteAllBytes(fontPath, fontBytes);

        // 3. Opening fonts: path, seekable stream (leaveOpen true/false), non-seekable stream, ReadOnlyMemory, PropertyGroup, Copy
        using (var fPath = Font.Open(fontPath, 16f))
        {
            Check(fPath.Size == 16f, "Font.Size == 16");
            Check(!string.IsNullOrEmpty(fPath.FamilyName), $"Font.FamilyName non-empty: {fPath.FamilyName}");
            Check(!string.IsNullOrEmpty(fPath.StyleName), $"Font.StyleName non-empty: {fPath.StyleName}");
            Check(fPath.FaceCount >= 1, "Font.FaceCount >= 1");
            Check(fPath.IsScalable, "ProggyClean.ttf is scalable");
            Check(fPath.Height > 0 && fPath.Ascent > 0 && fPath.LineSkip > 0, "Font metrics positive");
            Check(fPath.Weight > 0, $"Font.Weight > 0: {fPath.Weight}");
            _ = fPath.IsFixedWidth;

            var genBefore = fPath.Generation;
            fPath.Size = 24f;
            Check(fPath.Size == 24f && fPath.Generation != genBefore, "SetFontSize updates size & generation");

            fPath.SetSize(18f, 96, 96);
            fPath.GetDpi(out var hdpi, out var vdpi);
            Check(hdpi == 96 && vdpi == 96, $"Font DPI 96x96, got {hdpi}x{vdpi}");

            // Style, outline, hinting, SDF, alignment, kerning, direction, script, language
            fPath.Style = FontStyleFlags.Bold | FontStyleFlags.Underline;
            Check(fPath.Style == (FontStyleFlags.Bold | FontStyleFlags.Underline), "Font.Style round-trip");
            fPath.Style = FontStyleFlags.Normal;

            fPath.Outline = 2;
            Check(fPath.Outline == 2, "Font.Outline round-trip");
            fPath.Outline = 0;

            fPath.Hinting = FontHinting.Light;
            Check(fPath.Hinting == FontHinting.Light, "Font.Hinting round-trip");

            fPath.Sdf = true;
            Check(fPath.Sdf, "Font.Sdf true");
            fPath.Sdf = false;

            fPath.WrapAlignment = HorizontalAlignment.Center;
            Check(fPath.WrapAlignment == HorizontalAlignment.Center, "Font.WrapAlignment round-trip");

            fPath.Kerning = false;
            Check(!fPath.Kerning, "Font.Kerning false");
            fPath.Kerning = true;

            fPath.LineSkip = fPath.LineSkip + 2;
            fPath.Direction = TextDirection.LeftToRight;
            Check(fPath.Direction == TextDirection.LeftToRight, "Font.Direction round-trip");
            fPath.Script = latn;
            Check(fPath.Script == latn, "Font.Script round-trip");
            fPath.SetLanguage("en-US");
            fPath.SetLanguage(null);

            using (var props = fPath.Properties)
            {
                props.SetNumber("test.font", 7);
                Check(props.GetNumber("test.font") == 7, "Font.Properties accessible");
            }

            // CopyFont
            using (var copy = fPath.Copy())
                Check(copy.Size == fPath.Size && copy.FamilyName == fPath.FamilyName, "Font.Copy preserves size and family");

            // Glyphs & measurement
            Check(fPath.HasGlyph('A') && fPath.HasGlyph(new Rune('Z')), "Font.HasGlyph('A', 'Z')");
            var gm = fPath.GetGlyphMetrics('A');
            Check(gm.Advance > 0, $"GlyphMetrics('A').Advance > 0: {gm.Advance}");
            _ = fPath.GetGlyphKerning('A', 'V');

            using (var gImg = fPath.GetGlyphImage('A', out var imgType))
                Check(gImg.Width > 0 && gImg.Height > 0 && imgType != GlyphImageType.Invalid, $"GetGlyphImage('A') {gImg.Width}x{gImg.Height} ({imgType})");
            using (var gIdx = fPath.GetGlyphImageForIndex(1, out _))
                Check(gIdx.Width >= 0 && gIdx.Height >= 0, "GetGlyphImageForIndex(1) succeeds");

            var sz = fPath.GetStringSize("Hello SDL3_ttf!");
            Check(sz.W > 0 && sz.H > 0, $"GetStringSize > 0: {sz}");
            var szWrap = fPath.GetStringSizeWrapped("Hello world wrapped across lines", 60);
            Check(szWrap.H >= sz.H, $"GetStringSizeWrapped height {szWrap.H} >= single-line {sz.H}");
            fPath.MeasureString("Hello SDL3_ttf!", sz.W / 2, out var mw, out var mlen);
            Check(mw > 0 && mw <= sz.W / 2 && mlen > 0 && mlen < "Hello SDL3_ttf!".Length, $"MeasureString partial fit: w={mw}, len={mlen}");

            // Direct surface rendering (Solid, Shaded, Blended, LCD, wrapped & glyph)
            var white = new Color(255, 255, 255, 255);
            var black = new Color(0, 0, 0, 255);
            using (var s = fPath.RenderSolid("Solid", white)) Check(s.Width > 0 && s.Height > 0, "RenderSolid");
            using (var s = fPath.RenderSolidWrapped("Solid wrapped", white, 50)) Check(s.Width > 0 && s.Height > 0, "RenderSolidWrapped");
            using (var s = fPath.RenderGlyphSolid('A', white)) Check(s.Width > 0 && s.Height > 0, "RenderGlyphSolid");
            using (var s = fPath.RenderShaded("Shaded", white, black)) Check(s.Width > 0 && s.Height > 0, "RenderShaded");
            using (var s = fPath.RenderShadedWrapped("Shaded wrapped", white, black, 50)) Check(s.Width > 0 && s.Height > 0, "RenderShadedWrapped");
            using (var s = fPath.RenderGlyphShaded('A', white, black)) Check(s.Width > 0 && s.Height > 0, "RenderGlyphShaded");
            using (var s = fPath.RenderBlended("Blended", white)) Check(s.Width > 0 && s.Height > 0, "RenderBlended");
            using (var s = fPath.RenderBlendedWrapped("Blended wrapped", white, 50)) Check(s.Width > 0 && s.Height > 0, "RenderBlendedWrapped");
            using (var s = fPath.RenderGlyphBlended('A', white)) Check(s.Width > 0 && s.Height > 0, "RenderGlyphBlended");
            using (var s = fPath.RenderLcd("LCD", white, black)) Check(s.Width > 0 && s.Height > 0, "RenderLcd");
            using (var s = fPath.RenderLcdWrapped("LCD wrapped", white, black, 50)) Check(s.Width > 0 && s.Height > 0, "RenderLcdWrapped");
            using (var s = fPath.RenderGlyphLcd('A', white, black)) Check(s.Width > 0 && s.Height > 0, "RenderGlyphLcd");
        }

        // Stream leaveOpen=true & leaveOpen=false + non-seekable + ReadOnlyMemory + PropertyGroup
        using (var keepOpen = new TrackingMemoryStream(fontBytes))
        {
            using (var fStream = Font.Open(keepOpen, 16f, leaveOpen: true))
            {
                using var rendered = fStream.RenderBlended("LazyRead", new Color(255, 255, 255, 255));
                Check(rendered.Width > 0, "Font.Open(Stream, leaveOpen=true) lazy glyph read");
            }
            Check(!keepOpen.IsDisposed, "Font.Open leaveOpen=true keeps stream open");
        }

        var autoClose = new TrackingMemoryStream(fontBytes);
        using (var fClose = Font.Open(autoClose, 16f, leaveOpen: false))
        {
            Check(fClose.HasGlyph('B'), "Font.Open(Stream, leaveOpen=false) readable");
        }
        Check(autoClose.IsDisposed, "Font.Open leaveOpen=false disposes stream on close");

        using (var nonSeek = new NonSeekableReadStream(fontBytes))
        using (var fNonSeek = Font.Open(nonSeek, 16f))
            Check(fNonSeek.HasGlyph('C'), "Font.Open(non-seekable Stream)");

        using (var fMem = Font.Open((ReadOnlyMemory<byte>)fontBytes, 16f))
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            using var r = fMem.RenderBlended("PinnedGC", new Color(255, 255, 255, 255));
            Check(r.Width > 0, "Font.Open(ReadOnlyMemory) survives GC");
        }

        using (var props = new PropertyGroup())
        {
            props.SetString(Font.PropCreateFilename, fontPath);
            props.SetFloat(Font.PropCreateSize, 20f);
            using var fProps = Font.Open(props);
            Check(fProps.Size == 20f, "Font.Open(PropertyGroup)");
        }

        // 4. Fallback font lease retention
        using (var primary = Font.Open(fontPath, 16f))
        using (var fallback = Font.Open(fontPath, 16f))
        {
            primary.AddFallbackFont(fallback);
            CheckThrows<InvalidOperationException>(() => fallback.Dispose(), "Cannot dispose fallback font while attached");
            primary.RemoveFallbackFont(fallback);
            primary.AddFallbackFont(fallback);
            primary.ClearFallbackFonts();
            fallback.Dispose();
            CheckThrows<ObjectDisposedException>(() => _ = fallback.Size, "Fallback font disposed after ClearFallbackFonts");
        }

        // 5. SurfaceTextEngine + TtfText + Editing + Substrings & Hit-Testing
        using (var font = Font.Open(fontPath, 18f))
        using (var font2 = Font.Open(fontPath, 24f))
        using (var engine = SurfaceTextEngine.Create())
        using (var text = engine.CreateText(font, "Hello World"))
        {
            Check(text.Text == "Hello World", $"TtfText.Text == 'Hello World', got '{text.Text}'");
            Check(text.LineCount >= 1, $"TtfText.LineCount >= 1: {text.LineCount}");
            Check(text.Size.W > 0 && text.Size.H > 0, $"TtfText.Size > 0: {text.Size}");

            text.Color = new Color(255, 200, 100, 255);
            Check(text.Color == new Color(255, 200, 100, 255), "TtfText.Color round-trip");
            text.ColorFloat = new FColor(1f, 0.5f, 0.25f, 1f);
            var cf = text.ColorFloat;
            Check(MathF.Abs(cf.R - 1f) < 0.01f && MathF.Abs(cf.G - 0.5f) < 0.01f, "TtfText.ColorFloat round-trip");

            text.Position = new Point(10, 20);
            Check(text.Position == new Point(10, 20), "TtfText.Position round-trip");

            text.WrapWidth = 80;
            Check(text.WrapWidth == 80, "TtfText.WrapWidth round-trip");
            text.WrapWhitespaceVisible = true;
            Check(text.WrapWhitespaceVisible, "TtfText.WrapWhitespaceVisible round-trip");
            text.Direction = TextDirection.LeftToRight;
            Check(text.Direction == TextDirection.LeftToRight, "TtfText.Direction round-trip");
            text.Script = latn;
            Check(text.Script == latn, "TtfText.Script round-trip");

            using (var tp = text.Properties)
            {
                tp.SetNumber("k", 99);
                Check(tp.GetNumber("k") == 99, "TtfText.Properties accessible");
            }

            // String mutations
            text.AppendString("!");
            Check(text.Text == "Hello World!", "AppendString");
            text.InsertString(5, " SDL3");
            Check(text.Text == "Hello SDL3 World!", "InsertString");
            text.DeleteString(5, 5);
            Check(text.Text == "Hello World!", "DeleteString");
            text.SetString("Line1\nLine2");
            Check(text.Text == "Line1\nLine2" && text.LineCount == 2, $"SetString multiline: lines={text.LineCount}");
            text.Update();

            // Substrings & hit-testing
            var sub0 = text.GetSubString(0);
            Check(sub0.Offset == 0 && sub0.Length > 0 && (sub0.Flags & TextSubStringFlags.TextStart) != 0, $"GetSubString(0): {sub0}");
            var next = text.GetNextSubString(in sub0);
            Check(next.Offset > sub0.Offset, $"GetNextSubString advances: {next.Offset} > {sub0.Offset}");
            var prev = text.GetPreviousSubString(in next);
            Check(prev.Offset == sub0.Offset, "GetPreviousSubString returns to sub0");
            var line1 = text.GetSubStringForLine(1);
            Check(line1.LineIndex == 1, $"GetSubStringForLine(1): line={line1.LineIndex}");
            var range = text.GetSubStringsForRange(0, 5);
            Check(range.Length > 0, $"GetSubStringsForRange non-empty: {range.Length}");
            var hit = text.GetSubStringForPoint(sub0.Rect.X + 1, sub0.Rect.Y + 1);
            Check(hit.Offset >= 0, $"GetSubStringForPoint valid: {hit}");

            // Draw onto a surface and confirm pixels were written
            using (var canvas = Surface.Create(200, 100, PixelFormat.Rgba32))
            {
                canvas.Clear(0, 0, 0, 0);
                text.Color = new Color(255, 255, 255, 255);
                engine.Draw(text, 4, 4, canvas);
                var nonZero = false;
                for (var y = 0; y < canvas.Height && !nonZero; y++)
                for (var x = 0; x < canvas.Width && !nonZero; x++)
                    if (canvas.ReadPixel(x, y).A > 0) nonZero = true;
                Check(nonZero, "SurfaceTextEngine.Draw rendered non-empty pixels");
            }

            // Dual lease tracking: cannot dispose attached font or engine while TtfText uses them
            CheckThrows<InvalidOperationException>(() => font.Dispose(), "Cannot dispose Font while attached to TtfText");
            CheckThrows<InvalidOperationException>(() => engine.Dispose(), "Cannot dispose TextEngine while attached to TtfText");

            // Swap font & detach engine -> old font & engine become disposable
            text.Font = font2;
            Check(text.Font == font2, "TtfText.Font getter matches swapped font");
            font.Dispose(); // now succeeds!
            CheckThrows<InvalidOperationException>(() => font2.Dispose(), "Cannot dispose newly attached font2");
            text.Engine = null;
            Check(text.Engine is null, "TtfText.Engine detached");
            engine.Dispose(); // now succeeds!
        }

        // 6. RendererTextEngine on software renderer + lease enforcement
        using (var font = Font.Open(fontPath, 16f))
        using (var target = Surface.Create(200, 80, PixelFormat.Rgba32))
        using (var renderer = Renderer.CreateSoftware(target))
        {
            using (var rEngine = RendererTextEngine.Create(renderer, atlasTextureSize: 256))
            using (var rText = rEngine.CreateText(font, "RendererText"))
            {
                CheckThrows<InvalidOperationException>(() => renderer.Dispose(), "Cannot dispose Renderer while RendererTextEngine is active");
                rText.Color = new Color(255, 255, 255, 255);
                renderer.DrawColor = new Color(0, 0, 0, 255);
                renderer.Clear();
                rEngine.Draw(rText, 8f, 8f);
                renderer.Present();
                var drawn = false;
                for (var y = 0; y < target.Height && !drawn; y++)
                for (var x = 0; x < target.Width && !drawn; x++)
                    if (target.ReadPixel(x, y).R > 0) drawn = true;
                Check(drawn, "RendererTextEngine.Draw rendered visible pixels onto software target");
            }
        }
    }
    finally
    {
        if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
    }

    // 7. Error handling: invalid font data throws SdlException
    CheckThrows<SdlException>(() => Font.Open((ReadOnlyMemory<byte>)new byte[] { 1, 2, 3, 4 }, 16f), "Corrupt font bytes throw SdlException");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"UNHANDLED EXCEPTION: {ex}");
    return 1;
}

Check(!SdlTtf.IsInitialized && SdlTtf.InitCount == 0, "TTF uninitialized after session disposed");
Console.WriteLine($"SdlSharp.Ttf checks: {checks}, failures: {failures} ({RuntimeInformation.ProcessArchitecture}).");
return failures == 0 ? 0 : 1;

static void WriteAbiMetadata(string output)
{
    var types = typeof(SdlTtf).Assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Ttf.Native" && (t.IsPublic || t.IsNestedPublic)).ToArray();
    var sizes = new Dictionary<string, int>();
    var offsets = new Dictionary<string, int>();
    var constants = new Dictionary<string, string>();
    var functions = new List<object>();

    foreach (var type in types)
    {
        if (type.IsValueType && type.Name.StartsWith("TTF_") && !type.Name.Contains('`'))
        {
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
            if (type.IsEnum || fields.Length > 0)
                sizes[type.Name] = (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)!;
            foreach (var field in fields.Where(f => !type.IsEnum))
            {
                var dm = new DynamicMethod("Offset", typeof(int), Type.EmptyTypes, typeof(SdlTtf).Module, true);
                var il = dm.GetILGenerator();
                var local = il.DeclareLocal(type);
                il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Ldflda, field); il.Emit(OpCodes.Conv_I);
                il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Conv_I); il.Emit(OpCodes.Sub);
                il.Emit(OpCodes.Conv_I4); il.Emit(OpCodes.Ret);
                offsets[$"{type.Name}.{field.Name}"] = ((Func<int>)dm.CreateDelegate(typeof(Func<int>)))();
            }
        }
        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral))
        {
            if (field.Name.StartsWith("TTF_") && field.GetRawConstantValue() is { } val)
                constants[field.Name] = Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture)!;
        }
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            if (method.GetCustomAttribute<LibraryImportAttribute>() is { } import)
                functions.Add(new { name = import.EntryPoint ?? method.Name, result = TypeName(method.ReturnType), parameters = method.GetParameters().Select(p => TypeName(p.ParameterType)).ToArray() });
        }
    }
    File.WriteAllText(output, JsonSerializer.Serialize(new { sizes, offsets, constants, functions }, new JsonSerializerOptions { WriteIndented = true }));

    static string TypeName(Type t)
    {
        if (t.IsByRef || t.IsPointer || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ReadOnlySpan<>)))
            return TypeName(t.GetElementType() ?? t.GetGenericArguments()[0]) + "*";
        return t.Name;
    }
}

sealed class TrackingMemoryStream(byte[] buffer) : MemoryStream(buffer)
{
    public bool IsDisposed { get; private set; }
    protected override void Dispose(bool disposing) { IsDisposed = true; base.Dispose(disposing); }
}

sealed class NonSeekableReadStream(byte[] data) : Stream
{
    private int _pos;
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count)
    {
        var n = Math.Min(count, data.Length - _pos);
        Array.Copy(data, _pos, buffer, offset, n);
        _pos += n;
        return n;
    }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
