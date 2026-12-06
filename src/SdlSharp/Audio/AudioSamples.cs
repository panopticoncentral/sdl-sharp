using System.Runtime.InteropServices;
using static SdlSharp.Native.Audio;
using static SdlSharp.Native.Common;

namespace SdlSharp.Audio;

/// <summary>
/// Stateless helpers for mixing and converting raw audio sample buffers.
/// </summary>
public static unsafe class AudioSamples
{
    /// <summary>
    /// Mixes <paramref name="source"/> into <paramref name="destination"/> at the given volume,
    /// interpreting both buffers as samples of <paramref name="format"/>. The two spans must be
    /// the same length.
    /// </summary>
    public static void Mix(Span<byte> destination, ReadOnlySpan<byte> source, AudioFormat format, float volume)
    {
        if (destination.Length != source.Length)
            throw new ArgumentException("Destination and source must be the same length.", nameof(source));
        if (source.IsEmpty) return;

        fixed (byte* dst = destination)
        fixed (byte* src = source)
        {
            Check(SDL_MixAudio(dst, src, (Native.SDL_AudioFormat)format, (uint)source.Length, volume));
        }
    }

    /// <summary>Mixes typed sample spans (for example <see cref="float"/> or <see cref="short"/>) in place.</summary>
    public static void Mix<T>(Span<T> destination, ReadOnlySpan<T> source, AudioFormat format, float volume) where T : unmanaged =>
        Mix(MemoryMarshal.AsBytes(destination), MemoryMarshal.AsBytes(source), format, volume);

    /// <summary>
    /// Converts a complete audio buffer from one format to another. Suitable for whole,
    /// in-memory clips; for streaming conversion use <see cref="AudioStream"/>.
    /// </summary>
    public static byte[] Convert(AudioSpec sourceSpec, ReadOnlySpan<byte> sourceData, AudioSpec destinationSpec)
    {
        if (sourceData.IsEmpty) return [];

        var srcSpec = sourceSpec.ToNative();
        var dstSpec = destinationSpec.ToNative();
        byte* dstData;
        int dstLen;

        fixed (byte* src = sourceData)
        {
            Check(SDL_ConvertAudioSamples(&srcSpec, src, sourceData.Length, &dstSpec, &dstData, &dstLen));
        }

        try
        {
            var result = new byte[dstLen];
            new ReadOnlySpan<byte>(dstData, dstLen).CopyTo(result);
            return result;
        }
        finally
        {
            SDL_free(dstData);
        }
    }
}
