using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Properties;

namespace SdlSharp;

/// <summary>
/// A managed wrapper around an SDL property group (SDL_PropertiesID).
/// Names beginning with "SdlSharp." are reserved for ownership metadata and cannot be mutated through this API.
/// </summary>
public sealed unsafe class PropertyGroup : IDisposable, IEquatable<PropertyGroup>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    /// <summary>
    /// The underlying SDL properties ID.
    /// </summary>
    internal SDL_PropertiesID Id
    {
        get
        {
            ObjectDisposedException.ThrowIf(_id.Value == 0, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _id;
        }
    }

    private SDL_PropertiesID _id;

    internal PropertyGroup(SDL_PropertiesID id, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _id = id;
        Lifetime = NativeLifetime.Get(typeof(PropertyGroup), (nint)id.Value, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>
    /// Creates a new property group.
    /// </summary>
    public PropertyGroup() : this(CheckId(SDL_CreateProperties()), ownsHandle: true)
    {
    }

    /// <summary>
    /// Gets the global SDL properties.
    /// </summary>
    public static PropertyGroup Global => new(CheckId(SDL_GetGlobalProperties()), ownsHandle: false);

    /// <summary>
    /// Copies public properties to another group. Cleanup registrations and reserved ownership metadata are excluded.
    /// </summary>
    public void CopyTo(PropertyGroup destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        var source = Id; var target = destination.Id;
        // Snapshot with SDL's cleanup-property exclusion, then remove internal keys
        // before copying. Even keys installed by a native producer cannot overwrite
        // a destination's ownership metadata through this managed operation.
        using var snapshot = new PropertyGroup();
        Check(SDL_CopyProperties(source, snapshot.Id));
        Span<byte> stackBuffer = stackalloc byte[128];
        foreach (var name in snapshot.GetNamesCore(includeInternal: true))
        {
            if (IsInternalName(name))
            {
                using var utf8 = Utf8Scratch.Require(name, stackBuffer, nameof(name));
                Check(SDL_ClearProperty(snapshot.Id, utf8.Span));
            }
        }
        Check(SDL_CopyProperties(snapshot.Id, target));
    }

    private static bool IsInternalName(string name) => name.StartsWith("SdlSharp.", StringComparison.Ordinal);

    private static Utf8Scratch WritableName(string name, Span<byte> stackBuffer)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        if (name.Contains('\0') || IsInternalName(name))
            throw new ArgumentException("Property names cannot contain null characters or use the reserved SdlSharp. prefix.", nameof(name));
        return Utf8Scratch.Require(name, stackBuffer, nameof(name));
    }

    /// <summary>
    /// Locks the property group for multi-threaded access.
    /// </summary>
    public SdlScope Lock()
    {
        var id = Id;
        Lifetime.AddLease();
        try
        {
            Check(SDL_LockProperties(id));
            return new SdlScope(() => { SDL_UnlockProperties(id); Lifetime.RemoveLease(); });
        }
        catch { Lifetime.RemoveLease(); throw; }
    }

    /// <summary>
    /// Sets a string property.
    /// </summary>
    public void SetString(string name, string? value)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        using var valUtf8 = Utf8Scratch.Optional(value, stackalloc byte[256], nameof(value));
        Check(SDL_SetStringProperty(Id, nameUtf8.Span, valUtf8.Span));
    }

    /// <summary>
    /// Sets a number (long) property.
    /// </summary>
    public void SetNumber(string name, long value)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        Check(SDL_SetNumberProperty(Id, nameUtf8.Span, value));
    }

    /// <summary>
    /// Sets a float property.
    /// </summary>
    public void SetFloat(string name, float value)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        Check(SDL_SetFloatProperty(Id, nameUtf8.Span, value));
    }

    /// <summary>
    /// Sets a boolean property.
    /// </summary>
    public void SetBoolean(string name, bool value)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        Check(SDL_SetBooleanProperty(Id, nameUtf8.Span, value));
    }

    /// <summary>
    /// Sets a pointer-valued property. The caller owns whatever the pointer references.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The pointer value, or 0 to clear.</param>
    public void SetPointer(string name, nint value)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        Check(SDL_SetPointerProperty(Id, nameUtf8.Span, (void*)value));
    }

    /// <summary>
    /// Returns whether a property exists.
    /// </summary>
    public bool Has(string name)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_HasProperty(Id, nameUtf8.Span);
    }

    /// <summary>
    /// Gets the type of a property.
    /// </summary>
    public PropertyType GetPropertyType(string name)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return (PropertyType)SDL_GetPropertyType(Id, nameUtf8.Span);
    }

    /// <summary>
    /// Gets a pointer-valued property.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="defaultValue">Value returned when the property is unset.</param>
    public nint GetPointer(string name, nint defaultValue = 0)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return (nint)SDL_GetPointerProperty(Id, nameUtf8.Span, (void*)defaultValue);
    }

    /// <summary>
    /// Gets a string property.
    /// </summary>
    public string? GetString(string name, string? defaultValue = null)
    {
        var id = Id;
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        Lifetime.AddLease();
        var locked = false;
        try
        {
            Check(SDL_LockProperties(id));
            locked = true;
            var value = SDL_GetStringProperty(id, nameUtf8.Span, default);
            return value == null ? defaultValue : Marshal.PtrToStringUTF8((nint)value);
        }
        finally
        {
            if (locked) SDL_UnlockProperties(id);
            Lifetime.RemoveLease();
        }
    }

    /// <summary>
    /// Gets a number (long) property.
    /// </summary>
    public long GetNumber(string name, long defaultValue = 0)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_GetNumberProperty(Id, nameUtf8.Span, defaultValue);
    }

    /// <summary>
    /// Gets a float property.
    /// </summary>
    public float GetFloat(string name, float defaultValue = 0f)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_GetFloatProperty(Id, nameUtf8.Span, defaultValue);
    }

    /// <summary>
    /// Gets a boolean property.
    /// </summary>
    public bool GetBoolean(string name, bool defaultValue = false)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_GetBooleanProperty(Id, nameUtf8.Span, defaultValue);
    }

    /// <summary>
    /// Clears a property.
    /// </summary>
    public void Clear(string name)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        Check(SDL_ClearProperty(Id, nameUtf8.Span));
    }

    /// <summary>
    /// Enumerates public property names, excluding reserved ownership metadata.
    /// </summary>
    public IReadOnlyList<string> GetNames() => GetNamesCore(includeInternal: false);

    private IReadOnlyList<string> GetNamesCore(bool includeInternal)
    {
        var names = new List<string>();
        var handle = CallbackHandle.Alloc(names);
        try
        {
            Check(SDL_EnumerateProperties(Id, &Callback, (void*)(nint)handle));
        }
        finally
        {
            handle.Free();
        }

        return includeInternal ? names : names.Where(name => !IsInternalName(name)).ToArray();

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
        static void Callback(void* userdata, SDL_PropertiesID props, byte* name)
        {
            try
            {
                using var scope = CallbackErrors.Enter();
                if (CallbackHandle.FromIntPtr((nint)userdata).Target is List<string> list)
                {
                    var str = Marshal.PtrToStringUTF8((nint)name);
                    if (str != null) list.Add(str);
                }
            }
            catch (Exception error) { CallbackErrors.Capture(error); }
        }
    }

    /// <summary>Transfers a pointer with a cleanup action to SDL. Cleanup runs once when the value is replaced, cleared, or destroyed, including native setup failure. Rejected arguments do not transfer ownership.</summary>
    public void SetPointer(string name, nint value, Action<nint> cleanup)
    {
        using var nameUtf8 = WritableName(name, stackalloc byte[128]);
        SetPointerCore(nameUtf8.Span, value, cleanup);
    }

    internal void SetOwnershipPointer(string name, nint value, Action<nint> cleanup)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        SetPointerCore(nameUtf8.Span, value, cleanup);
    }

    private void SetPointerCore(ReadOnlySpan<byte> name, nint value, Action<nint> cleanup)
    {
        ArgumentNullException.ThrowIfNull(cleanup);
        var id = Id;
        var registration = CallbackHandle.Alloc(cleanup);
        if (!SDL_SetPointerPropertyWithCleanup(id, name, (void*)value, &CleanupPointer, (void*)(nint)registration))
        {
            // SDL invokes cleanup even when setting the property fails.
            registration.Free();
            throw new SdlException();
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void CleanupPointer(void* data, void* value)
    {
        var registration = CallbackHandle.FromIntPtr((nint)data);
        try
        {
            using var scope = CallbackErrors.Enter();
            if (registration.Target is Action<nint> cleanup) cleanup((nint)value);
        }
        catch (Exception error) { CallbackErrors.Capture(error); }
        finally { registration.Free(); }
    }

    /// <inheritdoc/>
    public bool Equals(PropertyGroup? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is PropertyGroup other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two wrappers by underlying native property group identity.</summary>
    public static bool operator ==(PropertyGroup? left, PropertyGroup? right) => Equals(left, right);

    /// <summary>Compares two wrappers by underlying native property group identity.</summary>
    public static bool operator !=(PropertyGroup? left, PropertyGroup? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _id.Value != 0)
        {
            Lifetime.Release(() =>
            {
                SDL_DestroyProperties(_id);
            });
        }
        _id = default;
    }
}
