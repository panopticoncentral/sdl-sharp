using System.Runtime.CompilerServices;
using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using SDL_AudioSpec = SdlSharp.Native.SDL_AudioSpec;
using SDL_PropertiesID = SdlSharp.Native.SDL_PropertiesID;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// A standalone streaming audio decoder (<c>MIX_AudioDecoder</c>) for decoding audio files or streams
/// to raw PCM without running a <see cref="Mixer"/>.
/// </summary>
public sealed unsafe class AudioDecoder : IDisposable, IEquatable<AudioDecoder>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal MIX_AudioDecoder* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private MIX_AudioDecoder* _handle;

    internal AudioDecoder(MIX_AudioDecoder* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(AudioDecoder), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates an audio decoder from a file path.</summary>
    public static AudioDecoder Create(string path, PropertyGroup? properties = null)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        var propsId = properties != null ? properties.Id : default(SDL_PropertiesID);
        return new AudioDecoder(Check(MIX_CreateAudioDecoder(pathUtf8.Span, propsId)));
    }

    /// <summary>Creates an audio decoder reading from a managed stream.</summary>
    public static AudioDecoder Create(Stream stream, PropertyGroup? properties = null, bool leaveOpen = true)
    {
        var propsId = properties != null ? properties.Id : default(SDL_PropertiesID);
        var bridge = RetainedStreamBridge.ForReading(stream, leaveOpen: leaveOpen, requireSeekable: true);
        MIX_AudioDecoder* handle = null;
        try
        {
            handle = MIX_CreateAudioDecoder_IO(bridge.Handle, true, propsId);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new AudioDecoder(handle);
        }
        catch
        {
            if (handle != null) MIX_DestroyAudioDecoder(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Creates an audio decoder reading from encoded bytes held in memory.</summary>
    public static AudioDecoder Create(ReadOnlyMemory<byte> encoded, PropertyGroup? properties = null)
    {
        var propsId = properties != null ? properties.Id : default(SDL_PropertiesID);
        var bridge = RetainedStreamBridge.ForMemory(encoded);
        MIX_AudioDecoder* handle = null;
        try
        {
            handle = MIX_CreateAudioDecoder_IO(bridge.Handle, true, propsId);
            bridge.ThrowIfError();
            if (handle == null) throw new SdlException();
            bridge.MarkAsync();
            return new AudioDecoder(handle);
        }
        catch
        {
            if (handle != null) MIX_DestroyAudioDecoder(handle);
            else bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>Gets the properties (including metadata tags) associated with this decoder (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(MIX_GetAudioDecoderProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the native decoded format of the source audio.</summary>
    public AudioSpec Format
    {
        get
        {
            SDL_AudioSpec spec = default;
            Check(MIX_GetAudioDecoderFormat(Handle, &spec));
            return AudioSpec.FromNative(spec);
        }
    }

    /// <summary>
    /// Decodes PCM audio into <paramref name="destination"/> converted to <paramref name="spec"/>.
    /// Returns the number of bytes written, or <c>0</c> when end-of-stream is reached.
    /// </summary>
    public int Decode(Span<byte> destination, in AudioSpec spec)
    {
        if (destination.IsEmpty) return 0;
        var nativeSpec = spec.ToNative();
        fixed (byte* ptr = destination)
        {
            var bytes = MIX_DecodeAudio(Handle, ptr, destination.Length, &nativeSpec);
            if (bytes < 0) throw new SdlException();
            return bytes;
        }
    }

    /// <inheritdoc/>
    public bool Equals(AudioDecoder? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AudioDecoder other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two decoder wrappers by underlying native identity.</summary>
    public static bool operator ==(AudioDecoder? left, AudioDecoder? right) => Equals(left, right);
    /// <summary>Compares two decoder wrappers by underlying native identity.</summary>
    public static bool operator !=(AudioDecoder? left, AudioDecoder? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => MIX_DestroyAudioDecoder(_handle));
        }

        _handle = null;
    }
}
