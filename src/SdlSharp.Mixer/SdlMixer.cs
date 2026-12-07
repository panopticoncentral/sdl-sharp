using System.Runtime.InteropServices;
using static SdlSharp.Native.Audio;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// High-level entry points for SDL3_mixer: version query, initialization session,
/// available audio decoder discovery, and frame/millisecond conversion helpers.
/// </summary>
public static unsafe class SdlMixer
{
    /// <summary>Duration sentinel indicating the length of an audio clip is unknown (<c>MIX_DURATION_UNKNOWN</c>).</summary>
    public const long DurationUnknown = MIX_DURATION_UNKNOWN;

    /// <summary>Duration sentinel indicating an audio clip loops or generates infinitely (<c>MIX_DURATION_INFINITE</c>).</summary>
    public const long DurationInfinite = MIX_DURATION_INFINITE;

    /// <summary>Device ID constant representing SDL's default audio playback device.</summary>
    public static uint DefaultPlaybackDevice => SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK.Value;

    /// <summary>Gets the linked version of SDL3_mixer.</summary>
    public static System.Version Version
    {
        get
        {
            var v = MIX_Version();
            return new System.Version(v / 1000000, v / 1000 % 1000, v % 1000);
        }
    }

    /// <summary>Initializes SDL3_mixer and returns a disposable <see cref="MixerSession"/>.</summary>
    public static MixerSession Init() => new();

    /// <summary>Gets the names of all audio decoders available in this SDL3_mixer build.</summary>
    public static string[] GetAudioDecoders()
    {
        var count = MIX_GetNumAudioDecoders();
        if (count <= 0) return [];
        var result = new string[count];
        for (var i = 0; i < count; i++)
        {
            result[i] = Marshal.PtrToStringUTF8((nint)MIX_GetAudioDecoder(i)) ?? string.Empty;
        }

        return result;
    }

    /// <summary>Converts milliseconds to sample frames at the specified <paramref name="sampleRate"/>.</summary>
    public static long MillisecondsToFrames(int sampleRate, long milliseconds) =>
        MIX_MSToFrames(sampleRate, milliseconds);

    /// <summary>Converts sample frames to milliseconds at the specified <paramref name="sampleRate"/>.</summary>
    public static long FramesToMilliseconds(int sampleRate, long frames) =>
        MIX_FramesToMS(sampleRate, frames);
}

/// <summary>
/// Owns a paired <c>MIX_Init</c>/<c>MIX_Quit</c> initialization reference.
/// Dispose all mixers, tracks, groups, audio clips, and decoders before disposing the final session.
/// </summary>
public sealed class MixerSession : IDisposable
{
    private int _disposed;

    /// <summary>Initializes SDL3_mixer.</summary>
    public MixerSession()
    {
        Check(MIX_Init());
    }

    /// <summary>Shuts down this SDL3_mixer initialization reference once via <c>MIX_Quit</c>.</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            CallbackErrors.EnsureOutsideCallback();
            MIX_Quit();
        }
    }
}
