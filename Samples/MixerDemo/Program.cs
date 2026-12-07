using SdlSharp;
using SdlSharp.Audio;
using SdlSharp.Mixer;

using var app = new Application(InitFlags.Audio);
using var mixerSession = SdlMixer.Init();

Console.WriteLine($"SDL3 {Sdl.Version}, SDL3_mixer {SdlMixer.Version}");
Console.WriteLine($"Available decoders: {string.Join(", ", SdlMixer.GetAudioDecoders())}");

// Demonstrate offline multi-track mixing with a group, tag, 3D position, and post-mix callback
var spec = new AudioSpec(AudioFormat.F32, 2, 48000);
using var mixer = Mixer.CreateOffline(in spec);
using var group = mixer.CreateGroup();
using var track = mixer.CreateTrack();
using var chord = MixerAudio.CreateSineWave(mixer, 440, 0.5f, milliseconds: 250);

track.SetGroup(group);
track.SetAudio(chord);
track.AddTag("lead");
track.Position3D = new Point3D(0.5f, 0f, -1f);

var peak = 0f;
mixer.SetPostMixCallback((Mixer _, in AudioSpec _, Span<float> samples) =>
{
    foreach (var s in samples)
    {
        var abs = MathF.Abs(s);
        if (abs > peak) peak = abs;
    }
});

mixer.PlayTag("lead", new MixerPlayOptions { FadeInMilliseconds = 25 });

var buffer = new float[2048];
var totalFrames = 0;
while (track.IsPlaying)
{
    var floats = mixer.Generate(buffer);
    totalFrames += floats / spec.Channels;
}

Console.WriteLine($"Mixed {totalFrames} stereo frames offline; peak amplitude={peak:F4}");
