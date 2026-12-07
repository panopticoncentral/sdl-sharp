using System.Runtime.CompilerServices;
using SdlSharp.Graphics;
using SdlSharp.Input;
using SdlSharp.Image.Native;
using static SdlSharp.Native.Common;
using static SdlSharp.Image.Native.Image;

namespace SdlSharp.Image;

/// <summary>
/// A managed wrapper around an SDL3_image animation (<c>IMG_Animation</c>) containing
/// all decoded frames and per-frame delays.
/// </summary>
public sealed unsafe class Animation : IDisposable, IEquatable<Animation>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal IMG_Animation* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private IMG_Animation* _handle;

    internal Animation(IMG_Animation* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Animation), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Gets the width of the animation frames in pixels.</summary>
    public int Width => Handle->w;

    /// <summary>Gets the height of the animation frames in pixels.</summary>
    public int Height => Handle->h;

    /// <summary>Gets the number of frames in the animation.</summary>
    public int FrameCount => Handle->count;

    /// <summary>Gets the size of the animation frames in pixels.</summary>
    public Size Size => new(Handle->w, Handle->h);

    /// <summary>
    /// Gets the frame surface at <paramref name="index"/> as a borrowed view owned by this animation.
    /// Disposing this animation invalidates the returned surface.
    /// </summary>
    public Surface GetFrame(int index)
    {
        var handle = Handle;
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, handle->count);
        var surface = handle->frames[index];
        if (surface == null) throw new InvalidOperationException($"Animation frame {index} is null.");
        return new Surface(surface, ownsHandle: false, parent: Lifetime);
    }

    /// <summary>Gets the delay of the frame at <paramref name="index"/> in milliseconds.</summary>
    public int GetDelayMilliseconds(int index)
    {
        var handle = Handle;
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, handle->count);
        return handle->delays[index];
    }

    /// <summary>Gets a copy of all frame delays in milliseconds.</summary>
    public int[] GetDelaysMilliseconds()
    {
        var handle = Handle;
        return new ReadOnlySpan<int>(handle->delays, handle->count).ToArray();
    }

    /// <summary>Loads an animation from a file path.</summary>
    public static Animation Load(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        return new Animation(Check(IMG_LoadAnimation(pathUtf8.Span)));
    }

    /// <summary>Loads an animation from a managed stream, leaving the stream open.</summary>
    public static Animation Load(Stream stream, string? type = null)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        IMG_Animation* result;
        if (type is null)
        {
            result = IMG_LoadAnimation_IO(bridge.Handle, false);
        }
        else
        {
            using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
            result = IMG_LoadAnimationTyped_IO(bridge.Handle, false, typeUtf8.Span);
        }

        try
        {
            bridge.ThrowIfError();
            return new Animation(Check(result));
        }
        catch
        {
            if (result != null) IMG_FreeAnimation(result);
            throw;
        }
    }

    /// <summary>Loads an animation from encoded bytes in memory.</summary>
    public static Animation Load(ReadOnlySpan<byte> encoded, string? type = null)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded animation data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return Load(stream, type);
        }
    }

    /// <summary>Loads an animation of a specific format from a managed stream, leaving the stream open.</summary>
    public static Animation Load(Stream stream, AnimationFormat format)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = format switch
        {
            AnimationFormat.Ani => IMG_LoadANIAnimation_IO(bridge.Handle),
            AnimationFormat.Apng => IMG_LoadAPNGAnimation_IO(bridge.Handle),
            AnimationFormat.Avif => IMG_LoadAVIFAnimation_IO(bridge.Handle),
            AnimationFormat.Gif => IMG_LoadGIFAnimation_IO(bridge.Handle),
            AnimationFormat.Webp => IMG_LoadWEBPAnimation_IO(bridge.Handle),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported animation format.")
        };

        try
        {
            bridge.ThrowIfError();
            return new Animation(Check(result));
        }
        catch
        {
            if (result != null) IMG_FreeAnimation(result);
            throw;
        }
    }

    /// <summary>Loads an animation of a specific format from encoded bytes in memory.</summary>
    public static Animation Load(ReadOnlySpan<byte> encoded, AnimationFormat format)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded animation data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return Load(stream, format);
        }
    }

    /// <summary>Saves this animation to a file path, inferring the format from the file extension.</summary>
    public void Save(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Check(IMG_SaveAnimation(Handle, pathUtf8.Span));
    }

    /// <summary>Saves this animation to a managed stream using the specified format extension (e.g. "GIF", "APNG", "WEBP"), leaving the stream open.</summary>
    public void Save(Stream stream, string type)
    {
        using var typeUtf8 = Utf8Scratch.Require(type, stackalloc byte[32], nameof(type));
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var ok = IMG_SaveAnimationTyped_IO(Handle, bridge.Handle, false, typeUtf8.Span);
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Saves this animation to a managed stream in the specified format, leaving the stream open.</summary>
    public void Save(Stream stream, AnimationFormat format, int quality = 90)
    {
        using var bridge = SdlStreamBridge.ForWriting(stream);
        var handle = Handle;
        var ok = format switch
        {
            AnimationFormat.Ani => IMG_SaveANIAnimation_IO(handle, bridge.Handle, false),
            AnimationFormat.Apng => IMG_SaveAPNGAnimation_IO(handle, bridge.Handle, false),
            AnimationFormat.Avif => IMG_SaveAVIFAnimation_IO(handle, bridge.Handle, false, quality),
            AnimationFormat.Gif => IMG_SaveGIFAnimation_IO(handle, bridge.Handle, false),
            AnimationFormat.Webp => IMG_SaveWEBPAnimation_IO(handle, bridge.Handle, false, quality),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported animation format.")
        };
        bridge.ThrowIfError();
        Check(ok);
        bridge.CompleteWrite();
    }

    /// <summary>Creates an animated mouse cursor from this animation.</summary>
    public Cursor CreateCursor(int hotX, int hotY) =>
        new(Check(IMG_CreateAnimatedCursor(Handle, hotX, hotY)));

    /// <inheritdoc/>
    public bool Equals(Animation? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Animation other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two animation wrappers by underlying native identity.</summary>
    public static bool operator ==(Animation? left, Animation? right) => Equals(left, right);
    /// <summary>Compares two animation wrappers by underlying native identity.</summary>
    public static bool operator !=(Animation? left, Animation? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => IMG_FreeAnimation(_handle));
        }

        _handle = null;
    }
}
