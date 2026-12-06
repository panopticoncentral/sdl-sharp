using System.Numerics;
using SdlSharp;
using SdlSharp.Audio;
using SdlSharp.Graphics;
using SdlSharp.Graphics.Gpu;
using SdlSharp.Input;
using SdlSharp.IO;
using N = SdlSharp.Native;

internal static unsafe class OverhaulRegressionTests
{
    public static void Run(Action<bool, string> check)
    {
        GeometryAndMath(check);
        RawEventAndAppEvents(check);
        HidAndTextEncoding(check);
        AudioAndStorageSafety(check);
        GraphicsAndEquality(check);
        GpuLifecycleAndUnwind(check);
    }

    private static void GeometryAndMath(Action<bool, string> check)
    {
        check(new FRectangle(0, 0, 0, 10).IsEmpty, "FRectangle zero width is empty");
        check(new FRectangle(0, 0, -5, 10).IsEmpty, "FRectangle negative width is empty");
        check(new FRectangle(0, 0, 10, -1).IsEmpty, "FRectangle negative height is empty");
        check(!new FRectangle(0, 0, 10, 10).IsEmpty, "FRectangle positive size is not empty");

        var rect = new FRectangle(10, 20, 30, 40);
        check(rect.Contains(new FPoint(10, 20)), "FRectangle includes top-left corner");
        check(rect.Contains(new FPoint(39.99f, 59.99f)), "FRectangle includes interior near bottom-right");
        check(!rect.Contains(new FPoint(40, 20)), "FRectangle excludes right edge (half-open)");
        check(!rect.Contains(new FPoint(10, 60)), "FRectangle excludes bottom edge (half-open)");

        var rgb = new FColor(0.25f, 0.5f, 0.75f);
        check(rgb.A == 1f, "FColor 3-arg ctor defaults alpha to 1");
        Vector4 v4 = rgb;
        FColor back4 = v4;
        check(back4 == rgb, "FColor/Vector4 implicit round-trip");
        check(FColor.White == new FColor(1f, 1f, 1f, 1f) && FColor.Clear == new FColor(0f, 0f, 0f, 0f), "FColor presets");

        var pt = new FPoint(3f, 4f);
        Vector2 v2 = pt;
        FPoint back2 = v2;
        check(back2 == pt, "FPoint/Vector2 implicit round-trip");
    }

    private static void RawEventAndAppEvents(Action<bool, string> check)
    {
        Throws<InvalidOperationException>(() => _ = default(RawEvent).ToSnapshot(), check, "default(RawEvent).ToSnapshot throws");
        check(default(RawEvent).Window == null, "default(RawEvent).Window safely returns null");
        check(default(RawEvent).Description == string.Empty, "default(RawEvent).Description safely returns empty");

        var sensorData = new SensorData();
        sensorData[0] = 1.5f;
        sensorData[5] = -2.5f;
        ReadOnlySpan<float> sensorSpan = sensorData;
        check(sensorSpan.Length == 6 && sensorSpan[0] == 1.5f && sensorSpan[5] == -2.5f, "SensorData inline array round-trip");

        SdlHints.Set(HintNames.VideoDriver, "dummy");
        SdlHints.Set(HintNames.AudioDriver, "dummy");
        using var app = new Application(InitFlags.Video | InitFlags.Events);

        Throws<ArgumentOutOfRangeException>(() => Application.PushUserEvent(EventType.Quit, 0), check, "PushUserEvent rejects non-user event types");

        EventType? observedWindowType = null;
        EventType? observedSystemType = null;
        Application.Window += e => observedWindowType = e.Type;
        Application.SystemEvent += e => observedSystemType = e.Type;

        var winEvent = new N.SDL_Event { type = (uint)EventType.WindowResized };
        winEvent.window.type = (N.SDL_EventType)EventType.WindowResized;
        winEvent.window.data1 = 640;
        winEvent.window.data2 = 480;
        N.Events.SDL_PushEvent(&winEvent);

        var sysEvent = new N.SDL_Event { type = (uint)EventType.SystemThemeChanged };
        N.Events.SDL_PushEvent(&sysEvent);

        Application.DispatchEvents();
        check(observedWindowType == EventType.WindowResized, "WindowEventArgs preserves exact EventType");
        check(observedSystemType == EventType.SystemThemeChanged, "SystemEvent dispatches system/theme events");

        check(!Application.WaitDispatchEvent(out var gotQuit, 0) && !gotQuit, "WaitDispatchEvent(0) returns false when queue is empty");

        var kbState = Keyboard.GetState();
        check(kbState.Length > 0, "Keyboard.GetState returns active key state span");

        var buttons = Mouse.GetState(out _, out _);
        check(Mouse.IsButtonPressed(buttons, MouseButton.Left) == ((buttons & MouseButtonMask.Left) != 0), "MouseButtonMask consistency");
    }

    private static void HidAndTextEncoding(Action<bool, string> check)
    {
        // Verify lenient HID text decoding replaces malformed surrogate pairs instead of throwing.
        ushort[] badUtf16 = [0x0041, 0xD800, 0x0042, 0x0000];
        fixed (ushort* p = badUtf16)
        {
            var decoded = HidText.Decode(p, 2);
            check(decoded == "A\uFFFDB", "HidText.Decode replaces malformed UTF-16 code units");
        }
        uint[] badUtf32 = [0x0041, 0x00110000, 0x0042, 0x0000];
        fixed (uint* p = badUtf32)
        {
            var decoded = HidText.Decode(p, 4);
            check(decoded == "A\uFFFDB", "HidText.Decode replaces out-of-range UTF-32 scalars");
        }

        // Verify padded HID Write/SendFeatureReport counts (> buffer.Length) succeed (Windows hidapi behavior).
        using var hid = new HidApi();
        var native = new PaddedWriteHid();
        using var device = new HidDevice((N.SDL_hid_device*)0x51900001, hid.Lifetime, native);
        check(device.Write([0, 1, 2]) == 64, "HidDevice.Write accepts Windows-padded report count > buffer.Length");
        check(device.SendFeatureReport([7, 8]) == 64, "HidDevice.SendFeatureReport accepts Windows-padded report count > buffer.Length");
        var desc = device.GetReportDescriptor();
        check(desc.Length == 3 && desc[0] == 0x05, "HidDevice.GetReportDescriptor() returns exact descriptor bytes");
    }

    private static void AudioAndStorageSafety(Action<bool, string> check)
    {
        SdlHints.Set(HintNames.AudioDriver, "dummy");
        using var app = new Application(InitFlags.Audio);

        var spec = new AudioSpec(AudioFormat.F32, 1, 48000);
        using (var stream = AudioStream.Create(spec, spec))
        {
            // Empty span guards must be safe no-ops without passing null pointers to SDL.
            stream.PutData(ReadOnlySpan<byte>.Empty);
            stream.PutData<float>(ReadOnlySpan<float>.Empty);
            check(stream.GetData(Span<byte>.Empty) == 0, "AudioStream.GetData empty span returns 0");
            check(stream.GetData<float>(Span<float>.Empty) == 0, "AudioStream.GetData<float> empty span returns 0");

            float[] samples = [0.25f, -0.5f, 0.75f, 1.0f];
            stream.PutData<float>(samples);
            float[] readBack = new float[4];
            var read = stream.GetData<float>(readBack);
            check(read == 4 && readBack.SequenceEqual(samples), "AudioStream typed PutData<float>/GetData<float> round-trip");

            Throws<ArgumentException>(() => stream.SetInputChannelMap(Array.Empty<int>()), check, "Empty input channel map array rejected");
            Throws<ArgumentException>(() => stream.SetOutputChannelMap(Array.Empty<int>()), check, "Empty output channel map array rejected");
            stream.ResetInputChannelMap();
            stream.ResetOutputChannelMap();

            // Value equality across wrappers for the same native handle.
            using var alias = new AudioStream(stream.Handle, ownsHandle: false);
            check(stream.Equals(alias) && stream == alias && stream.GetHashCode() == alias.GetHashCode(), "AudioStream value equality");
        }

        // AudioSamples empty span guards.
        AudioSamples.Mix(Span<byte>.Empty, ReadOnlySpan<byte>.Empty, AudioFormat.F32, 1.0f);
        AudioSamples.Mix<float>(Span<float>.Empty, ReadOnlySpan<float>.Empty, AudioFormat.F32, 1.0f);
        check(AudioSamples.Convert(spec, ReadOnlySpan<byte>.Empty, spec).Length == 0, "AudioSamples.Convert empty input returns empty array");

        // StorageBackend.Dispose allows disposing nested SDL resources via CallbackErrors.SuspendForClose().
        using var backend = new ClosingResourceBackend();
        using (var container = StorageContainer.Open(backend))
        {
            container.WriteAllText("hello.txt", "world");
            check(container.ReadAllText("hello.txt") == "world", "StorageContainer ReadAllText/WriteAllText round-trip");
            // Still blocked inside ordinary storage callbacks!
            var oneByte = new byte[1];
            Throws<InvalidOperationException>(() => container.ReadFile("trigger-dispose", oneByte), check, "Storage callback still blocks disposing SDL resources");
        }
        check(backend.ClosedNestedPalette, "StorageBackend.Close permits disposing nested SDL resources");
    }

    private static void GraphicsAndEquality(Action<bool, string> check)
    {
        SdlHints.Set(HintNames.VideoDriver, "dummy");
        using var app = new Application(InitFlags.Video);

        using var window = Window.Create("equality", 32, 32, WindowFlags.Hidden);
        using var renderer = Renderer.Create(window);

        // Viewport getter returns null when unset, Rectangle when set.
        check(renderer.Viewport == null, "Renderer.Viewport returns null when unset");
        renderer.Viewport = new Rectangle(2, 3, 10, 12);
        check(renderer.Viewport == new Rectangle(2, 3, 10, 12), "Renderer.Viewport returns configured rectangle");
        renderer.Viewport = null;
        check(renderer.Viewport == null, "Renderer.Viewport resets back to null");

        // RenderGeometry index bounds validation.
        Vertex[] verts = [new(new(0, 0), FColor.White, default), new(new(10, 0), FColor.White, default), new(new(0, 10), FColor.White, default)];
        Throws<ArgumentOutOfRangeException>(() => renderer.RenderGeometry(null, verts, [0, 1, 3]), check, "RenderGeometry rejects out-of-range index");
        Throws<ArgumentOutOfRangeException>(() => renderer.RenderGeometry(null, verts, [0, -1, 2]), check, "RenderGeometry rejects negative index");
        renderer.RenderGeometry(null, verts);

        // RenderGeometryRaw stride == 0 broadcasts a single constant color across all vertices.
        renderer.RenderGeometryRaw(null, [0f, 0f, 10f, 0f, 0f, 10f], 8, [FColor.White], 0, [], 0, 3, []);
        check(true, "RenderGeometryRaw stride-0 color broadcast accepted");

        // Surface.Blit unified signature + LoadBmp/LoadPng from ReadOnlySpan<byte>.
        using var src = Surface.Create(4, 4, PixelFormat.Rgba32);
        using var dst = Surface.Create(4, 4, PixelFormat.Rgba32);
        src.WritePixel(1, 1, new Color(10, 20, 30, 255));
        src.Blit(dst);
        check(dst.ReadPixel(1, 1).R == 10 && dst.ReadPixel(1, 1).G == 20, "Surface.Blit(destination) copies pixels");

        using var bmpMem = new MemoryStream();
        src.SaveBmp(bmpMem);
        using var fromBmpBytes = Surface.LoadBmp(bmpMem.ToArray());
        check(fromBmpBytes.Width == 4 && fromBmpBytes.ReadPixel(1, 1).R == 10, "Surface.LoadBmp(ReadOnlySpan<byte>) round-trip");

        using var pngMem = new MemoryStream();
        src.SavePng(pngMem);
        using var fromPngBytes = Surface.LoadPng(pngMem.ToArray());
        check(fromPngBytes.Width == 4 && fromPngBytes.ReadPixel(1, 1).B == 30, "Surface.LoadPng(ReadOnlySpan<byte>) round-trip");

        // Value equality & ObjectDisposedException object name check.
        using var p1 = new Palette(2);
        using var pAlias = new Palette(p1.Handle, ownsHandle: false);
        check(p1 == pAlias && p1.Equals(pAlias) && p1.GetHashCode() == pAlias.GetHashCode(), "Palette value equality");
        p1.Dispose();
        try
        {
            _ = pAlias.Count;
            check(false, "Disposed palette alias must throw");
        }
        catch (ObjectDisposedException ex)
        {
            check(ex.ObjectName != typeof(string).FullName, $"ObjectDisposedException reports real type name (got '{ex.ObjectName}')");
        }
    }

    private static void GpuLifecycleAndUnwind(Action<bool, string> check)
    {
        // Strict child GPU resource ownership enforcement on GpuDevice.Dispose().
        var device = new GpuDevice((N.SDL_GPUDevice*)0x910001);
        var buffer = new GpuBuffer(device, (N.SDL_GPUBuffer*)0x910002);
        var sampler = new GpuSampler(device, (N.SDL_GPUSampler*)0x910003);
        Throws<InvalidOperationException>(device.Dispose, check, "GpuDevice.Dispose rejects live owned GpuBuffer and GpuSampler");
        buffer.Lifetime.Invalidate();
        buffer.Dispose();
        Throws<InvalidOperationException>(device.Dispose, check, "GpuDevice.Dispose still rejects remaining live GpuSampler");
        sampler.Lifetime.Invalidate();
        sampler.Dispose();

        // GpuCommandBuffer active pass + swapchain texture lifecycle cleanup.
        var cmd = new GpuCommandBuffer(device, (N.SDL_GPUCommandBuffer*)0x910004);
        var fakePass = new object();
        cmd.BeginPass(fakePass);
        var swapTexture = new GpuTexture(device, (N.SDL_GPUTexture*)0x910005, ownsHandle: false, parent: cmd.Lifetime) { OwnerCommand = cmd };
        cmd.Complete();
        cmd.Dispose();
        Throws<ObjectDisposedException>(() => _ = swapTexture.NativeHandle, check, "Swapchain texture invalidated after command completion");
        swapTexture.Dispose();

        // Value equality across wrappers for the same GPU device handle.
        using var devAlias = new GpuDevice((N.SDL_GPUDevice*)0x910001, ownsHandle: false);
        check(device == devAlias && device.Equals(devAlias) && device.GetHashCode() == devAlias.GetHashCode(), "GpuDevice value equality");

        device.Lifetime.Invalidate();
        device.Dispose();
    }

    private sealed class PaddedWriteHid : HidDeviceApi
    {
        internal override int Write(N.SDL_hid_device* device, byte* data, nuint length) => 64;
        internal override int SendFeatureReport(N.SDL_hid_device* device, byte* data, nuint length) => 64;
        internal override int GetReportDescriptor(N.SDL_hid_device* device, byte* buf, nuint bufSize)
        {
            if (bufSize < 3) return -1;
            buf[0] = 0x05; buf[1] = 0x01; buf[2] = 0x09;
            return 3;
        }
        internal override int Close(N.SDL_hid_device* device) => 0;
    }

    private sealed class ClosingResourceBackend : StorageBackend
    {
        private readonly Dictionary<string, byte[]> _files = new(StringComparer.Ordinal);
        private readonly Palette _nested = new(2);
        internal bool ClosedNestedPalette { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _nested.Dispose();
                ClosedNestedPalette = true;
            }
        }

        public override bool IsReady => true;
        public override StoragePathInfo GetPathInfo(string path)
        {
            if (_files.TryGetValue(path, out var data))
                return new StoragePathInfo(StoragePathType.File, (ulong)data.Length, null, null, null);
            if (path == "trigger-dispose")
                return new StoragePathInfo(StoragePathType.File, 1, null, null, null);
            return new StoragePathInfo(StoragePathType.None, 0, null, null, null);
        }

        public override void ReadFile(string path, Span<byte> destination)
        {
            if (path == "trigger-dispose")
            {
                _nested.Dispose();
                return;
            }
            if (!_files.TryGetValue(path, out var data) || data.Length != destination.Length)
                throw new FileNotFoundException(path);
            data.CopyTo(destination);
        }

        public override void WriteFile(string path, ReadOnlySpan<byte> source)
        {
            _files[path] = source.ToArray();
        }
    }

    private static void Throws<T>(Action action, Action<bool, string> check, string message) where T : Exception
    {
        try { action(); check(false, $"{message} (did not throw {typeof(T).Name})"); }
        catch (T) { check(true, message); }
        catch (Exception ex) { check(false, $"{message} (threw {ex.GetType().Name} instead of {typeof(T).Name})"); }
    }
}
