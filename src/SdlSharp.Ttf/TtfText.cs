using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Graphics;
using SdlSharp.Ttf.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Ttf.Native.Ttf;

namespace SdlSharp.Ttf;

/// <summary>
/// A managed wrapper around an editable, shaped SDL3_ttf text layout object (<c>TTF_Text</c>).
/// Retains lifetime leases on its attached <see cref="Font"/> and optional <see cref="TextEngine"/>
/// until detached or disposed.
/// </summary>
public sealed unsafe class TtfText : IDisposable, IEquatable<TtfText>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;
    private NativeLifetime? _fontLease;
    private NativeLifetime? _engineLease;

    internal TTF_Text* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private TTF_Text* _handle;

    private TtfText(TTF_Text* handle, NativeLifetime? fontLease, NativeLifetime? engineLease)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(TtfText), (nint)handle, owns: true, threadAffine: false);
        _ownsHandle = true;
        _viewParent = null;
        _fontLease = fontLease;
        _engineLease = engineLease;
    }

    /// <summary>Creates a new text object using an optional <see cref="TextEngine"/> and required <see cref="Font"/>.</summary>
    public static TtfText Create(TextEngine? engine, Font font, string? text = null)
    {
        using var utf8 = Utf8Scratch.Range(text, stackalloc byte[256]);
        return Create(engine, font, utf8.Span);
    }

    /// <summary>Creates a new text object from UTF-8 bytes using an optional <see cref="TextEngine"/> and required <see cref="Font"/>.</summary>
    public static TtfText Create(TextEngine? engine, Font font, ReadOnlySpan<byte> utf8Text)
    {
        ArgumentNullException.ThrowIfNull(font);
        var fontHandle = font.Handle;
        var engineHandle = engine != null ? engine.Handle : null;

        font.Lifetime.AddLease();
        var engineLeased = false;
        try
        {
            if (engine != null)
            {
                engine.Lifetime.AddLease();
                engineLeased = true;
            }

            var native = utf8Text.IsEmpty
                ? TTF_CreateText(engineHandle, fontHandle, "\0"u8, 0)
                : TTF_CreateText(engineHandle, fontHandle, utf8Text, (nuint)utf8Text.Length);

            return new TtfText(Check(native), font.Lifetime, engine?.Lifetime);
        }
        catch
        {
            if (engineLeased) engine!.Lifetime.RemoveLease();
            font.Lifetime.RemoveLease();
            throw;
        }
    }

    /// <summary>Gets the properties associated with this text object (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(TTF_GetTextProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the current UTF-8 text string stored in this object.</summary>
    public string Text => Marshal.PtrToStringUTF8((nint)Handle->text) ?? string.Empty;

    /// <summary>Gets the number of laid-out lines in this text object, updating layout if needed.</summary>
    public int LineCount
    {
        get
        {
            var handle = Handle;
            Check(TTF_UpdateText(handle));
            return handle->num_lines;
        }
    }

    /// <summary>Gets or sets the attached <see cref="TextEngine"/> (may be <c>null</c> for layout-only usage).</summary>
    public TextEngine? Engine
    {
        get
        {
            var engine = TTF_GetTextEngine(Handle);
            return engine == null ? null : new BorrowedTextEngine(engine, parent: Lifetime);
        }
        set
        {
            var handle = Handle;
            var nextHandle = value != null ? value.Handle : null;
            var nextLease = value?.Lifetime;
            if (nextLease != null) nextLease.AddLease();
            try
            {
                Check(TTF_SetTextEngine(handle, nextHandle));
            }
            catch
            {
                nextLease?.RemoveLease();
                throw;
            }

            var previous = _engineLease;
            _engineLease = nextLease;
            previous?.RemoveLease();
        }
    }

    /// <summary>Gets or sets the attached <see cref="Font"/> (setting <c>null</c> detaches the font).</summary>
    public Font? Font
    {
        get
        {
            var font = TTF_GetTextFont(Handle);
            return font == null ? null : new Font(font, ownsHandle: false, parent: Lifetime);
        }
        set
        {
            var handle = Handle;
            var nextHandle = value != null ? value.Handle : null;
            var nextLease = value?.Lifetime;
            if (nextLease != null) nextLease.AddLease();
            try
            {
                Check(TTF_SetTextFont(handle, nextHandle));
            }
            catch
            {
                nextLease?.RemoveLease();
                throw;
            }

            var previous = _fontLease;
            _fontLease = nextLease;
            previous?.RemoveLease();
        }
    }

    /// <summary>Gets or sets the text layout direction.</summary>
    public TextDirection Direction
    {
        get => (TextDirection)TTF_GetTextDirection(Handle);
        set => Check(TTF_SetTextDirection(Handle, (TTF_Direction)value));
    }

    /// <summary>Gets or sets the ISO 15924 script tag for this text object.</summary>
    public uint Script
    {
        get => TTF_GetTextScript(Handle);
        set => Check(TTF_SetTextScript(Handle, value));
    }

    /// <summary>Gets or sets the RGBA byte color of the text.</summary>
    public Color Color
    {
        get
        {
            byte r = 0, g = 0, b = 0, a = 0;
            Check(TTF_GetTextColor(Handle, &r, &g, &b, &a));
            return new Color(r, g, b, a);
        }
        set => Check(TTF_SetTextColor(Handle, value.R, value.G, value.B, value.A));
    }

    /// <summary>Gets or sets the floating-point RGBA color of the text.</summary>
    public FColor ColorFloat
    {
        get
        {
            float r = 0, g = 0, b = 0, a = 0;
            Check(TTF_GetTextColorFloat(Handle, &r, &g, &b, &a));
            return new FColor(r, g, b, a);
        }
        set => Check(TTF_SetTextColorFloat(Handle, value.R, value.G, value.B, value.A));
    }

    /// <summary>Gets or sets the position offset of the text in pixels.</summary>
    public Point Position
    {
        get
        {
            int x = 0, y = 0;
            Check(TTF_GetTextPosition(Handle, &x, &y));
            return new Point(x, y);
        }
        set => Check(TTF_SetTextPosition(Handle, value.X, value.Y));
    }

    /// <summary>Gets or sets the wrap width in pixels (0 wraps on newlines only).</summary>
    public int WrapWidth
    {
        get
        {
            int w = 0;
            Check(TTF_GetTextWrapWidth(Handle, &w));
            return w;
        }
        set => Check(TTF_SetTextWrapWidth(Handle, value));
    }

    /// <summary>Gets or sets whether trailing whitespace on wrapped lines is visible in layout metrics.</summary>
    public bool WrapWhitespaceVisible
    {
        get => TTF_TextWrapWhitespaceVisible(Handle);
        set => Check(TTF_SetTextWrapWhitespaceVisible(Handle, value));
    }

    /// <summary>Gets the laid-out pixel size of the text.</summary>
    public Size Size
    {
        get
        {
            int w = 0, h = 0;
            Check(TTF_GetTextSize(Handle, &w, &h));
            return new Size(w, h);
        }
    }

    // --- String mutations ---

    /// <summary>Replaces the entire string content of this text object.</summary>
    public void SetString(string? text)
    {
        using var utf8 = Utf8Scratch.Range(text, stackalloc byte[256]);
        SetString(utf8.Span);
    }

    /// <summary>Replaces the entire UTF-8 string content of this text object.</summary>
    public void SetString(ReadOnlySpan<byte> utf8Text)
    {
        if (utf8Text.IsEmpty)
            Check(TTF_SetTextString(Handle, "\0"u8, 0));
        else
            Check(TTF_SetTextString(Handle, utf8Text, (nuint)utf8Text.Length));
    }

    /// <summary>Inserts <paramref name="text"/> at UTF-8 byte <paramref name="utf8Offset"/>.</summary>
    public void InsertString(int utf8Offset, string text)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        InsertString(utf8Offset, utf8.Span);
    }

    /// <summary>Inserts UTF-8 bytes at <paramref name="utf8Offset"/>.</summary>
    public void InsertString(int utf8Offset, ReadOnlySpan<byte> utf8Text)
    {
        if (utf8Text.IsEmpty) return;
        Check(TTF_InsertTextString(Handle, utf8Offset, utf8Text, (nuint)utf8Text.Length));
    }

    /// <summary>Appends <paramref name="text"/> to the end of this text object.</summary>
    public void AppendString(string text)
    {
        using var utf8 = Utf8Scratch.RequireRange(text, stackalloc byte[256], nameof(text));
        AppendString(utf8.Span);
    }

    /// <summary>Appends UTF-8 bytes to the end of this text object.</summary>
    public void AppendString(ReadOnlySpan<byte> utf8Text)
    {
        if (utf8Text.IsEmpty) return;
        Check(TTF_AppendTextString(Handle, utf8Text, (nuint)utf8Text.Length));
    }

    /// <summary>Deletes <paramref name="utf8Length"/> bytes starting at <paramref name="utf8Offset"/> (-1 deletes to the end).</summary>
    public void DeleteString(int utf8Offset, int utf8Length = -1) =>
        Check(TTF_DeleteTextString(Handle, utf8Offset, utf8Length));

    /// <summary>Synchronizes pending layout or font changes with the attached text engine.</summary>
    public void Update() => Check(TTF_UpdateText(Handle));

    // --- Substrings & hit-testing ---

    /// <summary>Gets the shaped substring cluster containing UTF-8 byte <paramref name="utf8Offset"/>.</summary>
    public TextSubString GetSubString(int utf8Offset)
    {
        TTF_SubString native = default;
        Check(TTF_GetTextSubString(Handle, utf8Offset, &native));
        return TextSubString.FromNative(in native);
    }

    /// <summary>Gets the shaped substring covering line <paramref name="line"/>.</summary>
    public TextSubString GetSubStringForLine(int line)
    {
        TTF_SubString native = default;
        Check(TTF_GetTextSubStringForLine(Handle, line, &native));
        return TextSubString.FromNative(in native);
    }

    /// <summary>Gets all shaped substrings intersecting the UTF-8 byte range [<paramref name="utf8Offset"/>, <paramref name="utf8Offset"/> + <paramref name="utf8Length"/>).</summary>
    public TextSubString[] GetSubStringsForRange(int utf8Offset, int utf8Length = -1)
    {
        int count = 0;
        var ptrs = TTF_GetTextSubStringsForRange(Handle, utf8Offset, utf8Length, &count);
        if (ptrs == null) throw new SdlException();
        try
        {
            var result = new TextSubString[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = TextSubString.FromNative(in *ptrs[i]);
            }

            return result;
        }
        finally
        {
            SDL_free(ptrs);
        }
    }

    /// <summary>Gets the shaped substring nearest to the point (<paramref name="x"/>, <paramref name="y"/>) relative to the text origin.</summary>
    public TextSubString GetSubStringForPoint(int x, int y)
    {
        TTF_SubString native = default;
        Check(TTF_GetTextSubStringForPoint(Handle, x, y, &native));
        return TextSubString.FromNative(in native);
    }

    /// <summary>Gets the shaped substring immediately preceding <paramref name="substring"/>.</summary>
    public TextSubString GetPreviousSubString(in TextSubString substring)
    {
        var input = substring.ToNative();
        TTF_SubString prev = default;
        Check(TTF_GetPreviousTextSubString(Handle, &input, &prev));
        return TextSubString.FromNative(in prev);
    }

    /// <summary>Gets the shaped substring immediately following <paramref name="substring"/>.</summary>
    public TextSubString GetNextSubString(in TextSubString substring)
    {
        var input = substring.ToNative();
        TTF_SubString next = default;
        Check(TTF_GetNextTextSubString(Handle, &input, &next));
        return TextSubString.FromNative(in next);
    }

    /// <inheritdoc/>
    public bool Equals(TtfText? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is TtfText other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two text wrappers by underlying native identity.</summary>
    public static bool operator ==(TtfText? left, TtfText? right) => Equals(left, right);
    /// <summary>Compares two text wrappers by underlying native identity.</summary>
    public static bool operator !=(TtfText? left, TtfText? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            var handle = _handle;
            Lifetime.Release(() =>
            {
                TTF_DestroyText(handle);
                _engineLease?.RemoveLease();
                _engineLease = null;
                _fontLease?.RemoveLease();
                _fontLease = null;
            });
        }

        _handle = null;
    }
}
