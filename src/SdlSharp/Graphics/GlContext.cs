using System.Runtime.CompilerServices;
using SdlSharp.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Video;

namespace SdlSharp.Graphics;

/// <summary>
/// A managed wrapper around an SDL OpenGL context (SDL_GLContext).
/// </summary>
public sealed unsafe class GlContext : IDisposable, IEquatable<GlContext>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    /// <summary>
    /// The underlying native SDL_GLContext pointer.
    /// </summary>
    internal SDL_GLContextState* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private SDL_GLContextState* _handle;

    internal GlContext(SDL_GLContextState* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(GlContext), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>
    /// Makes this context the current OpenGL context for the given window. This is only
    /// needed when switching contexts or windows — <see cref="Window.CreateGlContext"/>
    /// already makes the new context current.
    /// </summary>
    /// <param name="window">The window to make this context current on.</param>
    /// <seealso cref="Window.CreateGlContext"/>
    /// <seealso cref="Window.GlSwap"/>
    public void MakeCurrent(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        Check(SDL_GL_MakeCurrent(window.Handle, Handle));
    }

    /// <summary>
    /// Detaches any current OpenGL context from the calling thread (for example, before making it current on another thread).
    /// </summary>
    /// <param name="window">An optional window, or null to unbind without a window.</param>
    public static void ClearCurrent(Window? window = null) =>
        Check(SDL_GL_MakeCurrent(window is not null ? window.Handle : null, null));

    /// <summary>
    /// Gets the currently active OpenGL context, as a non-owning wrapper, or <c>null</c> if no context is current.
    /// </summary>
    public static GlContext? Current
    {
        get
        {
            var handle = SDL_GL_GetCurrentContext();
            return handle == null ? null : new GlContext(handle, ownsHandle: false);
        }
    }

    /// <summary>
    /// Gets the window whose OpenGL context is current, as a non-owning wrapper, or <c>null</c> if no context is current.
    /// </summary>
    public static Window? CurrentWindow
    {
        get
        {
            var handle = SDL_GL_GetCurrentWindow();
            return handle == null ? null : new Window(handle, ownsHandle: false);
        }
    }

    private int _dependentCount;
    internal void ValidateDependentOwner() { _ = Handle; if (!_ownsHandle) throw new ArgumentException("Pass the original owning SDL wrapper; borrowed aliases cannot retain native lifetime."); }
    internal void RetainDependent() { ValidateDependentOwner(); Lifetime.AddLease(); Interlocked.Increment(ref _dependentCount); }
    internal void ReleaseDependent() { Interlocked.Decrement(ref _dependentCount); Lifetime.RemoveLease(); }

    /// <inheritdoc/>
    public bool Equals(GlContext? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GlContext other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);

    /// <summary>Compares two OpenGL context wrappers by underlying native identity.</summary>
    public static bool operator ==(GlContext? left, GlContext? right) => Equals(left, right);

    /// <summary>Compares two OpenGL context wrappers by underlying native identity.</summary>
    public static bool operator !=(GlContext? left, GlContext? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Volatile.Read(ref _dependentCount) != 0) throw new InvalidOperationException("Dispose dependent backends before this resource.");
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                _ = SDL_GL_DestroyContext(_handle);
            });
        }
        _handle = null;
    }
}
