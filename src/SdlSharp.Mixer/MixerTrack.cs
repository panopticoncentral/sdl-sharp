using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using SDL_AudioSpec = SdlSharp.Native.SDL_AudioSpec;
using SDL_PropertiesID = SdlSharp.Native.SDL_PropertiesID;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// A managed wrapper around an SDL3_mixer mixing track (<c>MIX_Track</c>) belonging to a <see cref="Mixer"/>.
/// </summary>
public sealed unsafe class MixerTrack : IDisposable, IEquatable<MixerTrack>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime MixerLifetime;
    private readonly NativeLifetime? _viewParent;
    private NativeLifetime? _audioStreamLease;

    private sealed record StoppedHolder(MixerTrack Track, MixerTrackStoppedCallback Callback);
    private sealed record MixHolder(MixerTrack Track, MixerTrackMixCallback Callback);

    private sealed class CallbackSlots
    {
        internal readonly Lock Sync = new();
        internal CallbackHandle Stopped;
        internal CallbackHandle Raw;
        internal CallbackHandle Cooked;

        internal void Free()
        {
            CallbackHandle stopped, raw, cooked;
            lock (Sync)
            {
                stopped = Stopped; raw = Raw; cooked = Cooked;
                Stopped = default; Raw = default; Cooked = default;
            }

            stopped.Free();
            raw.Free();
            cooked.Free();
        }
    }

    internal MIX_Track* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private MIX_Track* _handle;

    internal MixerTrack(Mixer mixer, MIX_Track* handle, bool ownsHandle = true)
    {
        _handle = handle;
        MixerLifetime = mixer.Lifetime;
        Lifetime = NativeLifetime.Get(typeof(MixerTrack), (nint)handle, ownsHandle, threadAffine: false, parent: mixer.Lifetime);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : mixer.Lifetime;
        if (ownsHandle)
        {
            mixer.Lifetime.AddLease();
            Lifetime.AddCleanup(mixer.Lifetime.RemoveLease);
        }
    }

    /// <summary>Gets the owning <see cref="Mixer"/> as a borrowed view.</summary>
    public Mixer Mixer => new(Check(MIX_GetTrackMixer(Handle)), ownsHandle: false, parent: MixerLifetime);

    /// <summary>Gets the properties associated with this track (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(MIX_GetTrackProperties(Handle)), ownsHandle: false, parent: Lifetime);

    // --- Input binding ---

    /// <summary>Binds a <see cref="MixerAudio"/> asset to this track, or clears the input when <c>null</c>.</summary>
    public void SetAudio(MixerAudio? audio)
    {
        var handle = Handle;
        var audioPtr = audio != null ? audio.Handle : null;
        Check(MIX_SetTrackAudio(handle, audioPtr));
        ReleaseAudioStreamLease();
    }

    /// <summary>Gets the <see cref="MixerAudio"/> currently bound to this track (borrowed view), or <c>null</c>.</summary>
    public MixerAudio? Audio
    {
        get
        {
            var ptr = MIX_GetTrackAudio(Handle);
            return ptr == null ? null : new MixerAudio(ptr, ownsHandle: false, parent: Lifetime);
        }
    }

    /// <summary>
    /// Binds an <see cref="SdlSharp.Audio.AudioStream"/> as the live input source for this track, or clears it when <c>null</c>.
    /// Retains a lifetime lease on <paramref name="stream"/> until replaced or this track is disposed.
    /// </summary>
    public void SetAudioStream(AudioStream? stream)
    {
        var handle = Handle;
        var streamPtr = stream != null ? stream.Handle : null;
        var nextLease = stream?.Lifetime;
        if (nextLease != null) nextLease.AddLease();
        try
        {
            Check(MIX_SetTrackAudioStream(handle, streamPtr));
        }
        catch
        {
            nextLease?.RemoveLease();
            throw;
        }

        var prev = _audioStreamLease;
        _audioStreamLease = nextLease;
        prev?.RemoveLease();
    }

    /// <summary>Gets the <see cref="SdlSharp.Audio.AudioStream"/> currently bound to this track (borrowed view), or <c>null</c>.</summary>
    public AudioStream? AudioStream
    {
        get
        {
            var ptr = MIX_GetTrackAudioStream(Handle);
            return ptr == null ? null : new AudioStream(ptr, ownsHandle: false, parent: Lifetime);
        }
    }

    /// <summary>
    /// Binds a managed <see cref="Stream"/> containing encoded audio to stream on the fly from disk or memory.
    /// Pass <c>null</c> to detach the current input.
    /// </summary>
    public void SetStream(Stream? stream, bool leaveOpen = true)
    {
        var handle = Handle;
        if (stream is null)
        {
            Check(MIX_SetTrackIOStream(handle, null, false));
            ReleaseAudioStreamLease();
            return;
        }

        var bridge = RetainedStreamBridge.ForReading(stream, leaveOpen: leaveOpen, requireSeekable: true);
        try
        {
            var ok = MIX_SetTrackIOStream(handle, bridge.Handle, true);
            bridge.ThrowIfError();
            Check(ok);
            bridge.MarkAsync();
            ReleaseAudioStreamLease();
        }
        catch
        {
            bridge.DisposeIfNotClosed();
            throw;
        }
    }

    /// <summary>
    /// Binds a managed <see cref="Stream"/> containing raw PCM data described by <paramref name="spec"/>.
    /// Pass <c>null</c> to detach the current input.
    /// </summary>
    public void SetRawStream(Stream? stream, in AudioSpec spec, bool leaveOpen = true)
    {
        var handle = Handle;
        var nativeSpec = spec.ToNative();
        if (stream is null)
        {
            Check(MIX_SetTrackRawIOStream(handle, null, &nativeSpec, false));
            ReleaseAudioStreamLease();
            return;
        }

        var bridge = RetainedStreamBridge.ForReading(stream, leaveOpen: leaveOpen, requireSeekable: true);
        try
        {
            var ok = MIX_SetTrackRawIOStream(handle, bridge.Handle, &nativeSpec, true);
            bridge.ThrowIfError();
            Check(ok);
            bridge.MarkAsync();
            ReleaseAudioStreamLease();
        }
        catch
        {
            bridge.DisposeIfNotClosed();
            throw;
        }
    }

    private void ReleaseAudioStreamLease()
    {
        var prev = _audioStreamLease;
        _audioStreamLease = null;
        prev?.RemoveLease();
    }

    // --- Playback control ---

    /// <summary>Starts playing this track with optional SDL play properties.</summary>
    public void Play(PropertyGroup? options = null)
    {
        var propsId = options != null ? options.Id : default(SDL_PropertiesID);
        Check(MIX_PlayTrack(Handle, propsId));
    }

    /// <summary>Starts playing this track with strongly-typed <see cref="MixerPlayOptions"/>.</summary>
    public void Play(in MixerPlayOptions options)
    {
        using var props = options.ToPropertyGroup();
        Play(props);
    }

    /// <summary>Stops playback on this track, optionally fading out over <paramref name="fadeOutFrames"/> sample frames.</summary>
    public void Stop(long fadeOutFrames = 0) => Check(MIX_StopTrack(Handle, fadeOutFrames));

    /// <summary>Pauses playback on this track.</summary>
    public void Pause() => Check(MIX_PauseTrack(Handle));

    /// <summary>Resumes playback on this track.</summary>
    public void Resume() => Check(MIX_ResumeTrack(Handle));

    /// <summary>Gets whether this track is currently playing (including while paused).</summary>
    public bool IsPlaying => MIX_TrackPlaying(Handle);

    /// <summary>Gets whether this track is currently paused.</summary>
    public bool IsPaused => MIX_TrackPaused(Handle);

    /// <summary>Gets or sets the current playback position in sample frames.</summary>
    public long PlaybackPositionFrames
    {
        get => MIX_GetTrackPlaybackPosition(Handle);
        set => Check(MIX_SetTrackPlaybackPosition(Handle, value));
    }

    /// <summary>Gets the remaining frames until the track stops, or a duration sentinel if unknown/infinite.</summary>
    public long RemainingFrames => MIX_GetTrackRemaining(Handle);

    /// <summary>Gets the number of frames remaining in an active fade-in (positive) or fade-out (negative), or 0 if not fading.</summary>
    public long FadeFrames => MIX_GetTrackFadeFrames(Handle);

    /// <summary>Gets or sets the remaining loop count (-1 for infinite).</summary>
    public int Loops
    {
        get => MIX_GetTrackLoops(Handle);
        set => Check(MIX_SetTrackLoops(Handle, value));
    }

    /// <summary>Converts milliseconds to sample frames using this track's current input sample rate.</summary>
    public long MillisecondsToFrames(long milliseconds) => MIX_TrackMSToFrames(Handle, milliseconds);

    /// <summary>Converts sample frames to milliseconds using this track's current input sample rate.</summary>
    public long FramesToMilliseconds(long frames) => MIX_TrackFramesToMS(Handle, frames);

    // --- Mixing & spatialization ---

    /// <summary>Gets or sets this track's gain multiplier.</summary>
    public float Gain
    {
        get => MIX_GetTrackGain(Handle);
        set => Check(MIX_SetTrackGain(Handle, value));
    }

    /// <summary>Gets or sets this track's frequency (speed/pitch) ratio.</summary>
    public float FrequencyRatio
    {
        get => MIX_GetTrackFrequencyRatio(Handle);
        set => Check(MIX_SetTrackFrequencyRatio(Handle, value));
    }

    /// <summary>Forces stereo output with custom left/right gains, or passes <c>null</c> to disable forced stereo.</summary>
    public void SetStereo(StereoGains? gains)
    {
        if (gains is { } g)
        {
            var native = g.ToNative();
            Check(MIX_SetTrackStereo(Handle, &native));
        }
        else
        {
            Check(MIX_SetTrackStereo(Handle, null));
        }
    }

    /// <summary>Applies an output channel map matching the mixer's channel count, or clears the channel map when <paramref name="channelMap"/> is empty.</summary>
    public void SetOutputChannelMap(ReadOnlySpan<int> channelMap)
    {
        var handle = Handle;
        if (channelMap.IsEmpty)
        {
            SDL_AudioSpec spec = default;
            var mixer = MIX_GetTrackMixer(handle);
            var channels = mixer != null && MIX_GetMixerFormat(mixer, &spec) ? spec.channels : 0;
            Check(MIX_SetTrackOutputChannelMap(handle, null, channels));
            return;
        }

        fixed (int* ptr = channelMap)
        {
            Check(MIX_SetTrackOutputChannelMap(handle, ptr, channelMap.Length));
        }
    }

    /// <summary>Gets or sets the 3D spatialization coordinates for this track (setting <c>null</c> disables 3D spatialization).</summary>
    public Point3D? Position3D
    {
        get
        {
            MIX_Point3D pos = default;
            Check(MIX_GetTrack3DPosition(Handle, &pos));
            return Point3D.FromNative(in pos);
        }
        set
        {
            if (value is { } p)
            {
                var native = p.ToNative();
                Check(MIX_SetTrack3DPosition(Handle, &native));
            }
            else
            {
                Check(MIX_SetTrack3DPosition(Handle, null));
            }
        }
    }

    // --- Groups & tags ---

    /// <summary>Assigns this track to a <see cref="MixerGroup"/> on the same mixer, or returns it to the default group when <c>null</c>.</summary>
    public void SetGroup(MixerGroup? group)
    {
        var handle = Handle;
        if (group is not null && !ReferenceEquals(MixerLifetime, group.MixerLifetime))
            throw new ArgumentException("The mixer group belongs to a different mixer.", nameof(group));
        Check(MIX_SetTrackGroup(handle, group != null ? group.Handle : null));
    }

    /// <summary>Adds a tag string to this track.</summary>
    public void AddTag(string tag)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        Check(MIX_TagTrack(Handle, tagUtf8.Span));
    }

    /// <summary>Removes a tag string from this track.</summary>
    public void RemoveTag(string tag)
    {
        using var tagUtf8 = Utf8Scratch.Require(tag, stackalloc byte[64], nameof(tag));
        MIX_UntagTrack(Handle, tagUtf8.Span);
    }

    /// <summary>Gets all tags currently assigned to this track.</summary>
    public string[] GetTags()
    {
        int count = 0;
        var ptrs = MIX_GetTrackTags(Handle, &count);
        if (ptrs == null) throw new SdlException();
        try
        {
            var result = new string[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = Marshal.PtrToStringUTF8((nint)ptrs[i]) ?? string.Empty;
            }

            return result;
        }
        finally
        {
            SDL_free(ptrs);
        }
    }

    // --- Callbacks ---

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void StoppedTrampoline(void* userdata, MIX_Track* track)
    {
        try
        {
            using var scope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is StoppedHolder holder)
            {
                holder.Callback(holder.Track);
            }
        }
        catch (Exception ex)
        {
            CallbackErrors.Capture(ex);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void MixTrampoline(void* userdata, MIX_Track* track, SDL_AudioSpec* spec, float* pcm, int samples)
    {
        try
        {
            using var scope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is MixHolder holder)
            {
                var managedSpec = AudioSpec.FromNative(*spec);
                holder.Callback(holder.Track, in managedSpec, new Span<float>(pcm, samples));
            }
        }
        catch (Exception ex)
        {
            CallbackErrors.Capture(ex);
        }
    }

    private CallbackSlots GetOrCreateSlots()
    {
        var created = false;
        var slots = Lifetime.GetOrCreateAttachment(() => { created = true; return new CallbackSlots(); });
        if (created) Lifetime.AddCleanup(slots.Free);
        return slots;
    }

    /// <summary>Installs or clears (<c>null</c>) a callback invoked when this track stops playing.</summary>
    public void SetStoppedCallback(MixerTrackStoppedCallback? callback)
    {
        CallbackErrors.EnsureOutsideCallback();
        var handle = Handle;
        var slots = GetOrCreateSlots();
        CallbackHandle previous;
        lock (slots.Sync)
        {
            previous = slots.Stopped;
            if (callback is null)
            {
                Check(MIX_SetTrackStoppedCallback(handle, null, null));
                slots.Stopped = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new StoppedHolder(this, callback));
                if (!MIX_SetTrackStoppedCallback(handle, &StoppedTrampoline, (void*)CallbackHandle.ToIntPtr(next)))
                {
                    next.Free();
                    throw new SdlException();
                }

                slots.Stopped = next;
            }
        }

        previous.Free();
    }

    /// <summary>Installs or clears (<c>null</c>) a callback receiving raw decoded float32 PCM samples before track effects.</summary>
    public void SetRawCallback(MixerTrackMixCallback? callback) => SetMixCallbackCore(callback, raw: true);

    /// <summary>Installs or clears (<c>null</c>) a callback receiving processed float32 PCM samples after fades and spatialization.</summary>
    public void SetCookedCallback(MixerTrackMixCallback? callback) => SetMixCallbackCore(callback, raw: false);

    private void SetMixCallbackCore(MixerTrackMixCallback? callback, bool raw)
    {
        CallbackErrors.EnsureOutsideCallback();
        var handle = Handle;
        var slots = GetOrCreateSlots();
        CallbackHandle previous;
        lock (slots.Sync)
        {
            previous = raw ? slots.Raw : slots.Cooked;
            if (callback is null)
            {
                Check(raw ? MIX_SetTrackRawCallback(handle, null, null) : MIX_SetTrackCookedCallback(handle, null, null));
                if (raw) slots.Raw = default;
                else slots.Cooked = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new MixHolder(this, callback));
                var ok = raw
                    ? MIX_SetTrackRawCallback(handle, &MixTrampoline, (void*)CallbackHandle.ToIntPtr(next))
                    : MIX_SetTrackCookedCallback(handle, &MixTrampoline, (void*)CallbackHandle.ToIntPtr(next));
                if (!ok)
                {
                    next.Free();
                    throw new SdlException();
                }

                if (raw) slots.Raw = next;
                else slots.Cooked = next;
            }
        }

        previous.Free();
    }

    /// <inheritdoc/>
    public bool Equals(MixerTrack? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is MixerTrack other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two track wrappers by underlying native identity.</summary>
    public static bool operator ==(MixerTrack? left, MixerTrack? right) => Equals(left, right);
    /// <summary>Compares two track wrappers by underlying native identity.</summary>
    public static bool operator !=(MixerTrack? left, MixerTrack? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() =>
            {
                MIX_DestroyTrack(_handle);
                ReleaseAudioStreamLease();
            });
        }

        _handle = null;
    }
}
