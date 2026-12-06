using System.Runtime.InteropServices;

using static SdlSharp.Native.Events;

namespace SdlSharp.Input;

/// <summary>
/// A raw SDL event handed to <see cref="Application.RawEventFilter"/> before typed dispatch,
/// and to <see cref="Application.AddEventWatch"/>/<see cref="Application.SetEventFilter"/>/<see cref="Application.FilterEvents"/> callbacks.
/// </summary>
public readonly ref struct RawEvent(EventType Type, nint Pointer)
{
    /// <summary>The event type.</summary>
    public EventType Type { get; } = Type;
    /// <summary>Transient native address; valid only during the callback.</summary>
    public nint Pointer { get; } = Pointer;

    private unsafe Native.SDL_Event* RequirePointer() =>
        Pointer == 0
            ? throw new InvalidOperationException("The raw event pointer is null.")
            : (Native.SDL_Event*)Pointer;

    /// <summary>
    /// Gets the window associated with this event, or <c>null</c> if it has none. The
    /// returned wrapper does not own the window. Only valid while <see cref="Pointer"/> is.
    /// </summary>
    public unsafe Graphics.Window? Window
    {
        get
        {
            if (Pointer == 0) return null;
            var window = SDL_GetWindowFromEvent((Native.SDL_Event*)Pointer);
            return window == null ? null : new Graphics.Window(window, ownsHandle: false);
        }
    }

    /// <summary>
    /// Gets a human-readable description of this event, for logging and debugging. Only
    /// valid while <see cref="Pointer"/> is.
    /// </summary>
    public unsafe string Description
    {
        get
        {
            if (Pointer == 0) return string.Empty;
            var e = (Native.SDL_Event*)Pointer;
            var length = SDL_GetEventDescription(e, null, 0);
            if (length <= 0) return string.Empty;

            Span<byte> buffer = length < 256 ? stackalloc byte[length + 1] : new byte[length + 1];
            fixed (byte* buf = buffer)
            {
                var written = SDL_GetEventDescription(e, buf, buffer.Length);
                return written <= 0 ? string.Empty : Marshal.PtrToStringUTF8((nint)buf) ?? string.Empty;
            }
        }
    }

    /// <summary>Copies event metadata and its formatted description for retention beyond this callback. Pointer-valued payloads are not retained.</summary>
    public unsafe EventSnapshot ToSnapshot()
    {
        var native = RequirePointer();
        var window = SDL_GetWindowFromEvent(native);
        return new(Type, native->common.timestamp, window == null ? null : Native.Video.SDL_GetWindowID(window).Value, Description);
    }
}
