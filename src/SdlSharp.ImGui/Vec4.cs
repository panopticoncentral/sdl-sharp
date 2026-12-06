using System.Runtime.InteropServices;
using SdlSharp.Graphics;

namespace SdlSharp.ImGui;

/// <summary>
/// A 4D float vector used for RGBA colors and padding/margin quads. Layout-compatible with ImVec4.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vec4(float X, float Y, float Z, float W)
{
    /// <summary>The zero vector (0, 0, 0, 0).</summary>
    public static Vec4 Zero => default;

    /// <summary>The unit vector (1, 1, 1, 1).</summary>
    public static Vec4 One => new(1f, 1f, 1f, 1f);

    /// <summary>Converts to the BCL vector type.</summary>
    public static implicit operator System.Numerics.Vector4(Vec4 v) => new(v.X, v.Y, v.Z, v.W);

    /// <summary>Converts from the BCL vector type.</summary>
    public static implicit operator Vec4(System.Numerics.Vector4 v) => new(v.X, v.Y, v.Z, v.W);

    /// <summary>Converts to an SDL floating-point RGBA color.</summary>
    public static implicit operator FColor(Vec4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>Converts from an SDL floating-point RGBA color.</summary>
    public static implicit operator Vec4(FColor value) => new(value.R, value.G, value.B, value.A);

    /// <summary>Adds two vectors component-wise.</summary>
    public static Vec4 operator +(Vec4 left, Vec4 right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

    /// <summary>Subtracts two vectors component-wise.</summary>
    public static Vec4 operator -(Vec4 left, Vec4 right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

    /// <summary>Negates a vector component-wise.</summary>
    public static Vec4 operator -(Vec4 value) => new(-value.X, -value.Y, -value.Z, -value.W);

    /// <summary>Multiplies two vectors component-wise.</summary>
    public static Vec4 operator *(Vec4 left, Vec4 right) => new(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W);

    /// <summary>Multiplies a vector by a scalar.</summary>
    public static Vec4 operator *(Vec4 value, float scalar) => new(value.X * scalar, value.Y * scalar, value.Z * scalar, value.W * scalar);

    /// <summary>Multiplies a scalar by a vector.</summary>
    public static Vec4 operator *(float scalar, Vec4 value) => new(scalar * value.X, scalar * value.Y, scalar * value.Z, scalar * value.W);

    /// <summary>Divides two vectors component-wise.</summary>
    public static Vec4 operator /(Vec4 left, Vec4 right) => new(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W);

    /// <summary>Divides a vector by a scalar.</summary>
    public static Vec4 operator /(Vec4 value, float scalar) => new(value.X / scalar, value.Y / scalar, value.Z / scalar, value.W / scalar);
}
