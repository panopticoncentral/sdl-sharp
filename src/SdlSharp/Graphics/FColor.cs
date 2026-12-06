using System.Numerics;
using System.Runtime.InteropServices;

using SdlSharp.Native;

namespace SdlSharp.Graphics;

/// <summary>
/// A color with floating point RGBA components.
/// </summary>
[StructLayout(LayoutKind.Sequential)] // Layout must match SDL_FColor (r, g, b, a floats): spans of this type are reinterpret-cast to SDL_FColor*.
public readonly record struct FColor(float R, float G, float B, float A)
{
    /// <summary>Creates a fully opaque floating-point color.</summary>
    public FColor(float r, float g, float b) : this(r, g, b, Opaque) { }

    /// <summary>Black (0, 0, 0, 1).</summary>
    public static readonly FColor Black = new(0f, 0f, 0f, 1f);
    /// <summary>White (1, 1, 1, 1).</summary>
    public static readonly FColor White = new(1f, 1f, 1f, 1f);
    /// <summary>Red (1, 0, 0, 1).</summary>
    public static readonly FColor Red = new(1f, 0f, 0f, 1f);
    /// <summary>Green (0, 1, 0, 1).</summary>
    public static readonly FColor Green = new(0f, 1f, 0f, 1f);
    /// <summary>Blue (0, 0, 1, 1).</summary>
    public static readonly FColor Blue = new(0f, 0f, 1f, 1f);
    /// <summary>Transparent black (0, 0, 0, 0).</summary>
    public static readonly FColor Clear = new(0f, 0f, 0f, 0f);

    /// <summary>A fully opaque alpha value (1.0f).</summary>
    public const float Opaque = Native.Pixels.SDL_ALPHA_OPAQUE_FLOAT;
    /// <summary>A fully transparent alpha value (0.0f).</summary>
    public const float Transparent = Native.Pixels.SDL_ALPHA_TRANSPARENT_FLOAT;

    /// <summary>Converts to a <see cref="Vector4"/>.</summary>
    public static implicit operator Vector4(FColor c) => new(c.R, c.G, c.B, c.A);
    /// <summary>Converts from a <see cref="Vector4"/>.</summary>
    public static implicit operator FColor(Vector4 v) => new(v.X, v.Y, v.Z, v.W);

    internal SDL_FColor ToNative() => new() { r = R, g = G, b = B, a = A };

    internal static FColor FromNative(SDL_FColor c) => new(c.r, c.g, c.b, c.a);
}
