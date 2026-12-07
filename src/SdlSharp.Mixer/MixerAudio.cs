using System.Buffers;
using System.Runtime.CompilerServices;
using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using SDL_AudioSpec = SdlSharp.Native.SDL_AudioSpec;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// A managed wrapper around an SDL3_mixer audio asset (<c>MIX_Audio</c>).
/// Audio assets can be played simultaneously on multiple <see cref="MixerTrack"/> instances.
/// </summary>
public sealed unsafe class MixerAudio : IDisposable, IEquatable<MixerAudio>
{
    /// <summary>Load property: native <c>SDL_IOStream*</c> pointer (pointer).</summary>
    public const string PropLoadIoStream = MIX_PROP_AUDIO_LOAD_IOSTREAM_POINTER;
    /// <summary>Load property: automatically close the IOStream (boolean).</summary>
    public const string PropLoadCloseIo = MIX_PROP_AUDIO_LOAD_CLOSEIO_BOOLEAN;
    /// <summary>Load property: predecode entire audio to PCM in memory (boolean).</summary>
    public const string PropLoadPredecode = MIX_PROP_AUDIO_LOAD_PREDECODE_BOOLEAN;
    /// <summary>Load property: preferred <c>MIX_Mixer*</c> format hint (pointer).</summary>
    public const string PropLoadPreferredMixer = MIX_PROP_AUDIO_LOAD_PREFERRED_MIXER_POINTER;
    /// <summary>Load property: skip metadata tag parsing (boolean).</summary>
    public const string PropLoadSkipMetadataTags = MIX_PROP_AUDIO_LOAD_SKIP_METADATA_TAGS_BOOLEAN;
    /// <summary>Load property: ignore embedded loop points (boolean).</summary>
    public const string PropLoadIgnoreLoops = MIX_PROP_AUDIO_LOAD_IGNORE_LOOPS_BOOLEAN;
    /// <summary>Load property: force a specific decoder by name (string).</summary>
    public const string PropAudioDecoder = MIX_PROP_AUDIO_DECODER_STRING;

    /// <summary>Metadata property: track title (string).</summary>
    public const string PropMetadataTitle = MIX_PROP_METADATA_TITLE_STRING;
    /// <summary>Metadata property: artist name (string).</summary>
    public const string PropMetadataArtist = MIX_PROP_METADATA_ARTIST_STRING;
    /// <summary>Metadata property: album title (string).</summary>
    public const string PropMetadataAlbum = MIX_PROP_METADATA_ALBUM_STRING;
    /// <summary>Metadata property: copyright notice (string).</summary>
    public const string PropMetadataCopyright = MIX_PROP_METADATA_COPYRIGHT_STRING;
    /// <summary>Metadata property: track number (number).</summary>
    public const string PropMetadataTrack = MIX_PROP_METADATA_TRACK_NUMBER;
    /// <summary>Metadata property: total track count (number).</summary>
    public const string PropMetadataTotalTracks = MIX_PROP_METADATA_TOTAL_TRACKS_NUMBER;
    /// <summary>Metadata property: release year (number).</summary>
    public const string PropMetadataYear = MIX_PROP_METADATA_YEAR_NUMBER;
    /// <summary>Metadata property: duration in sample frames (number).</summary>
    public const string PropMetadataDurationFrames = MIX_PROP_METADATA_DURATION_FRAMES_NUMBER;
    /// <summary>Metadata property: whether duration is infinite (boolean).</summary>
    public const string PropMetadataDurationInfinite = MIX_PROP_METADATA_DURATION_INFINITE_BOOLEAN;

    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    internal MIX_Audio* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private MIX_Audio* _handle;

    internal MixerAudio(MIX_Audio* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(MixerAudio), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Loads an audio file from disk.</summary>
    public static MixerAudio Load(Mixer? mixer, string path, bool predecode = true)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        var mixerPtr = mixer != null ? mixer.Handle : null;
        return new MixerAudio(Check(MIX_LoadAudio(mixerPtr, pathUtf8.Span, predecode)));
    }

    /// <summary>Loads encoded audio from a managed stream, leaving the stream open.</summary>
    public static MixerAudio Load(Mixer? mixer, Stream stream, bool predecode = true)
    {
        var mixerPtr = mixer != null ? mixer.Handle : null;
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = MIX_LoadAudio_IO(mixerPtr, bridge.Handle, predecode, false);
        try
        {
            bridge.ThrowIfError();
            return new MixerAudio(Check(result));
        }
        catch
        {
            if (result != null) MIX_DestroyAudio(result);
            throw;
        }
    }

    /// <summary>Loads encoded audio from a byte span in memory.</summary>
    public static MixerAudio Load(Mixer? mixer, ReadOnlySpan<byte> encoded, bool predecode = true)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded audio data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return Load(mixer, stream, predecode);
        }
    }

    /// <summary>Loads audio configured via SDL properties.</summary>
    public static MixerAudio Load(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return new MixerAudio(Check(MIX_LoadAudioWithProperties(properties.Id)));
    }

    /// <summary>
    /// Loads encoded audio directly from pinned managed memory without copying.
    /// The memory remains pinned until this <see cref="MixerAudio"/> is disposed.
    /// </summary>
    public static MixerAudio LoadNoCopy(Mixer? mixer, ReadOnlyMemory<byte> encoded)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded audio data is empty.", nameof(encoded));
        var mixerPtr = mixer != null ? mixer.Handle : null;
        var pin = encoded.Pin();
        MIX_Audio* result = null;
        try
        {
            result = Check(MIX_LoadAudioNoCopy(mixerPtr, pin.Pointer, (nuint)encoded.Length, free_when_done: false));
            var audio = new MixerAudio(result);
            audio.Lifetime.AddCleanup(() => pin.Dispose());
            return audio;
        }
        catch
        {
            if (result != null) MIX_DestroyAudio(result);
            pin.Dispose();
            throw;
        }
    }

    /// <summary>Loads raw PCM audio bytes from a span.</summary>
    public static MixerAudio LoadRaw(Mixer? mixer, ReadOnlySpan<byte> pcmData, in AudioSpec spec)
    {
        if (pcmData.IsEmpty) throw new ArgumentException("Raw PCM data is empty.", nameof(pcmData));
        var mixerPtr = mixer != null ? mixer.Handle : null;
        var nativeSpec = spec.ToNative();
        fixed (byte* ptr = pcmData)
        {
            return new MixerAudio(Check(MIX_LoadRawAudio(mixerPtr, ptr, (nuint)pcmData.Length, &nativeSpec)));
        }
    }

    /// <summary>Loads raw PCM audio from a managed stream, leaving the stream open.</summary>
    public static MixerAudio LoadRaw(Mixer? mixer, Stream stream, in AudioSpec spec)
    {
        var mixerPtr = mixer != null ? mixer.Handle : null;
        var nativeSpec = spec.ToNative();
        using var bridge = SdlStreamBridge.ForReading(stream);
        var result = MIX_LoadRawAudio_IO(mixerPtr, bridge.Handle, &nativeSpec, false);
        try
        {
            bridge.ThrowIfError();
            return new MixerAudio(Check(result));
        }
        catch
        {
            if (result != null) MIX_DestroyAudio(result);
            throw;
        }
    }

    /// <summary>
    /// Loads raw PCM audio directly from pinned managed memory without copying.
    /// The memory remains pinned until this <see cref="MixerAudio"/> is disposed.
    /// </summary>
    public static MixerAudio LoadRawNoCopy(Mixer? mixer, ReadOnlyMemory<byte> pcmData, in AudioSpec spec)
    {
        if (pcmData.IsEmpty) throw new ArgumentException("Raw PCM data is empty.", nameof(pcmData));
        var mixerPtr = mixer != null ? mixer.Handle : null;
        var nativeSpec = spec.ToNative();
        var pin = pcmData.Pin();
        MIX_Audio* result = null;
        try
        {
            result = Check(MIX_LoadRawAudioNoCopy(mixerPtr, pin.Pointer, (nuint)pcmData.Length, &nativeSpec, free_when_done: false));
            var audio = new MixerAudio(result);
            audio.Lifetime.AddCleanup(() => pin.Dispose());
            return audio;
        }
        catch
        {
            if (result != null) MIX_DestroyAudio(result);
            pin.Dispose();
            throw;
        }
    }

    /// <summary>Creates a procedural sine-wave audio clip at <paramref name="hz"/> Hz and <paramref name="amplitude"/> (0.0 to 1.0).</summary>
    public static MixerAudio CreateSineWave(Mixer? mixer, int hz, float amplitude, long milliseconds = -1)
    {
        var mixerPtr = mixer != null ? mixer.Handle : null;
        return new MixerAudio(Check(MIX_CreateSineWaveAudio(mixerPtr, hz, amplitude, milliseconds)));
    }

    /// <summary>Gets the properties (including parsed metadata tags) associated with this audio (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(MIX_GetAudioProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the audio format of this asset.</summary>
    public AudioSpec Format
    {
        get
        {
            SDL_AudioSpec spec = default;
            Check(MIX_GetAudioFormat(Handle, &spec));
            return AudioSpec.FromNative(spec);
        }
    }

    /// <summary>
    /// Gets the duration of this audio asset in sample frames, or <see cref="SdlMixer.DurationUnknown"/> /
    /// <see cref="SdlMixer.DurationInfinite"/>.
    /// </summary>
    public long DurationFrames => MIX_GetAudioDuration(Handle);

    /// <summary>Converts milliseconds to sample frames using this audio asset's sample rate.</summary>
    public long MillisecondsToFrames(long milliseconds) => MIX_AudioMSToFrames(Handle, milliseconds);

    /// <summary>Converts sample frames to milliseconds using this audio asset's sample rate.</summary>
    public long FramesToMilliseconds(long frames) => MIX_AudioFramesToMS(Handle, frames);

    /// <inheritdoc/>
    public bool Equals(MixerAudio? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is MixerAudio other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two audio wrappers by underlying native identity.</summary>
    public static bool operator ==(MixerAudio? left, MixerAudio? right) => Equals(left, right);
    /// <summary>Compares two audio wrappers by underlying native identity.</summary>
    public static bool operator !=(MixerAudio? left, MixerAudio? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => MIX_DestroyAudio(_handle));
        }

        _handle = null;
    }
}
