using static SdlSharp.ImGui.Native;
namespace SdlSharp.ImGui;

/// <summary>Owns an ImGui context and its resources on one thread. Dispose deterministically.</summary>
public sealed unsafe class Context : IDisposable
{
    private static readonly Lock ContextsSync = new();
    private static readonly Dictionary<nint, WeakReference<Context>> Contexts = [];
    private static Context? _current;
    private static int _abiValidated;

    private IGSharp_Context* _handle;
    private int _callbackDepth;
    internal readonly Dictionary<nint, Stack<StateStorageScope>> StorageScopes = [];
    internal readonly Stack<nint> TableHostWindows = [];
    internal nint? DragSourceHostWindow;

    internal void EnsureStorageRestored()
    {
        CheckCurrent();
        if (StorageScopes.Count != 0) throw new InvalidOperationException("Dispose state-storage scopes before ending or starting a frame.");
    }

    internal void EnsureWindowStorageRestored()
    {
        CheckCurrent();
        if (StorageScopes.ContainsKey((nint)IGSharp_GetWindowDrawList())) throw new InvalidOperationException("Dispose this window's state-storage scopes before ending it.");
    }

    internal void CheckOutsideCallback() { if (_callbackDepth != 0) throw new InvalidOperationException("This operation is not allowed during a native callback."); }

    internal readonly ref struct CallbackScope(Context? context)
    {
        public void Dispose()
        {
            if (context != null) context._callbackDepth--;
        }
    }

    internal CallbackScope EnterCallback()
    {
        CheckCurrent();
        _callbackDepth++;
        return new CallbackScope(this);
    }

    internal static CallbackScope TryEnterCallback()
    {
        var current = TryGetCurrent();
        if (current == null) return default;
        current.CheckCurrent();
        current._callbackDepth++;
        return new CallbackScope(current);
    }

    private readonly int _thread = Environment.CurrentManagedThreadId;
    internal Lifetime Lifetime { get; }
    internal IGSharp_Context* Handle { get { CheckAccess(); return _handle; } }

    private Context(IGSharp_Context* handle)
    {
        _handle = handle;
        Lifetime = new((nint)handle, this, kind: typeof(IGSharp_Context));
        lock (ContextsSync) Contexts[(nint)handle] = new(this);
    }

    /// <summary>Creates and activates a context with its own font atlas.</summary>
    public static Context Create() => CreateCore(null);

    /// <summary>Creates a context retaining a shared, owned font atlas until context disposal.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "The lease is transferred to the context lifetime, or disposed in the catch path.")]
    public static Context Create(OwnedFontAtlas sharedAtlas)
    {
        ArgumentNullException.ThrowIfNull(sharedAtlas);
        var atlas = sharedAtlas.Atlas;
        var retention = atlas.Lifetime.RetainContextUser();
        try { var context = CreateCore(atlas.Handle); context.Lifetime.AddCleanup(retention.Dispose); return context; }
        catch { retention.Dispose(); throw; }
    }

    private static Context CreateCore(IGSharp_FontAtlas* atlas)
    {
        if (TryGetCurrent() is { _callbackDepth: > 0 }) throw new InvalidOperationException("A native callback cannot create another context.");
        EnsureAbiValidated();
        var handle = IGSharp_CreateContext(atlas);
        if (handle == null) throw new OutOfMemoryException();
        IGSharp_SetCurrentContext(handle);
        var context = new Context(handle);
        Volatile.Write(ref _current, context);
        if (atlas == null) _ = new Lifetime((nint)IGSharp_GetIO()->Fonts, context, context.Lifetime, kind: typeof(IGSharp_FontAtlas));
        return context;
    }

    private static void EnsureAbiValidated()
    {
        if (Volatile.Read(ref _abiValidated) != 0) return;
        ValidateAbi();
        Volatile.Write(ref _abiValidated, 1);
    }

    /// <summary>The active managed context; throws when none is active.</summary>
    public static Context Current => TryGetCurrent() ?? throw new InvalidOperationException("No managed ImGui context is current.");

    internal static Context? TryGetCurrent()
    {
        var cached = Volatile.Read(ref _current);
        if (cached is { _handle: not null }) return cached;
        return null;
    }

    /// <summary>Whether this context has been disposed.</summary>
    public bool IsDisposed => _handle == null;

    /// <summary>Whether this context is currently active.</summary>
    public bool IsCurrent => _handle != null && ReferenceEquals(Volatile.Read(ref _current), this);

    internal void CheckAccess()
    {
        ObjectDisposedException.ThrowIf(_handle == null, this);
        if (_thread != Environment.CurrentManagedThreadId) throw new InvalidOperationException("Use this context on its creating thread.");
    }

    internal void CheckCurrent()
    {
        CheckAccess();
        if (!IsCurrent) throw new InvalidOperationException("The resource's ImGui context is not current. Use Context.Enter().");
    }

    /// <summary>Makes this context current.</summary>
    public void MakeCurrent()
    {
        CheckAccess();
        if (TryGetCurrent() is { _callbackDepth: > 0 } active && !ReferenceEquals(active, this))
            throw new InvalidOperationException("A native callback cannot switch contexts.");
        IGSharp_SetCurrentContext(_handle);
        Volatile.Write(ref _current, this);
    }

    /// <summary>Activates this context until the returned scope is disposed, then restores the previous context.</summary>
    public IDisposable Enter()
    {
        CheckAccess();
        var previous = TryGetCurrent();
        MakeCurrent();
        return new ReleaseAction(() =>
        {
            if (_thread != Environment.CurrentManagedThreadId) throw new InvalidOperationException("Dispose a context scope on its creating thread.");
            if (previous is { IsDisposed: false }) previous.MakeCurrent();
            else
            {
                TryGetCurrent()?.CheckOutsideCallback();
                IGSharp_SetCurrentContext(null);
                Volatile.Write(ref _current, null);
            }
        });
    }

    /// <summary>Starts a headless/custom-backend frame after IO has been configured.</summary>
    public void NewFrame()
    {
        CheckCurrent();
        CheckOutsideCallback();
        EnsureStorageRestored();
        TableHostWindows.Clear();
        DragSourceHostWindow = null;
        ImGui.ReleaseFrameCallbacks();
        Lifetime.AdvanceFrame();
        IGSharp_NewFrame();
    }

    /// <summary>Disposes owned children before destroying the context, restoring the previous context when possible.</summary>
    public void Dispose()
    {
        if (_handle == null) return;
        CheckAccess();
        if (_callbackDepth != 0) throw new InvalidOperationException("A context cannot be disposed from inside a native callback.");
        var previous = TryGetCurrent();
        MakeCurrent();
        var pointer = (nint)_handle;
        try
        {
            Lifetime.EnsureContextCanDispose();
            DrawList.ReleaseFrame(pointer);
            Lifetime.Dispose();
            IGSharp_DestroyContext(_handle);
            _handle = null;
            PlatformIO.ReleaseContext(pointer);
            Io.ReleaseContext(pointer);
            ImGui.ReleaseContext(pointer);
            DrawList.ReleaseContext(pointer);
            lock (ContextsSync) Contexts.Remove(pointer);
        }
        finally
        {
            var restore = previous is { IsDisposed: false } ? previous : null;
            IGSharp_SetCurrentContext(restore != null ? restore._handle : null);
            Volatile.Write(ref _current, restore);
        }
    }
}
