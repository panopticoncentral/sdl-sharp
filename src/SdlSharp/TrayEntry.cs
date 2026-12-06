using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Tray;

namespace SdlSharp;

/// <summary>
/// An entry in a tray menu. This is a view over tray-owned state: it is valid only
/// while the owning tray lives and the entry has not been removed.
/// </summary>
public sealed unsafe class TrayEntry : IEquatable<TrayEntry>
{
    internal sealed record CallbackHolder(Tray Tray, Action<TrayEntry> Callback);

    private sealed class CallbackSlot
    {
        internal readonly Lock Sync = new();
        internal CallbackHandle Handle;

        internal void Free()
        {
            CallbackHandle handle;
            lock (Sync)
            {
                handle = Handle;
                Handle = default;
            }
            handle.Free();
        }
    }

    private readonly Native.SDL_TrayEntry* _entry;
    private readonly Tray _tray;
    internal readonly NativeLifetime Lifetime;

    internal TrayEntry(Native.SDL_TrayEntry* entry, Tray tray, NativeLifetime? parent = null)
    {
        _entry = entry;
        _tray = tray;
        Lifetime = NativeLifetime.Get(typeof(TrayEntry), (nint)entry, false, threadAffine: true, parent: parent ?? tray.Lifetime);
    }

    private Native.SDL_TrayEntry* Entry
    {
        get
        {
            Lifetime.Check();
            return _entry;
        }
    }

    /// <summary>Gets or sets the entry label. Null denotes a separator.</summary>
    public string? Label
    {
        get => Marshal.PtrToStringUTF8((nint)SDL_GetTrayEntryLabel(Entry));
        set
        {
            using var labelUtf8 = Utf8Scratch.Optional(value, stackalloc byte[256], nameof(value));
            SDL_SetTrayEntryLabel(Entry, labelUtf8.Span);
        }
    }

    /// <summary>Gets or sets whether a checkbox entry is checked.</summary>
    public bool IsChecked
    {
        get => SDL_GetTrayEntryChecked(Entry);
        set => SDL_SetTrayEntryChecked(Entry, value);
    }

    /// <summary>Gets or sets whether the entry can be selected.</summary>
    public bool IsEnabled
    {
        get => SDL_GetTrayEntryEnabled(Entry);
        set => SDL_SetTrayEntryEnabled(Entry, value);
    }

    /// <summary>Creates a submenu for this entry (the entry must have been created with <see cref="TrayEntryFlags.Submenu"/>).</summary>
    public TrayMenu CreateSubmenu() => new(Check(SDL_CreateTraySubmenu(Entry)), _tray, Lifetime);

    /// <summary>Gets this entry's submenu, or null if it has none.</summary>
    public TrayMenu? Submenu
    {
        get
        {
            var menu = SDL_GetTraySubmenu(Entry);
            return menu == null ? null : new TrayMenu(menu, _tray, Lifetime);
        }
    }

    /// <summary>Gets the menu containing this entry.</summary>
    public TrayMenu Parent => new(Check(SDL_GetTrayEntryParent(Entry)), _tray);

    /// <summary>Simulates a click on this entry (fires its callback).</summary>
    public void Click() => SDL_ClickTrayEntry(Entry);

    /// <summary>
    /// Sets or clears (<c>null</c>) the callback invoked when this entry is selected.
    /// Setting replaces any previous callback.
    /// </summary>
    /// <param name="callback">The callback, or null to clear.</param>
    public void SetCallback(Action<TrayEntry>? callback)
    {
        CallbackErrors.EnsureOutsideCallback();
        var entry = Entry;
        var createdSlot = false;
        var slot = Lifetime.GetOrCreateAttachment(() => { createdSlot = true; return new CallbackSlot(); });
        if (createdSlot) Lifetime.AddCleanup(slot.Free);

        CallbackHandle previous;
        lock (slot.Sync)
        {
            previous = slot.Handle;
            if (callback == null)
            {
                SDL_SetTrayEntryCallback(entry, null, null);
                slot.Handle = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new CallbackHolder(_tray, callback));
                SDL_SetTrayEntryCallback(entry, &Tray.EntryCallback, (void*)CallbackHandle.ToIntPtr(next));
                slot.Handle = next;
            }
        }
        previous.Free();
    }

    /// <summary>
    /// Removes this entry (and any submenu under it) from its menu. The wrapper is
    /// invalid afterward and all descendant callbacks are released immediately.
    /// </summary>
    public void Remove()
    {
        Lifetime.EnsureCanDestroy();
        SDL_RemoveTrayEntry(Entry);
        Lifetime.Invalidate();
    }

    /// <inheritdoc/>
    public bool Equals(TrayEntry? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is TrayEntry other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two tray entry views by underlying native identity.</summary>
    public static bool operator ==(TrayEntry? left, TrayEntry? right) => Equals(left, right);

    /// <summary>Compares two tray entry views by underlying native identity.</summary>
    public static bool operator !=(TrayEntry? left, TrayEntry? right) => !Equals(left, right);
}
