using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Tray;

namespace SdlSharp;

/// <summary>
/// A system tray (notification area / menu bar) icon with an optional menu.
/// Tray APIs must be called on the main thread. Menus and entries are owned by
/// the tray: they become invalid when the tray is disposed or an entry is removed.
/// </summary>
public sealed unsafe class Tray : IDisposable, IEquatable<Tray>
{
    internal Native.SDL_Tray* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            return _handle;
        }
    }

    private Native.SDL_Tray* _handle;
    internal readonly NativeLifetime Lifetime;

    internal bool IsDisposed => _handle == null;

    internal Tray(Native.SDL_Tray* handle)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Tray), (nint)handle, true, threadAffine: true);
    }

    /// <summary>
    /// Creates a tray icon.
    /// </summary>
    /// <param name="icon">The icon image, or null for a platform default/blank icon.</param>
    /// <param name="tooltip">Tooltip text, or null.</param>
    public static Tray Create(Graphics.Surface? icon = null, string? tooltip = null)
    {
        using var tooltipUtf8 = Utf8Scratch.Optional(tooltip, stackalloc byte[256], nameof(tooltip));
        return new(Check(SDL_CreateTray(icon != null ? icon.Handle : null, tooltipUtf8.Span)));
    }

    /// <summary>Replaces the tray icon.</summary>
    /// <param name="icon">The new icon, or null to remove it.</param>
    public void SetIcon(Graphics.Surface? icon) => SDL_SetTrayIcon(Handle, icon != null ? icon.Handle : null);

    /// <summary>Replaces the tooltip text.</summary>
    /// <param name="tooltip">The new tooltip, or null to remove it.</param>
    public void SetTooltip(string? tooltip)
    {
        using var tooltipUtf8 = Utf8Scratch.Optional(tooltip, stackalloc byte[256], nameof(tooltip));
        SDL_SetTrayTooltip(Handle, tooltipUtf8.Span);
    }

    /// <summary>Creates the tray's root menu. Call at most once per tray (SDL contract).</summary>
    public TrayMenu CreateMenu() => new(Check(SDL_CreateTrayMenu(Handle)), this);

    /// <summary>Gets the tray's root menu, or null if none was created.</summary>
    public TrayMenu? Menu
    {
        get
        {
            var menu = SDL_GetTrayMenu(Handle);
            return menu == null ? null : new TrayMenu(menu, this);
        }
    }

    /// <summary>
    /// Processes pending tray events. Call this if the app does not run an SDL event
    /// loop; apps that pump events regularly do not need it.
    /// </summary>
    public static void Update() => SDL_UpdateTrays();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void EntryCallback(void* userdata, Native.SDL_TrayEntry* entry)
    {
        try
        {
            using var callbackScope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is TrayEntry.CallbackHolder holder)
                holder.Callback(new TrayEntry(entry, holder.Tray));
        }
        catch (Exception error)
        {
            CallbackErrors.Capture(error);
            // Exceptions must not cross the native boundary.
        }
    }

    /// <inheritdoc/>
    public bool Equals(Tray? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Tray other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two tray wrappers by underlying native identity.</summary>
    public static bool operator ==(Tray? left, Tray? right) => Equals(left, right);

    /// <summary>Compares two tray wrappers by underlying native identity.</summary>
    public static bool operator !=(Tray? left, Tray? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_handle != null)
        {
            Lifetime.Release(() => SDL_DestroyTray(_handle));
        }

        _handle = null;
    }
}
