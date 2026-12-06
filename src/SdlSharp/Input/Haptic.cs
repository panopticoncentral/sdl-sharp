// src/SdlSharp/Input/Haptic.cs
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Haptic;

namespace SdlSharp.Input;

/// <summary>
/// Managed wrapper for an SDL haptic (force feedback) device.
/// </summary>
public sealed unsafe class Haptic : IDisposable, IEquatable<Haptic>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal Native.SDL_Haptic* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private Native.SDL_Haptic* _handle;
    private Action<nint> _close = pointer => SDL_CloseHaptic((Native.SDL_Haptic*)pointer);

    internal Haptic(Native.SDL_Haptic* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Haptic), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Opens a haptic device by instance ID.</summary>
    public static Haptic Open(uint id) =>
        new(Check(SDL_OpenHaptic(new Native.SDL_HapticID(id))));

    /// <summary>Opens the haptic device associated with the mouse.</summary>
    public static Haptic OpenFromMouse() =>
        new(Check(SDL_OpenHapticFromMouse()));

    /// <summary>Opens the haptic device associated with a joystick, retaining the joystick until all references to the haptic device close.</summary>
    public static Haptic OpenFromJoystick(Joystick joystick) => OpenFromJoystickCore(joystick,
        pointer => (nint)Check(SDL_OpenHapticFromJoystick((Native.SDL_Joystick*)pointer)),
        pointer => SDL_CloseHaptic((Native.SDL_Haptic*)pointer));

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "The shared haptic lifetime owns the joystick lease until final close; failed opens release it immediately.")]
    internal static Haptic OpenFromJoystickCore(Joystick joystick, Func<nint, nint> open, Action<nint> close)
    {
        ArgumentNullException.ThrowIfNull(joystick);
        var pointer = (nint)joystick.Handle;
        var lease = joystick.Lifetime.Retain();
        nint handle = 0;
        try
        {
            handle = open(pointer);
            var result = new Haptic((Native.SDL_Haptic*)handle) { _close = close };
            result.Lifetime.AddCleanup(lease.Dispose);
            return result;
        }
        catch { if (handle != 0) close(handle); lease.Dispose(); throw; }
    }

    /// <summary>Gets the instance IDs of all connected haptic devices.</summary>
    /// <exception cref="SdlException">The device list could not be retrieved (an empty array is the no-devices result).</exception>
    public static uint[] GetDevices()
    {
        var ids = SDL_GetHaptics(out var count);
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

    /// <summary>Gets the name of a haptic device by instance ID.</summary>
    public static string? GetName(uint id) =>
        Marshal.PtrToStringUTF8((nint)SDL_GetHapticNameForID(new Native.SDL_HapticID(id)));

    /// <summary>Gets the name of this haptic device.</summary>
    public string? Name => Marshal.PtrToStringUTF8((nint)SDL_GetHapticName(Handle));

    /// <summary>Gets whether simple rumble is supported on this device.</summary>
    public bool RumbleSupported => SDL_HapticRumbleSupported(Handle);

    /// <summary>Initializes the device for simple rumble playback.</summary>
    public void InitRumble() => Check(SDL_InitHapticRumble(Handle));

    /// <summary>Plays a simple rumble effect.</summary>
    /// <param name="strength">Strength from 0.0 to 1.0.</param>
    /// <param name="durationMs">Duration in milliseconds.</param>
    public void PlayRumble(float strength, uint durationMs) =>
        Check(SDL_PlayHapticRumble(Handle, strength, durationMs));

    /// <summary>Plays a simple rumble effect.</summary>
    /// <param name="strength">Strength from 0.0 to 1.0.</param>
    /// <param name="duration">How long to rumble.</param>
    public void PlayRumble(float strength, TimeSpan duration) =>
        Check(SDL_PlayHapticRumble(Handle, strength, (uint)Math.Clamp(duration.TotalMilliseconds, 0, uint.MaxValue)));

    /// <summary>Stops the simple rumble on this device.</summary>
    public void StopRumble() => Check(SDL_StopHapticRumble(Handle));

    internal bool IsDisposed => _handle == null || !Lifetime.IsAlive;

    /// <summary>Gets the instance ID of this haptic device.</summary>
    public uint Id => CheckId(SDL_GetHapticID(Handle).Value);

    /// <summary>
    /// Gets an existing opened haptic device by instance ID, or <c>null</c> if none is open.
    /// The returned wrapper does not own the device; effects created through it track the
    /// underlying native device's lifetime independently of the borrowed wrapper.
    /// </summary>
    /// <param name="id">The haptic instance ID.</param>
    public static Haptic? FromId(uint id)
    {
        var handle = SDL_GetHapticFromID(new Native.SDL_HapticID(id));
        return handle == null ? null : new Haptic(handle, ownsHandle: false);
    }

    /// <summary>Gets the effect kinds and controls this device supports.</summary>
    public HapticFeatures Features => (HapticFeatures)SDL_GetHapticFeatures(Handle);

    /// <summary>Gets the number of axes the device can use for effects.</summary>
    public int NumAxes
    {
        get
        {
            var result = SDL_GetNumHapticAxes(Handle);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Gets how many effects the device can store.</summary>
    public int MaxEffects
    {
        get
        {
            var result = SDL_GetMaxHapticEffects(Handle);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Gets how many effects the device can play at the same time.</summary>
    public int MaxEffectsPlaying
    {
        get
        {
            var result = SDL_GetMaxHapticEffectsPlaying(Handle);
            if (result < 0) throw new SdlException();
            return result;
        }
    }

    /// <summary>Gets whether the mouse has haptic capabilities.</summary>
    public static bool IsMouseHaptic => SDL_IsMouseHaptic();

    /// <summary>Stops playback of all effects on this device.</summary>
    public void StopAllEffects() => Check(SDL_StopHapticEffects(Handle));

    /// <summary>Pauses effect playback on this device (device must support <see cref="HapticFeatures.Pause"/>).</summary>
    public void Pause() => Check(SDL_PauseHaptic(Handle));

    /// <summary>Resumes effect playback after <see cref="Pause"/>.</summary>
    public void Resume() => Check(SDL_ResumeHaptic(Handle));

    /// <summary>Sets the global gain (0-100; device must support <see cref="HapticFeatures.Gain"/>).</summary>
    /// <param name="gain">The gain percentage, 0 to 100.</param>
    public void SetGain(int gain) => Check(SDL_SetHapticGain(Handle, gain));

    /// <summary>Sets autocentering strength (0 = off, 100 = strongest; device must support <see cref="HapticFeatures.Autocenter"/>).</summary>
    /// <param name="autocenter">The autocenter percentage, 0 to 100.</param>
    public void SetAutocenter(int autocenter) => Check(SDL_SetHapticAutocenter(Handle, autocenter));

    private HapticEffect CreateEffectCore(Native.SDL_HapticEffect* native)
    {
        var id = SDL_CreateHapticEffect(Handle, native);
        if (id.Value < 0) throw new SdlException();
        return new HapticEffect(this, id.Value);
    }

    private bool SupportedCore(Native.SDL_HapticEffect* native) => SDL_HapticEffectSupported(Handle, native);

    /// <summary>Uploads a constant-force effect to the device.</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticConstantEffect effect)
    {
        var native = effect.ToNative();
        return CreateEffectCore(&native);
    }

    /// <summary>Uploads a periodic effect to the device.</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticPeriodicEffect effect)
    {
        var native = effect.ToNative();
        return CreateEffectCore(&native);
    }

    /// <summary>Uploads a condition effect to the device.</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticConditionEffect effect)
    {
        var native = effect.ToNative();
        return CreateEffectCore(&native);
    }

    /// <summary>Uploads a ramp effect to the device.</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticRampEffect effect)
    {
        var native = effect.ToNative();
        return CreateEffectCore(&native);
    }

    /// <summary>Uploads a left/right rumble effect to the device.</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticLeftRightEffect effect)
    {
        var native = effect.ToNative();
        return CreateEffectCore(&native);
    }

    /// <summary>Uploads a custom-waveform effect to the device (the sample data is copied by SDL).</summary>
    /// <param name="effect">The effect parameters.</param>
    public HapticEffect CreateEffect(in HapticCustomEffect effect)
    {
        fixed (ushort* data = effect.Data)
        {
            var native = effect.ToNative(data);
            return CreateEffectCore(&native);
        }
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticConstantEffect effect)
    {
        var native = effect.ToNative();
        return SupportedCore(&native);
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticPeriodicEffect effect)
    {
        var native = effect.ToNative();
        return SupportedCore(&native);
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticConditionEffect effect)
    {
        var native = effect.ToNative();
        return SupportedCore(&native);
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticRampEffect effect)
    {
        var native = effect.ToNative();
        return SupportedCore(&native);
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticLeftRightEffect effect)
    {
        var native = effect.ToNative();
        return SupportedCore(&native);
    }

    /// <summary>Gets whether the device supports the given effect (no-throw).</summary>
    /// <param name="effect">The effect parameters.</param>
    public bool SupportsEffect(in HapticCustomEffect effect)
    {
        fixed (ushort* data = effect.Data)
        {
            var native = effect.ToNative(data);
            return SupportedCore(&native);
        }
    }

    /// <inheritdoc/>
    public bool Equals(Haptic? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Haptic other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two haptic wrappers by underlying native identity.</summary>
    public static bool operator ==(Haptic? left, Haptic? right) => Equals(left, right);
    /// <summary>Compares two haptic wrappers by underlying native identity.</summary>
    public static bool operator !=(Haptic? left, Haptic? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                _close((nint)_handle);
            });
        }
        _handle = null;
    }
}
