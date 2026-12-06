using System.Numerics;
using System.Runtime.InteropServices;

using SdlSharp.Native;

namespace SdlSharp.Graphics;

/// <summary>
/// A point using floating point coordinates.
/// </summary>
[StructLayout(LayoutKind.Sequential)] // Layout must match SDL_FPoint (x, y floats): spans of this type are reinterpret-cast to SDL_FPoint*.
public readonly record struct FPoint(float X, float Y)
{
    /// <summary>
    /// A point at the origin (0, 0).
    /// </summary>
    public static readonly FPoint Zero = new(0f, 0f);

    /// <summary>Converts to a <see cref="Vector2"/>.</summary>
    public static implicit operator Vector2(FPoint p) => new(p.X, p.Y);
    /// <summary>Converts from a <see cref="Vector2"/>.</summary>
    public static implicit operator FPoint(Vector2 v) => new(v.X, v.Y);

    internal SDL_FPoint ToNative() => new() { x = X, y = Y };

    internal static FPoint FromNative(SDL_FPoint p) => new(p.x, p.y);
}
