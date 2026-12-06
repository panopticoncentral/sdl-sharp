using static SdlSharp.Native.Common;

namespace SdlSharp.Audio;

/// <summary>
/// Audio format specification: format, channels, and sample rate.
/// </summary>
/// <param name="Format">Audio data format.</param>
/// <param name="Channels">Number of channels (1 = mono, 2 = stereo, etc.).</param>
/// <param name="Frequency">Sample rate in sample frames per second.</param>
public readonly record struct AudioSpec(AudioFormat Format, int Channels, int Frequency)
{
    /// <summary>
    /// Gets the size in bytes of one full sample frame (one sample per channel).
    /// </summary>
    public int FrameSize => Format.GetByteSize() * Channels;

    internal Native.SDL_AudioSpec ToNative() => new()
    {
        format = (Native.SDL_AudioFormat)Format,
        channels = Channels,
        freq = Frequency,
    };

    internal static AudioSpec FromNative(Native.SDL_AudioSpec spec) =>
        new((AudioFormat)spec.format, spec.channels, spec.freq);

    internal static unsafe int[]? ReadChannelMap(int* map, int count)
    {
        if (map == null) return null;
        try
        {
            var result = new int[count];
            new ReadOnlySpan<int>(map, count).CopyTo(result);
            return result;
        }
        finally
        {
            SDL_free(map);
        }
    }
}
