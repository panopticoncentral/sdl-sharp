using System.Runtime.CompilerServices;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Pixels;

namespace SdlSharp.Graphics;

/// <summary>
/// A set of indexed colors.
/// </summary>
public sealed unsafe class Palette : IDisposable, IEquatable<Palette>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal Native.SDL_Palette* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private Native.SDL_Palette* _handle;

    internal Palette(Native.SDL_Palette* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Palette), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>
    /// Creates a new palette with the specified number of color entries (initialized to white).
    /// </summary>
    public Palette(int colorCount) : this(Check(SDL_CreatePalette(colorCount)))
    {
    }

    /// <summary>
    /// The number of colors in the palette.
    /// </summary>
    public int Count => Handle->ncolors;

    /// <summary>
    /// Gets a color at the specified index.
    /// </summary>
    public Color this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Handle->ncolors);
            return Color.FromNative(Handle->colors[index]);
        }
    }

    /// <summary>
    /// Sets a range of colors in the palette.
    /// </summary>
    /// <param name="colors">The colors to set.</param>
    /// <param name="firstColor">The index of the first palette entry to modify.</param>
    public void SetColors(ReadOnlySpan<Color> colors, int firstColor = 0)
    {
        // Color and SDL_Color have the same layout (4 bytes: r, g, b, a)
        fixed (Color* ptr = colors)
        {
            Check(SDL_SetPaletteColors(Handle, (Native.SDL_Color*)ptr, firstColor, colors.Length));
        }
    }

    /// <inheritdoc/>
    public bool Equals(Palette? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Palette other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two palette wrappers by underlying native identity.</summary>
    public static bool operator ==(Palette? left, Palette? right) => Equals(left, right);

    /// <summary>Compares two palette wrappers by underlying native identity.</summary>
    public static bool operator !=(Palette? left, Palette? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                SDL_DestroyPalette(_handle);
            });
        }
        _handle = null;
    }
}
