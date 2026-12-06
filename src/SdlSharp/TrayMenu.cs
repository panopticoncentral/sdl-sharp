using System.Runtime.CompilerServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Tray;

namespace SdlSharp;

/// <summary>
/// A menu attached to a <see cref="Tray"/> or to a submenu entry. This is a view over
/// tray-owned state: it is valid only while the owning tray lives.
/// </summary>
public sealed unsafe class TrayMenu : IEquatable<TrayMenu>
{
    private readonly Native.SDL_TrayMenu* _menu;
    private readonly Tray _tray;
    internal readonly NativeLifetime Lifetime;

    internal TrayMenu(Native.SDL_TrayMenu* menu, Tray tray, NativeLifetime? parent = null)
    {
        _menu = menu;
        _tray = tray;
        Lifetime = NativeLifetime.Get(typeof(TrayMenu), (nint)menu, false, threadAffine: true, parent: parent ?? tray.Lifetime);
    }

    private Native.SDL_TrayMenu* Menu
    {
        get
        {
            Lifetime.Check();
            return _menu;
        }
    }

    /// <summary>
    /// Inserts an entry into the menu.
    /// </summary>
    /// <param name="index">Position to insert at, or -1 to append.</param>
    /// <param name="label">The entry label, or null for a separator.</param>
    /// <param name="flags">Entry kind and initial state (ignored for separators).</param>
    /// <returns>The new entry (separators included; SDL returns an entry for every successful insert).</returns>
    public TrayEntry InsertEntry(int index, string? label, TrayEntryFlags flags = TrayEntryFlags.Button)
    {
        using var labelUtf8 = Utf8Scratch.Optional(label, stackalloc byte[256], nameof(label));
        return new(Check(SDL_InsertTrayEntryAt(Menu, index, labelUtf8.Span, (uint)flags)), _tray, Lifetime);
    }

    /// <summary>Gets a snapshot of the menu's entries.</summary>
    public TrayEntry[] Entries
    {
        get
        {
            var entries = SDL_GetTrayEntries(Menu, out var count);
            if (entries == null || count <= 0) return [];

            var result = new TrayEntry[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = new TrayEntry(entries[i], _tray, Lifetime);
            }

            return result;
        }
    }

    /// <summary>Gets the entry this menu is a submenu of, or null for a tray root menu.</summary>
    public TrayEntry? ParentEntry
    {
        get
        {
            var entry = SDL_GetTrayMenuParentEntry(Menu);
            return entry == null ? null : new TrayEntry(entry, _tray);
        }
    }

    /// <summary>Gets the tray this menu is the root menu of, or null when this menu is a submenu.</summary>
    public Tray? ParentTray => SDL_GetTrayMenuParentTray(Menu) == null ? null : _tray;

    /// <inheritdoc/>
    public bool Equals(TrayMenu? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is TrayMenu other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two tray menu views by underlying native identity.</summary>
    public static bool operator ==(TrayMenu? left, TrayMenu? right) => Equals(left, right);

    /// <summary>Compares two tray menu views by underlying native identity.</summary>
    public static bool operator !=(TrayMenu? left, TrayMenu? right) => !Equals(left, right);
}
