using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Native;
// ReSharper disable InconsistentNaming

[assembly: DisableRuntimeMarshalling]

namespace SdlSharp.Mixer.Native;

public struct MIX_Mixer;
public struct MIX_Audio;
public struct MIX_Track;
public struct MIX_Group;
public struct MIX_AudioDecoder;

[StructLayout(LayoutKind.Sequential)]
public struct MIX_StereoGains
{
    public float left;
    public float right;
}

[StructLayout(LayoutKind.Sequential)]
public struct MIX_Point3D
{
    public float x;
    public float y;
    public float z;
}

public static unsafe partial class Mixer
{
    public const string Sdl3Mixer = "SDL3_mixer";

    public const string MIX_PROP_MIXER_DEVICE_NUMBER = "SDL_mixer.mixer.device";

    public const string MIX_PROP_AUDIO_LOAD_IOSTREAM_POINTER = "SDL_mixer.audio.load.iostream";
    public const string MIX_PROP_AUDIO_LOAD_CLOSEIO_BOOLEAN = "SDL_mixer.audio.load.closeio";
    public const string MIX_PROP_AUDIO_LOAD_PREDECODE_BOOLEAN = "SDL_mixer.audio.load.predecode";
    public const string MIX_PROP_AUDIO_LOAD_PREFERRED_MIXER_POINTER = "SDL_mixer.audio.load.preferred_mixer";
    public const string MIX_PROP_AUDIO_LOAD_SKIP_METADATA_TAGS_BOOLEAN = "SDL_mixer.audio.load.skip_metadata_tags";
    public const string MIX_PROP_AUDIO_LOAD_IGNORE_LOOPS_BOOLEAN = "SDL_mixer.audio.load.ignore_loops";
    public const string MIX_PROP_AUDIO_DECODER_STRING = "SDL_mixer.audio.decoder";

    public const string MIX_PROP_METADATA_TITLE_STRING = "SDL_mixer.metadata.title";
    public const string MIX_PROP_METADATA_ARTIST_STRING = "SDL_mixer.metadata.artist";
    public const string MIX_PROP_METADATA_ALBUM_STRING = "SDL_mixer.metadata.album";
    public const string MIX_PROP_METADATA_COPYRIGHT_STRING = "SDL_mixer.metadata.copyright";
    public const string MIX_PROP_METADATA_TRACK_NUMBER = "SDL_mixer.metadata.track";
    public const string MIX_PROP_METADATA_TOTAL_TRACKS_NUMBER = "SDL_mixer.metadata.total_tracks";
    public const string MIX_PROP_METADATA_YEAR_NUMBER = "SDL_mixer.metadata.year";
    public const string MIX_PROP_METADATA_DURATION_FRAMES_NUMBER = "SDL_mixer.metadata.duration_frames";
    public const string MIX_PROP_METADATA_DURATION_INFINITE_BOOLEAN = "SDL_mixer.metadata.duration_infinite";

    public const long MIX_DURATION_UNKNOWN = -1;
    public const long MIX_DURATION_INFINITE = -2;

    public const string MIX_PROP_PLAY_LOOPS_NUMBER = "SDL_mixer.play.loops";
    public const string MIX_PROP_PLAY_MAX_FRAME_NUMBER = "SDL_mixer.play.max_frame";
    public const string MIX_PROP_PLAY_MAX_MILLISECONDS_NUMBER = "SDL_mixer.play.max_milliseconds";
    public const string MIX_PROP_PLAY_START_FRAME_NUMBER = "SDL_mixer.play.start_frame";
    public const string MIX_PROP_PLAY_START_MILLISECOND_NUMBER = "SDL_mixer.play.start_millisecond";
    public const string MIX_PROP_PLAY_START_ORDER_NUMBER = "SDL_mixer.play.start_order";
    public const string MIX_PROP_PLAY_LOOP_START_FRAME_NUMBER = "SDL_mixer.play.loop_start_frame";
    public const string MIX_PROP_PLAY_LOOP_START_MILLISECOND_NUMBER = "SDL_mixer.play.loop_start_millisecond";
    public const string MIX_PROP_PLAY_FADE_IN_FRAMES_NUMBER = "SDL_mixer.play.fade_in_frames";
    public const string MIX_PROP_PLAY_FADE_IN_MILLISECONDS_NUMBER = "SDL_mixer.play.fade_in_milliseconds";
    public const string MIX_PROP_PLAY_FADE_IN_START_GAIN_FLOAT = "SDL_mixer.play.fade_in_start_gain";
    public const string MIX_PROP_PLAY_APPEND_SILENCE_FRAMES_NUMBER = "SDL_mixer.play.append_silence_frames";
    public const string MIX_PROP_PLAY_APPEND_SILENCE_MILLISECONDS_NUMBER = "SDL_mixer.play.append_silence_milliseconds";
    public const string MIX_PROP_PLAY_HALT_WHEN_EXHAUSTED_BOOLEAN = "SDL_mixer.play.halt_when_exhausted";

    // Version, init, decoders

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_Version")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int MIX_Version();

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_Init")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_Init();

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_Quit")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_Quit();

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetNumAudioDecoders")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int MIX_GetNumAudioDecoders();

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* MIX_GetAudioDecoder(int index);

    // Mixer lifecycle & properties

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateMixerDevice")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Mixer* MIX_CreateMixerDevice(SDL_AudioDeviceID devid, SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Mixer* MIX_CreateMixer(SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DestroyMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_DestroyMixer(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetMixerProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID MIX_GetMixerProperties(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetMixerFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_GetMixerFormat(MIX_Mixer* mixer, SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LockMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_LockMixer(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_UnlockMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_UnlockMixer(MIX_Mixer* mixer);

    // Audio loading & queries

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadAudio_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadAudio_IO(MIX_Mixer* mixer, SDL_IOStream* io, [MarshalAs(UnmanagedType.U1)] bool predecode, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadAudio(MIX_Mixer* mixer, ReadOnlySpan<byte> path, [MarshalAs(UnmanagedType.U1)] bool predecode);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadAudioNoCopy")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadAudioNoCopy(MIX_Mixer* mixer, void* data, nuint datalen, [MarshalAs(UnmanagedType.U1)] bool free_when_done);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadAudioWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadAudioWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadRawAudio_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadRawAudio_IO(MIX_Mixer* mixer, SDL_IOStream* io, SDL_AudioSpec* spec, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadRawAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadRawAudio(MIX_Mixer* mixer, void* data, nuint datalen, SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_LoadRawAudioNoCopy")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_LoadRawAudioNoCopy(MIX_Mixer* mixer, void* data, nuint datalen, SDL_AudioSpec* spec, [MarshalAs(UnmanagedType.U1)] bool free_when_done);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateSineWaveAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_CreateSineWaveAudio(MIX_Mixer* mixer, int hz, float amplitude, long ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID MIX_GetAudioProperties(MIX_Audio* audio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioDuration")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_GetAudioDuration(MIX_Audio* audio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_GetAudioFormat(MIX_Audio* audio, SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DestroyAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_DestroyAudio(MIX_Audio* audio);

    // Tracks

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Track* MIX_CreateTrack(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DestroyTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_DestroyTrack(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID MIX_GetTrackProperties(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Mixer* MIX_GetTrackMixer(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackAudio(MIX_Track* track, MIX_Audio* audio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackAudioStream")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackAudioStream(MIX_Track* track, SDL_AudioStream* stream);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackIOStream")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackIOStream(MIX_Track* track, SDL_IOStream* io, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackRawIOStream")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackRawIOStream(MIX_Track* track, SDL_IOStream* io, SDL_AudioSpec* spec, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_TagTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_TagTrack(MIX_Track* track, ReadOnlySpan<byte> tag);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_UntagTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_UntagTrack(MIX_Track* track, ReadOnlySpan<byte> tag);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackTags")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte** MIX_GetTrackTags(MIX_Track* track, int* count);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTaggedTracks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Track** MIX_GetTaggedTracks(MIX_Mixer* mixer, ReadOnlySpan<byte> tag, int* count);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackPlaybackPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackPlaybackPosition(MIX_Track* track, long frames);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackPlaybackPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_GetTrackPlaybackPosition(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackFadeFrames")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_GetTrackFadeFrames(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackLoops")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int MIX_GetTrackLoops(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackLoops")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackLoops(MIX_Track* track, int num_loops);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Audio* MIX_GetTrackAudio(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackAudioStream")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_AudioStream* MIX_GetTrackAudioStream(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackRemaining")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_GetTrackRemaining(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_TrackMSToFrames")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_TrackMSToFrames(MIX_Track* track, long ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_TrackFramesToMS")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_TrackFramesToMS(MIX_Track* track, long frames);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_AudioMSToFrames")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_AudioMSToFrames(MIX_Audio* audio, long ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_AudioFramesToMS")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_AudioFramesToMS(MIX_Audio* audio, long frames);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_MSToFrames")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_MSToFrames(int sample_rate, long ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_FramesToMS")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long MIX_FramesToMS(int sample_rate, long frames);

    // Playback control

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PlayTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PlayTrack(MIX_Track* track, SDL_PropertiesID options);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PlayTag")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PlayTag(MIX_Mixer* mixer, ReadOnlySpan<byte> tag, SDL_PropertiesID options);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PlayAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PlayAudio(MIX_Mixer* mixer, MIX_Audio* audio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_StopTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_StopTrack(MIX_Track* track, long fade_out_frames);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_StopAllTracks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_StopAllTracks(MIX_Mixer* mixer, long fade_out_ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_StopTag")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_StopTag(MIX_Mixer* mixer, ReadOnlySpan<byte> tag, long fade_out_ms);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PauseTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PauseTrack(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PauseAllTracks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PauseAllTracks(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_PauseTag")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_PauseTag(MIX_Mixer* mixer, ReadOnlySpan<byte> tag);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_ResumeTrack")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_ResumeTrack(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_ResumeAllTracks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_ResumeAllTracks(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_ResumeTag")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_ResumeTag(MIX_Mixer* mixer, ReadOnlySpan<byte> tag);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_TrackPlaying")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_TrackPlaying(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_TrackPaused")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_TrackPaused(MIX_Track* track);

    // Gain, frequency ratio, channel map, stereo, 3D

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetMixerGain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetMixerGain(MIX_Mixer* mixer, float gain);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetMixerGain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float MIX_GetMixerGain(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackGain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackGain(MIX_Track* track, float gain);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackGain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float MIX_GetTrackGain(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTagGain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTagGain(MIX_Mixer* mixer, ReadOnlySpan<byte> tag, float gain);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetMixerFrequencyRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetMixerFrequencyRatio(MIX_Mixer* mixer, float ratio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetMixerFrequencyRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float MIX_GetMixerFrequencyRatio(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackFrequencyRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackFrequencyRatio(MIX_Track* track, float ratio);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrackFrequencyRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float MIX_GetTrackFrequencyRatio(MIX_Track* track);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackOutputChannelMap")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackOutputChannelMap(MIX_Track* track, int* chmap, int count);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackStereo")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackStereo(MIX_Track* track, MIX_StereoGains* gains);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrack3DPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrack3DPosition(MIX_Track* track, MIX_Point3D* position);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetTrack3DPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_GetTrack3DPosition(MIX_Track* track, MIX_Point3D* position);

    // Groups

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateGroup")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Group* MIX_CreateGroup(MIX_Mixer* mixer);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DestroyGroup")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_DestroyGroup(MIX_Group* group);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetGroupProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID MIX_GetGroupProperties(MIX_Group* group);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetGroupMixer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_Mixer* MIX_GetGroupMixer(MIX_Group* group);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackGroup")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackGroup(MIX_Track* track, MIX_Group* group);

    // Callbacks

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackStoppedCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackStoppedCallback(MIX_Track* track, delegate* unmanaged[Cdecl]<void*, MIX_Track*, void> cb, void* userdata);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackRawCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackRawCallback(MIX_Track* track, delegate* unmanaged[Cdecl]<void*, MIX_Track*, SDL_AudioSpec*, float*, int, void> cb, void* userdata);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetTrackCookedCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetTrackCookedCallback(MIX_Track* track, delegate* unmanaged[Cdecl]<void*, MIX_Track*, SDL_AudioSpec*, float*, int, void> cb, void* userdata);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetGroupPostMixCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetGroupPostMixCallback(MIX_Group* group, delegate* unmanaged[Cdecl]<void*, MIX_Group*, SDL_AudioSpec*, float*, int, void> cb, void* userdata);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_SetPostMixCallback")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_SetPostMixCallback(MIX_Mixer* mixer, delegate* unmanaged[Cdecl]<void*, MIX_Mixer*, SDL_AudioSpec*, float*, int, void> cb, void* userdata);

    // Offline mixing & standalone decoder

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_Generate")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int MIX_Generate(MIX_Mixer* mixer, void* buffer, int buflen);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateAudioDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_AudioDecoder* MIX_CreateAudioDecoder(ReadOnlySpan<byte> path, SDL_PropertiesID props);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_CreateAudioDecoder_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial MIX_AudioDecoder* MIX_CreateAudioDecoder_IO(SDL_IOStream* io, [MarshalAs(UnmanagedType.U1)] bool closeio, SDL_PropertiesID props);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DestroyAudioDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void MIX_DestroyAudioDecoder(MIX_AudioDecoder* audiodecoder);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioDecoderProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID MIX_GetAudioDecoderProperties(MIX_AudioDecoder* audiodecoder);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_GetAudioDecoderFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool MIX_GetAudioDecoderFormat(MIX_AudioDecoder* audiodecoder, SDL_AudioSpec* spec);

    [LibraryImport(Sdl3Mixer, EntryPoint = "MIX_DecodeAudio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int MIX_DecodeAudio(MIX_AudioDecoder* audiodecoder, void* buffer, int buflen, SDL_AudioSpec* spec);
}
