using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

using SdlSharp.Input;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Events;
using static SdlSharp.Native.Init;

namespace SdlSharp;

/// <summary>
/// Manages the SDL library lifecycle: initialization, metadata, and shutdown.
/// </summary>
public sealed unsafe class Application : IDisposable
{
    private static readonly Lock SessionGate = new();
    private static readonly Lock FilterSync = new();
    private static Application? _current;
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private bool _disposed;
    private static int _pendingOperations;

    internal static IDisposable BeginOperation()
    {
        Interlocked.Increment(ref _pendingOperations);
        return new SdlScope(() => Interlocked.Decrement(ref _pendingOperations), threadAffine: false);
    }

    internal static object? CurrentSession => _current;

    /// <summary>Rethrows the next exception caught at an SDL callback boundary.</summary>
    public static void ThrowPendingCallbackException() => CallbackErrors.ThrowPending();

    private sealed record PendingMainThread(Action Action, IDisposable Operation, bool Wait)
    {
        internal ExceptionDispatchInfo? Error;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void RunOnMainThreadCallback(void* userdata)
    {
        var handle = CallbackHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not PendingMainThread pending) return;
        try
        {
            pending.Action();
        }
        catch (Exception error)
        {
            if (pending.Wait) pending.Error = ExceptionDispatchInfo.Capture(error);
            else CallbackErrors.Capture(error);
        }
        finally { handle.Free(); pending.Operation.Dispose(); }
    }

    /// <summary>
    /// Initializes SDL with the specified subsystems.
    /// </summary>
    /// <param name="flags">The subsystems to initialize.</param>
    public Application(InitFlags flags)
    {
        lock (SessionGate)
        {
            if (_current != null) throw new InvalidOperationException("Only one SDL application may be active at a time.");
            Check(SDL_Init((Native.SDL_InitFlags)flags));
            _current = this;
        }
    }

    /// <summary>
    /// Initializes additional SDL subsystems.
    /// </summary>
    /// <param name="flags">The additional subsystems to initialize.</param>
    public static void InitSubSystem(InitFlags flags) =>
        Check(SDL_InitSubSystem((Native.SDL_InitFlags)flags));

    /// <summary>
    /// Shuts down specific SDL subsystems.
    /// </summary>
    /// <param name="flags">The subsystems to shut down.</param>
    public static void QuitSubSystem(InitFlags flags)
    {
        CallbackErrors.EnsureOutsideCallback();
        if (_current is { } current && (WasInit() & ~flags) == InitFlags.None)
            NativeLifetime.CheckSessionShutdown(current);
        SDL_QuitSubSystem((Native.SDL_InitFlags)flags);
    }

    /// <summary>
    /// Gets a mask of the currently initialized subsystems.
    /// </summary>
    /// <param name="flags">The subsystems to check, or 0 for all.</param>
    public static InitFlags WasInit(InitFlags flags = 0) =>
        (InitFlags)SDL_WasInit((Native.SDL_InitFlags)flags);

    /// <summary>
    /// Returns whether this is the main thread.
    /// </summary>
    public static bool IsMainThread => SDL_IsMainThread();

    /// <summary>
    /// Gets the current system theme (light, dark, or unknown).
    /// </summary>
    public static Graphics.SystemTheme SystemTheme => (Graphics.SystemTheme)Native.Video.SDL_GetSystemTheme();

    /// <summary>
    /// Runs an action on the main thread during event processing.
    /// If called from the main thread, the action executes immediately.
    /// </summary>
    /// <param name="action">The action to run on the main thread.</param>
    /// <param name="waitComplete">true to block until the action completes, false to return immediately.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "The lease is transferred to the returned scope or lifetime cleanup, which releases it exactly once.")]
    public static void RunOnMainThread(Action action, bool waitComplete = true)
    {
        ArgumentNullException.ThrowIfNull(action);
        var pending = new PendingMainThread(action, BeginOperation(), waitComplete);
        var handle = CallbackHandle.Alloc(pending);
        if (!SDL_RunOnMainThread(&RunOnMainThreadCallback, (void*)(nint)handle, waitComplete))
        {
            handle.Free(); pending.Operation.Dispose();
            throw new SdlException();
        }
        pending.Error?.Throw();
    }

    /// <summary>
    /// Sets basic metadata about the application.
    /// </summary>
    /// <param name="name">The name of the application.</param>
    /// <param name="version">The version of the application.</param>
    /// <param name="identifier">A unique reverse-domain identifier.</param>
    public static void SetMetadata(string? name, string? version, string? identifier)
    {
        using var nameUtf8 = Utf8Scratch.Optional(name, stackalloc byte[128], nameof(name));
        using var versionUtf8 = Utf8Scratch.Optional(version, stackalloc byte[64], nameof(version));
        using var idUtf8 = Utf8Scratch.Optional(identifier, stackalloc byte[128], nameof(identifier));
        Check(SDL_SetAppMetadata(nameUtf8.Span, versionUtf8.Span, idUtf8.Span));
    }

    /// <summary>
    /// Sets a specific metadata property.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The property value, or null to remove.</param>
    public static void SetMetadataProperty(string name, string? value)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        using var valUtf8 = Utf8Scratch.Optional(value, stackalloc byte[256], nameof(value));
        Check(SDL_SetAppMetadataProperty(nameUtf8.Span, valUtf8.Span));
    }

    /// <summary>
    /// Gets a metadata property value.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <returns>The property value, or null if not set.</returns>
    public static string? GetMetadataProperty(string name)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return Marshal.PtrToStringUTF8((nint)SDL_GetAppMetadataProperty(nameUtf8.Span));
    }

    /// <summary>
    /// Pumps the event loop, gathering pending input events.
    /// Must be called on the main thread.
    /// </summary>
    public static void PumpEvents() => Native.Events.SDL_PumpEvents();

    /// <summary>
    /// Handles a raw event before typed dispatch.
    /// </summary>
    /// <param name="e">The raw event.</param>
    public delegate void RawEventHandler(in RawEvent e);

    /// <summary>
    /// A predicate applied to a raw event at queue-insertion time (see
    /// <see cref="SetEventFilter"/> and <see cref="FilterEvents"/>). Return true to keep
    /// the event, false to drop it. The event's <see cref="RawEvent.Pointer"/> is only
    /// valid during the call.
    /// </summary>
    /// <param name="e">The raw event.</param>
    /// <returns>True to keep the event, false to drop it.</returns>
    public delegate bool RawEventPredicate(in RawEvent e);

    private static readonly Dictionary<RawEventHandler, CallbackHandle> WatchHandles = new();
    private static CallbackHandle _eventFilterHandle;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte WatchTrampoline(void* userdata, Native.SDL_Event* e)
    {
        try
        {
            using var callbackScope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is RawEventHandler handler)
                handler(new RawEvent((EventType)e->type, (nint)e));
        }
        catch (Exception error)
        {
            CallbackErrors.Capture(error);
            // A throwing watch must not drop the event or cross the boundary.
        }

        return 1; // Watches ignore the return value; keep the event regardless.
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte FilterTrampoline(void* userdata, Native.SDL_Event* e)
    {
        try
        {
            using var callbackScope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is not RawEventPredicate predicate) return 1;
            return predicate(new RawEvent((EventType)e->type, (nint)e)) ? (byte)1 : (byte)0;
        }
        catch (Exception error)
        {
            CallbackErrors.Capture(error);
            return 1; // On error keep the event rather than silently dropping it.
        }
    }

    /// <summary>
    /// Registers a callback invoked for every event as it is added to the queue. Watches
    /// may fire from the thread that pushes the event, including during
    /// <see cref="PumpEvents"/> or from SDL-internal threads. The same handler cannot be
    /// added twice.
    /// </summary>
    /// <param name="watch">The watch callback.</param>
    /// <exception cref="ArgumentException">The handler is already registered.</exception>
    public static void AddEventWatch(RawEventHandler watch)
    {
        ArgumentNullException.ThrowIfNull(watch);
        CallbackErrors.EnsureOutsideCallback();
        lock (WatchHandles)
        {
            if (WatchHandles.ContainsKey(watch))
            {
                throw new ArgumentException("This handler is already registered as an event watch.", nameof(watch));
            }

            var handle = CallbackHandle.Alloc(watch);
            if (!SDL_AddEventWatch(&WatchTrampoline, (void*)CallbackHandle.ToIntPtr(handle)))
            {
                handle.Free();
                throw new SdlException();
            }

            WatchHandles[watch] = handle;
        }
    }

    /// <summary>
    /// Removes a watch previously registered with <see cref="AddEventWatch"/>. Does nothing
    /// if the handler was not registered.
    /// </summary>
    /// <param name="watch">The watch callback to remove.</param>
    public static void RemoveEventWatch(RawEventHandler watch)
    {
        ArgumentNullException.ThrowIfNull(watch);
        CallbackErrors.EnsureOutsideCallback();
        CallbackHandle handle;
        lock (WatchHandles)
            if (!WatchHandles.Remove(watch, out handle)) return;
        SDL_RemoveEventWatch(&WatchTrampoline, (void*)CallbackHandle.ToIntPtr(handle));
        handle.Free();
    }

    /// <summary>
    /// Sets or clears (<c>null</c>) the event filter. Unlike <see cref="RawEventFilter"/>
    /// (which observes events during dispatch on the main loop), this filter runs at the
    /// moment an event is added to the queue — possibly on another thread — and dropping
    /// an event here prevents it from ever being queued. Only one filter is installed at a
    /// time; setting a new one replaces the previous.
    /// </summary>
    /// <param name="filter">The filter predicate, or <c>null</c> to clear.</param>
    public static void SetEventFilter(RawEventPredicate? filter)
    {
        CallbackErrors.EnsureOutsideCallback();
        CallbackHandle previous;
        lock (FilterSync)
        {
            previous = _eventFilterHandle;
            if (filter == null)
            {
                SDL_SetEventFilter(null, null);
                _eventFilterHandle = default;
            }
            else
            {
                var handle = CallbackHandle.Alloc(filter);
                SDL_SetEventFilter(&FilterTrampoline, (void*)CallbackHandle.ToIntPtr(handle));
                _eventFilterHandle = handle;
            }
        }

        if (previous.IsAllocated)
        {
            previous.Free();
        }
    }

    /// <summary>
    /// Runs a predicate over every event currently in the queue, removing those for which
    /// it returns false. This is a one-shot sweep and does not install a persistent filter.
    /// </summary>
    /// <param name="predicate">The predicate; return false to remove an event.</param>
    public static void FilterEvents(RawEventPredicate predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var handle = CallbackHandle.Alloc(predicate);
        try
        {
            SDL_FilterEvents(&FilterTrampoline, (void*)CallbackHandle.ToIntPtr(handle));
        }
        finally
        {
            handle.Free();
        }
    }

    // Replacing a single hub instance at Application.Dispose() guarantees no event
    // subscription can ever leak across SDL sessions when new events are added.
    private sealed class EventHub
    {
        public RawEventHandler? RawEventFilter;
        public Action<QuitEventArgs>? Quit;
        public Action<SystemEventArgs>? SystemEvent;
        public Action<KeyEventArgs>? KeyDown;
        public Action<KeyEventArgs>? KeyUp;
        public Action<TextInputEventArgs>? TextInput;
        public Action<MouseMotionEventArgs>? MouseMotion;
        public Action<MouseButtonEventArgs>? MouseButtonDown;
        public Action<MouseButtonEventArgs>? MouseButtonUp;
        public Action<MouseWheelEventArgs>? MouseWheel;
        public Action<WindowEventArgs>? Window;
        public Action<UserEventArgs>? UserEvent;
        public Action<DisplayEventArgs>? Display;
        public Action<InputDeviceEventArgs>? KeyboardAdded;
        public Action<InputDeviceEventArgs>? KeyboardRemoved;
        public Action<InputDeviceEventArgs>? MouseAdded;
        public Action<InputDeviceEventArgs>? MouseRemoved;
        public Action<TextEditingEventArgs>? TextEditing;
        public Action<TextEditingCandidatesEventArgs>? TextEditingCandidates;
        public Action<JoyAxisEventArgs>? JoystickAxisMotion;
        public Action<JoyBallEventArgs>? JoystickBallMotion;
        public Action<JoyHatEventArgs>? JoystickHatMotion;
        public Action<JoyButtonEventArgs>? JoystickButtonDown;
        public Action<JoyButtonEventArgs>? JoystickButtonUp;
        public Action<JoyDeviceEventArgs>? JoystickAdded;
        public Action<JoyDeviceEventArgs>? JoystickRemoved;
        public Action<JoyDeviceEventArgs>? JoystickUpdateComplete;
        public Action<JoyBatteryEventArgs>? JoystickBatteryUpdated;
        public Action<GamepadAxisEventArgs>? GamepadAxisMotion;
        public Action<GamepadButtonEventArgs>? GamepadButtonDown;
        public Action<GamepadButtonEventArgs>? GamepadButtonUp;
        public Action<GamepadDeviceEventArgs>? GamepadAdded;
        public Action<GamepadDeviceEventArgs>? GamepadRemoved;
        public Action<GamepadDeviceEventArgs>? GamepadRemapped;
        public Action<GamepadDeviceEventArgs>? GamepadUpdateComplete;
        public Action<GamepadDeviceEventArgs>? GamepadSteamHandleUpdated;
        public Action<GamepadTouchpadEventArgs>? GamepadTouchpadDown;
        public Action<GamepadTouchpadEventArgs>? GamepadTouchpadMotion;
        public Action<GamepadTouchpadEventArgs>? GamepadTouchpadUp;
        public Action<GamepadSensorEventArgs>? GamepadSensorUpdate;
        public Action<TouchFingerEventArgs>? FingerDown;
        public Action<TouchFingerEventArgs>? FingerUp;
        public Action<TouchFingerEventArgs>? FingerMotion;
        public Action<TouchFingerEventArgs>? FingerCanceled;
        public Action<PinchFingerEventArgs>? PinchBegin;
        public Action<PinchFingerEventArgs>? PinchUpdate;
        public Action<PinchFingerEventArgs>? PinchEnd;
        public Action<PenProximityEventArgs>? PenProximityIn;
        public Action<PenProximityEventArgs>? PenProximityOut;
        public Action<PenTouchEventArgs>? PenDown;
        public Action<PenTouchEventArgs>? PenUp;
        public Action<PenMotionEventArgs>? PenMotion;
        public Action<PenButtonEventArgs>? PenButtonDown;
        public Action<PenButtonEventArgs>? PenButtonUp;
        public Action<PenAxisEventArgs>? PenAxisMotion;
        public Action<DropEventArgs>? Drop;
        public Action<ClipboardEventArgs>? ClipboardUpdate;
        public Action<SensorEventArgs>? SensorUpdate;
        public Action<AudioDeviceEventArgs>? AudioDeviceEvent;
        public Action<CameraDeviceEventArgs>? CameraDeviceEvent;
        public Action<RenderEventArgs>? RenderEvent;
    }

    private static EventHub _events = new();

    /// <summary>
    /// Raised for every polled event before typed dispatch. The event's
    /// <see cref="RawEvent.Pointer"/> is only valid during the callback.
    /// </summary>
    public static event RawEventHandler? RawEventFilter { add => _events.RawEventFilter += value; remove => _events.RawEventFilter -= value; }

    /// <summary>Raised when the user requests a quit (e.g. closes the last window).</summary>
    public static event Action<QuitEventArgs>? Quit { add => _events.Quit += value; remove => _events.Quit -= value; }

    /// <summary>Raised for application and system lifecycle events (theme, locale, keymap, low memory, background/foreground, screen keyboard).</summary>
    public static event Action<SystemEventArgs>? SystemEvent { add => _events.SystemEvent += value; remove => _events.SystemEvent -= value; }

    /// <summary>Raised when a key is pressed.</summary>
    public static event Action<KeyEventArgs>? KeyDown { add => _events.KeyDown += value; remove => _events.KeyDown -= value; }

    /// <summary>Raised when a key is released.</summary>
    public static event Action<KeyEventArgs>? KeyUp { add => _events.KeyUp += value; remove => _events.KeyUp -= value; }

    /// <summary>Raised when text is entered via the keyboard.</summary>
    public static event Action<TextInputEventArgs>? TextInput { add => _events.TextInput += value; remove => _events.TextInput -= value; }

    /// <summary>Raised when the mouse moves.</summary>
    public static event Action<MouseMotionEventArgs>? MouseMotion { add => _events.MouseMotion += value; remove => _events.MouseMotion -= value; }

    /// <summary>Raised when a mouse button is pressed.</summary>
    public static event Action<MouseButtonEventArgs>? MouseButtonDown { add => _events.MouseButtonDown += value; remove => _events.MouseButtonDown -= value; }

    /// <summary>Raised when a mouse button is released.</summary>
    public static event Action<MouseButtonEventArgs>? MouseButtonUp { add => _events.MouseButtonUp += value; remove => _events.MouseButtonUp -= value; }

    /// <summary>Raised when the mouse wheel is scrolled.</summary>
    public static event Action<MouseWheelEventArgs>? MouseWheel { add => _events.MouseWheel += value; remove => _events.MouseWheel -= value; }

    /// <summary>Raised for window events (shown, hidden, moved, resized, etc.).</summary>
    public static event Action<WindowEventArgs>? Window { add => _events.Window += value; remove => _events.Window -= value; }

    /// <summary>Raised for user-defined events (see <see cref="RegisterEvents"/>).</summary>
    public static event Action<UserEventArgs>? UserEvent { add => _events.UserEvent += value; remove => _events.UserEvent -= value; }

    /// <summary>Raised for display events (orientation, connect/disconnect, moved, etc.).</summary>
    public static event Action<DisplayEventArgs>? Display { add => _events.Display += value; remove => _events.Display -= value; }

    /// <summary>Raised when a keyboard is connected.</summary>
    public static event Action<InputDeviceEventArgs>? KeyboardAdded { add => _events.KeyboardAdded += value; remove => _events.KeyboardAdded -= value; }
    /// <summary>Raised when a keyboard is disconnected.</summary>
    public static event Action<InputDeviceEventArgs>? KeyboardRemoved { add => _events.KeyboardRemoved += value; remove => _events.KeyboardRemoved -= value; }
    /// <summary>Raised when a mouse is connected.</summary>
    public static event Action<InputDeviceEventArgs>? MouseAdded { add => _events.MouseAdded += value; remove => _events.MouseAdded -= value; }
    /// <summary>Raised when a mouse is disconnected.</summary>
    public static event Action<InputDeviceEventArgs>? MouseRemoved { add => _events.MouseRemoved += value; remove => _events.MouseRemoved -= value; }

    /// <summary>Raised while composing text through an IME.</summary>
    public static event Action<TextEditingEventArgs>? TextEditing { add => _events.TextEditing += value; remove => _events.TextEditing -= value; }
    /// <summary>Raised when the IME candidate list changes.</summary>
    public static event Action<TextEditingCandidatesEventArgs>? TextEditingCandidates { add => _events.TextEditingCandidates += value; remove => _events.TextEditingCandidates -= value; }

    /// <summary>Raised on joystick axis motion.</summary>
    public static event Action<JoyAxisEventArgs>? JoystickAxisMotion { add => _events.JoystickAxisMotion += value; remove => _events.JoystickAxisMotion -= value; }
    /// <summary>Raised on joystick trackball motion.</summary>
    public static event Action<JoyBallEventArgs>? JoystickBallMotion { add => _events.JoystickBallMotion += value; remove => _events.JoystickBallMotion -= value; }
    /// <summary>Raised on joystick hat motion.</summary>
    public static event Action<JoyHatEventArgs>? JoystickHatMotion { add => _events.JoystickHatMotion += value; remove => _events.JoystickHatMotion -= value; }
    /// <summary>Raised when a joystick button is pressed.</summary>
    public static event Action<JoyButtonEventArgs>? JoystickButtonDown { add => _events.JoystickButtonDown += value; remove => _events.JoystickButtonDown -= value; }
    /// <summary>Raised when a joystick button is released.</summary>
    public static event Action<JoyButtonEventArgs>? JoystickButtonUp { add => _events.JoystickButtonUp += value; remove => _events.JoystickButtonUp -= value; }
    /// <summary>Raised when a joystick is connected.</summary>
    public static event Action<JoyDeviceEventArgs>? JoystickAdded { add => _events.JoystickAdded += value; remove => _events.JoystickAdded -= value; }
    /// <summary>Raised when a joystick is disconnected.</summary>
    public static event Action<JoyDeviceEventArgs>? JoystickRemoved { add => _events.JoystickRemoved += value; remove => _events.JoystickRemoved -= value; }
    /// <summary>Raised when a joystick finishes an update cycle.</summary>
    public static event Action<JoyDeviceEventArgs>? JoystickUpdateComplete { add => _events.JoystickUpdateComplete += value; remove => _events.JoystickUpdateComplete -= value; }
    /// <summary>Raised when a joystick battery level changes.</summary>
    public static event Action<JoyBatteryEventArgs>? JoystickBatteryUpdated { add => _events.JoystickBatteryUpdated += value; remove => _events.JoystickBatteryUpdated -= value; }

    /// <summary>Raised on gamepad axis motion.</summary>
    public static event Action<GamepadAxisEventArgs>? GamepadAxisMotion { add => _events.GamepadAxisMotion += value; remove => _events.GamepadAxisMotion -= value; }
    /// <summary>Raised when a gamepad button is pressed.</summary>
    public static event Action<GamepadButtonEventArgs>? GamepadButtonDown { add => _events.GamepadButtonDown += value; remove => _events.GamepadButtonDown -= value; }
    /// <summary>Raised when a gamepad button is released.</summary>
    public static event Action<GamepadButtonEventArgs>? GamepadButtonUp { add => _events.GamepadButtonUp += value; remove => _events.GamepadButtonUp -= value; }
    /// <summary>Raised when a gamepad is connected.</summary>
    public static event Action<GamepadDeviceEventArgs>? GamepadAdded { add => _events.GamepadAdded += value; remove => _events.GamepadAdded -= value; }
    /// <summary>Raised when a gamepad is disconnected.</summary>
    public static event Action<GamepadDeviceEventArgs>? GamepadRemoved { add => _events.GamepadRemoved += value; remove => _events.GamepadRemoved -= value; }
    /// <summary>Raised when a gamepad mapping is updated.</summary>
    public static event Action<GamepadDeviceEventArgs>? GamepadRemapped { add => _events.GamepadRemapped += value; remove => _events.GamepadRemapped -= value; }
    /// <summary>Raised when a gamepad finishes an update cycle.</summary>
    public static event Action<GamepadDeviceEventArgs>? GamepadUpdateComplete { add => _events.GamepadUpdateComplete += value; remove => _events.GamepadUpdateComplete -= value; }
    /// <summary>Raised when a gamepad's Steam handle changes.</summary>
    public static event Action<GamepadDeviceEventArgs>? GamepadSteamHandleUpdated { add => _events.GamepadSteamHandleUpdated += value; remove => _events.GamepadSteamHandleUpdated -= value; }
    /// <summary>Raised when a gamepad touchpad finger touches down.</summary>
    public static event Action<GamepadTouchpadEventArgs>? GamepadTouchpadDown { add => _events.GamepadTouchpadDown += value; remove => _events.GamepadTouchpadDown -= value; }
    /// <summary>Raised when a gamepad touchpad finger moves.</summary>
    public static event Action<GamepadTouchpadEventArgs>? GamepadTouchpadMotion { add => _events.GamepadTouchpadMotion += value; remove => _events.GamepadTouchpadMotion -= value; }
    /// <summary>Raised when a gamepad touchpad finger lifts.</summary>
    public static event Action<GamepadTouchpadEventArgs>? GamepadTouchpadUp { add => _events.GamepadTouchpadUp += value; remove => _events.GamepadTouchpadUp -= value; }
    /// <summary>Raised on a gamepad sensor update.</summary>
    public static event Action<GamepadSensorEventArgs>? GamepadSensorUpdate { add => _events.GamepadSensorUpdate += value; remove => _events.GamepadSensorUpdate -= value; }

    /// <summary>Raised when a finger touches down.</summary>
    public static event Action<TouchFingerEventArgs>? FingerDown { add => _events.FingerDown += value; remove => _events.FingerDown -= value; }
    /// <summary>Raised when a finger lifts.</summary>
    public static event Action<TouchFingerEventArgs>? FingerUp { add => _events.FingerUp += value; remove => _events.FingerUp -= value; }
    /// <summary>Raised when a finger moves.</summary>
    public static event Action<TouchFingerEventArgs>? FingerMotion { add => _events.FingerMotion += value; remove => _events.FingerMotion -= value; }
    /// <summary>Raised when a finger touch is canceled.</summary>
    public static event Action<TouchFingerEventArgs>? FingerCanceled { add => _events.FingerCanceled += value; remove => _events.FingerCanceled -= value; }
    /// <summary>Raised when a pinch gesture begins.</summary>
    public static event Action<PinchFingerEventArgs>? PinchBegin { add => _events.PinchBegin += value; remove => _events.PinchBegin -= value; }
    /// <summary>Raised as a pinch gesture updates.</summary>
    public static event Action<PinchFingerEventArgs>? PinchUpdate { add => _events.PinchUpdate += value; remove => _events.PinchUpdate -= value; }
    /// <summary>Raised when a pinch gesture ends.</summary>
    public static event Action<PinchFingerEventArgs>? PinchEnd { add => _events.PinchEnd += value; remove => _events.PinchEnd -= value; }

    /// <summary>Raised when a pen enters proximity.</summary>
    public static event Action<PenProximityEventArgs>? PenProximityIn { add => _events.PenProximityIn += value; remove => _events.PenProximityIn -= value; }
    /// <summary>Raised when a pen leaves proximity.</summary>
    public static event Action<PenProximityEventArgs>? PenProximityOut { add => _events.PenProximityOut += value; remove => _events.PenProximityOut -= value; }
    /// <summary>Raised when a pen touches down.</summary>
    public static event Action<PenTouchEventArgs>? PenDown { add => _events.PenDown += value; remove => _events.PenDown -= value; }
    /// <summary>Raised when a pen lifts.</summary>
    public static event Action<PenTouchEventArgs>? PenUp { add => _events.PenUp += value; remove => _events.PenUp -= value; }
    /// <summary>Raised when a pen moves.</summary>
    public static event Action<PenMotionEventArgs>? PenMotion { add => _events.PenMotion += value; remove => _events.PenMotion -= value; }
    /// <summary>Raised when a pen button is pressed.</summary>
    public static event Action<PenButtonEventArgs>? PenButtonDown { add => _events.PenButtonDown += value; remove => _events.PenButtonDown -= value; }
    /// <summary>Raised when a pen button is released.</summary>
    public static event Action<PenButtonEventArgs>? PenButtonUp { add => _events.PenButtonUp += value; remove => _events.PenButtonUp -= value; }
    /// <summary>Raised on a pen axis change.</summary>
    public static event Action<PenAxisEventArgs>? PenAxisMotion { add => _events.PenAxisMotion += value; remove => _events.PenAxisMotion -= value; }

    /// <summary>Raised for each drop event (begin, file, text, position, complete).</summary>
    public static event Action<DropEventArgs>? Drop { add => _events.Drop += value; remove => _events.Drop -= value; }

    /// <summary>Raised when the clipboard contents change.</summary>
    public static event Action<ClipboardEventArgs>? ClipboardUpdate { add => _events.ClipboardUpdate += value; remove => _events.ClipboardUpdate -= value; }

    /// <summary>Raised on a sensor update.</summary>
    public static event Action<SensorEventArgs>? SensorUpdate { add => _events.SensorUpdate += value; remove => _events.SensorUpdate -= value; }

    /// <summary>Raised on audio-device hotplug (added, removed, format changed).</summary>
    public static event Action<AudioDeviceEventArgs>? AudioDeviceEvent { add => _events.AudioDeviceEvent += value; remove => _events.AudioDeviceEvent -= value; }

    /// <summary>Raised on camera-device hotplug/permission changes.</summary>
    public static event Action<CameraDeviceEventArgs>? CameraDeviceEvent { add => _events.CameraDeviceEvent += value; remove => _events.CameraDeviceEvent -= value; }

    /// <summary>Raised on render target/device reset or loss.</summary>
    public static event Action<RenderEventArgs>? RenderEvent { add => _events.RenderEvent += value; remove => _events.RenderEvent -= value; }

    /// <summary>
    /// Allocates a contiguous block of user event types for use with <see cref="PushUserEvent"/>.
    /// </summary>
    /// <param name="count">The number of event types to allocate.</param>
    /// <returns>The first allocated event type; subsequent types are consecutive.</returns>
    /// <exception cref="SdlException">No more user event types are available.</exception>
    public static EventType RegisterEvents(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        var first = SDL_RegisterEvents(count);
        if (first == 0)
        {
            throw new SdlException();
        }

        return (EventType)first;
    }

    /// <summary>
    /// Pushes a user-defined event onto the queue. Register the type with
    /// <see cref="RegisterEvents"/> first. Any memory referenced by <paramref name="data1"/>
    /// or <paramref name="data2"/> is owned by the caller and must outlive the event's dispatch.
    /// </summary>
    /// <param name="type">A type obtained from <see cref="RegisterEvents"/>.</param>
    /// <param name="code">A user-defined code.</param>
    /// <param name="data1">A user-defined pointer, or 0.</param>
    /// <param name="data2">A user-defined pointer, or 0.</param>
    /// <param name="windowId">An optional associated window ID, or 0.</param>
    /// <returns>True if the event was queued; false if a filter dropped it.</returns>
    public static bool PushUserEvent(EventType type, int code, nint data1 = 0, nint data2 = 0, uint windowId = 0)
    {
        if (type < EventType.User || type > EventType.Last)
            throw new ArgumentOutOfRangeException(nameof(type), "User events must use a type registered via RegisterEvents (at or above EventType.User).");

        var e = new Native.SDL_Event
        {
            user = new Native.SDL_UserEvent
            {
                type = (uint)type,
                windowID = new Native.SDL_WindowID(windowId),
                code = code,
                data1 = (void*)data1,
                data2 = (void*)data2,
            }
        };

        return SDL_PushEvent(&e);
    }

    /// <summary>
    /// Polls all pending events and dispatches them to the appropriate event handlers.
    /// Must be called on the main thread. Returns true if a quit event was received.
    /// </summary>
    /// <returns>True if a quit event was received.</returns>
    public static bool DispatchEvents()
    {
        Native.SDL_Event e;
        var gotQuit = false;

        while (SDL_PollEvent(&e))
        {
            if (DispatchOne(&e))
            {
                gotQuit = true;
            }
        }

        return gotQuit;
    }

    /// <summary>
    /// Waits for the next event (up to an optional timeout), then dispatches it through
    /// the same filter and typed-handler path as <see cref="DispatchEvents"/>.
    /// Must be called on the main thread.
    /// </summary>
    /// <param name="timeoutMilliseconds">Maximum time to wait, or -1 to wait indefinitely.</param>
    /// <returns>True if an event was dispatched, false if the wait timed out.</returns>
    public static bool WaitDispatchEvent(int timeoutMilliseconds = -1) =>
        WaitDispatchEvent(out _, timeoutMilliseconds);

    /// <summary>
    /// Waits for the next event (up to an optional timeout), dispatches it, and reports whether it was a quit event.
    /// Must be called on the main thread.
    /// </summary>
    /// <param name="gotQuit">Set to true if the dispatched event was a quit event.</param>
    /// <param name="timeoutMilliseconds">Maximum time to wait, or -1 to wait indefinitely.</param>
    /// <returns>True if an event was dispatched, false if the wait timed out.</returns>
    public static bool WaitDispatchEvent(out bool gotQuit, int timeoutMilliseconds = -1)
    {
        Native.SDL_Event e;
        var got = timeoutMilliseconds < 0
            ? SDL_WaitEvent(&e)
            : SDL_WaitEventTimeout(&e, timeoutMilliseconds);

        if (!got)
        {
            gotQuit = false;
            return false;
        }

        gotQuit = DispatchOne(&e);
        return true;
    }

    private static bool DispatchOne(Native.SDL_Event* ep)
    {
        ref var e = ref *ep;
        var events = _events;
        var gotQuit = false;

        events.RawEventFilter?.Invoke(new RawEvent((EventType)e.type, (nint)ep));

        switch ((Native.SDL_EventType)e.type)
        {
            case Native.SDL_EventType.SDL_EVENT_QUIT:
                gotQuit = true;
                events.Quit?.Invoke(new QuitEventArgs());
                break;

            case Native.SDL_EventType.SDL_EVENT_KEY_DOWN:
            case Native.SDL_EventType.SDL_EVENT_KEY_UP:
                var keyHandler = e.type == (uint)Native.SDL_EventType.SDL_EVENT_KEY_DOWN ? events.KeyDown : events.KeyUp;
                keyHandler?.Invoke(new KeyEventArgs(
                    e.key.windowID.Value,
                    (Scancode)e.key.scancode,
                    (Keycode)e.key.key,
                    (KeyModifiers)e.key.mod,
                    e.key.down != 0,
                    e.key.repeat != 0));
                break;

            case Native.SDL_EventType.SDL_EVENT_TEXT_INPUT:
                events.TextInput?.Invoke(new TextInputEventArgs(
                    e.text.windowID.Value,
                    Marshal.PtrToStringUTF8((nint)e.text.text)));
                break;

            case Native.SDL_EventType.SDL_EVENT_MOUSE_MOTION:
                events.MouseMotion?.Invoke(new MouseMotionEventArgs(
                    e.motion.windowID.Value,
                    e.motion.x, e.motion.y,
                    e.motion.xrel, e.motion.yrel,
                    (MouseButtonMask)e.motion.state));
                break;

            case Native.SDL_EventType.SDL_EVENT_MOUSE_BUTTON_DOWN:
            case Native.SDL_EventType.SDL_EVENT_MOUSE_BUTTON_UP:
                var btnHandler = e.type == (uint)Native.SDL_EventType.SDL_EVENT_MOUSE_BUTTON_DOWN ? events.MouseButtonDown : events.MouseButtonUp;
                btnHandler?.Invoke(new MouseButtonEventArgs(
                    e.button.windowID.Value,
                    (MouseButton)e.button.button,
                    e.button.down != 0,
                    e.button.clicks,
                    e.button.x, e.button.y));
                break;

            case Native.SDL_EventType.SDL_EVENT_MOUSE_WHEEL:
                events.MouseWheel?.Invoke(new MouseWheelEventArgs(
                    e.wheel.windowID.Value,
                    e.wheel.x, e.wheel.y,
                    e.wheel.mouse_x, e.wheel.mouse_y,
                    (MouseWheelDirection)e.wheel.direction));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_WINDOW_FIRST and <= Native.SDL_EventType.SDL_EVENT_WINDOW_LAST:
                events.Window?.Invoke(new WindowEventArgs(
                    (EventType)e.type,
                    e.window.windowID.Value,
                    e.window.data1, e.window.data2));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_USER:
                events.UserEvent?.Invoke(new UserEventArgs(
                    (EventType)e.type,
                    e.user.windowID.Value,
                    e.user.code,
                    (nint)e.user.data1,
                    (nint)e.user.data2));
                break;

            default:
                DispatchExtended(events, ref e);
                break;
        }

        return gotQuit;
    }

    private static void DispatchExtended(EventHub events, ref Native.SDL_Event e)
    {
        switch ((Native.SDL_EventType)e.type)
        {
            case Native.SDL_EventType.SDL_EVENT_TERMINATING:
            case Native.SDL_EventType.SDL_EVENT_LOW_MEMORY:
            case Native.SDL_EventType.SDL_EVENT_WILL_ENTER_BACKGROUND:
            case Native.SDL_EventType.SDL_EVENT_DID_ENTER_BACKGROUND:
            case Native.SDL_EventType.SDL_EVENT_WILL_ENTER_FOREGROUND:
            case Native.SDL_EventType.SDL_EVENT_DID_ENTER_FOREGROUND:
            case Native.SDL_EventType.SDL_EVENT_LOCALE_CHANGED:
            case Native.SDL_EventType.SDL_EVENT_SYSTEM_THEME_CHANGED:
            case Native.SDL_EventType.SDL_EVENT_KEYMAP_CHANGED:
            case Native.SDL_EventType.SDL_EVENT_SCREEN_KEYBOARD_SHOWN:
            case Native.SDL_EventType.SDL_EVENT_SCREEN_KEYBOARD_HIDDEN:
                events.SystemEvent?.Invoke(new SystemEventArgs((EventType)e.type));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_DISPLAY_FIRST and <= Native.SDL_EventType.SDL_EVENT_DISPLAY_LAST:
                events.Display?.Invoke(new DisplayEventArgs(
                    (EventType)e.type, e.display.displayID.Value, e.display.data1, e.display.data2));
                break;

            case Native.SDL_EventType.SDL_EVENT_KEYBOARD_ADDED:
                events.KeyboardAdded?.Invoke(new InputDeviceEventArgs(e.kdevice.which));
                break;
            case Native.SDL_EventType.SDL_EVENT_KEYBOARD_REMOVED:
                events.KeyboardRemoved?.Invoke(new InputDeviceEventArgs(e.kdevice.which));
                break;
            case Native.SDL_EventType.SDL_EVENT_MOUSE_ADDED:
                events.MouseAdded?.Invoke(new InputDeviceEventArgs(e.mdevice.which));
                break;
            case Native.SDL_EventType.SDL_EVENT_MOUSE_REMOVED:
                events.MouseRemoved?.Invoke(new InputDeviceEventArgs(e.mdevice.which));
                break;

            case Native.SDL_EventType.SDL_EVENT_TEXT_EDITING:
                events.TextEditing?.Invoke(new TextEditingEventArgs(
                    e.edit.windowID.Value,
                    Marshal.PtrToStringUTF8((nint)e.edit.text),
                    e.edit.start, e.edit.length));
                break;
            case Native.SDL_EventType.SDL_EVENT_TEXT_EDITING_CANDIDATES:
                events.TextEditingCandidates?.Invoke(new TextEditingCandidatesEventArgs(
                    e.editCandidates.windowID.Value,
                    ReadStringArray(e.editCandidates.candidates, e.editCandidates.num_candidates),
                    e.editCandidates.selected_candidate,
                    e.editCandidates.horizontal != 0));
                break;

            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_AXIS_MOTION:
                events.JoystickAxisMotion?.Invoke(new JoyAxisEventArgs(e.jaxis.which.Value, e.jaxis.axis, e.jaxis.value));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_BALL_MOTION:
                events.JoystickBallMotion?.Invoke(new JoyBallEventArgs(e.jball.which.Value, e.jball.ball, e.jball.xrel, e.jball.yrel));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_HAT_MOTION:
                events.JoystickHatMotion?.Invoke(new JoyHatEventArgs(e.jhat.which.Value, e.jhat.hat, (HatPosition)e.jhat.value));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_BUTTON_DOWN:
                events.JoystickButtonDown?.Invoke(new JoyButtonEventArgs(e.jbutton.which.Value, e.jbutton.button, e.jbutton.down != 0));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_BUTTON_UP:
                events.JoystickButtonUp?.Invoke(new JoyButtonEventArgs(e.jbutton.which.Value, e.jbutton.button, e.jbutton.down != 0));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_ADDED:
                events.JoystickAdded?.Invoke(new JoyDeviceEventArgs(e.jdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_REMOVED:
                events.JoystickRemoved?.Invoke(new JoyDeviceEventArgs(e.jdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_UPDATE_COMPLETE:
                events.JoystickUpdateComplete?.Invoke(new JoyDeviceEventArgs(e.jdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_JOYSTICK_BATTERY_UPDATED:
                events.JoystickBatteryUpdated?.Invoke(new JoyBatteryEventArgs(
                    e.jbattery.which.Value, (PowerState)e.jbattery.state, e.jbattery.percent));
                break;

            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_AXIS_MOTION:
                events.GamepadAxisMotion?.Invoke(new GamepadAxisEventArgs(e.gaxis.which.Value, (GamepadAxis)(sbyte)e.gaxis.axis, e.gaxis.value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_BUTTON_DOWN:
                events.GamepadButtonDown?.Invoke(new GamepadButtonEventArgs(e.gbutton.which.Value, (GamepadButton)(sbyte)e.gbutton.button, e.gbutton.down != 0));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_BUTTON_UP:
                events.GamepadButtonUp?.Invoke(new GamepadButtonEventArgs(e.gbutton.which.Value, (GamepadButton)(sbyte)e.gbutton.button, e.gbutton.down != 0));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_ADDED:
                events.GamepadAdded?.Invoke(new GamepadDeviceEventArgs(e.gdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_REMOVED:
                events.GamepadRemoved?.Invoke(new GamepadDeviceEventArgs(e.gdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_REMAPPED:
                events.GamepadRemapped?.Invoke(new GamepadDeviceEventArgs(e.gdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_UPDATE_COMPLETE:
                events.GamepadUpdateComplete?.Invoke(new GamepadDeviceEventArgs(e.gdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_STEAM_HANDLE_UPDATED:
                events.GamepadSteamHandleUpdated?.Invoke(new GamepadDeviceEventArgs(e.gdevice.which.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_TOUCHPAD_DOWN:
                events.GamepadTouchpadDown?.Invoke(ToTouchpadArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_TOUCHPAD_MOTION:
                events.GamepadTouchpadMotion?.Invoke(ToTouchpadArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_TOUCHPAD_UP:
                events.GamepadTouchpadUp?.Invoke(ToTouchpadArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_GAMEPAD_SENSOR_UPDATE:
                events.GamepadSensorUpdate?.Invoke(new GamepadSensorEventArgs(
                    e.gsensor.which.Value, (SensorType)e.gsensor.sensor,
                    e.gsensor.data[0], e.gsensor.data[1], e.gsensor.data[2],
                    e.gsensor.sensor_timestamp));
                break;

            case Native.SDL_EventType.SDL_EVENT_FINGER_DOWN:
                events.FingerDown?.Invoke(ToFingerArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_FINGER_UP:
                events.FingerUp?.Invoke(ToFingerArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_FINGER_MOTION:
                events.FingerMotion?.Invoke(ToFingerArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_FINGER_CANCELED:
                events.FingerCanceled?.Invoke(ToFingerArgs(ref e));
                break;
            case Native.SDL_EventType.SDL_EVENT_PINCH_BEGIN:
                events.PinchBegin?.Invoke(new PinchFingerEventArgs(e.pinch.scale, e.pinch.windowID.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_PINCH_UPDATE:
                events.PinchUpdate?.Invoke(new PinchFingerEventArgs(e.pinch.scale, e.pinch.windowID.Value));
                break;
            case Native.SDL_EventType.SDL_EVENT_PINCH_END:
                events.PinchEnd?.Invoke(new PinchFingerEventArgs(e.pinch.scale, e.pinch.windowID.Value));
                break;

            case Native.SDL_EventType.SDL_EVENT_PEN_PROXIMITY_IN:
                events.PenProximityIn?.Invoke(new PenProximityEventArgs(e.pproximity.windowID.Value, e.pproximity.which, (PenInput)e.pproximity.pen_state, (PenDeviceType)e.pproximity.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_PROXIMITY_OUT:
                events.PenProximityOut?.Invoke(new PenProximityEventArgs(e.pproximity.windowID.Value, e.pproximity.which, (PenInput)e.pproximity.pen_state, (PenDeviceType)e.pproximity.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_DOWN:
                events.PenDown?.Invoke(new PenTouchEventArgs(e.ptouch.windowID.Value, e.ptouch.which, e.ptouch.x, e.ptouch.y, e.ptouch.eraser != 0, e.ptouch.down != 0, (PenInput)e.ptouch.pen_state, (PenDeviceType)e.ptouch.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_UP:
                events.PenUp?.Invoke(new PenTouchEventArgs(e.ptouch.windowID.Value, e.ptouch.which, e.ptouch.x, e.ptouch.y, e.ptouch.eraser != 0, e.ptouch.down != 0, (PenInput)e.ptouch.pen_state, (PenDeviceType)e.ptouch.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_MOTION:
                events.PenMotion?.Invoke(new PenMotionEventArgs(e.pmotion.windowID.Value, e.pmotion.which, e.pmotion.x, e.pmotion.y, (PenInput)e.pmotion.pen_state, (PenDeviceType)e.pmotion.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_BUTTON_DOWN:
                events.PenButtonDown?.Invoke(new PenButtonEventArgs(e.pbutton.windowID.Value, e.pbutton.which, e.pbutton.x, e.pbutton.y, e.pbutton.button, e.pbutton.down != 0, (PenInput)e.pbutton.pen_state, (PenDeviceType)e.pbutton.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_BUTTON_UP:
                events.PenButtonUp?.Invoke(new PenButtonEventArgs(e.pbutton.windowID.Value, e.pbutton.which, e.pbutton.x, e.pbutton.y, e.pbutton.button, e.pbutton.down != 0, (PenInput)e.pbutton.pen_state, (PenDeviceType)e.pbutton.device_type));
                break;
            case Native.SDL_EventType.SDL_EVENT_PEN_AXIS:
                events.PenAxisMotion?.Invoke(new PenAxisEventArgs(e.paxis.windowID.Value, e.paxis.which, e.paxis.x, e.paxis.y, (PenAxis)e.paxis.axis, e.paxis.value, (PenInput)e.paxis.pen_state, (PenDeviceType)e.paxis.device_type));
                break;

            case Native.SDL_EventType.SDL_EVENT_DROP_FILE:
            case Native.SDL_EventType.SDL_EVENT_DROP_TEXT:
            case Native.SDL_EventType.SDL_EVENT_DROP_BEGIN:
            case Native.SDL_EventType.SDL_EVENT_DROP_COMPLETE:
            case Native.SDL_EventType.SDL_EVENT_DROP_POSITION:
                events.Drop?.Invoke(new DropEventArgs(
                    (EventType)e.type, e.drop.windowID.Value, e.drop.x, e.drop.y,
                    Marshal.PtrToStringUTF8((nint)e.drop.source),
                    Marshal.PtrToStringUTF8((nint)e.drop.data)));
                break;

            case Native.SDL_EventType.SDL_EVENT_CLIPBOARD_UPDATE:
                events.ClipboardUpdate?.Invoke(new ClipboardEventArgs(
                    e.clipboard.owner != 0,
                    ReadStringArray(e.clipboard.mime_types, e.clipboard.num_mime_types)));
                break;

            case Native.SDL_EventType.SDL_EVENT_SENSOR_UPDATE:
                events.SensorUpdate?.Invoke(ToSensorArgs(ref e));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_AUDIO_DEVICE_ADDED and <= Native.SDL_EventType.SDL_EVENT_AUDIO_DEVICE_FORMAT_CHANGED:
                events.AudioDeviceEvent?.Invoke(new AudioDeviceEventArgs(
                    (EventType)e.type, e.adevice.which.Value, e.adevice.recording != 0));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_CAMERA_DEVICE_ADDED and <= Native.SDL_EventType.SDL_EVENT_CAMERA_DEVICE_DENIED:
                events.CameraDeviceEvent?.Invoke(new CameraDeviceEventArgs((EventType)e.type, e.cdevice.which.Value));
                break;

            case >= Native.SDL_EventType.SDL_EVENT_RENDER_TARGETS_RESET and <= Native.SDL_EventType.SDL_EVENT_RENDER_DEVICE_LOST:
                events.RenderEvent?.Invoke(new RenderEventArgs((EventType)e.type, e.render.windowID.Value));
                break;
        }
    }

    private static GamepadTouchpadEventArgs ToTouchpadArgs(ref Native.SDL_Event e) =>
        new(e.gtouchpad.which.Value, e.gtouchpad.touchpad, e.gtouchpad.finger, e.gtouchpad.x, e.gtouchpad.y, e.gtouchpad.pressure);

    private static TouchFingerEventArgs ToFingerArgs(ref Native.SDL_Event e) =>
        new(e.tfinger.touchID, e.tfinger.fingerID, e.tfinger.x, e.tfinger.y, e.tfinger.dx, e.tfinger.dy, e.tfinger.pressure, e.tfinger.windowID.Value);

    private static SensorEventArgs ToSensorArgs(ref Native.SDL_Event e)
    {
        SensorData data = default;
        for (var i = 0; i < 6; i++)
        {
            data[i] = e.sensor.data[i];
        }

        return new SensorEventArgs(e.sensor.which, data, e.sensor.sensor_timestamp);
    }

    private static string?[] ReadStringArray(byte** array, int count)
    {
        if (array == null || count <= 0)
        {
            return [];
        }

        var result = new string?[count];
        for (var i = 0; i < count; i++)
        {
            result[i] = Marshal.PtrToStringUTF8((nint)array[i]);
        }

        return result;
    }

    /// <summary>Gets whether at least one event of the given type is queued.</summary>
    /// <param name="type">The event type.</param>
    public static bool HasEvent(EventType type) => SDL_HasEvent((uint)type);

    /// <summary>Gets whether at least one event in the inclusive type range is queued.</summary>
    /// <param name="minType">The lowest event type.</param>
    /// <param name="maxType">The highest event type.</param>
    public static bool HasEvents(EventType minType, EventType maxType) =>
        SDL_HasEvents((uint)minType, (uint)maxType);

    /// <summary>Removes all queued events of the given type.</summary>
    /// <param name="type">The event type to flush.</param>
    public static void FlushEvent(EventType type) => SDL_FlushEvent((uint)type);

    /// <summary>Removes all queued events in the inclusive type range.</summary>
    /// <param name="minType">The lowest event type.</param>
    /// <param name="maxType">The highest event type.</param>
    public static void FlushEvents(EventType minType, EventType maxType) =>
        SDL_FlushEvents((uint)minType, (uint)maxType);

    /// <summary>Enables or disables processing of the given event type.</summary>
    /// <param name="type">The event type.</param>
    /// <param name="enabled">True to enable, false to disable.</param>
    public static void SetEventEnabled(EventType type, bool enabled) =>
        SDL_SetEventEnabled((uint)type, enabled);

    /// <summary>Gets whether the given event type is currently enabled.</summary>
    /// <param name="type">The event type.</param>
    public static bool IsEventEnabled(EventType type) => SDL_EventEnabled((uint)type);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        if (_thread != Environment.CurrentManagedThreadId) throw new InvalidOperationException("Dispose the application on its creating thread.");
        CallbackErrors.EnsureOutsideCallback();
        if (Volatile.Read(ref _pendingOperations) != 0) throw new InvalidOperationException("Complete or dispose outstanding SDL operations first.");
        NativeLifetime.CheckSessionShutdown(this);

        CallbackHandle previousFilter;
        lock (FilterSync)
        {
            SDL_SetEventFilter(null, null);
            previousFilter = _eventFilterHandle;
            _eventFilterHandle = default;
        }
        previousFilter.Free();

        RawEventHandler[] watches;
        lock (WatchHandles) watches = WatchHandles.Keys.ToArray();
        foreach (var watch in watches) RemoveEventWatch(watch);

        SdlLog.SetOutputFunction(null);
        SdlAssert.SetAssertionHandler(null);
        Mouse.SetRelativeTransform(null);
        Keyboard.ReleaseNames();
        if ((WasInit(InitFlags.Video) & InitFlags.Video) != 0)
            Native.Clipboard.SDL_ClearClipboardData();

        SDL_Quit();
        NativeLifetime.EndSession(this);
        _events = new();
        _disposed = true;
        lock (SessionGate) _current = null;
    }

    /// <summary>Reads a batch from the event queue and invokes a callback for each event while its native data is valid. Returns the number read. Set remove to false to peek.</summary>
    public static int ReadEvents(RawEventHandler callback, int maximumCount = 64, bool remove = true, EventType minimum = 0, EventType maximum = (EventType)0xFFFF)
    {
        ArgumentNullException.ThrowIfNull(callback);
        ArgumentOutOfRangeException.ThrowIfNegative(maximumCount);
        if (maximumCount == 0) return 0;

        Native.SDL_Event[]? rented = null;
        Span<Native.SDL_Event> events = maximumCount <= 64
            ? stackalloc Native.SDL_Event[maximumCount]
            : (rented = ArrayPool<Native.SDL_Event>.Shared.Rent(maximumCount)).AsSpan(0, maximumCount);
        try
        {
            fixed (Native.SDL_Event* data = events)
            {
                var count = SDL_PeepEvents(data, maximumCount, remove ? Native.SDL_EventAction.SDL_GETEVENT : Native.SDL_EventAction.SDL_PEEKEVENT, (uint)minimum, (uint)maximum);
                if (count < 0) throw new SdlException();
                for (var i = 0; i < count; i++) callback(new RawEvent((EventType)data[i].type, (nint)(data + i)));
                return count;
            }
        }
        finally
        {
            if (rented is not null) ArrayPool<Native.SDL_Event>.Shared.Return(rented);
        }
    }
}
