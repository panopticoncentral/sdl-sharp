using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using SdlSharp;
using SdlSharp.Audio;
using SdlSharp.Mixer;

if (args is ["--abi", var abiOutput])
{
    WriteAbiMetadata(abiOutput);
    return 0;
}

SdlHints.Set(HintNames.VideoDriver, "dummy");
SdlHints.Set(HintNames.AudioDriver, "dummy");

int checks = 0, failures = 0;
void Check(bool condition, string message)
{
    Interlocked.Increment(ref checks);
    if (!condition)
    {
        Console.Error.WriteLine($"FAIL: {message}");
        Interlocked.Increment(ref failures);
    }
}

void CheckThrows<TException>(Action action, string message) where TException : Exception
{
    Interlocked.Increment(ref checks);
    try
    {
        action();
        Console.Error.WriteLine($"FAIL (no exception): {message}");
        Interlocked.Increment(ref failures);
    }
    catch (TException)
    {
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"FAIL (wrong exception {ex.GetType().Name}: {ex.Message}): {message}");
        Interlocked.Increment(ref failures);
    }
}

try
{
    // 1. Export & P/Invoke attribute verification
    var assembly = typeof(SdlMixer).Assembly;
    var arch = RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();
    var nativePath = OperatingSystem.IsLinux()
        ? "libSDL3_mixer.so.0"
        : Path.Combine(AppContext.BaseDirectory, "runtimes", $"{(OperatingSystem.IsMacOS() ? "osx" : "win")}-{arch}", "native", OperatingSystem.IsMacOS() ? "libSDL3_mixer.dylib" : "SDL3_mixer.dll");
    var library = NativeLibrary.Load(nativePath);
    var exports = new HashSet<string>();
    foreach (var type in assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Mixer.Native"))
    {
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            var import = method.GetCustomAttribute<LibraryImportAttribute>();
            if (import is null) continue;
            Check(method.GetCustomAttribute<UnmanagedCallConvAttribute>()?.CallConvs?.Contains(typeof(CallConvCdecl)) == true, $"Missing Cdecl on {method.Name}");
            foreach (var param in method.GetParameters().Append(method.ReturnParameter))
            {
                if (param.ParameterType == typeof(bool))
                    Check(param.GetCustomAttribute<MarshalAsAttribute>()?.Value == UnmanagedType.U1, $"Incorrect bool width on {method.Name}");
            }
            var entry = import.EntryPoint ?? method.Name;
            if (exports.Add(entry))
                Check(NativeLibrary.TryGetExport(library, entry, out _), $"Missing export {entry}");
        }
    }
    Check(exports.Count == 94, $"Expected 94 MIX_* exports, bound {exports.Count}");
    Check(SdlMixer.Version == new Version(3, 2, 4), $"Expected SDL3_mixer 3.2.4, got {SdlMixer.Version}");
    Check(SdlMixer.MillisecondsToFrames(48000, 1000) == 48000, "MillisecondsToFrames(48000, 1000) == 48000");
    Check(SdlMixer.FramesToMilliseconds(48000, 48000) == 1000, "FramesToMilliseconds(48000, 48000) == 1000");

    using var app = new Application(InitFlags.Audio);
    using var mixSession = SdlMixer.Init();
    using (var nested = SdlMixer.Init()) { nested.Dispose(); nested.Dispose(); }

    var decoders = SdlMixer.GetAudioDecoders();
    Check(decoders.Length > 0 && decoders.Contains("WAV", StringComparer.OrdinalIgnoreCase), $"Audio decoders include WAV: [{string.Join(", ", decoders)}]");

    // Generate a valid 16-bit mono 44100Hz WAV in memory (0.2s 440Hz sine wave)
    var wavBytes = CreateSineWav(44100, 440f, 8820);
    var pcmSpec = new AudioSpec(AudioFormat.S16, 1, 44100);
    var rawPcm = wavBytes[44..];

    var tempDir = Path.Combine(Path.GetTempPath(), $"sdlsharp-mixer-tests-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);
    try
    {
        var wavPath = Path.Combine(tempDir, "tone.wav");
        File.WriteAllBytes(wavPath, wavBytes);

        // 2. Offline mixer + MixerAudio loading variants
        var outSpec = new AudioSpec(AudioFormat.F32, 2, 48000);
        using (var mixer = Mixer.CreateOffline(in outSpec))
        {
            Check(mixer.Format.Channels == 2 && mixer.Format.Frequency == 48000, $"Offline mixer format: {mixer.Format}");
            using (var mp = mixer.Properties)
            {
                mp.SetNumber("test.mix", 123);
                Check(mp.GetNumber("test.mix") == 123, "Mixer.Properties accessible");
            }

            mixer.Gain = 0.75f;
            Check(MathF.Abs(mixer.Gain - 0.75f) < 0.001f, "Mixer.Gain round-trip");
            mixer.Gain = 1.0f;

            mixer.FrequencyRatio = 1.25f;
            Check(MathF.Abs(mixer.FrequencyRatio - 1.25f) < 0.001f, "Mixer.FrequencyRatio round-trip");
            mixer.FrequencyRatio = 1.0f;

            // Lock scope & lease check
            using (var lk = mixer.Lock())
            {
                CheckThrows<InvalidOperationException>(() => mixer.Dispose(), "Cannot dispose Mixer while locked");
                lk.Dispose();
                lk.Dispose(); // idempotent
            }

            // Load audio via SineWave, file, stream, span, PropertyGroup, LoadNoCopy, LoadRaw, LoadRawNoCopy
            using (var sine = MixerAudio.CreateSineWave(mixer, 440, 0.5f, 500))
            {
                Check(sine.DurationFrames > 0, $"Sine duration frames > 0: {sine.DurationFrames}");
                Check(sine.FramesToMilliseconds(sine.DurationFrames) >= 490, "Sine FramesToMilliseconds ~500ms");
                Check(sine.MillisecondsToFrames(500) > 0, "Sine MillisecondsToFrames > 0");
                Check(sine.Format.Frequency > 0, $"Sine format: {sine.Format}");
                using var ap = sine.Properties;
                ap.SetString("k", "v");
                Check(ap.GetString("k") == "v", "MixerAudio.Properties accessible");
            }

            using (var aFile = MixerAudio.Load(mixer, wavPath, predecode: true))
                Check(aFile.DurationFrames > 0, "MixerAudio.Load(path)");

            using (var ms = new MemoryStream(wavBytes))
            using (var aStream = MixerAudio.Load(mixer, ms, predecode: false))
                Check(aStream.DurationFrames > 0, "MixerAudio.Load(Stream, predecode=false)");

            using (var aSpan = MixerAudio.Load(mixer, wavBytes.AsSpan(), predecode: true))
                Check(aSpan.DurationFrames > 0, "MixerAudio.Load(Span)");

            using (var aNoCopy = MixerAudio.LoadNoCopy(mixer, (ReadOnlyMemory<byte>)wavBytes))
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                Check(aNoCopy.DurationFrames > 0, "MixerAudio.LoadNoCopy survives GC");
            }

            using (var aRaw = MixerAudio.LoadRaw(mixer, rawPcm, in pcmSpec))
                Check(aRaw.DurationFrames == 8820, $"MixerAudio.LoadRaw frames == 8820, got {aRaw.DurationFrames}");

            using (var rawMs = new MemoryStream(rawPcm))
            using (var aRawStream = MixerAudio.LoadRaw(mixer, rawMs, in pcmSpec))
                Check(aRawStream.DurationFrames == 8820, "MixerAudio.LoadRaw(Stream)");

            using (var aRawNoCopy = MixerAudio.LoadRawNoCopy(mixer, (ReadOnlyMemory<byte>)rawPcm, in pcmSpec))
                Check(aRawNoCopy.DurationFrames == 8820, "MixerAudio.LoadRawNoCopy");

            using (var props = new PropertyGroup())
            using (var bridge = SdlStreamBridge.ForReading(new MemoryStream(wavBytes)))
            {
                unsafe { props.SetPointer(MixerAudio.PropLoadIoStream, (nint)bridge.Handle); }
                props.SetBoolean(MixerAudio.PropLoadPredecode, true);
                using var aProps = MixerAudio.Load(props);
                Check(aProps.DurationFrames > 0, "MixerAudio.Load(PropertyGroup)");
            }

            // 3. Track playback, options, gain, pitch, stereo, 3D, channel map, tags, groups, callbacks
            using var clip = MixerAudio.Load(mixer, wavBytes.AsSpan(), predecode: true);
            using var track = mixer.CreateTrack();
            using var group = mixer.CreateGroup();

            // Parent/child lifetime: mixer cannot be disposed while track or group is alive
            CheckThrows<InvalidOperationException>(() => mixer.Dispose(), "Cannot dispose Mixer with live Track/Group");

            Check(track.Mixer == mixer, "Track.Mixer equals owning mixer");
            Check(group.Mixer == mixer, "Group.Mixer equals owning mixer");
            using (var tp = track.Properties) { tp.SetNumber("t", 1); Check(tp.GetNumber("t") == 1, "Track.Properties"); }
            using (var gp = group.Properties) { gp.SetNumber("g", 2); Check(gp.GetNumber("g") == 2, "Group.Properties"); }

            // Cross-mixer group assignment rejected
            using (var otherMixer = Mixer.CreateOffline(in outSpec))
            using (var otherGroup = otherMixer.CreateGroup())
                CheckThrows<ArgumentException>(() => track.SetGroup(otherGroup), "Cross-mixer SetGroup rejected");

            track.SetGroup(group);
            track.SetAudio(clip);
            Check(track.Audio == clip, $"Track.Audio matches bound clip (got {track.Audio is not null}, clipChannels={clip.Format.Channels})");
            Check(track.MillisecondsToFrames(100) > 0 && track.FramesToMilliseconds(4800) > 0, "Track frame/ms conversions");

            track.Gain = 0.8f;
            Check(MathF.Abs(track.Gain - 0.8f) < 0.001f, "Track.Gain round-trip");
            track.FrequencyRatio = 1.1f;
            Check(MathF.Abs(track.FrequencyRatio - 1.1f) < 0.001f, "Track.FrequencyRatio round-trip");
            track.FrequencyRatio = 1.0f;

            track.SetStereo(new StereoGains(0.5f, 1.0f));
            track.SetStereo(null);
            track.Position3D = new Point3D(1f, 2f, -3f);
            var pos3d = track.Position3D;
            Check(pos3d is { X: 1f, Y: 2f, Z: -3f }, $"Track.Position3D round-trip: {pos3d}");
            track.Position3D = null;
            track.SetOutputChannelMap([1, 0]);
            track.SetOutputChannelMap([]);

            // Tagging
            track.AddTag("sfx");
            track.AddTag("ui");
            var tags = track.GetTags();
            Check(tags.Contains("sfx") && tags.Contains("ui"), $"Track.GetTags: [{string.Join(',', tags)}]");
            var taggedTracks = mixer.GetTaggedTracks("sfx");
            Check(taggedTracks.Length == 1 && taggedTracks[0] == track, "Mixer.GetTaggedTracks returns track");
            track.RemoveTag("ui");
            Check(!track.GetTags().Contains("ui"), "Track.RemoveTag removes tag");

            // Callbacks: raw, cooked, group post-mix, master post-mix, stopped
            int rawCalls = 0, cookedCalls = 0, groupCalls = 0, postCalls = 0, stoppedCalls = 0;
            bool reentrantDisposeRejected = false;

            track.SetRawCallback((MixerTrack _, in AudioSpec _, Span<float> samples) => { Interlocked.Increment(ref rawCalls); });
            track.SetCookedCallback((MixerTrack _, in AudioSpec _, Span<float> samples) => { Interlocked.Increment(ref cookedCalls); });
            group.SetPostMixCallback((MixerGroup _, in AudioSpec _, Span<float> samples) =>
            {
                Interlocked.Increment(ref groupCalls);
                for (var i = 0; i < samples.Length; i++) samples[i] *= 0.5f;
            });
            mixer.SetPostMixCallback((Mixer m, in AudioSpec _, Span<float> samples) =>
            {
                Interlocked.Increment(ref postCalls);
                try { m.Dispose(); }
                catch (InvalidOperationException) { reentrantDisposeRejected = true; }
            });
            track.SetStoppedCallback(_ => Interlocked.Increment(ref stoppedCalls));

            // Play via tag + options (fade-in) and generate samples
            mixer.PlayTag("sfx", new MixerPlayOptions { Loops = 0, FadeInMilliseconds = 20, FadeInStartGain = 0.1f });
            Check(track.IsPlaying && !track.IsPaused, "Track playing after PlayTag");
            Check(track.FadeFrames >= 0, $"Track.FadeFrames >= 0: {track.FadeFrames}");
            Check(track.RemainingFrames > 0, $"Track.RemainingFrames > 0: {track.RemainingFrames}");

            var mixBuf = new float[2048];
            var floatsGenerated = mixer.Generate(mixBuf);
            Check(floatsGenerated > 0 && floatsGenerated <= mixBuf.Length, $"Mixer.Generate wrote {floatsGenerated} floats");
            Check(mixBuf.Any(v => MathF.Abs(v) > 1e-5f), "Generated audio contains non-zero sine samples");
            Check(track.PlaybackPositionFrames > 0, $"Track.PlaybackPositionFrames advanced: {track.PlaybackPositionFrames}");
            Check(rawCalls > 0 && cookedCalls > 0 && groupCalls > 0 && postCalls > 0, $"All mix callbacks fired (raw={rawCalls}, cooked={cookedCalls}, group={groupCalls}, post={postCalls})");
            Check(reentrantDisposeRejected, "Destructive reentrancy inside PostMixCallback rejected");

            // Pause/resume/tag gain/loops/seek
            mixer.PauseTag("sfx");
            Check(track.IsPaused, "PauseTag pauses track");
            mixer.ResumeTag("sfx");
            Check(!track.IsPaused, "ResumeTag resumes track");
            mixer.SetTagGain("sfx", 0.5f);
            track.Loops = 1;
            Check(track.Loops == 1, "Track.Loops round-trip");
            track.Loops = 0;
            track.PlaybackPositionFrames = 0;

            // Callback exception containment
            mixer.SetPostMixCallback((Mixer _, in AudioSpec _, Span<float> _) => throw new InvalidOperationException("postmix-boom"));
            _ = mixer.Generate(mixBuf);
            Check(Sdl.TryDequeueCallbackException(out var cbEx) && cbEx is InvalidOperationException { Message: "postmix-boom" }, "Callback exception captured safely");
            mixer.SetPostMixCallback(null);

            // Drain until stopped callback fires
            for (var i = 0; i < 30 && track.IsPlaying; i++) _ = mixer.Generate(mixBuf);
            Check(!track.IsPlaying && stoppedCalls >= 1, $"Track stopped and stopped callback fired ({stoppedCalls})");

            // Clear callbacks
            track.SetRawCallback(null);
            track.SetCookedCallback(null);
            track.SetStoppedCallback(null);
            group.SetPostMixCallback(null);

            // 4. AudioStream integration + lease retention
            using (var audioStream = AudioStream.Create(pcmSpec, pcmSpec))
            {
                audioStream.PutData(rawPcm);
                audioStream.Flush();
                track.SetAudioStream(audioStream);
                Check(track.AudioStream == audioStream, "Track.AudioStream matches bound AudioStream");
                CheckThrows<InvalidOperationException>(() => audioStream.Dispose(), "Cannot dispose AudioStream while bound to MixerTrack");
                track.Play();
                _ = mixer.Generate(mixBuf);
                track.Stop();
                track.SetAudioStream(null);
                Check(track.AudioStream is null, "Track.AudioStream detached");
            }

            // 5. Long-lived streaming track IO (SetStream & SetRawStream + leaveOpen)
            using var trackStream = new TrackingMemoryStream(wavBytes);
            track.SetStream(trackStream, leaveOpen: false);
            track.Play();
            Array.Clear(mixBuf);
            _ = mixer.Generate(mixBuf);
            Check(mixBuf.Any(v => MathF.Abs(v) > 1e-5f), "SetStream produced non-zero mixed samples");
            track.SetStream(null);
            Check(trackStream.IsDisposed, "SetStream(leaveOpen=false) closed stream on detach");

            using (var rawTrackStream = new TrackingMemoryStream(rawPcm))
            {
                track.SetRawStream(rawTrackStream, in pcmSpec, leaveOpen: true);
                track.Play();
                Array.Clear(mixBuf);
                _ = mixer.Generate(mixBuf);
                Check(mixBuf.Any(v => MathF.Abs(v) > 1e-5f), "SetRawStream produced non-zero mixed samples");
                track.SetRawStream(null, in pcmSpec);
                Check(!rawTrackStream.IsDisposed, "SetRawStream(leaveOpen=true) kept stream open");
            }
        }

        // 6. Standalone AudioDecoder (path, stream with leaveOpen=false, ReadOnlyMemory)
        using (var dec = AudioDecoder.Create(wavPath))
        {
            Check(dec.Format.Frequency == 44100 && dec.Format.Channels == 1, $"AudioDecoder.Format: {dec.Format}");
            using (var dp = dec.Properties)
            {
                dp.SetNumber("d", 5);
                Check(dp.GetNumber("d") == 5, "AudioDecoder.Properties accessible");
            }

            var buf = new byte[4096];
            int total = 0, read;
            while ((read = dec.Decode(buf, in pcmSpec)) > 0) total += read;
            Check(total == rawPcm.Length, $"AudioDecoder decoded full PCM ({total} == {rawPcm.Length})");
        }

        var decStream = new TrackingMemoryStream(wavBytes);
        using (var dec = AudioDecoder.Create(decStream, leaveOpen: false))
        {
            var buf = new byte[1024];
            Check(dec.Decode(buf, in pcmSpec) > 0, "AudioDecoder(Stream) decodes bytes");
        }
        Check(decStream.IsDisposed, "AudioDecoder(Stream, leaveOpen=false) disposes stream");

        using (var decMem = AudioDecoder.Create((ReadOnlyMemory<byte>)wavBytes))
        {
            var buf = new byte[1024];
            Check(decMem.Decode(buf, in pcmSpec) > 0, "AudioDecoder(ReadOnlyMemory) decodes bytes");
        }

        // 7. Device mixer smoke test on SDL dummy audio driver
        using (var devMixer = Mixer.CreateForDevice())
        using (var tone = MixerAudio.CreateSineWave(devMixer, 440, 0.25f, 100))
        {
            devMixer.PlayAudio(tone);
            devMixer.PauseAllTracks();
            devMixer.ResumeAllTracks();
            devMixer.StopAllTracks();
        }
    }
    finally
    {
        if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
    }

    // 8. Corrupt audio throws SdlException
    CheckThrows<SdlException>(() => MixerAudio.Load(null, new byte[] { 1, 2, 3, 4 }), "Corrupt audio bytes throw SdlException");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"UNHANDLED EXCEPTION: {ex}");
    return 1;
}

Console.WriteLine($"SdlSharp.Mixer checks: {checks}, failures: {failures} ({RuntimeInformation.ProcessArchitecture}).");
return failures == 0 ? 0 : 1;

static byte[] CreateSineWav(int sampleRate, float hz, int frameCount)
{
    var dataBytes = frameCount * 2;
    var wav = new byte[44 + dataBytes];
    Encoding.ASCII.GetBytes("RIFF").CopyTo(wav, 0);
    BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(4), 36 + dataBytes);
    Encoding.ASCII.GetBytes("WAVE").CopyTo(wav, 8);
    Encoding.ASCII.GetBytes("fmt ").CopyTo(wav, 12);
    BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(16), 16);
    BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(20), 1); // PCM
    BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(22), 1); // mono
    BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(24), sampleRate);
    BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(28), sampleRate * 2);
    BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(32), 2);
    BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(34), 16);
    Encoding.ASCII.GetBytes("data").CopyTo(wav, 36);
    BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(40), dataBytes);
    for (var i = 0; i < frameCount; i++)
    {
        var sample = (short)(MathF.Sin(2f * MathF.PI * hz * i / sampleRate) * 16000f);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(44 + i * 2), sample);
    }
    return wav;
}

static void WriteAbiMetadata(string output)
{
    var types = typeof(SdlMixer).Assembly.GetTypes().Where(t => t.Namespace == "SdlSharp.Mixer.Native" && (t.IsPublic || t.IsNestedPublic)).ToArray();
    var sizes = new Dictionary<string, int>();
    var offsets = new Dictionary<string, int>();
    var constants = new Dictionary<string, string>();
    var functions = new List<object>();

    foreach (var type in types)
    {
        if (type.IsValueType && type.Name.StartsWith("MIX_") && !type.Name.Contains('`'))
        {
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
            if (type.IsEnum || fields.Length > 0)
                sizes[type.Name] = (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)!;
            foreach (var field in fields.Where(f => !type.IsEnum))
            {
                var dm = new DynamicMethod("Offset", typeof(int), Type.EmptyTypes, typeof(SdlMixer).Module, true);
                var il = dm.GetILGenerator();
                var local = il.DeclareLocal(type);
                il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Ldflda, field); il.Emit(OpCodes.Conv_I);
                il.Emit(OpCodes.Ldloca, local); il.Emit(OpCodes.Conv_I); il.Emit(OpCodes.Sub);
                il.Emit(OpCodes.Conv_I4); il.Emit(OpCodes.Ret);
                offsets[$"{type.Name}.{field.Name}"] = ((Func<int>)dm.CreateDelegate(typeof(Func<int>)))();
            }
        }
        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral))
        {
            if (field.Name.StartsWith("MIX_") && field.GetRawConstantValue() is { } val)
                constants[field.Name] = Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture)!;
        }
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            if (method.GetCustomAttribute<LibraryImportAttribute>() is { } import)
                functions.Add(new { name = import.EntryPoint ?? method.Name, result = TypeName(method.ReturnType), parameters = method.GetParameters().Select(p => TypeName(p.ParameterType)).ToArray() });
        }
    }
    File.WriteAllText(output, JsonSerializer.Serialize(new { sizes, offsets, constants, functions }, new JsonSerializerOptions { WriteIndented = true }));

    static string TypeName(Type t)
    {
        if (t.IsByRef || t.IsPointer || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ReadOnlySpan<>)))
            return TypeName(t.GetElementType() ?? t.GetGenericArguments()[0]) + "*";
        if (t.IsFunctionPointer)
            return $"callback({string.Join(",", t.GetFunctionPointerParameterTypes().Select(TypeName))})->{TypeName(t.GetFunctionPointerReturnType())}";
        return t.Name;
    }
}

sealed class TrackingMemoryStream(byte[] buffer) : MemoryStream(buffer)
{
    public bool IsDisposed { get; private set; }
    protected override void Dispose(bool disposing) { IsDisposed = true; base.Dispose(disposing); }
}
