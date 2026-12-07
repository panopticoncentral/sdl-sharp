using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using SdlSharp;
using SdlSharp.Graphics;
using SdlSharp.Image;
using SdlSharp.Image.Native;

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

// 1. Export & P/Invoke attribute verification
var assembly = typeof(SdlImage).Assembly;
var arch = RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();
var nativePath = OperatingSystem.IsLinux()
    ? "libSDL3_image.so.0"
    : Path.Combine(AppContext.BaseDirectory, "runtimes", $"{(OperatingSystem.IsMacOS() ? "osx" : "win")}-{arch}", "native", OperatingSystem.IsMacOS() ? "libSDL3_image.dylib" : "SDL3_image.dll");
var library = NativeLibrary.Load(nativePath);
var exports = new HashSet<string>();
foreach (var type in assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Image.Native"))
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
Check(exports.Count == 102, $"Expected 102 IMG_* exports, bound {exports.Count}");
Check(SdlImage.Version == new Version(3, 4, 8), $"Expected SDL3_image 3.4.8, got {SdlImage.Version}");

using var app = new Application(InitFlags.Video);

var tempDir = Path.Combine(Path.GetTempPath(), $"sdlsharp-image-tests-{Guid.NewGuid():N}");
Directory.CreateDirectory(tempDir);
try
{
    // Helper to create a 16x16 test surface with known pixel pattern
    static Surface CreateTestSurface(byte r, byte g, byte b)
    {
        var s = Surface.Create(16, 16, PixelFormat.Rgba32);
        s.Clear(r / 255f, g / 255f, b / 255f, 1f);
        s.WritePixel(0, 0, new Color(10, 20, 30, 255));
        s.WritePixel(15, 15, new Color(200, 150, 100, 255));
        return s;
    }

    // 2. Save & Load round-trips (PNG, BMP, TGA, JPG, GIF, ICO, CUR)
    using (var src = CreateTestSurface(64, 128, 192))
    {
        // PNG via file, seekable stream, non-seekable stream, span, typed format
        var pngPath = Path.Combine(tempDir, "test.png");
        SdlImage.SavePng(src, pngPath);
        using (var loaded = SdlImage.LoadSurface(pngPath))
        {
            Check(loaded.Width == 16 && loaded.Height == 16, "PNG file dimensions match");
            var px = loaded.ReadPixel(0, 0);
            Check(px.R == 10 && px.G == 20 && px.B == 30 && px.A == 255, $"PNG pixel(0,0) match, got {px}");
        }

        using var pngMs = new MemoryStream();
        SdlImage.SavePng(src, pngMs);
        var pngBytes = pngMs.ToArray();
        Check(pngBytes.Length > 0, "PNG stream non-empty");
        Check(SdlImage.IsFormat(pngBytes, ImageFormat.Png), "IsFormat(PNG) true for PNG");
        Check(!SdlImage.IsFormat(pngBytes, ImageFormat.Bmp), "IsFormat(BMP) false for PNG");
        Check(SdlImage.DetectFormat(pngBytes) == ImageFormat.Png, "DetectFormat detects PNG");

        pngMs.Position = 0;
        Check(SdlImage.IsFormat(pngMs, ImageFormat.Png), "IsFormat(Stream, PNG) true");
        Check(pngMs.Position == 0, "IsFormat preserves seekable stream position");

        using (var loadedStream = SdlImage.LoadSurface(pngMs))
            Check(loadedStream.Width == 16 && loadedStream.Height == 16, "PNG LoadSurface(Stream) dimensions");

        using (var nonSeekRead = new NonSeekableReadStream(pngBytes))
        using (var loadedNonSeek = SdlImage.LoadSurface(nonSeekRead, "PNG"))
            Check(loadedNonSeek.Width == 16 && loadedNonSeek.Height == 16, "PNG LoadSurface(non-seekable, typed)");

        using (var loadedTyped = SdlImage.LoadSurface(pngBytes, ImageFormat.Png))
            Check(loadedTyped.Width == 16 && loadedTyped.Height == 16, "PNG LoadSurface(ImageFormat.Png)");

        // Generic Save + SaveImage extension
        var genericPath = Path.Combine(tempDir, "generic.bmp");
        src.SaveImage(genericPath);
        using (var bmpLoaded = SdlImage.LoadSurface(genericPath))
            Check(bmpLoaded.Width == 16 && bmpLoaded.Height == 16, "Generic SaveImage(BMP) round-trip");

        // Non-seekable write stream
        using var backing = new MemoryStream();
        using (var nonSeekWrite = new NonSeekableWriteStream(backing))
            src.SaveImage(nonSeekWrite, "PNG");
        Check(SdlImage.IsFormat(backing.ToArray(), ImageFormat.Png), "Non-seekable SaveImage(Stream, PNG)");

        // BMP, TGA, JPG, GIF, ICO, CUR stream saves & reloads
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveBmp(src, ms);
            Check(SdlImage.IsFormat(ms.ToArray(), ImageFormat.Bmp), "SaveBmp stream");
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Bmp);
            Check(s2.Width == 16, "LoadSurface(Bmp)");
        }
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveTga(src, ms);
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Tga);
            Check(s2.Width == 16, "LoadSurface(Tga)");
        }
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveJpg(src, ms, quality: 85);
            Check(SdlImage.IsFormat(ms.ToArray(), ImageFormat.Jpg), "SaveJpg stream");
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Jpg);
            Check(s2.Width == 16, "LoadSurface(Jpg)");
        }
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveGif(src, ms);
            Check(SdlImage.IsFormat(ms.ToArray(), ImageFormat.Gif), "SaveGif stream");
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Gif);
            Check(s2.Width == 16, "LoadSurface(Gif)");
        }
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveIco(src, ms);
            Check(SdlImage.IsFormat(ms.ToArray(), ImageFormat.Ico), "SaveIco stream");
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Ico);
            Check(s2.Width == 16, "LoadSurface(Ico)");
        }
        using (var ms = new MemoryStream())
        {
            SdlImage.SaveCur(src, ms);
            Check(SdlImage.IsFormat(ms.ToArray(), ImageFormat.Cur), "SaveCur stream");
            using var s2 = SdlImage.LoadSurface(ms.ToArray(), ImageFormat.Cur);
            Check(s2.Width == 16, "LoadSurface(Cur)");
        }
    }

    // 3. Inline SVG & XPM loading
    var svgBytes = Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' width='32' height='24'><rect width='32' height='24' fill='#ff0000'/></svg>");
    Check(SdlImage.IsFormat(svgBytes, ImageFormat.Svg), "IsFormat(SVG)");
    using (var svg = SdlImage.LoadSurface(svgBytes, ImageFormat.Svg))
        Check(svg.Width == 32 && svg.Height == 24, $"SVG dimensions 32x24, got {svg.Width}x{svg.Height}");
    using (var sizedSvg = SdlImage.LoadSizedSvg(svgBytes, 64, 48))
        Check(sizedSvg.Width == 64 && sizedSvg.Height == 48, $"Sized SVG dimensions 64x48, got {sizedSvg.Width}x{sizedSvg.Height}");

    string[] xpm =
    [
        "4 4 2 1",
        "  c #000000",
        "X c #FF0000",
        "X  X",
        " XX ",
        " XX ",
        "X  X"
    ];
    using (var xpmSurf = SdlImage.ReadXpmFromArray(xpm))
        Check(xpmSurf.Width == 4 && xpmSurf.Height == 4, "ReadXpmFromArray dimensions");
    using (var xpmRgb = SdlImage.ReadXpmFromArray(xpm, rgb888: true))
        Check(xpmRgb.Width == 4 && xpmRgb.Height == 4, "ReadXpmFromArrayToRGB888 dimensions");

    // 4. AnimationEncoder + Animation + AnimationDecoder round-trip (GIF & APNG)
    using var frame1 = CreateTestSurface(255, 0, 0);
    using var frame2 = CreateTestSurface(0, 255, 0);

    var gifAnimPath = Path.Combine(tempDir, "anim.gif");
    using (var enc = AnimationEncoder.Create(gifAnimPath))
    {
        enc.AddFrame(frame1, 100);
        enc.AddFrame(frame2, 150);
        enc.Close();
        CheckThrows<ObjectDisposedException>(() => enc.AddFrame(frame1, 50), "AnimationEncoder use-after-close");
    }

    using (var anim = Animation.Load(gifAnimPath))
    {
        Check(anim.Width == 16 && anim.Height == 16, "Animation GIF dimensions");
        Check(anim.FrameCount == 2, $"Animation GIF frame count == 2, got {anim.FrameCount}");
        var delays = anim.GetDelaysMilliseconds();
        Check(delays.Length == 2 && delays[0] == 100 && delays[1] == 150, $"Animation delays [100,150], got [{string.Join(',', delays)}]");
        var borrowedFrame = anim.GetFrame(0);
        Check(borrowedFrame.Width == 16, "Borrowed animation frame readable");
        // Disposing a borrowed view does not destroy the animation
        borrowedFrame.Dispose();
        Check(anim.GetFrame(1).Width == 16, "Animation still valid after borrowed frame view disposed");

        // Save animation to GIF stream & reload
        using var gifMs = new MemoryStream();
        anim.Save(gifMs, AnimationFormat.Gif);
        using var gifAnim = Animation.Load(gifMs.ToArray(), AnimationFormat.Gif);
        Check(gifAnim.FrameCount == 2 && gifAnim.Width == 16, "Animation GIF stream round-trip");

        // Dispose animation invalidates borrowed frame views
        var frameBeforeDispose = anim.GetFrame(0);
        anim.Dispose();
        CheckThrows<ObjectDisposedException>(() => _ = frameBeforeDispose.Width, "Borrowed animation frame invalidated on Animation.Dispose");
        CheckThrows<ObjectDisposedException>(() => _ = anim.FrameCount, "Animation use-after-dispose");
    }

    // Streaming AnimationEncoder to Stream (testing leaveOpen) + AnimationDecoder (path, stream, memory, properties)
    using var encodedGifStream = new TrackingMemoryStream();
    using (var enc = AnimationEncoder.Create(encodedGifStream, "GIF", leaveOpen: true))
    {
        enc.AddFrame(frame1, 80);
        enc.AddFrame(frame2, 120);
        enc.Close();
    }
    Check(!encodedGifStream.IsDisposed, "AnimationEncoder leaveOpen=true keeps stream open");
    var encodedGifBytes = encodedGifStream.ToArray();
    Check(encodedGifBytes.Length > 0, "Stream-encoded GIF non-empty");

    // Verify AnimationDecoder with leaveOpen=false actually closes stream on Dispose
    var closingStream = new TrackingMemoryStream(encodedGifBytes);
    using (var dec = AnimationDecoder.Create(closingStream, "GIF", leaveOpen: false))
    {
        Check(dec.Status == AnimationDecoderStatus.Ok, $"Initial decoder status Ok, got {dec.Status}");
        using (var props = dec.Properties)
        {
            props.SetNumber("test.marker", 42);
            Check(props.GetNumber("test.marker") == 42, "Decoder properties accessible");
        }

        int count = 0;
        while (dec.TryGetNextFrame(out var f, out var dur))
        {
            using (f!)
            {
                Check(f!.Width == 16 && f.Height == 16, $"Decoded frame {count} dimensions");
                Check(dur > 0, $"Decoded frame {count} duration > 0");
            }
            count++;
        }
        Check(count == 2, $"Streaming AnimationDecoder decoded 2 frames, got {count}");
        Check(dec.Status == AnimationDecoderStatus.Complete, $"Decoder status Complete, got {dec.Status}");

        dec.Reset();
        Check(dec.TryGetNextFrame(out var firstAgain, out _), "AnimationDecoder Reset yields frame 0 again");
        firstAgain?.Dispose();
        dec.Close();
    }
    Check(closingStream.IsDisposed, "AnimationDecoder leaveOpen=false disposes stream");

    // AnimationDecoder from ReadOnlyMemory<byte> + PropertyGroup
    using (var decMem = AnimationDecoder.Create((ReadOnlyMemory<byte>)encodedGifBytes, "GIF"))
    {
        Check(decMem.TryGetNextFrame(out var f, out _), "AnimationDecoder(ReadOnlyMemory) yields frame");
        f?.Dispose();
    }
    using (var props = new PropertyGroup())
    {
        props.SetString(AnimationDecoder.PropCreateFilename, gifAnimPath);
        using var decProps = AnimationDecoder.Create(props);
        Check(decProps.TryGetNextFrame(out var f, out _), "AnimationDecoder(PropertyGroup) yields frame");
        f?.Dispose();
    }

    // 5. 2D Renderer Texture loading + parent invalidation
    using (var renderTarget = Surface.Create(64, 64, PixelFormat.Rgba8888))
    {
        var renderer = Renderer.CreateSoftware(renderTarget);
        using var pngMs = new MemoryStream();
        using (var src = CreateTestSurface(20, 40, 60)) SdlImage.SavePng(src, pngMs);
        var pngBytes = pngMs.ToArray();

        var tex1 = renderer.LoadTexture(pngBytes, "PNG");
        Check(tex1.Width == 16 && tex1.Height == 16, "Renderer.LoadTexture(span) dimensions");
        tex1.Dispose();

        pngMs.Position = 0;
        var tex2 = SdlImage.LoadTexture(renderer, pngMs);
        Check(tex2.Width == 16 && tex2.Height == 16, "SdlImage.LoadTexture(stream) dimensions");

        // Disposing renderer invalidates its texture
        renderer.Dispose();
        CheckThrows<ObjectDisposedException>(() => _ = tex2.Width, "Texture invalidated on Renderer.Dispose");
    }

    // 6. Error handling & stream exception propagation
    CheckThrows<SdlException>(() => SdlImage.LoadSurface(new byte[] { 1, 2, 3, 4 }), "Corrupt image data throws SdlException");
    CheckThrows<InvalidDataException>(() => SdlImage.LoadSurface(new ThrowingReadStream()), "Managed IO exception propagates from LoadSurface");
    CheckThrows<InvalidDataException>(() =>
    {
        using var s = CreateTestSurface(1, 2, 3);
        SdlImage.SavePng(s, new ThrowingWriteStream());
    }, "Managed IO exception propagates from SavePng");
}
finally
{
    if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
}

Console.WriteLine($"SdlSharp.Image checks: {checks}, failures: {failures} ({RuntimeInformation.ProcessArchitecture}).");
return failures == 0 ? 0 : 1;

static void WriteAbiMetadata(string output)
{
    var types = typeof(SdlImage).Assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Image.Native" && (t.IsPublic || t.IsNestedPublic)).ToArray();
    var sizes = new Dictionary<string, int>();
    var offsets = new Dictionary<string, int>();
    var constants = new Dictionary<string, string>();
    var functions = new List<object>();

    foreach (var type in types)
    {
        if (type.IsValueType && type.Name.StartsWith("IMG_") && !type.Name.Contains('`'))
        {
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
            if (type.IsEnum || fields.Length > 0)
                sizes[type.Name] = (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)!;
            foreach (var field in fields.Where(f => !type.IsEnum))
            {
                var dm = new DynamicMethod("Offset", typeof(int), Type.EmptyTypes, typeof(SdlImage).Module, true);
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
            if (field.Name.StartsWith("IMG_") && field.GetRawConstantValue() is { } val)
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

sealed class NonSeekableWriteStream(Stream inner) : Stream
{
    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() => inner.Flush();
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => inner.Write(buffer, offset, count);
}

sealed class TrackingMemoryStream : MemoryStream
{
    public bool IsDisposed { get; private set; }
    public TrackingMemoryStream() { }
    public TrackingMemoryStream(byte[] buffer) : base(buffer) { }
    protected override void Dispose(bool disposing) { IsDisposed = true; base.Dispose(disposing); }
}

sealed class ThrowingReadStream : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => 16;
    public override long Position { get; set; }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new InvalidDataException("boom-read");
    public override long Seek(long offset, SeekOrigin origin) => 0;
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

sealed class ThrowingWriteStream : Stream
{
    public override bool CanRead => false;
    public override bool CanSeek => true;
    public override bool CanWrite => true;
    public override long Length => 0;
    public override long Position { get; set; }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => 0;
    public override void SetLength(long value) { }
    public override void Write(byte[] buffer, int offset, int count) => throw new InvalidDataException("boom-write");
}
