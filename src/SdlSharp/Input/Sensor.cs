// src/SdlSharp/Input/Sensor.cs
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Sensor;

namespace SdlSharp.Input;

/// <summary>
/// Managed wrapper for an SDL sensor device.
/// </summary>
public sealed unsafe class Sensor : IDisposable, IEquatable<Sensor>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal Native.SDL_Sensor* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private Native.SDL_Sensor* _handle;

    internal Sensor(Native.SDL_Sensor* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Sensor), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>A constant for gravity in m/s², for use with accelerometer data.</summary>
    public const float StandardGravity = 9.80665f;

    /// <summary>Opens a sensor by instance ID.</summary>
    public static Sensor Open(uint id) =>
        new(Check(SDL_OpenSensor(id)));

    /// <summary>
    /// Gets an opened sensor by instance ID, or <c>null</c> if none is open.
    /// The returned wrapper does not own the sensor.
    /// </summary>
    /// <param name="id">The sensor instance ID.</param>
    public static Sensor? FromId(uint id)
    {
        var handle = SDL_GetSensorFromID(id);
        return handle == null ? null : new Sensor(handle, ownsHandle: false);
    }

    /// <summary>Gets the instance IDs of all connected sensors.</summary>
    /// <exception cref="SdlException">The sensor list could not be retrieved.</exception>
    public static uint[] GetDevices()
    {
        int count;
        var ids = SDL_GetSensors(&count);
        if (ids == null) throw new SdlException();
        try
        {
            var result = new uint[count];
            for (var i = 0; i < count; i++)
                result[i] = ids[i];
            return result;
        }
        finally
        {
            SDL_free(ids);
        }
    }

    /// <summary>Gets the name of a sensor by instance ID.</summary>
    public static string? GetName(uint id) =>
        Marshal.PtrToStringUTF8((nint)SDL_GetSensorNameForID(id));

    /// <summary>Gets the type of a sensor by instance ID.</summary>
    public static SensorType GetType(uint id) =>
        (SensorType)SDL_GetSensorTypeForID(id);

    /// <summary>Gets the name of this sensor.</summary>
    public string? Name => Marshal.PtrToStringUTF8((nint)SDL_GetSensorName(Handle));

    /// <summary>Gets the type of this sensor.</summary>
    public SensorType Type => (SensorType)SDL_GetSensorType(Handle);

    /// <summary>Gets the non-portable type of this sensor.</summary>
    public int NonPortableType => SDL_GetSensorNonPortableType(Handle);

    /// <summary>Gets the instance ID of this sensor.</summary>
    public uint Id => CheckId(SDL_GetSensorID(Handle));

    /// <summary>Gets the current sensor data.</summary>
    /// <param name="data">A span to receive the sensor data values.</param>
    public void GetData(Span<float> data)
    {
        var handle = Handle;
        if (data.IsEmpty) return;
        fixed (float* ptr = data)
            Check(SDL_GetSensorData(handle, ptr, data.Length));
    }

    /// <summary>Gets the properties associated with this sensor.</summary>
    public PropertyGroup Properties =>
        new(CheckId(SDL_GetSensorProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Updates the state of all open sensors.</summary>
    public static void Update() => SDL_UpdateSensors();

    /// <inheritdoc/>
    public bool Equals(Sensor? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Sensor other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two sensor wrappers by underlying native identity.</summary>
    public static bool operator ==(Sensor? left, Sensor? right) => Equals(left, right);
    /// <summary>Compares two sensor wrappers by underlying native identity.</summary>
    public static bool operator !=(Sensor? left, Sensor? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                SDL_CloseSensor(_handle);
            });
        }
        _handle = null;
    }
    /// <summary>Gets the platform-specific sensor type for a connected instance ID.</summary>
    public static int GetNonPortableType(uint id) => SDL_GetSensorNonPortableTypeForID(id);
}
