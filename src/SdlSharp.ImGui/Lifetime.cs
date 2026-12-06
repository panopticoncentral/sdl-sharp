using System.Runtime.InteropServices;
using static SdlSharp.ImGui.Native;
namespace SdlSharp.ImGui;

// A view retains this identity, never just an address. Reusing a native address cannot
// revive a disposed view. Frame views additionally capture a frame number.
internal sealed unsafe class Lifetime
{
    private readonly record struct RegistryKey(nint Pointer, Type Kind);
    private static readonly Lock RegistrySync = new();
    private static readonly Dictionary<RegistryKey, WeakReference<Lifetime>> Registry = [];
    private static int _nextPrune = 1024;

    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly bool _threadIndependent;
    private readonly List<Lifetime> _children = [];
    private readonly List<Action> _cleanup = [];
    private readonly Action? _destroy;
    private readonly CpuHandle? _safeHandle;
    private readonly nint _pointer;
    private readonly Type _kind;
    private readonly int _parentGeneration;
    private readonly int _grandparentGeneration;
    private bool _registeredInParent;
    internal readonly Context? Context;
    internal readonly Lifetime? Parent;
    internal bool Owned => _destroy != null || _safeHandle != null;
    internal readonly HashSet<nint> TextureReferences = [];
    internal readonly Dictionary<ulong, GpuTextureReference> GpuTextures = [];
    internal bool ReadOnly { get; set; }
    internal bool IsSnapshot { get; set; }
    internal bool Disposed { get; private set; }
    internal int Version { get; private set; }
    internal int FrameVersion { get; private set; }
    private int _childGeneration;
    private int _grandchildGeneration;
    internal int EffectiveFrameVersion => FrameVersion + (Parent?.EffectiveFrameVersion ?? 0);
    internal void AdvanceFrame() => FrameVersion++;
    private readonly Dictionary<Lifetime, int> _retentionOwners = [];
    internal int Retainers { get; private set; }
    private int _contextUsers;
    internal bool Alive => !Disposed
        && (Parent == null || (Parent.Alive && Parent._childGeneration == _parentGeneration
            && (Parent.Parent == null || Parent.Parent._grandchildGeneration == _grandparentGeneration)));
    internal bool IsAccessibleOnCurrentThread => _threadIndependent || _thread == Environment.CurrentManagedThreadId;

    internal Lifetime(nint pointer, Context? context, Lifetime? parent = null, Action? destroy = null, bool threadIndependent = false, Type? kind = null)
    {
        _pointer = pointer;
        _kind = kind ?? typeof(object);
        _threadIndependent = threadIndependent;
        Context = context;
        Parent = parent;
        _parentGeneration = parent?._childGeneration ?? 0;
        _grandparentGeneration = parent?.Parent?._grandchildGeneration ?? 0;
        if (threadIndependent && destroy != null) _safeHandle = new CpuHandle(pointer, destroy);
        else _destroy = destroy;
        if (Owned) EnsureRegisteredInParent();
        if (pointer != 0)
        {
            var key = new RegistryKey(pointer, _kind);
            lock (RegistrySync)
            {
                if (Registry.Count >= _nextPrune) PruneRegistryLocked();
                Registry[key] = new(this);
            }
        }
    }

    private static void PruneRegistryLocked()
    {
        List<RegistryKey>? dead = null;
        foreach (var (key, weak) in Registry)
        {
            if (!weak.TryGetTarget(out var target) || !target.Alive)
                (dead ??= []).Add(key);
        }
        if (dead != null)
        {
            foreach (var key in dead) Registry.Remove(key);
        }
        _nextPrune = Math.Max(1024, Registry.Count * 2);
    }

    private void EnsureRegisteredInParent()
    {
        for (var node = this; node.Parent is { } parent && !node._registeredInParent; node = parent)
        {
            parent._children.Add(node);
            node._registeredInParent = true;
        }
    }

    internal static Lifetime Capture<T>(T* pointer, Lifetime? parent = null) where T : unmanaged =>
        Capture((nint)pointer, typeof(T), parent);

    internal static Lifetime Capture(nint pointer, Lifetime? parent = null) =>
        Capture(pointer, typeof(object), parent);

    internal static Lifetime Capture(nint pointer, Type kind, Lifetime? parent = null)
    {
        var key = new RegistryKey(pointer, kind);
        lock (RegistrySync)
            if (Registry.TryGetValue(key, out var weak) && weak.TryGetTarget(out var state) && state.Alive) return state;
        var context = parent?.Context ?? SdlSharp.ImGui.Context.TryGetCurrent();
        return new(pointer, parent == null ? context : parent.Context, parent ?? context?.Lifetime, kind: kind);
    }

    internal static Lifetime Own<T>(T* pointer, Action destroy, bool threadIndependent = false) where T : unmanaged =>
        Own((nint)pointer, destroy, threadIndependent, typeof(T));

    internal static Lifetime Own(nint pointer, Action destroy, bool threadIndependent = false, Type? kind = null)
    {
        if (pointer == 0) throw new OutOfMemoryException();
        var context = threadIndependent ? null : SdlSharp.ImGui.Context.TryGetCurrent();
        return new(pointer, context, context?.Lifetime, destroy, threadIndependent, kind);
    }

    internal void Check()
    {
        if (!Alive) throw new ObjectDisposedException(_kind.Name);
        if (!_threadIndependent && _thread != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("ImGui resources must be used on their creating thread.");
        Context?.CheckCurrent();
    }

    internal NativeCallLease Borrow() { Check(); return new(_safeHandle, this); }
    internal void AddCleanup(Action cleanup) { Check(); EnsureRegisteredInParent(); _cleanup.Add(cleanup); }
    internal IDisposable Retain()
    {
        Check(); EnsureRegisteredInParent(); Retainers++;
        return new ReleaseAction(() => Retainers--);
    }

    internal IDisposable RetainContextUser()
    {
        Check(); _contextUsers++;
        return new ReleaseAction(() => _contextUsers--);
    }

    // Internal leases are released by their owner during context teardown. Leases
    // without an owner (scopes, callbacks, external command buffers) must block it.
    internal IDisposable RetainFor(Lifetime owner)
    {
        Check(); owner.Check(); EnsureRegisteredInParent(); Retainers++;
        _retentionOwners[owner] = _retentionOwners.GetValueOrDefault(owner) + 1;
        return new ReleaseAction(() =>
        {
            Retainers--;
            if (--_retentionOwners[owner] == 0) _retentionOwners.Remove(owner);
        });
    }

    internal void EnsureContextCanDispose()
    {
        Check(); Context?.CheckOutsideCallback();
        var tree = new HashSet<Lifetime>();
        Collect(this);
        foreach (var item in tree)
        {
            var internalCount = 0;
            foreach (var pair in item._retentionOwners)
                if (tree.Contains(pair.Key)) internalCount += pair.Value;
            if (item.Retainers != internalCount)
                throw new InvalidOperationException("Release outstanding scopes, callbacks, and external submissions before disposing this context.");
        }
        void Collect(Lifetime item) { tree.Add(item); foreach (var child in item._children) Collect(child); }
    }

    internal void ReleaseAttachments()
    {
        Check();
        for (var i = _cleanup.Count - 1; i >= 0; i--) _cleanup[i]();
        _cleanup.Clear();
    }

    internal void InvalidateGrandchildren()
    {
        Check();
        foreach (var child in _children.ToArray()) child.InvalidateChildren();
        _grandchildGeneration++;
    }

    internal void InvalidateViews() { Check(); Version++; }

    internal void EnsureUnretained()
    {
        Check(); Context?.CheckOutsideCallback();
        if (Retainers != 0) throw new InvalidOperationException("A context or render container still retains this resource.");
        foreach (var child in _children)
            if (child.Retainers != 0) throw new InvalidOperationException("A context or render container still retains this resource.");
    }

    internal void InvalidateChildren()
    {
        Check();
        while (_children.Count != 0)
        {
            Lifetime? child = null;
            for (var i = _children.Count - 1; i >= 0; i--)
            {
                if (_children[i].Retainers == 0) { child = _children[i]; break; }
            }
            if (child == null) throw new InvalidOperationException("Resources are retained by an owner outside this context.");
            child.Dispose();
        }
        _children.Clear();
        _childGeneration++;
    }

    internal void Dispose()
    {
        if (Disposed) return;
        Check(); Context?.CheckOutsideCallback();
        if (Retainers != 0 || _contextUsers != 0)
            throw new InvalidOperationException("The resource is retained by a context, snapshot, or container. Dispose that owner first.");
        InvalidateChildren();
        // Native destruction can use attached source buffers and callback registrations.
        _destroy?.Invoke(); _safeHandle?.Dispose();
        for (var i = _cleanup.Count - 1; i >= 0; i--) _cleanup[i]();
        _cleanup.Clear(); Disposed = true;
        if (_registeredInParent && Parent != null)
        {
            Parent._children.Remove(this);
            _registeredInParent = false;
        }
        if (_pointer != 0)
        {
            var key = new RegistryKey(_pointer, _kind);
            lock (RegistrySync)
                if (Registry.TryGetValue(key, out var weak) && weak.TryGetTarget(out var value) && ReferenceEquals(value, this)) Registry.Remove(key);
        }
    }

    private sealed class CpuHandle(nint pointer, Action destroy) : SafeHandle(pointer, true)
    {
        public override bool IsInvalid => handle == 0;
        protected override bool ReleaseHandle() { destroy(); handle = 0; return true; }
    }
}

internal sealed class NoOpDisposable : IDisposable
{
    internal static readonly NoOpDisposable Instance = new();
    public void Dispose() { }
}

internal sealed class ReleaseAction(Action release) : IDisposable
{
    private Action? _release = release;
    public void Dispose() => Interlocked.Exchange(ref _release, null)?.Invoke();
}

internal readonly unsafe struct NativeView<T> where T : unmanaged
{
    private readonly T* _pointer;
    internal readonly Lifetime? Lifetime;
    private readonly int _frame;
    private readonly int _frameVersion;
    private readonly Context? _frameContext;
    private readonly int _version;

    internal NativeView(T* pointer, Lifetime? lifetime = null, bool frame = false)
    {
        _pointer = pointer;
        Lifetime = pointer == null ? null : lifetime ?? SdlSharp.ImGui.Lifetime.Capture(pointer);
        _frameContext = frame ? SdlSharp.ImGui.Context.TryGetCurrent() : null;
        _frame = frame && pointer != null && _frameContext != null ? IGSharp_GetFrameCount() : -1;
        _frameVersion = frame && Lifetime != null ? Lifetime.EffectiveFrameVersion : -1;
        _version = Lifetime?.Version ?? 0;
    }

    internal bool IsValid => _pointer != null
        && Lifetime is { Alive: true }
        && Lifetime.IsAccessibleOnCurrentThread
        && (Lifetime.Context == null || Lifetime.Context.IsCurrent)
        && Lifetime.Version == _version
        && (_frameVersion < 0 || Lifetime.EffectiveFrameVersion == _frameVersion)
        && (_frame < 0 || (_frameContext is { IsCurrent: true } && IGSharp_GetFrameCount() == _frame));

    internal T* Handle
    {
        get
        {
            if (_pointer == null) throw new InvalidOperationException("The ImGui view is empty.");
            Lifetime!.Check();
            if (!IsValid) throw new InvalidOperationException("The ImGui view expired after a frame change or mutation.");
            return _pointer;
        }
    }
}

// Keep SafeHandles alive and pin their release count for the full unmanaged call,
// including calls made through a temporary managed owner.
internal readonly struct NativeCallLease : IDisposable
{
    private readonly SafeHandle? _handle;
    private readonly object? _owner;
    internal NativeCallLease(SafeHandle? handle, object? owner = null)
    {
        _handle = handle; _owner = owner;
        if (handle != null) { var acquired = false; handle.DangerousAddRef(ref acquired); }
    }
    public void Dispose() { _handle?.DangerousRelease(); GC.KeepAlive(_owner); }
}
