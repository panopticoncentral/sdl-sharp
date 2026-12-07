using System.Runtime.CompilerServices;
using SdlSharp.Graphics;
using SDL_Surface = SdlSharp.Native.SDL_Surface;
using SdlSharp.Image.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Image.Native.Image;

namespace SdlSharp.Image;

/// <summary>
/// A streaming decoder for animated images (<c>IMG_AnimationDecoder</c>).
/// </summary>
public sealed unsafe class AnimationDecoder : IDisposable, IEquatable<AnimationDecoder>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    /// <summary>Property: filename to open for decoding (string).</summary>
    public const string PropCreateFilename = IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING;
    /// <summary>Property: native <c>SDL_IOStream*</c> pointer to decode from (pointer).</summary>
    public const string PropCreateIoStream = IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER;
    /// <summary>Property: whether to automatically close the IOStream (boolean).</summary>
    public const string PropCreateIoStreamAutoClose = IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN;
    /// <summary>Property: image format extension hint such as "GIF" or "WEBP" (string).</summary>
    public const string PropCreateType = IMG_PROP_ANIMATION_DECODER_CREATE_TYPE_STRING;
    /// <summary>Property: frame duration timebase numerator (number).</summary>
    public const string PropCreateTimebaseNumerator = IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_NUMERATOR_NUMBER;
    /// <summary>Property: frame duration timebase denominator (number).</summary>
    public const string PropCreateTimebaseDenominator = IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER;
    /// <summary>Property: maximum AVIF decoding threads (number).</summary>
    public const string PropCreateAvifMaxThreads = IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_MAX_THREADS_NUMBER;
    /// <summary>Property: allow incremental AVIF decoding (boolean).</summary>
    public const string PropCreateAvifAllowIncremental = IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_ALLOW_INCREMENTAL_BOOLEAN;
    /// <summary>Property: allow progressive AVIF decoding (boolean).</summary>
    public const string PropCreateAvifAllowProgressive = IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_ALLOW_PROGRESSIVE_BOOLEAN;
    /// <summary>Property: GIF transparent color index override (number).</summary>
    public const string PropCreateGifTransparentColorIndex = IMG_PROP_ANIMATION_DECODER_CREATE_GIF_TRANSPARENT_COLOR_INDEX_NUMBER;
    /// <summary>Property: GIF color count override (number).</summary>
    public const string PropCreateGifNumColors = IMG_PROP_ANIMATION_DECODER_CREATE_GIF_NUM_COLORS_NUMBER;

    /// <summary>Metadata property: ignore metadata properties during decoding (boolean).</summary>
    public const string PropMetadataIgnoreProps = IMG_PROP_METADATA_IGNORE_PROPS_BOOLEAN;
    /// <summary>Metadata property: animation description (string).</summary>
    public const string PropMetadataDescription = IMG_PROP_METADATA_DESCRIPTION_STRING;
    /// <summary>Metadata property: animation copyright (string).</summary>
    public const string PropMetadataCopyright = IMG_PROP_METADATA_COPYRIGHT_STRING;
    /// <summary>Metadata property: animation title (string).</summary>
    public const string PropMetadataTitle = IMG_PROP_METADATA_TITLE_STRING;
    /// <summary>Metadata property: animation author (string).</summary>
    public const string PropMetadataAuthor = IMG_PROP_METADATA_AUTHOR_STRING;
    /// <summary>Metadata property: animation creation time (string).</summary>
    public const string PropMetadataCreationTime = IMG_PROP_METADATA_CREATION_TIME_STRING;
    /// <summary>Metadata property: total animation frame count (number).</summary>
    public const string PropMetadataFrameCount = IMG_PROP_METADATA_FRAME_COUNT_NUMBER;
    /// <summary>Metadata property: animation loop count (number).</summary>
    public const string PropMetadataLoopCount = IMG_PROP_METADATA_LOOP_COUNT_NUMBER;

    internal IMG_AnimationDecoder* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private IMG_AnimationDecoder* _handle;

    internal AnimationDecoder(IMG_AnimationDecoder* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(AnimationDecoder), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates a streaming animation decoder from a file path.</summary>
    public static AnimationDecoder Create(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new AnimationDecoder(Check(IMG_CreateAnimationDecoder(pathUtf8.Span)));
    }

    /// <summary>Creates a streaming animation decoder from a managed stream.</summary>
    public static AnimationDecoder Create(Stream stream, string? type = null, bool leaveOpen = true)
    {
        var bridge = RetainedStreamBridge.ForReading(stream, leaveOpen: leaveOpen, requireSeekable: true);
        IMG_AnimationDecoder* handle = null;
        try
        {
            using var typeUtf8 = Utf8Scratch.Optional(type, stackalloc byte[32], nameof(type));
            handle = IMG_CreateAnimationDecoder_IO(bridge.Handle, true, typeUtf8.Span);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new AnimationDecoder(handle);
        }
        catch
        {
            if (handle != null) IMG_CloseAnimationDecoder(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Creates a streaming animation decoder from encoded bytes held in memory.</summary>
    public static AnimationDecoder Create(ReadOnlyMemory<byte> encoded, string? type = null)
    {
        var bridge = RetainedStreamBridge.ForMemory(encoded);
        IMG_AnimationDecoder* handle = null;
        try
        {
            using var typeUtf8 = Utf8Scratch.Optional(type, stackalloc byte[32], nameof(type));
            handle = IMG_CreateAnimationDecoder_IO(bridge.Handle, true, typeUtf8.Span);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new AnimationDecoder(handle);
        }
        catch
        {
            if (handle != null) IMG_CloseAnimationDecoder(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Creates a streaming animation decoder configured via SDL properties.</summary>
    public static AnimationDecoder Create(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return new AnimationDecoder(Check(IMG_CreateAnimationDecoderWithProperties(properties.Id)));
    }

    /// <summary>Gets the properties (including animation metadata) associated with this decoder.</summary>
    public PropertyGroup Properties =>
        new(CheckId(IMG_GetAnimationDecoderProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the current status of the animation decoder.</summary>
    public AnimationDecoderStatus Status => (AnimationDecoderStatus)IMG_GetAnimationDecoderStatus(Handle);

    /// <summary>
    /// Decodes the next frame in the animation.
    /// Returns <c>true</c> if a frame was decoded, or <c>false</c> when no more frames remain.
    /// Throws <see cref="SdlException"/> if decoding failed.
    /// The returned <paramref name="frame"/> is owned by the caller and should be disposed when no longer needed.
    /// </summary>
    public bool TryGetNextFrame(out Surface? frame, out ulong duration)
    {
        var handle = Handle;
        SDL_Surface* nativeSurface = null;
        ulong nativeDuration = 0;
        if (IMG_GetAnimationDecoderFrame(handle, &nativeSurface, &nativeDuration))
        {
            frame = nativeSurface != null ? new Surface(nativeSurface, ownsHandle: true) : null;
            duration = nativeDuration;
            return frame != null;
        }

        frame = null;
        duration = 0;
        var status = (AnimationDecoderStatus)IMG_GetAnimationDecoderStatus(handle);
        if (status == AnimationDecoderStatus.Failed)
        {
            throw new SdlException();
        }

        return false;
    }

    /// <summary>Resets the animation decoder back to the first frame.</summary>
    public void Reset() => Check(IMG_ResetAnimationDecoder(Handle));

    /// <summary>Closes the animation decoder and throws <see cref="SdlException"/> if finalization failed.</summary>
    public void Close()
    {
        if (!_ownsHandle || _handle == null) return;
        var handle = _handle;
        bool ok = true;
        try
        {
            Lifetime.Release(() => ok = IMG_CloseAnimationDecoder(handle));
        }
        finally
        {
            _handle = null;
        }

        Check(ok);
    }

    /// <inheritdoc/>
    public bool Equals(AnimationDecoder? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AnimationDecoder other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two animation decoder wrappers by underlying native identity.</summary>
    public static bool operator ==(AnimationDecoder? left, AnimationDecoder? right) => Equals(left, right);
    /// <summary>Compares two animation decoder wrappers by underlying native identity.</summary>
    public static bool operator !=(AnimationDecoder? left, AnimationDecoder? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            var handle = _handle;
            try
            {
                Lifetime.Release(() => _ = IMG_CloseAnimationDecoder(handle));
            }
            finally
            {
                _handle = null;
            }
        }
        else
        {
            _handle = null;
        }
    }
}
