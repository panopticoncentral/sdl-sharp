using System.Text;
using SdlSharp;
using SdlSharp.Graphics;
using SdlSharp.Image;

Console.WriteLine($"SDL3 {Sdl.Version}, SDL3_image {SdlImage.Version}");

using var app = new Application(InitFlags.Video);

// 1. Rasterize an inline SVG and save/probe/reload as PNG in memory
var svgBytes = Encoding.UTF8.GetBytes(
    "<svg xmlns='http://www.w3.org/2000/svg' width='64' height='64'>" +
    "<rect width='64' height='64' rx='12' fill='#2563eb'/>" +
    "<circle cx='32' cy='32' r='18' fill='#f8fafc'/></svg>");

using var rasterized = SdlImage.LoadSizedSvg(svgBytes, 128, 128);
using var pngStream = new MemoryStream();
SdlImage.SavePng(rasterized, pngStream);

var pngBytes = pngStream.ToArray();
Console.WriteLine($"SVG rasterized to {rasterized.Width}x{rasterized.Height}; PNG size={pngBytes.Length} bytes; detected={SdlImage.DetectFormat(pngBytes)}");

// 2. Encode and stream-decode a 2-frame GIF animation in memory
using var frameA = Surface.Create(32, 32, PixelFormat.Rgba32);
using var frameB = Surface.Create(32, 32, PixelFormat.Rgba32);
frameA.Clear(1f, 0.2f, 0.2f, 1f);
frameB.Clear(0.2f, 0.8f, 0.3f, 1f);

using var gifStream = new MemoryStream();
using (var encoder = AnimationEncoder.Create(gifStream, "GIF", leaveOpen: true))
{
    encoder.AddFrame(frameA, 100);
    encoder.AddFrame(frameB, 150);
    encoder.Close();
}

gifStream.Position = 0;
using var decoder = AnimationDecoder.Create(gifStream, "GIF", leaveOpen: true);
var index = 0;
while (decoder.TryGetNextFrame(out var frame, out var duration))
{
    using (frame!)
    {
        Console.WriteLine($"GIF frame {index++}: {frame!.Width}x{frame.Height}, duration={duration}ms");
    }
}
