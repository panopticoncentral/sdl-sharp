namespace SdlSharp.Input;

/// <summary>
/// Bitmask of currently pressed mouse buttons.
/// </summary>
[Flags]
public enum MouseButtonMask : uint
{
    /// <summary>No mouse buttons pressed.</summary>
    None = 0,
    /// <summary>Left mouse button.</summary>
    Left = 1u << 0,
    /// <summary>Middle mouse button.</summary>
    Middle = 1u << 1,
    /// <summary>Right mouse button.</summary>
    Right = 1u << 2,
    /// <summary>Extra button 1 (X1 / back).</summary>
    X1 = 1u << 3,
    /// <summary>Extra button 2 (X2 / forward).</summary>
    X2 = 1u << 4,
}
