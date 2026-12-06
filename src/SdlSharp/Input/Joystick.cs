// src/SdlSharp/Input/Joystick.cs
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using SdlSharp.Graphics;
using static SdlSharp.Native.Common;
using static SdlSharp.Native.Joystick;

namespace SdlSharp.Input;

/// <summary>
/// Managed wrapper for an SDL joystick device.
/// </summary>
public sealed unsafe class Joystick : IDisposable, IEquatable<Joystick>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal Native.SDL_Joystick* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private Native.SDL_Joystick* _handle;

    internal Joystick(Native.SDL_Joystick* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Joystick), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Opens a joystick by instance ID.</summary>
    public static Joystick Open(uint id) =>
        new(Check(SDL_OpenJoystick(new Native.SDL_JoystickID(id))));

    /// <summary>Gets the instance IDs of all connected joysticks.</summary>
    /// <exception cref="SdlException">The joystick list could not be retrieved.</exception>
    public static uint[] GetDevices()
    {
        int count;
        var ids = SDL_GetJoysticks(&count);
        if (ids == null) throw new SdlException();
        try
        {
            var result = new uint[count];
            for (var i = 0; i < count; i++)
                result[i] = ids[i].Value;
            return result;
        }
        finally
        {
            SDL_free(ids);
        }
    }

    /// <summary>Gets the name of a joystick by instance ID.</summary>
    public static string? GetName(uint id) =>
        Marshal.PtrToStringUTF8((nint)SDL_GetJoystickNameForID(new Native.SDL_JoystickID(id)));

    /// <summary>Gets the type of a joystick by instance ID.</summary>
    public static JoystickType GetType(uint id) =>
        (JoystickType)SDL_GetJoystickTypeForID(new Native.SDL_JoystickID(id));

    /// <summary>Gets the name of this joystick.</summary>
    public string? Name => Marshal.PtrToStringUTF8((nint)SDL_GetJoystickName(Handle));

    /// <summary>Gets the type of this joystick.</summary>
    public JoystickType Type => (JoystickType)SDL_GetJoystickType(Handle);

    /// <summary>Gets the number of axes.</summary>
    public int NumAxes { get { var r = SDL_GetNumJoystickAxes(Handle); return r < 0 ? throw new SdlException() : r; } }

    /// <summary>Gets the number of trackballs.</summary>
    public int NumBalls { get { var r = SDL_GetNumJoystickBalls(Handle); return r < 0 ? throw new SdlException() : r; } }

    /// <summary>Gets the number of hats.</summary>
    public int NumHats { get { var r = SDL_GetNumJoystickHats(Handle); return r < 0 ? throw new SdlException() : r; } }

    /// <summary>Gets the number of buttons.</summary>
    public int NumButtons { get { var r = SDL_GetNumJoystickButtons(Handle); return r < 0 ? throw new SdlException() : r; } }

    /// <summary>Gets the current value of an axis.</summary>
    public short GetAxis(int index) => SDL_GetJoystickAxis(Handle, index);

    /// <summary>
    /// Gets the initial state of an axis, if the axis reported one when the
    /// joystick was opened.
    /// </summary>
    /// <param name="axis">The zero-based axis index.</param>
    /// <param name="state">Receives the initial axis value, or 0 when none was reported.</param>
    /// <returns>True if the axis has an initial state; false otherwise. A false
    /// return is not an error — many axes simply report no initial value.</returns>
    public bool GetAxisInitialState(int axis, out short state)
    {
        short s;
        var result = SDL_GetJoystickAxisInitialState(Handle, axis, &s);
        state = s;
        return result;
    }

    /// <summary>Gets the current position of a hat.</summary>
    public HatPosition GetHat(int index) => (HatPosition)SDL_GetJoystickHat(Handle, index);

    /// <summary>Gets the current state of a button.</summary>
    public bool GetButton(int index) => SDL_GetJoystickButton(Handle, index);

    /// <summary>Gets the connection state of this joystick.</summary>
    public JoystickConnectionState ConnectionState =>
        (JoystickConnectionState)SDL_GetJoystickConnectionState(Handle);

    /// <summary>Updates the state of all open joysticks.</summary>
    public static void Update() => SDL_UpdateJoysticks();

    /// <summary>Gets whether any joystick is currently connected.</summary>
    public static bool HasJoystick => SDL_HasJoystick();

    /// <summary>Gets the instance ID of this joystick.</summary>
    public uint Id => CheckId(SDL_GetJoystickID(Handle).Value);

    /// <summary>Gets the joystick associated with an instance ID, or null if none. The returned wrapper does not own the handle.</summary>
    public static Joystick? FromId(uint id)
    {
        var handle = SDL_GetJoystickFromID(new Native.SDL_JoystickID(id));
        return handle == null ? null : new Joystick(handle, ownsHandle: false);
    }

    /// <summary>Gets the joystick associated with a player index, or null. The returned wrapper does not own the handle.</summary>
    public static Joystick? FromPlayerIndex(int playerIndex)
    {
        var handle = SDL_GetJoystickFromPlayerIndex(playerIndex);
        return handle == null ? null : new Joystick(handle, ownsHandle: false);
    }

    /// <summary>Gets whether this joystick is still connected.</summary>
    public bool Connected => SDL_JoystickConnected(Handle);

    /// <summary>Gets the GUID identifying this joystick model.</summary>
    public SdlGuid Guid => new(SDL_GetJoystickGUID(Handle));

    /// <summary>Gets the GUID for a joystick instance ID.</summary>
    public static SdlGuid GetGuidForId(uint id) => new(SDL_GetJoystickGUIDForID(new Native.SDL_JoystickID(id)));

    /// <summary>Gets the USB vendor ID, or 0 if unavailable.</summary>
    public ushort Vendor => SDL_GetJoystickVendor(Handle);

    /// <summary>Gets the USB vendor ID for a joystick instance ID, or 0 if unavailable.</summary>
    public static ushort GetVendorForId(uint id) => SDL_GetJoystickVendorForID(new Native.SDL_JoystickID(id));

    /// <summary>Gets the USB product ID, or 0 if unavailable.</summary>
    public ushort Product => SDL_GetJoystickProduct(Handle);

    /// <summary>Gets the USB product ID for a joystick instance ID, or 0 if unavailable.</summary>
    public static ushort GetProductForId(uint id) => SDL_GetJoystickProductForID(new Native.SDL_JoystickID(id));

    /// <summary>Gets the product version, or 0 if unavailable.</summary>
    public ushort ProductVersion => SDL_GetJoystickProductVersion(Handle);

    /// <summary>Gets the product version for a joystick instance ID, or 0 if unavailable.</summary>
    public static ushort GetProductVersionForId(uint id) => SDL_GetJoystickProductVersionForID(new Native.SDL_JoystickID(id));

    /// <summary>Gets the firmware version, or 0 if unavailable.</summary>
    public ushort FirmwareVersion => SDL_GetJoystickFirmwareVersion(Handle);

    /// <summary>Gets the serial number, or null if unavailable.</summary>
    public string? Serial => Marshal.PtrToStringUTF8((nint)SDL_GetJoystickSerial(Handle));

    /// <summary>Gets the implementation-dependent path, or null if unavailable.</summary>
    public string? Path => Marshal.PtrToStringUTF8((nint)SDL_GetJoystickPath(Handle));

    /// <summary>Gets the implementation-dependent path for a joystick instance ID, or null if unavailable.</summary>
    public static string? GetPathForId(uint id) =>
        Marshal.PtrToStringUTF8((nint)SDL_GetJoystickPathForID(new Native.SDL_JoystickID(id)));

    /// <summary>Gets the properties of this joystick (capability flags — names in <see cref="JoystickProperties"/>). Owned by SDL.</summary>
    public PropertyGroup Properties => new(CheckId(SDL_GetJoystickProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>
    /// Gets or sets the player index. The getter returns -1 when no player index is
    /// available for this joystick; setting -1 clears the index.
    /// </summary>
    public int PlayerIndex
    {
        get => SDL_GetJoystickPlayerIndex(Handle);
        set => Check(SDL_SetJoystickPlayerIndex(Handle, value));
    }

    /// <summary>Gets the player index for an instance ID, or -1.</summary>
    public static int GetPlayerIndexForId(uint id) => SDL_GetJoystickPlayerIndexForID(new Native.SDL_JoystickID(id));

    /// <summary>
    /// Gets the battery state. This method does not throw on failure — unlike the
    /// <c>Check</c>-wrapped methods in this class, failure is reported by returning
    /// <see cref="PowerState.Error"/>, which callers must handle.
    /// </summary>
    /// <param name="percent">Receives the charge percentage, or -1 if unknown.</param>
    /// <returns>The power state (<see cref="PowerState.Error"/> on failure).</returns>
    public PowerState GetPowerInfo(out int percent)
    {
        int p;
        var state = SDL_GetJoystickPowerInfo(Handle, &p);
        percent = p;
        return (PowerState)state;
    }

    /// <summary>
    /// Rumbles the joystick. Zero intensities stop rumbling. Throws <see cref="SdlException"/>
    /// on devices without rumble support. The rumble command is processed when events are
    /// pumped (<see cref="Update"/> or the event loop).
    /// </summary>
    /// <param name="lowFrequency">Low-frequency (left) motor intensity.</param>
    /// <param name="highFrequency">High-frequency (right) motor intensity.</param>
    /// <param name="duration">How long to rumble.</param>
    public void Rumble(ushort lowFrequency, ushort highFrequency, TimeSpan duration) =>
        Check(SDL_RumbleJoystick(Handle, lowFrequency, highFrequency, ToMilliseconds(duration)));

    /// <summary>
    /// Rumbles the triggers. Throws <see cref="SdlException"/> on devices without trigger
    /// rumble support. The rumble command is processed when events are pumped
    /// (<see cref="Update"/> or the event loop).
    /// </summary>
    /// <param name="left">Left trigger motor intensity.</param>
    /// <param name="right">Right trigger motor intensity.</param>
    /// <param name="duration">How long to rumble.</param>
    public void RumbleTriggers(ushort left, ushort right, TimeSpan duration) =>
        Check(SDL_RumbleJoystickTriggers(Handle, left, right, ToMilliseconds(duration)));

    /// <summary>
    /// Sets the LED color. Alpha is ignored. Throws <see cref="SdlException"/> on devices
    /// without an LED — query <see cref="JoystickProperties.CapRgbLed"/> via
    /// <see cref="Properties"/> to check support first.
    /// </summary>
    public void SetLed(Color color) => Check(SDL_SetJoystickLED(Handle, color.R, color.G, color.B));

    /// <summary>Sends a device-specific effect packet.</summary>
    public void SendEffect(ReadOnlySpan<byte> data)
    {
        var handle = Handle;
        if (data.IsEmpty) return;
        fixed (byte* p = data)
            Check(SDL_SendJoystickEffect(handle, p, data.Length));
    }

    /// <summary>Gets a trackball's movement delta since the last poll.</summary>
    public void GetBall(int ball, out int deltaX, out int deltaY)
    {
        int dx, dy;
        Check(SDL_GetJoystickBall(Handle, ball, &dx, &dy));
        deltaX = dx;
        deltaY = dy;
    }

    /// <summary>Enables or disables joystick event polling delivery.</summary>
    public static void SetEventsEnabled(bool enabled) => SDL_SetJoystickEventsEnabled(enabled);

    /// <summary>Gets whether joystick events are enabled.</summary>
    public static bool EventsEnabled => SDL_JoystickEventsEnabled();

    /// <summary>Gets whether this joystick has haptic (force feedback) capabilities.</summary>
    public bool IsHaptic => Native.Haptic.SDL_IsJoystickHaptic(Handle);

    /// <summary>Minimum value a joystick axis reports.</summary>
    public const short AxisMin = Native.Joystick.SDL_JOYSTICK_AXIS_MIN;

    /// <summary>Maximum value a joystick axis reports.</summary>
    public const short AxisMax = Native.Joystick.SDL_JOYSTICK_AXIS_MAX;

    private static uint ToMilliseconds(TimeSpan duration) =>
        (uint)Math.Clamp(duration.TotalMilliseconds, 0, uint.MaxValue);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                SDL_CloseJoystick(_handle);
            });
        }
        _handle = null;
    }
    /// <summary>Locks joystick state until the scope is disposed on this thread.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "The lease is transferred to the returned scope or lifetime cleanup, which releases it exactly once.")]
    public static SdlScope Lock()
    {
        var operation = Application.BeginOperation();
        SDL_LockJoysticks();
        return new SdlScope(() => { SDL_UnlockJoysticks(); operation.Dispose(); });
    }
    /// <summary>Returns whether an instance is a virtual joystick.</summary>
    public static bool IsVirtual(uint id) => SDL_IsJoystickVirtual(id);
    /// <summary>Queues an axis value for a virtual joystick.</summary>
    public void SetVirtualAxis(int axis, short value) => Check(SDL_SetJoystickVirtualAxis(Handle, axis, value));
    /// <summary>Queues relative ball motion for a virtual joystick.</summary>
    public void SetVirtualBall(int ball, short x, short y) => Check(SDL_SetJoystickVirtualBall(Handle, ball, x, y));
    /// <summary>Queues a button value for a virtual joystick.</summary>
    public void SetVirtualButton(int button, bool down) => Check(SDL_SetJoystickVirtualButton(Handle, button, down));
    /// <summary>Queues a hat value for a virtual joystick.</summary>
    public void SetVirtualHat(int hat, HatPosition position) => Check(SDL_SetJoystickVirtualHat(Handle, hat, (byte)position));
    /// <summary>Queues a touchpad contact for a virtual joystick.</summary>
    public void SetVirtualTouchpad(int touchpad, int finger, bool down, float x, float y, float pressure) => Check(SDL_SetJoystickVirtualTouchpad(Handle, touchpad, finger, down, x, y, pressure));
    /// <summary>Queues sensor values with a nanosecond timestamp for a virtual joystick.</summary>
    public void SendVirtualSensorData(SensorType type, ulong timestamp, ReadOnlySpan<float> data)
    {
        var handle = Handle;
        if (data.IsEmpty) return;
        fixed (float* values = data) Check(SDL_SendJoystickVirtualSensorData(handle, (Native.SDL_SensorType)type, timestamp, values, data.Length));
    }

    /// <inheritdoc/>
    public bool Equals(Joystick? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Joystick other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two joystick wrappers by underlying native identity.</summary>
    public static bool operator ==(Joystick? left, Joystick? right) => Equals(left, right);
    /// <summary>Compares two joystick wrappers by underlying native identity.</summary>
    public static bool operator !=(Joystick? left, Joystick? right) => !Equals(left, right);
}
