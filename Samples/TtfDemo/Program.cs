using SdlSharp;
using SdlSharp.Graphics;
using SdlSharp.Ttf;

using var app = new Application(InitFlags.Video);
using var ttf = SdlTtf.Init();

Console.WriteLine($"SDL3 {Sdl.Version}, SDL3_ttf {SdlTtf.Version} (FreeType {SdlTtf.FreeTypeVersion}, HarfBuzz {SdlTtf.HarfBuzzVersion})");

using var fontStream = typeof(Program).Assembly.GetManifestResourceStream("ProggyClean.ttf")!;
using var font = Font.Open(fontStream, 24f, leaveOpen: true);
Console.WriteLine($"Loaded font: {font.FamilyName} ({font.StyleName}), height={font.Height}px, ascent={font.Ascent}px");

// Measure, lay out, and render text via SurfaceTextEngine
using var engine = SurfaceTextEngine.Create();
using var text = engine.CreateText(font, "Hello from SDL3_ttf!\nManaged .NET 10 bindings.");
text.Color = new Color(240, 248, 255, 255);
text.Update();

Console.WriteLine($"Layout size: {text.Size.W}x{text.Size.H} across {text.LineCount} lines");
var firstCluster = text.GetSubString(0);
Console.WriteLine($"First cluster: offset={firstCluster.Offset}, len={firstCluster.Length}, rect={firstCluster.Rect}");

using var canvas = Surface.Create(text.Size.W + 16, text.Size.H + 16, PixelFormat.Rgba32);
canvas.Clear(0.08f, 0.1f, 0.14f, 1f);
engine.Draw(text, 8, 8, canvas);
Console.WriteLine($"Rendered onto {canvas.Width}x{canvas.Height} surface.");
