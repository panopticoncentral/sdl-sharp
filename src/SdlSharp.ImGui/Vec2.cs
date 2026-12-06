using System.Runtime.InteropServices;
using SdlSharp.Graphics;

namespace SdlSharp.ImGui;

/// <summary>
/// A 2D float vector used by ImGui draw APIs. Layout-compatible with ImVec2.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vec2(float X, float Y)
{
    /// <summary>The zero vector (0, 0).</summary>
    public static Vec2 Zero => default;

    /// <summary>The unit vector (1, 1).</summary>
    public static Vec2 One => new(1f, 1f);

    /// <summary>Converts to the BCL vector type.</summary>
    public static implicit operator System.Numerics.Vector2(Vec2 value) => new(value.X, value.Y);

    /// <summary>Converts from the BCL vector type.</summary>
    public static implicit operator Vec2(System.Numerics.Vector2 value) => new(value.X, value.Y);

    /// <summary>Converts to an SDL floating-point point.</summary>
    public static implicit operator FPoint(Vec2 value) => new(value.X, value.Y);

    /// <summary>Converts from an SDL floating-point point.</summary>
    public static implicit operator Vec2(FPoint value) => new(value.X, value.Y);

    /// <summary>Adds two vectors component-wise.</summary>
    public static Vec2 operator +(Vec2 left, Vec2 right) => new(left.X + right.X, left.Y + right.Y);

    /// <summary>Subtracts two vectors component-wise.</summary>
    public static Vec2 operator -(Vec2 left, Vec2 right) => new(left.X - right.X, left.Y - right.Y);

    /// <summary>Negates a vector component-wise.</summary>
    public static Vec2 operator -(Vec2 value) => new(-value.X, -value.Y);

    /// <summary>Multiplies two vectors component-wise.</summary>
    public static Vec2 operator *(Vec2 left, Vec2 right) => new(left.X * right.X, left.Y * right.Y);

    /// <summary>Multiplies a vector by a scalar.</summary>
    public static Vec2 operator *(Vec2 value, float scalar) => new(value.X * scalar, value.Y * scalar);

    /// <summary>Multiplies a scalar by a vector.</summary>
    public static Vec2 operator *(float scalar, Vec2 value) => new(scalar * value.X, scalar * value.Y);

    /// <summary>Divides two vectors component-wise.</summary>
    public static Vec2 operator /(Vec2 left, Vec2 right) => new(left.X / right.X, left.Y / right.Y);

    /// <summary>Divides a vector by a scalar.</summary>
    public static Vec2 operator /(Vec2 value, float scalar) => new(value.X / scalar, value.Y / scalar);

    /// <summary>Alias for <see cref="X"/> when the vector represents a size.</summary>
    public float Width => X;

    /// <summary>Alias for <see cref="Y"/> when the vector represents a size.</summary>
    public float Height => Y;
}
