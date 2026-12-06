using System.Runtime.InteropServices;
using SdlSharp.Native;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Camera;

namespace SdlSharp.Graphics;

/// <summary>
/// Managed wrapper for an SDL camera device.
/// </summary>
public sealed unsafe class Camera : IDisposable
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal SDL_Camera* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private SDL_Camera* _handle;

    internal Camera(SDL_Camera* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Camera), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Opens a camera device.</summary>
    /// <param name="id">The camera instance ID.</param>
    /// <param name="spec">Desired camera spec, or null for default.</param>
    public static Camera Open(uint id, CameraSpec? spec = null)
    {
        SDL_CameraSpec nativeSpec;
        SDL_CameraSpec* specPtr = null;
        if (spec is { } s)
        {
            nativeSpec = new SDL_CameraSpec
            {
                format = (SDL_PixelFormat)s.Format,
                colorspace = (SDL_Colorspace)s.Colorspace,
                width = s.Width,
                height = s.Height,
                framerate_numerator = s.FramerateNumerator,
                framerate_denominator = s.FramerateDenominator,
            };
            specPtr = &nativeSpec;
        }

        return new Camera(Check(SDL_OpenCamera(new SDL_CameraID(id), specPtr)));
    }

    /// <summary>Gets the instance IDs of all connected cameras.</summary>
    /// <exception cref="SdlException">The camera list could not be retrieved.</exception>
    public static uint[] GetDevices()
    {
        var ids = SDL_GetCameras(out var count);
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

    /// <summary>Gets the name of a camera by instance ID.</summary>
    public static string? GetName(uint id) =>
        Marshal.PtrToStringUTF8((nint)SDL_GetCameraName(new SDL_CameraID(id)));

    /// <summary>Gets the position of a camera by instance ID.</summary>
    public static CameraPosition GetPosition(uint id) =>
        (CameraPosition)SDL_GetCameraPosition(new SDL_CameraID(id));

    /// <summary>Gets the supported formats for a camera by instance ID.</summary>
    /// <exception cref="SdlException">The format list could not be retrieved.</exception>
    public static CameraSpec[] GetSupportedFormats(uint id)
    {
        var specs = SDL_GetCameraSupportedFormats(new SDL_CameraID(id), out var count);
        if (specs == null) throw new SdlException();
        try
        {
            var result = new CameraSpec[count];
            for (var i = 0; i < count; i++)
                result[i] = MarshalSpec(specs[i]);
            return result;
        }
        finally
        {
            SDL_free(specs);
        }
    }

    /// <summary>Gets the names of all built-in camera drivers.</summary>
    public static string[] GetDrivers()
    {
        var count = SDL_GetNumCameraDrivers();
        var result = new string[count];
        for (var i = 0; i < count; i++)
            result[i] = Marshal.PtrToStringUTF8((nint)SDL_GetCameraDriver(i)) ?? "";
        return result;
    }

    /// <summary>Gets the name of the current camera driver.</summary>
    public static string? GetCurrentDriver() =>
        Marshal.PtrToStringUTF8((nint)SDL_GetCurrentCameraDriver());

    /// <summary>Gets the current format of this camera.</summary>
    public CameraSpec Format
    {
        get
        {
            SDL_CameraSpec spec;
            Check(SDL_GetCameraFormat(Handle, &spec));
            return MarshalSpec(&spec);
        }
    }

    /// <summary>
    /// Gets whether the user has approved camera access. Poll while
    /// <see cref="CameraPermissionState.Waiting"/>; frames arrive only after approval.
    /// </summary>
    public CameraPermissionState PermissionState => (CameraPermissionState)SDL_GetCameraPermissionState(Handle);

    /// <summary>Gets the instance ID of this camera.</summary>
    public uint Id => CheckId(SDL_GetCameraID(Handle).Value);

    /// <summary>Gets the properties associated with this camera.</summary>
    public PropertyGroup Properties =>
        new(CheckId(SDL_GetCameraProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Acquires a frame lease, or returns null when no frame is ready. Dispose each frame before closing the camera.</summary>
    public CameraFrame? AcquireFrame()
    {
        var handle = Handle;
        ulong timestamp;
        Native.Error.SDL_ClearError();
        var surface = SDL_AcquireCameraFrame(handle, &timestamp);
        if (surface == null)
        {
            if (*Native.Error.SDL_GetError() != 0) throw new SdlException();
            return null;
        }
        return new CameraFrame(Lifetime, surface, timestamp, () => SDL_ReleaseCameraFrame(handle, surface));
    }

    private static CameraSpec MarshalSpec(SDL_CameraSpec* s) =>
        new((PixelFormat)s->format, (Colorspace)s->colorspace,
            s->width, s->height, s->framerate_numerator, s->framerate_denominator);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                SDL_CloseCamera(_handle);
            });
        }
        _handle = null;
    }
}
