using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.Ttf.Native.Ttf;

namespace SdlSharp.Ttf;

/// <summary>
/// High-level entry points for SDL3_ttf: version queries, initialization session management,
/// and OpenType/ISO 15924 script tag helpers.
/// </summary>
public static unsafe class SdlTtf
{
    /// <summary>Gets the linked version of SDL3_ttf.</summary>
    public static System.Version Version
    {
        get
        {
            var v = TTF_Version();
            return new System.Version(v / 1000000, v / 1000 % 1000, v % 1000);
        }
    }

    /// <summary>Gets the FreeType library version linked into SDL3_ttf (call after initializing SDL3_ttf via <see cref="Init"/>).</summary>
    public static System.Version FreeTypeVersion
    {
        get
        {
            int major = 0, minor = 0, patch = 0;
            TTF_GetFreeTypeVersion(&major, &minor, &patch);
            return new System.Version(major, minor, patch);
        }
    }

    /// <summary>Gets the HarfBuzz library version linked into SDL3_ttf (0.0.0 if built without HarfBuzz).</summary>
    public static System.Version HarfBuzzVersion
    {
        get
        {
            int major = 0, minor = 0, patch = 0;
            TTF_GetHarfBuzzVersion(&major, &minor, &patch);
            return new System.Version(major, minor, patch);
        }
    }

    /// <summary>Gets the current SDL3_ttf initialization reference count.</summary>
    public static int InitCount => TTF_WasInit();

    /// <summary>Gets whether SDL3_ttf is currently initialized.</summary>
    public static bool IsInitialized => TTF_WasInit() > 0;

    /// <summary>Initializes SDL3_ttf and returns a disposable <see cref="TtfSession"/> that calls <c>TTF_Quit</c> on disposal.</summary>
    public static TtfSession Init() => new();

    /// <summary>Converts a 4-character OpenType/ISO 15924 script string (e.g. "Latn") into a 32-bit tag.</summary>
    public static uint StringToTag(string tag)
    {
        using var utf8 = Utf8Scratch.Require(tag, stackalloc byte[16], nameof(tag));
        return TTF_StringToTag(utf8.Span);
    }

    /// <summary>Converts a 32-bit OpenType/ISO 15924 script tag back into its string representation.</summary>
    public static string TagToString(uint tag)
    {
        byte* buffer = stackalloc byte[8];
        TTF_TagToString(tag, buffer, 8);
        return Marshal.PtrToStringUTF8((nint)buffer) ?? string.Empty;
    }

    /// <summary>Gets the ISO 15924 script tag associated with a Unicode codepoint.</summary>
    public static uint GetGlyphScript(uint codepoint) => TTF_GetGlyphScript(codepoint);
}

/// <summary>
/// Owns a paired <c>TTF_Init</c>/<c>TTF_Quit</c> initialization reference.
/// Dispose all <see cref="Font"/>, <see cref="TextEngine"/>, and <see cref="TtfText"/> instances before disposing the final session.
/// </summary>
public sealed class TtfSession : IDisposable
{
    private int _disposed;

    /// <summary>Initializes SDL3_ttf, incrementing its internal initialization reference count.</summary>
    public TtfSession()
    {
        Check(TTF_Init());
    }

    /// <summary>Releases this initialization reference once via <c>TTF_Quit</c>.</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            CallbackErrors.EnsureOutsideCallback();
            TTF_Quit();
        }
    }
}
