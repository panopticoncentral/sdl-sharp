using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

/// <summary>
/// Key/value storage mapping ImGui IDs (<see cref="uint"/>) to int, bool, float, or
/// pointer values. Create your own instance with <see cref="Storage()"/> (dispose when done),
/// or obtain a non-owning frame-bound view of the current window's state storage via
/// <see cref="ImGui.GetStateStorage"/> — disposing a view is a no-op.
/// </summary>
public sealed unsafe class Storage : IDisposable
{
    private IGSharp_Storage* _handle;
    private readonly bool _ownsHandle;
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2213", Justification = "Borrowed frame context; disposing a storage must not destroy its context.")]
    private readonly Context? _frameContext;
    private readonly int _frame;
    private readonly int _frameVersion;
    internal readonly Lifetime Lifetime;

    internal IGSharp_Storage* Handle
    {
        get
        {
            ThrowIfDisposed();
            return _handle;
        }
    }

    /// <summary>Creates a new, empty storage owned by this wrapper.</summary>
    public Storage()
    {
        _handle = IGSharp_Storage_Create();
        _ownsHandle = true;
        _frame = -1;
        _frameVersion = -1;
        var pointer = (nint)_handle;
        Lifetime = Lifetime.Own(_handle, () => IGSharp_Storage_Destroy((IGSharp_Storage*)pointer), threadIndependent: true);
    }

    /// <summary>Wraps an ImGui-owned storage (e.g. window state storage) without taking ownership.</summary>
    internal Storage(IGSharp_Storage* handle)
    {
        _handle = handle;
        _ownsHandle = false;
        Lifetime = Lifetime.Capture(handle);
        if (!Lifetime.Owned)
        {
            _frameContext = Context.TryGetCurrent();
            _frame = _frameContext != null ? IGSharp_GetFrameCount() : -1;
            _frameVersion = Lifetime.EffectiveFrameVersion;
        }
        else
        {
            _frame = -1;
            _frameVersion = -1;
        }
    }

    /// <summary>Gets the int value for <paramref name="key"/>, or <paramref name="defaultValue"/> if not present.</summary>
    public int GetInt(uint key, int defaultValue = 0)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        return IGSharp_Storage_GetInt(_handle, key, defaultValue);
    }

    /// <summary>Sets the int value for <paramref name="key"/>.</summary>
    public void SetInt(uint key, int value)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_SetInt(_handle, key, value);
    }

    /// <summary>Gets the bool value for <paramref name="key"/>, or <paramref name="defaultValue"/> if not present.</summary>
    public bool GetBool(uint key, bool defaultValue = false)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        return IGSharp_Storage_GetBool(_handle, key, defaultValue);
    }

    /// <summary>Sets the bool value for <paramref name="key"/>.</summary>
    public void SetBool(uint key, bool value)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_SetBool(_handle, key, value);
    }

    /// <summary>Gets the float value for <paramref name="key"/>, or <paramref name="defaultValue"/> if not present.</summary>
    public float GetFloat(uint key, float defaultValue = 0f)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        return IGSharp_Storage_GetFloat(_handle, key, defaultValue);
    }

    /// <summary>Sets the float value for <paramref name="key"/>.</summary>
    public void SetFloat(uint key, float value)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_SetFloat(_handle, key, value);
    }

    /// <summary>Gets the pointer value for <paramref name="key"/>, or 0 if not present.</summary>
    public nint GetPointer(uint key)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        return (nint)IGSharp_Storage_GetVoidPtr(_handle, key);
    }

    /// <summary>Sets the pointer value for <paramref name="key"/>.</summary>
    public void SetPointer(uint key, nint value)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_SetVoidPtr(_handle, key, (void*)value);
    }

    /// <summary>Sets all int entries to <paramref name="value"/> (e.g. to open/close all tree nodes).</summary>
    public void SetAllInt(int value)
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_SetAllInt(_handle, value);
    }

    /// <summary>Sorts entries by key so lookups stay O(log N) after bulk insertion.</summary>
    public void BuildSortByKey()
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_BuildSortByKey(_handle);
    }

    /// <summary>Removes all entries.</summary>
    public void Clear()
    {
        ThrowIfDisposed(); using var nativeLease = Lifetime.Borrow();
        IGSharp_Storage_Clear(_handle);
    }

    /// <summary>Releases the unmanaged storage if owned; no-op for non-owned views.</summary>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Dispose();
            _handle = null;
        }
    }

    private void ThrowIfDisposed()
    {
        Lifetime.Check();
        if ((_frameVersion >= 0 && Lifetime.EffectiveFrameVersion != _frameVersion) ||
            (_frame >= 0 && (_frameContext is not { IsCurrent: true } || IGSharp_GetFrameCount() != _frame)))
            throw new InvalidOperationException("The borrowed ImGui storage view expired after a frame change.");
    }
}
