using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using SDL_AudioDeviceID = SdlSharp.Native.SDL_AudioDeviceID;
using SDL_AudioSpec = SdlSharp.Native.SDL_AudioSpec;
using SDL_PropertiesID = SdlSharp.Native.SDL_PropertiesID;
using static SdlSharp.Native.Audio;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// A managed wrapper around an SDL3_mixer mixer (<c>MIX_Mixer</c>), either driving an audio playback device
/// or generating audio offline via <see cref="Generate(Span{byte})"/>.
/// </summary>
public sealed unsafe class Mixer : IDisposable, IEquatable<Mixer>
{
    /// <summary>Property: the <c>SDL_AudioDeviceID</c> bound to this mixer (number).</summary>
    public const string PropDevice = MIX_PROP_MIXER_DEVICE_NUMBER;

    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;

    private sealed record PostMixHolder(Mixer Mixer, MixerPostMixCallback Callback);

    private sealed class PostMixSlot
    {
        internal readonly Lock Sync = new();
        internal CallbackHandle Handle;

        internal void Free()
        {
            CallbackHandle handle;
            lock (Sync)
            {
                handle = Handle;
                Handle = default;
            }

            handle.Free();
        }
    }

    internal MIX_Mixer* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private MIX_Mixer* _handle;

    internal Mixer(MIX_Mixer* handle, bool ownsHandle = true, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(Mixer), (nint)handle, ownsHandle, threadAffine: false, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates a mixer bound to an SDL audio playback device (defaults to the system default playback device).</summary>
    public static Mixer CreateForDevice(uint deviceId = 0, AudioSpec? spec = null)
    {
        var devId = deviceId == 0 ? SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK : new SDL_AudioDeviceID(deviceId);
        SDL_AudioSpec nativeSpec;
        SDL_AudioSpec* specPtr = null;
        if (spec is { } s)
        {
            nativeSpec = s.ToNative();
            specPtr = &nativeSpec;
        }

        return new Mixer(Check(MIX_CreateMixerDevice(devId, specPtr)));
    }

    /// <summary>Creates an offline mixer that renders mixed audio into caller-supplied buffers via <see cref="Generate(Span{byte})"/>.</summary>
    public static Mixer CreateOffline(in AudioSpec spec)
    {
        var nativeSpec = spec.ToNative();
        return new Mixer(Check(MIX_CreateMixer(&nativeSpec)));
    }

    /// <summary>Gets the properties associated with this mixer (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(MIX_GetMixerProperties(Handle)), ownsHandle: false, parent: Lifetime);

    /// <summary>Gets the output audio format of this mixer.</summary>
    public AudioSpec Format
    {
        get
        {
            SDL_AudioSpec spec = default;
            Check(MIX_GetMixerFormat(Handle, &spec));
            return AudioSpec.FromNative(spec);
        }
    }

    /// <summary>Gets or sets the master gain multiplier for this mixer.</summary>
    public float Gain
    {
        get => MIX_GetMixerGain(Handle);
        set => Check(MIX_SetMixerGain(Handle, value));
    }

    /// <summary>Gets or sets the master frequency (speed/pitch) ratio for this mixer.</summary>
    public float FrequencyRatio
    {
        get => MIX_GetMixerFrequencyRatio(Handle);
        set => Check(MIX_SetMixerFrequencyRatio(Handle, value));
    }

    /// <summary>Locks the mixer against concurrent audio-thread mixing until the returned scope is disposed.</summary>
    public SdlScope Lock()
    {
        var handle = Handle;
        Lifetime.AddLease();
        MIX_LockMixer(handle);
        return new SdlScope(() =>
        {
            MIX_UnlockMixer(handle);
            Lifetime.RemoveLease();
        });
    }

    /// <summary>Creates a new mixing track owned by this mixer.</summary>
    public MixerTrack CreateTrack() => new(this, Check(MIX_CreateTrack(Handle)));

    /// <summary>Creates a new mixing group owned by this mixer.</summary>
    public MixerGroup CreateGroup() => new(this, Check(MIX_CreateGroup(Handle)));

    /// <summary>Plays <paramref name="audio"/> once in fire-and-forget mode using an internal mixer track.</summary>
    public void PlayAudio(MixerAudio audio)
    {
        ArgumentNullException.ThrowIfNull(audio);
        Check(MIX_PlayAudio(Handle, audio.Handle));
    }

    /// <summary>Stops all currently playing tracks on this mixer, optionally fading out over <paramref name="fadeOutMilliseconds"/>.</summary>
    public void StopAllTracks(long fadeOutMilliseconds = 0) =>
        Check(MIX_StopAllTracks(Handle, fadeOutMilliseconds));

    /// <summary>Pauses all tracks on this mixer.</summary>
    public void PauseAllTracks() => Check(MIX_PauseAllTracks(Handle));

    /// <summary>Resumes all paused tracks on this mixer.</summary>
    public void ResumeAllTracks() => Check(MIX_ResumeAllTracks(Handle));

    // --- Tag operations ---

    /// <summary>Starts playback on all tracks carrying <paramref name="tag"/>.</summary>
    public void PlayTag(string tag, PropertyGroup? options = null)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        var propsId = options != null ? options.Id : default(SDL_PropertiesID);
        Check(MIX_PlayTag(Handle, tagUtf8.Span, propsId));
    }

    /// <summary>Starts playback on all tracks carrying <paramref name="tag"/> with strongly-typed play options.</summary>
    public void PlayTag(string tag, in MixerPlayOptions options)
    {
        using var props = options.ToPropertyGroup();
        PlayTag(tag, props);
    }

    /// <summary>Stops all tracks carrying <paramref name="tag"/>, optionally fading out over <paramref name="fadeOutMilliseconds"/>.</summary>
    public void StopTag(string tag, long fadeOutMilliseconds = 0)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        Check(MIX_StopTag(Handle, tagUtf8.Span, fadeOutMilliseconds));
    }

    /// <summary>Pauses all tracks carrying <paramref name="tag"/>.</summary>
    public void PauseTag(string tag)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        Check(MIX_PauseTag(Handle, tagUtf8.Span));
    }

    /// <summary>Resumes all paused tracks carrying <paramref name="tag"/>.</summary>
    public void ResumeTag(string tag)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        Check(MIX_ResumeTag(Handle, tagUtf8.Span));
    }

    /// <summary>Sets the gain on all tracks carrying <paramref name="tag"/>.</summary>
    public void SetTagGain(string tag, float gain)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        Check(MIX_SetTagGain(Handle, tagUtf8.Span, gain));
    }

    /// <summary>Gets all tracks currently carrying <paramref name="tag"/> as borrowed views owned by this mixer.</summary>
    public MixerTrack[] GetTaggedTracks(string tag)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        int count = 0;
        var ptrs = MIX_GetTaggedTracks(Handle, tagUtf8.Span, &count);
        if (ptrs == null) throw new SdlException();
        try
        {
            var result = new MixerTrack[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = new MixerTrack(this, ptrs[i], ownsHandle: false);
            }

            return result;
        }
        finally
        {
            SDL_free(ptrs);
        }
    }

    // --- Offline generation ---

    /// <summary>
    /// Generates mixed audio bytes directly into <paramref name="destination"/> for an offline mixer.
    /// Returns the number of bytes written.
    /// </summary>
    public int Generate(Span<byte> destination)
    {
        if (destination.IsEmpty) return 0;
        fixed (byte* ptr = destination)
        {
            var written = MIX_Generate(Handle, ptr, destination.Length);
            if (written < 0) throw new SdlException();
            return written;
        }
    }

    /// <summary>Generates mixed 32-bit float samples into <paramref name="destination"/> and returns the number of floats written.</summary>
    public int Generate(Span<float> destination)
    {
        var bytes = Generate(MemoryMarshal.AsBytes(destination));
        return bytes / sizeof(float);
    }

    /// <summary>Generates mixed 16-bit integer samples into <paramref name="destination"/> and returns the number of samples written.</summary>
    public int Generate(Span<short> destination)
    {
        var bytes = Generate(MemoryMarshal.AsBytes(destination));
        return bytes / sizeof(short);
    }

    // --- Master post-mix callback ---

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void PostMixTrampoline(void* userdata, MIX_Mixer* mixer, SDL_AudioSpec* spec, float* pcm, int samples)
    {
        try
        {
            using var scope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is PostMixHolder holder)
            {
                var managedSpec = AudioSpec.FromNative(*spec);
                holder.Callback(holder.Mixer, in managedSpec, new Span<float>(pcm, samples));
            }
        }
        catch (Exception ex)
        {
            CallbackErrors.Capture(ex);
        }
    }

    /// <summary>Installs or clears (<c>null</c>) a master post-mix callback invoked on the audio/generation thread.</summary>
    public void SetPostMixCallback(MixerPostMixCallback? callback)
    {
        CallbackErrors.EnsureOutsideCallback();
        var handle = Handle;
        var created = false;
        var slot = Lifetime.GetOrCreateAttachment(() => { created = true; return new PostMixSlot(); });
        if (created) Lifetime.AddCleanup(slot.Free);

        CallbackHandle previous;
        lock (slot.Sync)
        {
            previous = slot.Handle;
            if (callback is null)
            {
                Check(MIX_SetPostMixCallback(handle, null, null));
                slot.Handle = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new PostMixHolder(this, callback));
                if (!MIX_SetPostMixCallback(handle, &PostMixTrampoline, (void*)CallbackHandle.ToIntPtr(next)))
                {
                    next.Free();
                    throw new SdlException();
                }

                slot.Handle = next;
            }
        }

        previous.Free();
    }

    /// <inheritdoc/>
    public bool Equals(Mixer? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Mixer other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two mixer wrappers by underlying native identity.</summary>
    public static bool operator ==(Mixer? left, Mixer? right) => Equals(left, right);
    /// <summary>Compares two mixer wrappers by underlying native identity.</summary>
    public static bool operator !=(Mixer? left, Mixer? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => MIX_DestroyMixer(_handle));
        }

        _handle = null;
    }
}
