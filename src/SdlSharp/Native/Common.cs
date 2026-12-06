using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
// ReSharper disable InconsistentNaming

namespace SdlSharp.Native;

/// <summary>
/// Common constants, types, and helpers shared across all native SDL3 bindings.
/// </summary>
public static unsafe partial class Common
{
    /// <summary>
    /// The native SDL3 library name.
    /// </summary>
    public const string Sdl3 = "SDL3";

    /// <summary>
    /// Converts a string to a null-terminated UTF-8 byte array suitable for passing
    /// as a <c>ReadOnlySpan&lt;byte&gt;</c> to native SDL functions.
    /// Returns null for null input (which becomes a null pointer when pinned by LibraryImport).
    /// </summary>
    internal static byte[]? ToUtf8(string? s)
    {
        if (s is null)
        {
            return null;
        }

        if (s.Contains('\0')) throw new ArgumentException("Strings cannot contain embedded null characters.", nameof(s));

        var byteCount = Encoding.UTF8.GetByteCount(s);
        var bytes = new byte[byteCount + 1];
        Encoding.UTF8.GetBytes(s, bytes);
        // bytes[byteCount] is already 0 (null terminator)
        return bytes;
    }

    /// <summary>
    /// Converts a non-null string to a null-terminated UTF-8 byte array, throwing
    /// <see cref="ArgumentNullException"/> if null or <see cref="ArgumentException"/>
    /// if the string contains embedded NUL characters.
    /// </summary>
    internal static byte[] RequireUtf8(string s, [CallerArgumentExpression(nameof(s))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(s, paramName);
        if (s.Contains('\0')) throw new ArgumentException("Strings cannot contain embedded null characters.", paramName);

        var byteCount = Encoding.UTF8.GetByteCount(s);
        var bytes = new byte[byteCount + 1];
        Encoding.UTF8.GetBytes(s, bytes);
        return bytes;
    }

    /// <summary>
    /// Zero-allocation stack-backed UTF-8 encoder with <see cref="ArrayPool{T}"/> fallback
    /// for transient native C string arguments.
    /// </summary>
    internal ref struct Utf8Scratch
    {
        private byte[]? _rented;
        public ReadOnlySpan<byte> Span { get; private set; }

        public static Utf8Scratch Require(string text, Span<byte> stackBuffer, [CallerArgumentExpression(nameof(text))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(text, paramName);
            return Encode(text, stackBuffer, paramName);
        }

        public static Utf8Scratch Optional(string? text, Span<byte> stackBuffer, [CallerArgumentExpression(nameof(text))] string? paramName = null)
        {
            if (text is null) return default;
            return Encode(text, stackBuffer, paramName);
        }

        public static Utf8Scratch Range(string? text, Span<byte> stackBuffer)
        {
            if (string.IsNullOrEmpty(text)) return default;
            var byteCount = Encoding.UTF8.GetByteCount(text);
            byte[]? rented = null;
            Span<byte> dest = byteCount <= stackBuffer.Length
                ? stackBuffer[..byteCount]
                : (rented = ArrayPool<byte>.Shared.Rent(byteCount)).AsSpan(0, byteCount);
            Encoding.UTF8.GetBytes(text, dest);
            return new Utf8Scratch { _rented = rented, Span = dest };
        }

        public static Utf8Scratch RequireRange(string text, Span<byte> stackBuffer, [CallerArgumentExpression(nameof(text))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(text, paramName);
            return Range(text, stackBuffer);
        }

        private static Utf8Scratch Encode(string text, Span<byte> stackBuffer, string? paramName)
        {
            if (text.Contains('\0')) throw new ArgumentException("Strings cannot contain embedded null characters.", paramName);
            var byteCount = Encoding.UTF8.GetByteCount(text);
            var required = byteCount + 1;
            byte[]? rented = null;
            Span<byte> dest = required <= stackBuffer.Length
                ? stackBuffer[..required]
                : (rented = ArrayPool<byte>.Shared.Rent(required)).AsSpan(0, required);
            Encoding.UTF8.GetBytes(text, dest);
            dest[byteCount] = 0;
            return new Utf8Scratch { _rented = rented, Span = dest };
        }

        public void Dispose()
        {
            var rented = _rented;
            if (rented is not null)
            {
                _rented = null;
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    /// <summary>
    /// Checks a bool return value from SDL. Throws <see cref="SdlException"/> if false.
    /// </summary>
    /// <param name="result">The bool result from an SDL function.</param>
    public static void Check(bool result)
    {
        if (!result)
        {
            throw new SdlException();
        }
    }

    /// <summary>
    /// Checks a pointer return value from SDL. Throws <see cref="SdlException"/> if null.
    /// </summary>
    /// <typeparam name="T">The unmanaged pointer type.</typeparam>
    /// <param name="ptr">The pointer result from an SDL function.</param>
    /// <returns>The non-null pointer.</returns>
    public static T* Check<T>(T* ptr) where T : unmanaged
    {
        if (ptr == null)
        {
            throw new SdlException();
        }

        return ptr;
    }

    /// <summary>
    /// Checks a uint ID return value from SDL. Throws <see cref="SdlException"/> if 0.
    /// </summary>
    /// <param name="id">The ID result from an SDL function.</param>
    /// <returns>The non-zero ID.</returns>
    public static uint CheckId(uint id)
    {
        if (id == 0)
        {
            throw new SdlException();
        }

        return id;
    }

    /// <summary>
    /// Checks an SDL_PropertiesID return value. Throws <see cref="SdlException"/> if 0.
    /// </summary>
    public static SDL_PropertiesID CheckId(SDL_PropertiesID id)
    {
        if (id.Value == 0)
        {
            throw new SdlException();
        }

        return id;
    }

    /// <summary>
    /// Free memory allocated by SDL.
    /// </summary>
    [LibraryImport(Sdl3, EntryPoint = "SDL_free")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SDL_free(void* mem);
}
