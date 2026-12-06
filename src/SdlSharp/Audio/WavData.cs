using static SdlSharp.Native.Audio;
using static SdlSharp.Native.Common;

namespace SdlSharp.Audio;

/// <summary>
/// Holds audio data loaded from a WAV file.
/// </summary>
public readonly record struct WavData(AudioSpec Spec, byte[] Data)
{
    /// <summary>Loads audio data from a WAV file.</summary>
    public static unsafe WavData Load(string path)
    {
        using var pathUtf8 = Utf8Scratch.Require(path, stackalloc byte[256], nameof(path));
        Native.SDL_AudioSpec spec;
        byte* audioBuf;
        uint audioLen;
        Check(SDL_LoadWAV(pathUtf8.Span, &spec, &audioBuf, &audioLen));
        try
        {
            var data = new byte[checked((int)audioLen)];
            new Span<byte>(audioBuf, checked((int)audioLen)).CopyTo(data);
            return new WavData(AudioSpec.FromNative(spec), data);
        }
        finally
        {
            SDL_free(audioBuf);
        }
    }

    /// <summary>Decodes a WAV from memory.</summary>
    public static unsafe WavData Load(ReadOnlySpan<byte> encoded)
    {
        if (encoded.IsEmpty) throw new ArgumentException("Encoded data is empty.", nameof(encoded));
        fixed (byte* data = encoded)
        {
            using var stream = new UnmanagedMemoryStream(data, encoded.Length);
            return Load(stream);
        }
    }

    /// <summary>Loads a WAV from a managed stream, leaving it open.</summary>
    public static unsafe WavData Load(Stream stream)
    {
        using var bridge = SdlStreamBridge.ForReading(stream);
        Native.SDL_AudioSpec spec;
        byte* data = null;
        uint length;
        var success = SDL_LoadWAV_IO(bridge.Handle, false, &spec, &data, &length);
        try
        {
            bridge.ThrowIfError(); Check(success);
            return new(AudioSpec.FromNative(spec), new ReadOnlySpan<byte>(data, checked((int)length)).ToArray());
        }
        finally { SDL_free(data); }
    }
}
