using System.Runtime.CompilerServices;
using SdlSharp.Graphics;
using SdlSharp.Image.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Image.Native.Image;

namespace SdlSharp.Image;

/// <summary>
/// A streaming encoder for animated images (<c>IMG_AnimationEncoder</c>).
/// </summary>
public sealed unsafe class AnimationEncoder : IDisposable, IEquatable<AnimationEncoder>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    /// <summary>Property: filename to write the encoded animation to (string).</summary>
    public const string PropCreateFilename = IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING;
    /// <summary>Property: native <c>SDL_IOStream*</c> pointer to write to (pointer).</summary>
    public const string PropCreateIoStream = IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER;
    /// <summary>Property: whether to automatically close the IOStream (boolean).</summary>
    public const string PropCreateIoStreamAutoClose = IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN;
    /// <summary>Property: output format extension such as "GIF", "APNG", or "WEBP" (string).</summary>
    public const string PropCreateType = IMG_PROP_ANIMATION_ENCODER_CREATE_TYPE_STRING;
    /// <summary>Property: encoding quality (number).</summary>
    public const string PropCreateQuality = IMG_PROP_ANIMATION_ENCODER_CREATE_QUALITY_NUMBER;
    /// <summary>Property: frame duration timebase numerator (number).</summary>
    public const string PropCreateTimebaseNumerator = IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_NUMERATOR_NUMBER;
    /// <summary>Property: frame duration timebase denominator (number).</summary>
    public const string PropCreateTimebaseDenominator = IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER;
    /// <summary>Property: maximum AVIF encoding threads (number).</summary>
    public const string PropCreateAvifMaxThreads = IMG_PROP_ANIMATION_ENCODER_CREATE_AVIF_MAX_THREADS_NUMBER;
    /// <summary>Property: AVIF keyframe interval (number).</summary>
    public const string PropCreateAvifKeyframeInterval = IMG_PROP_ANIMATION_ENCODER_CREATE_AVIF_KEYFRAME_INTERVAL_NUMBER;
    /// <summary>Property: whether GIF encoding uses a lookup table (boolean).</summary>
    public const string PropCreateGifUseLut = IMG_PROP_ANIMATION_ENCODER_CREATE_GIF_USE_LUT_BOOLEAN;

    internal IMG_AnimationEncoder* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private IMG_AnimationEncoder* _handle;
    private RetainedStreamBridge? _bridge;

    internal AnimationEncoder(IMG_AnimationEncoder* handle, bool ownsHandle = true, NativeLifetime? parent = null, RetainedStreamBridge? bridge = null)
    {
        _handle = handle;
        _bridge = bridge;
        Lifetime = NativeLifetime.Get(typeof(AnimationEncoder), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates a streaming animation encoder writing to a file path.</summary>
    public static AnimationEncoder Create(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new AnimationEncoder(Check(IMG_CreateAnimationEncoder(pathUtf8.Span)));
    }

    /// <summary>Creates a streaming animation encoder writing to a managed stream.</summary>
    public static AnimationEncoder Create(Stream stream, string type, bool leaveOpen = true)
    {
        var bridge = RetainedStreamBridge.ForWriting(stream, leaveOpen: leaveOpen, requireSeekable: true);
        IMG_AnimationEncoder* handle = null;
        try
        {
            using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
            handle = IMG_CreateAnimationEncoder_IO(bridge.Handle, true, typeUtf8.Span);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            return new AnimationEncoder(handle, ownsHandle: true, parent: null, bridge: bridge);
        }
        catch
        {
            if (handle != null) IMG_CloseAnimationEncoder(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Creates a streaming animation encoder configured via SDL properties.</summary>
    public static AnimationEncoder Create(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return new AnimationEncoder(Check(IMG_CreateAnimationEncoderWithProperties(properties.Id)));
    }

    /// <summary>Appends a frame to the animation with the specified duration (milliseconds by default).</summary>
    public void AddFrame(Surface surface, ulong duration)
    {
        ArgumentNullException.ThrowIfNull(surface);
        var ok = IMG_AddAnimationEncoderFrame(Handle, surface.Handle, duration);
        _bridge?.ThrowIfError();
        Check(ok);
    }

    /// <summary>
    /// Finalizes and closes the animation encoder, throwing <see cref="SdlException"/> (or any underlying stream exception) if finalization failed.
    /// </summary>
    public void Close()
    {
        if (!_ownsHandle || _handle == null) return;
        var handle = _handle;
        var bridge = _bridge;
        bool ok = true;
        try
        {
            Lifetime.Release(() => ok = IMG_CloseAnimationEncoder(handle));
        }
        finally
        {
            _handle = null;
            _bridge = null;
        }

        bridge?.ThrowIfError();
        Check(ok);
    }

    /// <inheritdoc/>
    public bool Equals(AnimationEncoder? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AnimationEncoder other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two animation encoder wrappers by underlying native identity.</summary>
    public static bool operator ==(AnimationEncoder? left, AnimationEncoder? right) => Equals(left, right);
    /// <summary>Compares two animation encoder wrappers by underlying native identity.</summary>
    public static bool operator !=(AnimationEncoder? left, AnimationEncoder? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            var handle = _handle;
            try
            {
                Lifetime.Release(() => _ = IMG_CloseAnimationEncoder(handle));
            }
            finally
            {
                _handle = null;
                _bridge = null;
            }
        }
        else
        {
            _handle = null;
            _bridge = null;
        }
    }
}
