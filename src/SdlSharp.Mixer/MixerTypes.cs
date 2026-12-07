using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>Left and right channel gain multipliers for forced-stereo panning (<c>MIX_StereoGains</c>).</summary>
/// <param name="Left">Gain applied to the left channel (1.0 is unchanged).</param>
/// <param name="Right">Gain applied to the right channel (1.0 is unchanged).</param>
public readonly record struct StereoGains(float Left, float Right)
{
    internal MIX_StereoGains ToNative() => new() { left = Left, right = Right };
}

/// <summary>3D right-handed coordinates for spatialized audio positioning (<c>MIX_Point3D</c>).</summary>
/// <param name="X">X coordinate (negative left, positive right).</param>
/// <param name="Y">Y coordinate (negative down, positive up).</param>
/// <param name="Z">Z coordinate (negative in front, positive behind).</param>
public readonly record struct Point3D(float X, float Y, float Z)
{
    internal static Point3D FromNative(in MIX_Point3D p) => new(p.x, p.y, p.z);
    internal MIX_Point3D ToNative() => new() { x = X, y = Y, z = Z };
}

/// <summary>
/// Strongly-typed options passed to <see cref="MixerTrack.Play(in MixerPlayOptions)"/> or <see cref="Mixer.PlayTag(string, in MixerPlayOptions)"/>.
/// Any unset (<c>null</c>) fields use SDL3_mixer defaults.
/// </summary>
public readonly record struct MixerPlayOptions
{
    /// <summary>Property: loop count (-1 for infinite, 0 for no loop).</summary>
    public const string PropLoops = MIX_PROP_PLAY_LOOPS_NUMBER;
    /// <summary>Property: maximum frame count to play.</summary>
    public const string PropMaxFrame = MIX_PROP_PLAY_MAX_FRAME_NUMBER;
    /// <summary>Property: maximum milliseconds to play.</summary>
    public const string PropMaxMilliseconds = MIX_PROP_PLAY_MAX_MILLISECONDS_NUMBER;
    /// <summary>Property: starting sample frame offset.</summary>
    public const string PropStartFrame = MIX_PROP_PLAY_START_FRAME_NUMBER;
    /// <summary>Property: starting millisecond offset.</summary>
    public const string PropStartMillisecond = MIX_PROP_PLAY_START_MILLISECOND_NUMBER;
    /// <summary>Property: starting tracker order index.</summary>
    public const string PropStartOrder = MIX_PROP_PLAY_START_ORDER_NUMBER;
    /// <summary>Property: sample frame offset where loops restart.</summary>
    public const string PropLoopStartFrame = MIX_PROP_PLAY_LOOP_START_FRAME_NUMBER;
    /// <summary>Property: millisecond offset where loops restart.</summary>
    public const string PropLoopStartMillisecond = MIX_PROP_PLAY_LOOP_START_MILLISECOND_NUMBER;
    /// <summary>Property: fade-in duration in sample frames.</summary>
    public const string PropFadeInFrames = MIX_PROP_PLAY_FADE_IN_FRAMES_NUMBER;
    /// <summary>Property: fade-in duration in milliseconds.</summary>
    public const string PropFadeInMilliseconds = MIX_PROP_PLAY_FADE_IN_MILLISECONDS_NUMBER;
    /// <summary>Property: starting gain for fade-in (0.0 to 1.0).</summary>
    public const string PropFadeInStartGain = MIX_PROP_PLAY_FADE_IN_START_GAIN_FLOAT;
    /// <summary>Property: silence frames appended after track finishes.</summary>
    public const string PropAppendSilenceFrames = MIX_PROP_PLAY_APPEND_SILENCE_FRAMES_NUMBER;
    /// <summary>Property: silence milliseconds appended after track finishes.</summary>
    public const string PropAppendSilenceMilliseconds = MIX_PROP_PLAY_APPEND_SILENCE_MILLISECONDS_NUMBER;
    /// <summary>Property: halt track when input is exhausted (boolean).</summary>
    public const string PropHaltWhenExhausted = MIX_PROP_PLAY_HALT_WHEN_EXHAUSTED_BOOLEAN;

    /// <summary>Number of times to loop (-1 for infinite, 0 to play once).</summary>
    public long? Loops { get; init; }
    /// <summary>Maximum number of sample frames to play.</summary>
    public long? MaxFrame { get; init; }
    /// <summary>Maximum duration in milliseconds to play.</summary>
    public long? MaxMilliseconds { get; init; }
    /// <summary>Starting playback position in sample frames.</summary>
    public long? StartFrame { get; init; }
    /// <summary>Starting playback position in milliseconds.</summary>
    public long? StartMillisecond { get; init; }
    /// <summary>Starting order index for tracker music formats.</summary>
    public long? StartOrder { get; init; }
    /// <summary>Loop restart position in sample frames.</summary>
    public long? LoopStartFrame { get; init; }
    /// <summary>Loop restart position in milliseconds.</summary>
    public long? LoopStartMillisecond { get; init; }
    /// <summary>Fade-in duration in sample frames.</summary>
    public long? FadeInFrames { get; init; }
    /// <summary>Fade-in duration in milliseconds.</summary>
    public long? FadeInMilliseconds { get; init; }
    /// <summary>Starting gain for fade-in.</summary>
    public float? FadeInStartGain { get; init; }
    /// <summary>Silence appended at end of playback in sample frames.</summary>
    public long? AppendSilenceFrames { get; init; }
    /// <summary>Silence appended at end of playback in milliseconds.</summary>
    public long? AppendSilenceMilliseconds { get; init; }
    /// <summary>Whether to halt the track when its input stream runs dry.</summary>
    public bool? HaltWhenExhausted { get; init; }

    internal PropertyGroup ToPropertyGroup()
    {
        var props = new PropertyGroup();
        try
        {
            if (Loops is { } loops) props.SetNumber(PropLoops, loops);
            if (MaxFrame is { } maxFrame) props.SetNumber(PropMaxFrame, maxFrame);
            if (MaxMilliseconds is { } maxMs) props.SetNumber(PropMaxMilliseconds, maxMs);
            if (StartFrame is { } startFrame) props.SetNumber(PropStartFrame, startFrame);
            if (StartMillisecond is { } startMs) props.SetNumber(PropStartMillisecond, startMs);
            if (StartOrder is { } startOrder) props.SetNumber(PropStartOrder, startOrder);
            if (LoopStartFrame is { } loopFrame) props.SetNumber(PropLoopStartFrame, loopFrame);
            if (LoopStartMillisecond is { } loopMs) props.SetNumber(PropLoopStartMillisecond, loopMs);
            if (FadeInFrames is { } fadeFrames) props.SetNumber(PropFadeInFrames, fadeFrames);
            if (FadeInMilliseconds is { } fadeMs) props.SetNumber(PropFadeInMilliseconds, fadeMs);
            if (FadeInStartGain is { } fadeGain) props.SetFloat(PropFadeInStartGain, fadeGain);
            if (AppendSilenceFrames is { } silFrames) props.SetNumber(PropAppendSilenceFrames, silFrames);
            if (AppendSilenceMilliseconds is { } silMs) props.SetNumber(PropAppendSilenceMilliseconds, silMs);
            if (HaltWhenExhausted is { } halt) props.SetBoolean(PropHaltWhenExhausted, halt);
            return props;
        }
        catch
        {
            props.Dispose();
            throw;
        }
    }
}

/// <summary>
/// Callback invoked on SDL's audio thread after all mixer groups have been combined into the final float32 buffer.
/// Exceptions are captured and surfaced via <see cref="Sdl.TryDequeueCallbackException"/>.
/// </summary>
public delegate void MixerPostMixCallback(Mixer mixer, in AudioSpec spec, Span<float> samples);

/// <summary>
/// Callback invoked on SDL's audio thread after all tracks in a <see cref="MixerGroup"/> have been mixed.
/// Exceptions are captured and surfaced via <see cref="Sdl.TryDequeueCallbackException"/>.
/// </summary>
public delegate void MixerGroupMixCallback(MixerGroup group, in AudioSpec spec, Span<float> samples);

/// <summary>
/// Callback invoked on SDL's audio thread during raw or cooked track mixing.
/// Modify <paramref name="samples"/> in place; do not mutate or dispose the track from inside this callback.
/// </summary>
public delegate void MixerTrackMixCallback(MixerTrack track, in AudioSpec spec, Span<float> samples);

/// <summary>
/// Callback invoked when a <see cref="MixerTrack"/> stops playing.
/// Do not dispose native resources from inside this callback.
/// </summary>
public delegate void MixerTrackStoppedCallback(MixerTrack track);
