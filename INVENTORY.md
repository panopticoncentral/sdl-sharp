# SDL3 API Inventory

Per-API cross-reference updated for the SDL 3.4.18 managed ownership implementation. The authoritative current function accounting is `audit/sdl3-coverage-3.4.18.json`; see `SDL_REVIEW.md` for contracts, validation, and remaining platform scope. A managed implementation link can point to an internal bridge used by public APIs. Checkmarks are historical review markers, not platform test guarantees.

- **Native Wrapper**: Qualified name in the `SdlSharp.Native` namespace (e.g. `Pixels.SDL_GetMasksForPixelFormat`).
- **Managed Wrapper**: Qualified name of the public C# API (e.g. `PixelFormatExtensions.GetMasks`).
- **Notes**: Why an unwrapped API is skipped: *inline* = SDL_FORCE_INLINE (not exported), *variadic* = C va_list/printf-style, *.NET* = .NET has a built-in equivalent, *platform* = platform-specific API, *niche* = rarely needed, *own-design* = needs its own API design pass rather than a mechanical binding.
- **"-"**: Not wrapped (the Notes column gives the settled reason).
- **Fully deferred headers**: headers with no binding file at all (asyncio, atomic, bits/endian/intrin, egl/opengl\*, loadso, main(+impl), mutex, platform(+defines), process, stdinc, test\*, thread) carry their per-header rationale in `src/SdlSharp/Native/Deferred.cs`.

## SDL 3.4.18 release delta

- Dependency: SdlSharp.Redist 1.0.1 (SDL 3.4.18).
- Added Steam gamepad type and Front scancode/keycode in both layers.
- Added device type to all pen-event structs and state to proximity events; managed events preserve both fields on all dispatch paths.
- Added all 266 `HintNames` constants, including the five newly introduced hints.
- Fixed the 32-bit `SDL_AudioFormat` ABI and byte alignment of `SDL_GUID`.
- No new exported functions were introduced between SDL 3.4.2 and 3.4.18. Existing core function gaps are now implemented; see the coverage baseline for explicit .NET equivalents and optional/platform exclusions.

---

## SDL_assert.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_ASSERT_LEVEL | macro | - | - | macro — .NET has Debug.Assert |
| SDL_TriggerBreakpoint | macro | - | - | macro — use Debugger.Break() |
| SDL_FUNCTION | macro | - | - | macro |
| SDL_FILE | macro | - | - | macro |
| SDL_ASSERT_FILE | macro | - | - | macro |
| SDL_LINE | macro | - | - | macro |
| SDL_NULL_WHILE_LOOP_CONDITION | macro | - | - | macro — internal |
| SDL_disabled_assert | macro | - | - | macro — internal |
| SDL_enabled_assert | macro | - | - | macro — internal |
| SDL_AssertBreakpoint | macro | - | - | macro — internal |
| SDL_assert | macro | - | - | macro — .NET has Debug.Assert |
| SDL_assert_release | macro | - | - | macro — .NET has Debug.Assert |
| SDL_assert_paranoid | macro | - | - | macro — .NET has Debug.Assert |
| SDL_assert_always | macro | - | - | macro — .NET has Debug.Assert |
| SDL_AssertState | enum | Assert.SDL_AssertState | AssertState | |
| SDL_AssertData | struct | Assert.SDL_AssertData | AssertionData | |
| SDL_AssertionHandler | callback | Assert.SDL_SetAssertionHandler (function pointer) | SdlAssert.SetAssertionHandler | |
| SDL_ReportAssertion | function | - | - | internal — "never call this directly" |
| SDL_SetAssertionHandler | function | Assert.SDL_SetAssertionHandler | SdlAssert.SetAssertionHandler |  |
| SDL_GetDefaultAssertionHandler | function | Assert.SDL_GetDefaultAssertionHandler | - | niche — returns native function pointer |
| SDL_GetAssertionHandler | function | Assert.SDL_GetAssertionHandler | - | niche — returns native function pointer |
| SDL_GetAssertionReport | function | Assert.SDL_GetAssertionReport | SdlAssert.GetAssertionReport |  |
| SDL_ResetAssertionReport | function | Assert.SDL_ResetAssertionReport | SdlAssert.ResetAssertionReport |  |

## SDL_asyncio.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_AsyncIO | struct | - | - | .NET has async/await and System.IO |
| SDL_AsyncIOTaskType | enum | - | - | .NET has async/await |
| SDL_AsyncIOResult | enum | - | - | .NET has async/await |
| SDL_AsyncIOOutcome | struct | - | - | .NET has async/await |
| SDL_AsyncIOQueue | struct | - | - | .NET has async/await |
| SDL_AsyncIOFromFile | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_GetAsyncIOSize | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_ReadAsyncIO | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_WriteAsyncIO | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_CloseAsyncIO | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_CreateAsyncIOQueue | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_DestroyAsyncIOQueue | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_GetAsyncIOResult | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_WaitAsyncIOResult | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_SignalAsyncIOQueue | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |
| SDL_LoadFileAsync | function | - | - | System.IO asynchronous operations; no SDL async queue bridge. |

## SDL_atomic.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SpinLock | typedef | - | - | .NET has System.Threading.SpinLock |
| SDL_TryLockSpinlock | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_LockSpinlock | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_UnlockSpinlock | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_CompilerBarrier | macro | - | - | macro — compiler-specific; .NET has Interlocked/Volatile |
| SDL_MemoryBarrierReleaseFunction | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_MemoryBarrierAcquireFunction | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_MemoryBarrierRelease | macro | - | - | macro — .NET has Thread.MemoryBarrier |
| SDL_MemoryBarrierAcquire | macro | - | - | macro — .NET has Thread.MemoryBarrier |
| SDL_CPUPauseInstruction | macro | - | - | macro — .NET has Thread.SpinWait |
| SDL_AtomicInt | struct | - | - | .NET has Interlocked |
| SDL_CompareAndSwapAtomicInt | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_SetAtomicInt | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_GetAtomicInt | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_AddAtomicInt | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_AtomicIncRef | macro | - | - | macro — .NET has Interlocked.Increment |
| SDL_AtomicDecRef | macro | - | - | macro — .NET has Interlocked.Decrement |
| SDL_AtomicU32 | struct | - | - | .NET has Interlocked |
| SDL_CompareAndSwapAtomicU32 | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_SetAtomicU32 | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_GetAtomicU32 | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_AddAtomicU32 | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_CompareAndSwapAtomicPointer | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_SetAtomicPointer | function | - | - | Interlocked/Volatile and managed synchronization. |
| SDL_GetAtomicPointer | function | - | - | Interlocked/Volatile and managed synchronization. |

## SDL_audio.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_AudioFormat | enum | Audio.SDL_AudioFormat | AudioFormat | |
| SDL_AUDIO_UNKNOWN | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_UNKNOWN | AudioFormat.Unknown | |
| SDL_AUDIO_U8 | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_U8 | AudioFormat.U8 | |
| SDL_AUDIO_S8 | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_S8 | AudioFormat.S8 | |
| SDL_AUDIO_S16LE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_S16LE | AudioFormat.S16LE | |
| SDL_AUDIO_S16BE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_S16BE | AudioFormat.S16BE | |
| SDL_AUDIO_S32LE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_S32LE | AudioFormat.S32LE | |
| SDL_AUDIO_S32BE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_S32BE | AudioFormat.S32BE | |
| SDL_AUDIO_F32LE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_F32LE | AudioFormat.F32LE | |
| SDL_AUDIO_F32BE | enum value | Audio.SDL_AudioFormat.SDL_AUDIO_F32BE | AudioFormat.F32BE | |
| SDL_AUDIO_S16 / SDL_AUDIO_S32 / SDL_AUDIO_F32 | enum value | - | - | Native-byte-order aliases of the explicit LE/BE members already wrapped; callers pick the endian-explicit value |
| SDL_AUDIO_MASK_BITSIZE / _FLOAT / _BIG_ENDIAN / _SIGNED | macro | - | - | macro — format bit masks (4 constants) |
| SDL_DEFINE_AUDIO_FORMAT | macro | - | - | macro — internal format constructor |
| SDL_AUDIO_BITSIZE / BYTESIZE / ISFLOAT / ISBIGENDIAN / ISLITTLEENDIAN / ISSIGNED / ISINT / ISUNSIGNED | macro | - | - | macro — bit-twiddling format-introspection helpers over the AudioFormat value; not part of the callable API surface |
| SDL_AudioDeviceID | typedef | Audio.SDL_AudioDeviceID | - | Internal ID type |
| SDL_AudioSpec | struct | Audio.SDL_AudioSpec | AudioSpec | |
| SDL_AUDIO_FRAMESIZE | macro | - | - | macro — frame-size helper computable from AudioSpec.Format/Channels; not part of the callable API surface |
| SDL_AudioStream | opaque | Audio.SDL_AudioStream | AudioStream | |
| SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK | constant | Audio.SDL_AUDIO_DEVICE_DEFAULT_PLAYBACK | - | Used internally |
| SDL_AUDIO_DEVICE_DEFAULT_RECORDING | constant | Audio.SDL_AUDIO_DEVICE_DEFAULT_RECORDING | - | Used internally |
| SDL_PROP_AUDIOSTREAM_AUTO_CLEANUP_BOOLEAN | macro | Audio.SDL_PROP_AUDIOSTREAM_AUTO_CLEANUP_BOOLEAN | - | Property string constant |
| SDL_GetNumAudioDrivers | function | Audio.SDL_GetNumAudioDrivers | AudioDevice.NumAudioDrivers |  |
| SDL_GetAudioDriver | function | Audio.SDL_GetAudioDriver | AudioDevice.GetAudioDriver |  |
| SDL_GetCurrentAudioDriver | function | Audio.SDL_GetCurrentAudioDriver | AudioDevice.CurrentAudioDriver |  |
| SDL_GetAudioPlaybackDevices | function | Audio.SDL_GetAudioPlaybackDevices | AudioDevice.GetPlaybackDevices |  |
| SDL_GetAudioRecordingDevices | function | Audio.SDL_GetAudioRecordingDevices | AudioDevice.GetRecordingDevices |  |
| SDL_GetAudioDeviceName | function | Audio.SDL_GetAudioDeviceName | [AudioDevice](src/SdlSharp/Audio/AudioDevice.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetAudioDeviceFormat | function | Audio.SDL_GetAudioDeviceFormat | AudioDevice.GetFormat |  |
| SDL_OpenAudioDevice | function | Audio.SDL_OpenAudioDevice | AudioDevice.Open |  |
| SDL_CloseAudioDevice | function | Audio.SDL_CloseAudioDevice | AudioDevice.Dispose |  |
| SDL_PauseAudioDevice | function | Audio.SDL_PauseAudioDevice | AudioDevice.Pause |  |
| SDL_ResumeAudioDevice | function | Audio.SDL_ResumeAudioDevice | AudioDevice.Resume |  |
| SDL_AudioDevicePaused | function | Audio.SDL_AudioDevicePaused | AudioDevice.IsPaused |  |
| SDL_GetAudioDeviceGain | function | Audio.SDL_GetAudioDeviceGain | AudioDevice.Gain (get) |  |
| SDL_SetAudioDeviceGain | function | Audio.SDL_SetAudioDeviceGain | AudioDevice.Gain (set) |  |
| SDL_BindAudioStream | function | Audio.SDL_BindAudioStream | AudioDevice.Bind |  |
| SDL_UnbindAudioStream | function | Audio.SDL_UnbindAudioStream | AudioStream.Unbind |  |
| SDL_GetAudioStreamDevice | function | Audio.SDL_GetAudioStreamDevice | AudioStream.Device |  |
| SDL_CreateAudioStream | function | Audio.SDL_CreateAudioStream | AudioStream.Create |  |
| SDL_DestroyAudioStream | function | Audio.SDL_DestroyAudioStream | AudioStream.Dispose |  |
| SDL_OpenAudioDeviceStream | function | Audio.SDL_OpenAudioDeviceStream | AudioStream.OpenDevice |  |
| SDL_GetAudioStreamProperties | function | Audio.SDL_GetAudioStreamProperties | AudioStream.Properties |  |
| SDL_GetAudioStreamFormat | function | Audio.SDL_GetAudioStreamFormat | AudioStream.GetFormat |  |
| SDL_SetAudioStreamFormat | function | Audio.SDL_SetAudioStreamFormat | AudioStream.SetFormat |  |
| SDL_GetAudioStreamFrequencyRatio | function | Audio.SDL_GetAudioStreamFrequencyRatio | AudioStream.FrequencyRatio (get) |  |
| SDL_SetAudioStreamFrequencyRatio | function | Audio.SDL_SetAudioStreamFrequencyRatio | AudioStream.FrequencyRatio (set) |  |
| SDL_GetAudioStreamGain | function | Audio.SDL_GetAudioStreamGain | AudioStream.Gain (get) |  |
| SDL_SetAudioStreamGain | function | Audio.SDL_SetAudioStreamGain | AudioStream.Gain (set) |  |
| SDL_PutAudioStreamData | function | Audio.SDL_PutAudioStreamData | AudioStream.PutData |  |
| SDL_GetAudioStreamData | function | Audio.SDL_GetAudioStreamData | AudioStream.GetData |  |
| SDL_GetAudioStreamAvailable | function | Audio.SDL_GetAudioStreamAvailable | AudioStream.Available |  |
| SDL_GetAudioStreamQueued | function | Audio.SDL_GetAudioStreamQueued | AudioStream.Queued |  |
| SDL_FlushAudioStream | function | Audio.SDL_FlushAudioStream | AudioStream.Flush |  |
| SDL_ClearAudioStream | function | Audio.SDL_ClearAudioStream | AudioStream.Clear |  |
| SDL_PauseAudioStreamDevice | function | Audio.SDL_PauseAudioStreamDevice | AudioStream.PauseDevice |  |
| SDL_ResumeAudioStreamDevice | function | Audio.SDL_ResumeAudioStreamDevice | AudioStream.ResumeDevice |  |
| SDL_AudioStreamDevicePaused | function | Audio.SDL_AudioStreamDevicePaused | AudioStream.IsDevicePaused |  |
| SDL_LoadWAV | function | Audio.SDL_LoadWAV | WavData.Load |  |
| SDL_GetAudioFormatName | function | Audio.SDL_GetAudioFormatName | AudioFormatInfo.GetName |  |
| SDL_LoadWAV_IO | function | Audio.SDL_LoadWAV_IO | [WavData](src/SdlSharp/Audio/WavData.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_AudioPostmixCallback | callback | Audio.SDL_AudioPostmixCallback | AudioPostmixCallback | |
| SDL_SetAudioPostmixCallback | function | Audio.SDL_SetAudioPostmixCallback | AudioDevice.SetPostmixCallback |  |
| SDL_AudioStreamDataCompleteCallback | callback | - | - | Skipped: only consumed by SDL_PutAudioStreamDataNoCopy, which is itself skipped |
| SDL_PutAudioStreamDataNoCopy | function | Audio.SDL_PutAudioStreamDataNoCopy | [AudioStream](src/SdlSharp/Audio/AudioStream.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_PutAudioStreamPlanarData | function | Audio.SDL_PutAudioStreamPlanarData | AudioStream.PutPlanarData |  |
| SDL_ConvertAudioSamples | function | Audio.SDL_ConvertAudioSamples | AudioSamples.Convert |  |
| SDL_MixAudio | function | Audio.SDL_MixAudio | AudioSamples.Mix |  |
| SDL_GetSilenceValueForFormat | function | Audio.SDL_GetSilenceValueForFormat | AudioFormat.GetSilenceValue |  |
| SDL_AudioStreamCallback | callback | Audio.SDL_AudioStreamCallback | AudioStreamDataCallback | |
| SDL_SetAudioStreamGetCallback | function | Audio.SDL_SetAudioStreamGetCallback | AudioStream.SetGetCallback |  |
| SDL_SetAudioStreamPutCallback | function | Audio.SDL_SetAudioStreamPutCallback | AudioStream.SetPutCallback |  |
| SDL_GetAudioDeviceChannelMap | function | Audio.SDL_GetAudioDeviceChannelMap | AudioDevice.GetChannelMap |  |
| SDL_GetAudioStreamInputChannelMap | function | Audio.SDL_GetAudioStreamInputChannelMap | AudioStream.GetInputChannelMap |  |
| SDL_GetAudioStreamOutputChannelMap | function | Audio.SDL_GetAudioStreamOutputChannelMap | AudioStream.GetOutputChannelMap |  |
| SDL_SetAudioStreamInputChannelMap | function | Audio.SDL_SetAudioStreamInputChannelMap | AudioStream.SetInputChannelMap |  |
| SDL_SetAudioStreamOutputChannelMap | function | Audio.SDL_SetAudioStreamOutputChannelMap | AudioStream.SetOutputChannelMap |  |
| SDL_LockAudioStream | function | Audio.SDL_LockAudioStream | AudioStream.Lock |  |
| SDL_UnlockAudioStream | function | Audio.SDL_UnlockAudioStream | AudioStreamLock.Dispose |  |
| SDL_IsAudioDevicePhysical | function | Audio.SDL_IsAudioDevicePhysical | AudioDevice.IsPhysical |  |
| SDL_IsAudioDevicePlayback | function | Audio.SDL_IsAudioDevicePlayback | AudioDevice.IsPlayback |  |
| SDL_BindAudioStreams | function | Audio.SDL_BindAudioStreams | AudioDevice.Bind (multi) |  |
| SDL_UnbindAudioStreams | function | Audio.SDL_UnbindAudioStreams | AudioDevice.Unbind (multi) |  |

## SDL_blendmode.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_BlendMode | enum | BlendMode.SDL_BlendMode | BlendMode | |
| SDL_BlendOperation | enum | BlendMode.SDL_BlendOperation | BlendOperation | |
| SDL_BlendFactor | enum | BlendMode.SDL_BlendFactor | BlendFactor | |
| SDL_ComposeCustomBlendMode | function | BlendMode.SDL_ComposeCustomBlendMode | BlendModeExtensions.Compose |  |

## SDL_camera.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_CameraID | typedef | Camera.SDL_CameraID | - | Internal ID type |
| SDL_Camera | opaque | Camera.SDL_Camera | Camera | |
| SDL_CameraSpec | struct | Camera.SDL_CameraSpec | CameraSpec | |
| SDL_CameraPosition | enum | Camera.SDL_CameraPosition | CameraPosition | |
| SDL_CameraPermissionState | enum | - | CameraPermissionState | Native binding returns the raw int; managed enum types it |
| SDL_GetNumCameraDrivers | function | Camera.SDL_GetNumCameraDrivers | Camera.GetDrivers |  |
| SDL_GetCameraDriver | function | Camera.SDL_GetCameraDriver | Camera.GetDrivers |  |
| SDL_GetCurrentCameraDriver | function | Camera.SDL_GetCurrentCameraDriver | Camera.GetCurrentDriver |  |
| SDL_GetCameras | function | Camera.SDL_GetCameras | Camera.GetDevices |  |
| SDL_GetCameraSupportedFormats | function | Camera.SDL_GetCameraSupportedFormats | Camera.GetSupportedFormats |  |
| SDL_GetCameraName | function | Camera.SDL_GetCameraName | Camera.GetName |  |
| SDL_GetCameraPosition | function | Camera.SDL_GetCameraPosition | Camera.GetPosition |  |
| SDL_OpenCamera | function | Camera.SDL_OpenCamera | Camera.Open |  |
| SDL_GetCameraPermissionState | function | Camera.SDL_GetCameraPermissionState | Camera.PermissionState | Typed via CameraPermissionState |
| SDL_GetCameraID | function | Camera.SDL_GetCameraID | Camera.Id |  |
| SDL_GetCameraProperties | function | Camera.SDL_GetCameraProperties | Camera.Properties |  |
| SDL_GetCameraFormat | function | Camera.SDL_GetCameraFormat | Camera.Format |  |
| SDL_AcquireCameraFrame | function | Camera.SDL_AcquireCameraFrame | Camera.AcquireFrame |  |
| SDL_ReleaseCameraFrame | function | Camera.SDL_ReleaseCameraFrame | Camera.ReleaseFrame |  |
| SDL_CloseCamera | function | Camera.SDL_CloseCamera | Camera.Dispose |  |

## SDL_clipboard.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SetClipboardText | function | Clipboard.SDL_SetClipboardText | Clipboard.Text (set) |  |
| SDL_GetClipboardText | function | Clipboard.SDL_GetClipboardText | Clipboard.Text (get) |  |
| SDL_HasClipboardText | function | Clipboard.SDL_HasClipboardText | Clipboard.HasText |  |
| SDL_SetPrimarySelectionText | function | Clipboard.SDL_SetPrimarySelectionText | [Clipboard](src/SdlSharp/Clipboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetPrimarySelectionText | function | Clipboard.SDL_GetPrimarySelectionText | [Clipboard](src/SdlSharp/Clipboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_HasPrimarySelectionText | function | Clipboard.SDL_HasPrimarySelectionText | [Clipboard](src/SdlSharp/Clipboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_ClipboardDataCallback | callback | Clipboard.SDL_ClipboardDataCallback | Clipboard.ClipboardDataProvider | |
| SDL_ClipboardCleanupCallback | callback | Clipboard.SDL_ClipboardCleanupCallback | (internal) | |
| SDL_SetClipboardData | function | Clipboard.SDL_SetClipboardData | Clipboard.SetData |  |
| SDL_ClearClipboardData | function | Clipboard.SDL_ClearClipboardData | Clipboard.ClearData |  |
| SDL_GetClipboardData | function | Clipboard.SDL_GetClipboardData | Clipboard.GetData |  |
| SDL_HasClipboardData | function | Clipboard.SDL_HasClipboardData | Clipboard.HasData |  |
| SDL_GetClipboardMimeTypes | function | Clipboard.SDL_GetClipboardMimeTypes | Clipboard.GetMimeTypes |  |

## SDL_cpuinfo.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_CACHELINE_SIZE | constant | - | - | macro; compile-time guess (128) — use SystemInfo.CpuCacheLineSize for the runtime value |
| SDL_GetNumLogicalCPUCores | function | CpuInfo.SDL_GetNumLogicalCPUCores | SystemInfo.LogicalCpuCores |  |
| SDL_GetCPUCacheLineSize | function | CpuInfo.SDL_GetCPUCacheLineSize | SystemInfo.CpuCacheLineSize |  |
| SDL_HasAltiVec | function | CpuInfo.SDL_HasAltiVec | SystemInfo.HasAltiVec |  |
| SDL_HasMMX | function | CpuInfo.SDL_HasMMX | SystemInfo.HasMmx |  |
| SDL_HasSSE | function | CpuInfo.SDL_HasSSE | SystemInfo.HasSse |  |
| SDL_HasSSE2 | function | CpuInfo.SDL_HasSSE2 | SystemInfo.HasSse2 |  |
| SDL_HasSSE3 | function | CpuInfo.SDL_HasSSE3 | SystemInfo.HasSse3 |  |
| SDL_HasSSE41 | function | CpuInfo.SDL_HasSSE41 | SystemInfo.HasSse41 |  |
| SDL_HasSSE42 | function | CpuInfo.SDL_HasSSE42 | SystemInfo.HasSse42 |  |
| SDL_HasAVX | function | CpuInfo.SDL_HasAVX | SystemInfo.HasAvx |  |
| SDL_HasAVX2 | function | CpuInfo.SDL_HasAVX2 | SystemInfo.HasAvx2 |  |
| SDL_HasAVX512F | function | CpuInfo.SDL_HasAVX512F | SystemInfo.HasAvx512F |  |
| SDL_HasARMSIMD | function | CpuInfo.SDL_HasARMSIMD | SystemInfo.HasArmsimd |  |
| SDL_HasNEON | function | CpuInfo.SDL_HasNEON | SystemInfo.HasNeon |  |
| SDL_HasLSX | function | CpuInfo.SDL_HasLSX | SystemInfo.HasLsx |  |
| SDL_HasLASX | function | CpuInfo.SDL_HasLASX | SystemInfo.HasLasx |  |
| SDL_GetSystemRAM | function | CpuInfo.SDL_GetSystemRAM | SystemInfo.SystemRam |  |
| SDL_GetSIMDAlignment | function | CpuInfo.SDL_GetSIMDAlignment | SystemInfo.SimdAlignment |  |
| SDL_GetSystemPageSize | function | CpuInfo.SDL_GetSystemPageSize | SystemInfo.SystemPageSize |  |

## SDL_dialog.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_DialogFileFilter | struct | Dialog.SDL_DialogFileFilter | DialogFileFilter | |
| SDL_FileDialogType | enum | Dialog.SDL_FileDialogType | FileDialogType | |
| SDL_ShowOpenFileDialog | function | Dialog.SDL_ShowOpenFileDialog | FileDialog.OpenFile / FileDialog.OpenFileAsync |  |
| SDL_ShowSaveFileDialog | function | Dialog.SDL_ShowSaveFileDialog | FileDialog.SaveFile / FileDialog.SaveFileAsync |  |
| SDL_ShowOpenFolderDialog | function | Dialog.SDL_ShowOpenFolderDialog | FileDialog.OpenFolder / FileDialog.OpenFolderAsync |  |
| SDL_ShowFileDialogWithProperties | function | Dialog.SDL_ShowFileDialogWithProperties | [FileDialog](src/SdlSharp/Graphics/FileDialog.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_DialogFileCallback | callback | Dialog.SDL_ShowOpenFileDialog (function pointer) | FileDialog.DialogCallback (internal) | Surfaced as `Action<DialogResult>` |
| SDL_PROP_FILE_DIALOG_* | macro (8) | - | - | Property string constants — niche, only meaningful with the skipped SDL_ShowFileDialogWithProperties |

## SDL_error.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SetError | function | Error.SDL_SetError | - | niche — only needed by apps reporting errors back to SDL |
| SDL_SetErrorV | function | - | - | Variadic: C va_list has no safe C# equivalent |
| SDL_OutOfMemory | function | Error.SDL_OutOfMemory | - | niche — managed code uses OutOfMemoryException |
| SDL_GetError | function | Error.SDL_GetError | SdlException |  |
| SDL_ClearError | function | Error.SDL_ClearError | SdlException |  |
| SDL_Unsupported | macro | Error.SDL_Unsupported | - | macro — reimplemented as native helper; niche |
| SDL_InvalidParamError | macro | Error.SDL_InvalidParamError | - | macro — reimplemented as native helper; niche |

## SDL_events.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_EventType | enum | Events.SDL_EventType | EventType | |
| SDL_CommonEvent | struct | Events.SDL_CommonEvent | - | |
| SDL_DisplayEvent | struct | Events.SDL_DisplayEvent | - | |
| SDL_WindowEvent | struct | Events.SDL_WindowEvent | WindowEventArgs | |
| SDL_KeyboardDeviceEvent | struct | Events.SDL_KeyboardDeviceEvent | - | |
| SDL_KeyboardEvent | struct | Events.SDL_KeyboardEvent | KeyEventArgs | |
| SDL_TextEditingEvent | struct | Events.SDL_TextEditingEvent | - | |
| SDL_TextEditingCandidatesEvent | struct | Events.SDL_TextEditingCandidatesEvent | - | Used internally by event dispatch |
| SDL_TextInputEvent | struct | Events.SDL_TextInputEvent | TextInputEventArgs | |
| SDL_MouseDeviceEvent | struct | Events.SDL_MouseDeviceEvent | - | |
| SDL_MouseMotionEvent | struct | Events.SDL_MouseMotionEvent | MouseMotionEventArgs | |
| SDL_MouseButtonEvent | struct | Events.SDL_MouseButtonEvent | MouseButtonEventArgs | |
| SDL_MouseWheelEvent | struct | Events.SDL_MouseWheelEvent | MouseWheelEventArgs | |
| SDL_JoyAxisEvent | struct | Events.SDL_JoyAxisEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_JoyBallEvent | struct | Events.SDL_JoyBallEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_JoyHatEvent | struct | Events.SDL_JoyHatEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_JoyButtonEvent | struct | Events.SDL_JoyButtonEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_JoyDeviceEvent | struct | Events.SDL_JoyDeviceEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_JoyBatteryEvent | struct | Events.SDL_JoyBatteryEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_GamepadAxisEvent | struct | Events.SDL_GamepadAxisEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_GamepadButtonEvent | struct | Events.SDL_GamepadButtonEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_GamepadDeviceEvent | struct | Events.SDL_GamepadDeviceEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_GamepadTouchpadEvent | struct | Events.SDL_GamepadTouchpadEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_GamepadSensorEvent | struct | Events.SDL_GamepadSensorEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_TouchFingerEvent | struct | Events.SDL_TouchFingerEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PinchFingerEvent | struct | Events.SDL_PinchFingerEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PenProximityEvent | struct | Events.SDL_PenProximityEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PenMotionEvent | struct | Events.SDL_PenMotionEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PenTouchEvent | struct | Events.SDL_PenTouchEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PenButtonEvent | struct | Events.SDL_PenButtonEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_PenAxisEvent | struct | Events.SDL_PenAxisEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_DropEvent | struct | Events.SDL_DropEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_ClipboardEvent | struct | Events.SDL_ClipboardEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_SensorEvent | struct | Events.SDL_SensorEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_QuitEvent | struct | Events.SDL_QuitEvent | QuitEventArgs | |
| SDL_UserEvent | struct | Events.SDL_UserEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_RenderEvent | struct | Events.SDL_RenderEvent | - | Native struct bound; typed EventArgs not yet surfaced (added on demand) |
| SDL_Event | union | Events.SDL_Event | - | Used internally by event dispatch |
| SDL_PumpEvents | function | Events.SDL_PumpEvents | Application.PumpEvents |  |
| SDL_PollEvent | function | Events.SDL_PollEvent | Application.DispatchEvents | Drives the typed event dispatch loop |
| SDL_WaitEvent | function | Events.SDL_WaitEvent | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_WaitEventTimeout | function | Events.SDL_WaitEventTimeout | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_PushEvent | function | Events.SDL_PushEvent | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_HasEvent | function | Events.SDL_HasEvent | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_HasEvents | function | Events.SDL_HasEvents | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_FlushEvent | function | Events.SDL_FlushEvent | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_FlushEvents | function | Events.SDL_FlushEvents | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetEventEnabled | function | Events.SDL_SetEventEnabled | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_EventEnabled | function | Events.SDL_EventEnabled | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_RegisterEvents | function | Events.SDL_RegisterEvents | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_EventAction | enum | - | - | Skipped: only used by SDL_PeepEvents, which is skipped |
| SDL_PeepEvents | function | Events.SDL_PeepEvents | [Application](src/SdlSharp/Application.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_EventFilter | callback | Events.SDL_EventFilter | RawEventPredicate / RawEventHandler | Managed delegates surfaced via SetEventFilter/AddEventWatch/FilterEvents |
| SDL_SetEventFilter | function | Events.SDL_SetEventFilter | Application.SetEventFilter |  |
| SDL_GetEventFilter | function | - | - | Skipped: returns the currently-installed native filter pointer + userdata, only meaningful to whoever installed it; managed Application owns the single filter slot via SetEventFilter, so a getter would only expose an opaque native callback identity — see skip comment in Events.cs |
| SDL_AddEventWatch | function | Events.SDL_AddEventWatch | Application.AddEventWatch |  |
| SDL_RemoveEventWatch | function | Events.SDL_RemoveEventWatch | Application.RemoveEventWatch |  |
| SDL_FilterEvents | function | Events.SDL_FilterEvents | Application.FilterEvents |  |
| SDL_GetWindowFromEvent | function | Events.SDL_GetWindowFromEvent | RawEvent.Window |  |
| SDL_GetEventDescription | function | Events.SDL_GetEventDescription | RawEvent.Description |  |
| SDL_AudioDeviceEvent | struct | Events.SDL_AudioDeviceEvent | - | Used internally by event dispatch |
| SDL_CameraDeviceEvent | struct | Events.SDL_CameraDeviceEvent | - | Used internally by event dispatch |

## SDL_filesystem.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Folder | enum | FileSystem.SDL_Folder | SystemFolder | |
| SDL_GetBasePath | function | FileSystem.SDL_GetBasePath | SystemInfo.BasePath |  |
| SDL_GetPrefPath | function | FileSystem.SDL_GetPrefPath | SystemInfo.GetPrefPath |  |
| SDL_GetUserFolder | function | FileSystem.SDL_GetUserFolder | SystemInfo.GetUserFolder |  |
| SDL_CreateDirectory | function | FileSystem.SDL_CreateDirectory | SystemInfo.CreateDirectory |  |
| SDL_GetCurrentDirectory | function | FileSystem.SDL_GetCurrentDirectory | SystemInfo.GetCurrentDirectory |  |
| SDL_EnumerationResult | enum | SDL_EnumerationResult | StorageContainer / StorageBackend | Shared with storage; standalone filesystem operations use System.IO |
| SDL_EnumerateDirectoryCallback | callback | unmanaged function pointer | StorageContainer / StorageBackend | Shared with storage; standalone filesystem operations use System.IO |
| SDL_EnumerateDirectory | function | - | - | .NET has Directory.EnumerateFileSystemEntries |
| SDL_GlobFlags | typedef | SDL_GlobFlags | StorageContainer / StorageBackend | Shared with storage; standalone filesystem operations use System.IO |
| SDL_GLOB_CASEINSENSITIVE | constant | - | - | only used by SDL_GlobDirectory — .NET has Directory.GetFiles |
| SDL_GlobDirectory | function | - | - | .NET has Directory.GetFiles |
| SDL_PathType | enum | SDL_PathType | StorageContainer / StorageBackend | Shared with storage; standalone filesystem operations use System.IO |
| SDL_PathInfo | struct | SDL_PathInfo | StorageContainer / StorageBackend | Shared with storage; standalone filesystem operations use System.IO |
| SDL_GetPathInfo | function | - | - | .NET has FileInfo/DirectoryInfo |
| SDL_RemovePath | function | - | - | .NET has File.Delete/Directory.Delete |
| SDL_RenamePath | function | - | - | .NET has File.Move/Directory.Move |
| SDL_CopyFile | function | - | - | .NET has File.Copy |

## SDL_gamepad.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Gamepad | struct | Gamepad.SDL_Gamepad | Gamepad | |
| SDL_GamepadType | enum | Gamepad.SDL_GamepadType | GamepadType | |
| SDL_GamepadButton | enum | Gamepad.SDL_GamepadButton | GamepadButton | |
| SDL_GamepadButtonLabel | enum | Gamepad.SDL_GamepadButtonLabel | GamepadButtonLabel | |
| SDL_GamepadAxis | enum | Gamepad.SDL_GamepadAxis | GamepadAxis | |
| SDL_GamepadBindingType | enum | - | - | niche: binding introspection (mapping strings are the supported way to inspect/configure bindings) |
| SDL_GamepadBinding | struct | - | - | niche: binding introspection |
| SDL_GetGamepads | function | Gamepad.SDL_GetGamepads | Gamepad.GetDevices |  |
| SDL_IsGamepad | function | Gamepad.SDL_IsGamepad | Gamepad.IsGamepad |  |
| SDL_GetGamepadNameForID | function | Gamepad.SDL_GetGamepadNameForID | Gamepad.GetName |  |
| SDL_GetGamepadTypeForID | function | Gamepad.SDL_GetGamepadTypeForID | Gamepad.GetType |  |
| SDL_OpenGamepad | function | Gamepad.SDL_OpenGamepad | Gamepad.Open |  |
| SDL_GetGamepadFromID | function | Gamepad.SDL_GetGamepadFromID | Gamepad.FromId |  |
| SDL_GetGamepadName | function | Gamepad.SDL_GetGamepadName | Gamepad.Name |  |
| SDL_GetGamepadType | function | Gamepad.SDL_GetGamepadType | Gamepad.Type |  |
| SDL_GetGamepadJoystick | function | Gamepad.SDL_GetGamepadJoystick | Gamepad.GetJoystick |  |
| SDL_GetGamepadAxis | function | Gamepad.SDL_GetGamepadAxis | Gamepad.GetAxis |  |
| SDL_GetGamepadButton | function | Gamepad.SDL_GetGamepadButton | Gamepad.GetButton |  |
| SDL_GetGamepadButtonLabel | function | Gamepad.SDL_GetGamepadButtonLabel | Gamepad.GetButtonLabel |  |
| SDL_GetGamepadConnectionState | function | Gamepad.SDL_GetGamepadConnectionState | Gamepad.ConnectionState |  |
| SDL_CloseGamepad | function | Gamepad.SDL_CloseGamepad | Gamepad.Dispose |  |
| SDL_UpdateGamepads | function | Gamepad.SDL_UpdateGamepads | Gamepad.Update |  |
| SDL_AddGamepadMapping | function | Gamepad.SDL_AddGamepadMapping | Gamepad.AddMapping |  |
| SDL_AddGamepadMappingsFromIO | function | Gamepad.SDL_AddGamepadMappingsFromIO | [Gamepad](src/SdlSharp/Input/Gamepad.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_AddGamepadMappingsFromFile | function | Gamepad.SDL_AddGamepadMappingsFromFile | Gamepad.AddMappingsFromFile |  |
| SDL_ReloadGamepadMappings | function | Gamepad.SDL_ReloadGamepadMappings | Gamepad.ReloadMappings |  |
| SDL_GetGamepadMappings | function | Gamepad.SDL_GetGamepadMappings | [Gamepad](src/SdlSharp/Input/Gamepad.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetGamepadMappingForGUID | function | Gamepad.SDL_GetGamepadMappingForGUID | Gamepad.GetMappingForGuid |  |
| SDL_GetGamepadMapping | function | Gamepad.SDL_GetGamepadMapping | Gamepad.GetMapping |  |
| SDL_GetGamepadMappingForID | function | Gamepad.SDL_GetGamepadMappingForID | Gamepad.GetMappingForId |  |
| SDL_SetGamepadMapping | function | Gamepad.SDL_SetGamepadMapping | Gamepad.SetMapping |  |
| SDL_HasGamepad | function | Gamepad.SDL_HasGamepad | Gamepad.HasGamepad |  |
| SDL_GetGamepadPathForID | function | Gamepad.SDL_GetGamepadPathForID | Gamepad.GetPathForId |  |
| SDL_GetGamepadGUIDForID | function | Gamepad.SDL_GetGamepadGUIDForID | Gamepad.GetGuidForId |  |
| SDL_GetGamepadVendorForID | function | Gamepad.SDL_GetGamepadVendorForID | Gamepad.GetVendorForId |  |
| SDL_GetGamepadProductForID | function | Gamepad.SDL_GetGamepadProductForID | Gamepad.GetProductForId |  |
| SDL_GetGamepadProductVersionForID | function | Gamepad.SDL_GetGamepadProductVersionForID | Gamepad.GetProductVersionForId |  |
| SDL_GetRealGamepadTypeForID | function | Gamepad.SDL_GetRealGamepadTypeForID | Gamepad.GetRealType |  |
| SDL_GetGamepadPath | function | Gamepad.SDL_GetGamepadPath | Gamepad.Path |  |
| SDL_GetRealGamepadType | function | Gamepad.SDL_GetRealGamepadType | Gamepad.RealType |  |
| SDL_GetGamepadVendor | function | Gamepad.SDL_GetGamepadVendor | Gamepad.Vendor |  |
| SDL_GetGamepadProduct | function | Gamepad.SDL_GetGamepadProduct | Gamepad.Product |  |
| SDL_GetGamepadProductVersion | function | Gamepad.SDL_GetGamepadProductVersion | Gamepad.ProductVersion |  |
| SDL_GetGamepadFirmwareVersion | function | Gamepad.SDL_GetGamepadFirmwareVersion | Gamepad.FirmwareVersion |  |
| SDL_GetGamepadSerial | function | Gamepad.SDL_GetGamepadSerial | Gamepad.Serial |  |
| SDL_GetGamepadSteamHandle | function | Gamepad.SDL_GetGamepadSteamHandle | Gamepad.SteamHandle |  |
| SDL_GetGamepadPlayerIndexForID | function | Gamepad.SDL_GetGamepadPlayerIndexForID | Gamepad.GetPlayerIndexForId |  |
| SDL_GetGamepadFromPlayerIndex | function | Gamepad.SDL_GetGamepadFromPlayerIndex | Gamepad.FromPlayerIndex |  |
| SDL_GetGamepadPlayerIndex | function | Gamepad.SDL_GetGamepadPlayerIndex | Gamepad.PlayerIndex (get) |  |
| SDL_SetGamepadPlayerIndex | function | Gamepad.SDL_SetGamepadPlayerIndex | Gamepad.PlayerIndex (set) |  |
| SDL_GetGamepadProperties | function | Gamepad.SDL_GetGamepadProperties | Gamepad.Properties |  |
| SDL_PROP_GAMEPAD_CAP_*_BOOLEAN | macro (5) | Gamepad.SDL_PROP_GAMEPAD_CAP_*_BOOLEAN | GamepadProperties.Cap* | Aliases of the joystick CAP properties (SDL_gamepad.h lines 813-817) |
| SDL_GetGamepadID | function | Gamepad.SDL_GetGamepadID | Gamepad.Id |  |
| SDL_GamepadConnected | function | Gamepad.SDL_GamepadConnected | Gamepad.Connected |  |
| SDL_GetGamepadPowerInfo | function | Gamepad.SDL_GetGamepadPowerInfo | Gamepad.GetPowerInfo |  |
| SDL_SetGamepadEventsEnabled | function | Gamepad.SDL_SetGamepadEventsEnabled | Gamepad.SetEventsEnabled |  |
| SDL_GamepadEventsEnabled | function | Gamepad.SDL_GamepadEventsEnabled | Gamepad.EventsEnabled |  |
| SDL_GetGamepadBindings | function | Gamepad.SDL_GetGamepadBindings | [Gamepad](src/SdlSharp/Input/Gamepad.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetGamepadTypeFromString | function | Gamepad.SDL_GetGamepadTypeFromString | Gamepad.GetTypeFromString |  |
| SDL_GetGamepadStringForType | function | Gamepad.SDL_GetGamepadStringForType | Gamepad.GetStringForType |  |
| SDL_GetGamepadAxisFromString | function | Gamepad.SDL_GetGamepadAxisFromString | Gamepad.GetAxisFromString |  |
| SDL_GetGamepadStringForAxis | function | Gamepad.SDL_GetGamepadStringForAxis | Gamepad.GetStringForAxis |  |
| SDL_GetGamepadButtonFromString | function | Gamepad.SDL_GetGamepadButtonFromString | Gamepad.GetButtonFromString |  |
| SDL_GetGamepadStringForButton | function | Gamepad.SDL_GetGamepadStringForButton | Gamepad.GetStringForButton |  |
| SDL_GamepadHasAxis | function | Gamepad.SDL_GamepadHasAxis | Gamepad.HasAxis |  |
| SDL_GamepadHasButton | function | Gamepad.SDL_GamepadHasButton | Gamepad.HasButton |  |
| SDL_GetGamepadButtonLabelForType | function | Gamepad.SDL_GetGamepadButtonLabelForType | Gamepad.GetButtonLabelForType |  |
| SDL_GetNumGamepadTouchpads | function | Gamepad.SDL_GetNumGamepadTouchpads | Gamepad.NumTouchpads |  |
| SDL_GetNumGamepadTouchpadFingers | function | Gamepad.SDL_GetNumGamepadTouchpadFingers | Gamepad.GetNumTouchpadFingers |  |
| SDL_GetGamepadTouchpadFinger | function | Gamepad.SDL_GetGamepadTouchpadFinger | Gamepad.GetTouchpadFinger |  |
| SDL_GamepadHasSensor | function | Gamepad.SDL_GamepadHasSensor | Gamepad.HasSensor |  |
| SDL_SetGamepadSensorEnabled | function | Gamepad.SDL_SetGamepadSensorEnabled | Gamepad.SetSensorEnabled |  |
| SDL_GamepadSensorEnabled | function | Gamepad.SDL_GamepadSensorEnabled | Gamepad.IsSensorEnabled |  |
| SDL_GetGamepadSensorDataRate | function | Gamepad.SDL_GetGamepadSensorDataRate | Gamepad.GetSensorDataRate |  |
| SDL_GetGamepadSensorData | function | Gamepad.SDL_GetGamepadSensorData | Gamepad.GetSensorData |  |
| SDL_RumbleGamepad | function | Gamepad.SDL_RumbleGamepad | Gamepad.Rumble |  |
| SDL_RumbleGamepadTriggers | function | Gamepad.SDL_RumbleGamepadTriggers | Gamepad.RumbleTriggers |  |
| SDL_SetGamepadLED | function | Gamepad.SDL_SetGamepadLED | Gamepad.SetLed |  |
| SDL_SendGamepadEffect | function | Gamepad.SDL_SendGamepadEffect | Gamepad.SendEffect |  |
| SDL_GetGamepadAppleSFSymbolsNameForButton | function | - | - | platform: Apple SF Symbols |
| SDL_GetGamepadAppleSFSymbolsNameForAxis | function | - | - | platform: Apple SF Symbols |

## SDL_gpu.h

Enum values omitted for brevity — all values are wrapped 1:1 between native and managed.

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_GPUDevice | opaque | Gpu.SDL_GPUDevice | GpuDevice | |
| SDL_GPUBuffer | opaque | Gpu.SDL_GPUBuffer | GpuBuffer | |
| SDL_GPUTransferBuffer | opaque | Gpu.SDL_GPUTransferBuffer | GpuTransferBuffer | |
| SDL_GPUTexture | opaque | Gpu.SDL_GPUTexture | GpuTexture | |
| SDL_GPUSampler | opaque | Gpu.SDL_GPUSampler | GpuSampler | |
| SDL_GPUShader | opaque | Gpu.SDL_GPUShader | GpuShader | |
| SDL_GPUComputePipeline | opaque | Gpu.SDL_GPUComputePipeline | GpuComputePipeline | |
| SDL_GPUGraphicsPipeline | opaque | Gpu.SDL_GPUGraphicsPipeline | GpuGraphicsPipeline | |
| SDL_GPUCommandBuffer | opaque | Gpu.SDL_GPUCommandBuffer | GpuCommandBuffer | |
| SDL_GPURenderPass | opaque | Gpu.SDL_GPURenderPass | GpuRenderPass | |
| SDL_GPUComputePass | opaque | Gpu.SDL_GPUComputePass | GpuComputePass | |
| SDL_GPUCopyPass | opaque | Gpu.SDL_GPUCopyPass | GpuCopyPass | |
| SDL_GPUFence | opaque | Gpu.SDL_GPUFence | GpuFence | |
| SDL_GPUPrimitiveType | enum | Gpu.SDL_GPUPrimitiveType | GpuPrimitiveType | |
| SDL_GPULoadOp | enum | Gpu.SDL_GPULoadOp | GpuLoadOp | |
| SDL_GPUStoreOp | enum | Gpu.SDL_GPUStoreOp | GpuStoreOp | |
| SDL_GPUIndexElementSize | enum | Gpu.SDL_GPUIndexElementSize | GpuIndexElementSize | |
| SDL_GPUTextureFormat | enum | Gpu.SDL_GPUTextureFormat | GpuTextureFormat | |
| SDL_GPUTextureType | enum | Gpu.SDL_GPUTextureType | GpuTextureType | |
| SDL_GPUSampleCount | enum | Gpu.SDL_GPUSampleCount | GpuSampleCount | |
| SDL_GPUCubeMapFace | enum | Gpu.SDL_GPUCubeMapFace | GpuCubeMapFace | |
| SDL_GPUTransferBufferUsage | enum | Gpu.SDL_GPUTransferBufferUsage | GpuTransferBufferUsage | |
| SDL_GPUShaderStage | enum | Gpu.SDL_GPUShaderStage | GpuShaderStage | |
| SDL_GPUVertexElementFormat | enum | Gpu.SDL_GPUVertexElementFormat | GpuVertexElementFormat | |
| SDL_GPUVertexInputRate | enum | Gpu.SDL_GPUVertexInputRate | GpuVertexInputRate | |
| SDL_GPUFillMode | enum | Gpu.SDL_GPUFillMode | GpuFillMode | |
| SDL_GPUCullMode | enum | Gpu.SDL_GPUCullMode | GpuCullMode | |
| SDL_GPUFrontFace | enum | Gpu.SDL_GPUFrontFace | GpuFrontFace | |
| SDL_GPUCompareOp | enum | Gpu.SDL_GPUCompareOp | GpuCompareOp | |
| SDL_GPUStencilOp | enum | Gpu.SDL_GPUStencilOp | GpuStencilOp | |
| SDL_GPUBlendOp | enum | Gpu.SDL_GPUBlendOp | GpuBlendOp | |
| SDL_GPUBlendFactor | enum | Gpu.SDL_GPUBlendFactor | GpuBlendFactor | |
| SDL_GPUFilter | enum | Gpu.SDL_GPUFilter | GpuFilter | |
| SDL_GPUSamplerMipmapMode | enum | Gpu.SDL_GPUSamplerMipmapMode | GpuSamplerMipmapMode | |
| SDL_GPUSamplerAddressMode | enum | Gpu.SDL_GPUSamplerAddressMode | GpuSamplerAddressMode | |
| SDL_GPUPresentMode | enum | Gpu.SDL_GPUPresentMode | GpuPresentMode | |
| SDL_GPUSwapchainComposition | enum | Gpu.SDL_GPUSwapchainComposition | GpuSwapchainComposition | |
| SDL_GPUTextureUsageFlags | flags | Gpu.SDL_GPUTextureUsageFlags | GpuTextureUsage | |
| SDL_GPUBufferUsageFlags | flags | Gpu.SDL_GPUBufferUsageFlags | GpuBufferUsage | |
| SDL_GPUShaderFormat | flags | Gpu.SDL_GPUShaderFormat | GpuShaderFormat | |
| SDL_GPUColorComponentFlags | flags | Gpu.SDL_GPUColorComponentFlags | GpuColorComponentFlags | |
| SDL_GPUViewport | struct | Gpu.SDL_GPUViewport | GpuViewport | |
| SDL_GPUTextureTransferInfo | struct | Gpu.SDL_GPUTextureTransferInfo | GpuTextureTransferInfo | |
| SDL_GPUTransferBufferLocation | struct | Gpu.SDL_GPUTransferBufferLocation | GpuTransferBufferLocation | |
| SDL_GPUTextureLocation | struct | Gpu.SDL_GPUTextureLocation | GpuTextureLocation | |
| SDL_GPUTextureRegion | struct | Gpu.SDL_GPUTextureRegion | GpuTextureRegion | |
| SDL_GPUBlitRegion | struct | Gpu.SDL_GPUBlitRegion | GpuBlitRegion | |
| SDL_GPUBufferLocation | struct | Gpu.SDL_GPUBufferLocation | GpuBufferLocation | |
| SDL_GPUBufferRegion | struct | Gpu.SDL_GPUBufferRegion | GpuBufferRegion | |
| SDL_GPUIndirectDrawCommand | struct | Gpu.SDL_GPUIndirectDrawCommand | GpuIndirectDrawCommand | |
| SDL_GPUIndexedIndirectDrawCommand | struct | Gpu.SDL_GPUIndexedIndirectDrawCommand | GpuIndexedIndirectDrawCommand | |
| SDL_GPUIndirectDispatchCommand | struct | Gpu.SDL_GPUIndirectDispatchCommand | GpuIndirectDispatchCommand | |
| SDL_GPUSamplerCreateInfo | struct | Gpu.SDL_GPUSamplerCreateInfo | GpuSamplerCreateInfo | |
| SDL_GPUVertexBufferDescription | struct | Gpu.SDL_GPUVertexBufferDescription | GpuVertexBufferDescription | |
| SDL_GPUVertexAttribute | struct | Gpu.SDL_GPUVertexAttribute | GpuVertexAttribute | |
| SDL_GPUVertexInputState | struct | Gpu.SDL_GPUVertexInputState | GpuVertexInputState | |
| SDL_GPUStencilOpState | struct | Gpu.SDL_GPUStencilOpState | GpuStencilOpState | |
| SDL_GPUColorTargetBlendState | struct | Gpu.SDL_GPUColorTargetBlendState | GpuColorTargetBlendState | |
| SDL_GPUShaderCreateInfo | struct | Gpu.SDL_GPUShaderCreateInfo | GpuShaderCreateInfo | |
| SDL_GPUTextureCreateInfo | struct | Gpu.SDL_GPUTextureCreateInfo | GpuTextureCreateInfo | |
| SDL_GPUBufferCreateInfo | struct | Gpu.SDL_GPUBufferCreateInfo | GpuBufferCreateInfo | |
| SDL_GPUTransferBufferCreateInfo | struct | Gpu.SDL_GPUTransferBufferCreateInfo | GpuTransferBufferCreateInfo | |
| SDL_GPURasterizerState | struct | Gpu.SDL_GPURasterizerState | GpuRasterizerState | |
| SDL_GPUMultisampleState | struct | Gpu.SDL_GPUMultisampleState | GpuMultisampleState | |
| SDL_GPUDepthStencilState | struct | Gpu.SDL_GPUDepthStencilState | GpuDepthStencilState | |
| SDL_GPUColorTargetDescription | struct | Gpu.SDL_GPUColorTargetDescription | GpuColorTargetDescription | |
| SDL_GPUGraphicsPipelineTargetInfo | struct | Gpu.SDL_GPUGraphicsPipelineTargetInfo | GpuGraphicsPipelineTargetInfo | |
| SDL_GPUGraphicsPipelineCreateInfo | struct | Gpu.SDL_GPUGraphicsPipelineCreateInfo | GpuGraphicsPipelineCreateInfo | |
| SDL_GPUComputePipelineCreateInfo | struct | Gpu.SDL_GPUComputePipelineCreateInfo | GpuComputePipelineCreateInfo | |
| SDL_GPUColorTargetInfo | struct | Gpu.SDL_GPUColorTargetInfo | GpuColorTargetInfo | |
| SDL_GPUDepthStencilTargetInfo | struct | Gpu.SDL_GPUDepthStencilTargetInfo | GpuDepthStencilTargetInfo | |
| SDL_GPUBlitInfo | struct | Gpu.SDL_GPUBlitInfo | GpuBlitInfo | |
| SDL_GPUBufferBinding | struct | Gpu.SDL_GPUBufferBinding | GpuBufferBinding | |
| SDL_GPUTextureSamplerBinding | struct | Gpu.SDL_GPUTextureSamplerBinding | GpuTextureSamplerBinding | |
| SDL_GPUStorageBufferReadWriteBinding | struct | Gpu.SDL_GPUStorageBufferReadWriteBinding | GpuStorageBufferReadWriteBinding | |
| SDL_GPUStorageTextureReadWriteBinding | struct | Gpu.SDL_GPUStorageTextureReadWriteBinding | GpuStorageTextureReadWriteBinding | |
| SDL_GPUVulkanOptions | struct | - | - | niche: advanced Vulkan-specific configuration (SDL 3.4) — skip-commented in Native/Gpu.cs |
| SDL_GPUSupportsShaderFormats | function | Gpu.SDL_GPUSupportsShaderFormats | GpuDevice.SupportsShaderFormats |  |
| SDL_CreateGPUDevice | function | Gpu.SDL_CreateGPUDevice | GpuDevice.Create |  |
| SDL_CreateGPUDeviceWithProperties | function | Gpu.SDL_CreateGPUDeviceWithProperties | GpuDevice.Create(PropertyGroup) |  |
| SDL_PROP_GPU_DEVICE_CREATE_* | macro (21) | Gpu.SDL_PROP_GPU_DEVICE_CREATE_* | GpuDeviceProperties.* | |
| SDL_DestroyGPUDevice | function | Gpu.SDL_DestroyGPUDevice | GpuDevice.Dispose |  |
| SDL_GetNumGPUDrivers | function | Gpu.SDL_GetNumGPUDrivers | GpuDevice.NumDrivers |  |
| SDL_GetGPUDriver | function | Gpu.SDL_GetGPUDriver | GpuDevice.GetDriver |  |
| SDL_GetGPUDeviceDriver | function | Gpu.SDL_GetGPUDeviceDriver | GpuDevice.Driver |  |
| SDL_GetGPUShaderFormats | function | Gpu.SDL_GetGPUShaderFormats | GpuDevice.ShaderFormats |  |
| SDL_GetGPUDeviceProperties | function | Gpu.SDL_GetGPUDeviceProperties | GpuDevice.Properties |  |
| SDL_PROP_GPU_DEVICE_*_STRING | macro (4) | Gpu.SDL_PROP_GPU_DEVICE_*_STRING | - | Property string constants |
| SDL_CreateGPUComputePipeline | function | Gpu.SDL_CreateGPUComputePipeline | GpuDevice.CreateComputePipeline |  |
| SDL_CreateGPUGraphicsPipeline | function | Gpu.SDL_CreateGPUGraphicsPipeline | GpuDevice.CreateGraphicsPipeline |  |
| SDL_CreateGPUSampler | function | Gpu.SDL_CreateGPUSampler | GpuDevice.CreateSampler |  |
| SDL_CreateGPUShader | function | Gpu.SDL_CreateGPUShader | GpuDevice.CreateShader |  |
| SDL_CreateGPUTexture | function | Gpu.SDL_CreateGPUTexture | GpuDevice.CreateTexture |  |
| SDL_CreateGPUBuffer | function | Gpu.SDL_CreateGPUBuffer | GpuDevice.CreateBuffer |  |
| SDL_CreateGPUTransferBuffer | function | Gpu.SDL_CreateGPUTransferBuffer | GpuDevice.CreateTransferBuffer |  |
| SDL_PROP_GPU_*_CREATE_NAME_STRING | macro (7) | - | - | niche — debug-name create properties; SetName covers buffers/textures at runtime |
| SDL_PROP_GPU_TEXTURE_CREATE_D3D12_* | macro (6) | - | - | platform: D3D12-only clear-value hints; niche |
| SDL_SetGPUBufferName | function | Gpu.SDL_SetGPUBufferName | GpuBuffer.SetName |  |
| SDL_SetGPUTextureName | function | Gpu.SDL_SetGPUTextureName | GpuTexture.SetName |  |
| SDL_InsertGPUDebugLabel | function | Gpu.SDL_InsertGPUDebugLabel | GpuCommandBuffer.InsertDebugLabel |  |
| SDL_PushGPUDebugGroup | function | Gpu.SDL_PushGPUDebugGroup | GpuCommandBuffer.PushDebugGroup |  |
| SDL_PopGPUDebugGroup | function | Gpu.SDL_PopGPUDebugGroup | GpuCommandBuffer.PopDebugGroup |  |
| SDL_ReleaseGPUTexture | function | Gpu.SDL_ReleaseGPUTexture | GpuTexture.Dispose |  |
| SDL_ReleaseGPUSampler | function | Gpu.SDL_ReleaseGPUSampler | GpuSampler.Dispose |  |
| SDL_ReleaseGPUBuffer | function | Gpu.SDL_ReleaseGPUBuffer | GpuBuffer.Dispose |  |
| SDL_ReleaseGPUTransferBuffer | function | Gpu.SDL_ReleaseGPUTransferBuffer | GpuTransferBuffer.Dispose |  |
| SDL_ReleaseGPUComputePipeline | function | Gpu.SDL_ReleaseGPUComputePipeline | GpuComputePipeline.Dispose |  |
| SDL_ReleaseGPUShader | function | Gpu.SDL_ReleaseGPUShader | GpuShader.Dispose |  |
| SDL_ReleaseGPUGraphicsPipeline | function | Gpu.SDL_ReleaseGPUGraphicsPipeline | GpuGraphicsPipeline.Dispose |  |
| SDL_AcquireGPUCommandBuffer | function | Gpu.SDL_AcquireGPUCommandBuffer | GpuDevice.AcquireCommandBuffer |  |
| SDL_PushGPUVertexUniformData | function | Gpu.SDL_PushGPUVertexUniformData | GpuCommandBuffer.PushVertexUniformData | Generic `in T` and `ReadOnlySpan<byte>` overloads |
| SDL_PushGPUFragmentUniformData | function | Gpu.SDL_PushGPUFragmentUniformData | GpuCommandBuffer.PushFragmentUniformData | Generic `in T` and `ReadOnlySpan<byte>` overloads |
| SDL_PushGPUComputeUniformData | function | Gpu.SDL_PushGPUComputeUniformData | GpuCommandBuffer.PushComputeUniformData | Generic `in T` and `ReadOnlySpan<byte>` overloads |
| SDL_BeginGPURenderPass | function | Gpu.SDL_BeginGPURenderPass | GpuCommandBuffer.BeginRenderPass |  |
| SDL_BindGPUGraphicsPipeline | function | Gpu.SDL_BindGPUGraphicsPipeline | GpuRenderPass.BindGraphicsPipeline |  |
| SDL_SetGPUViewport | function | Gpu.SDL_SetGPUViewport | GpuRenderPass.SetViewport |  |
| SDL_SetGPUScissor | function | Gpu.SDL_SetGPUScissor | GpuRenderPass.SetScissor |  |
| SDL_SetGPUBlendConstants | function | Gpu.SDL_SetGPUBlendConstants | GpuRenderPass.SetBlendConstants |  |
| SDL_SetGPUStencilReference | function | Gpu.SDL_SetGPUStencilReference | GpuRenderPass.SetStencilReference |  |
| SDL_BindGPUVertexBuffers | function | Gpu.SDL_BindGPUVertexBuffers | GpuRenderPass.BindVertexBuffers |  |
| SDL_BindGPUIndexBuffer | function | Gpu.SDL_BindGPUIndexBuffer | GpuRenderPass.BindIndexBuffer |  |
| SDL_BindGPUVertexSamplers | function | Gpu.SDL_BindGPUVertexSamplers | GpuRenderPass.BindVertexSamplers |  |
| SDL_BindGPUVertexStorageTextures | function | Gpu.SDL_BindGPUVertexStorageTextures | GpuRenderPass.BindVertexStorageTextures |  |
| SDL_BindGPUVertexStorageBuffers | function | Gpu.SDL_BindGPUVertexStorageBuffers | GpuRenderPass.BindVertexStorageBuffers |  |
| SDL_BindGPUFragmentSamplers | function | Gpu.SDL_BindGPUFragmentSamplers | GpuRenderPass.BindFragmentSamplers |  |
| SDL_BindGPUFragmentStorageTextures | function | Gpu.SDL_BindGPUFragmentStorageTextures | GpuRenderPass.BindFragmentStorageTextures |  |
| SDL_BindGPUFragmentStorageBuffers | function | Gpu.SDL_BindGPUFragmentStorageBuffers | GpuRenderPass.BindFragmentStorageBuffers |  |
| SDL_DrawGPUPrimitives | function | Gpu.SDL_DrawGPUPrimitives | GpuRenderPass.DrawPrimitives |  |
| SDL_DrawGPUIndexedPrimitives | function | Gpu.SDL_DrawGPUIndexedPrimitives | GpuRenderPass.DrawIndexedPrimitives |  |
| SDL_DrawGPUPrimitivesIndirect | function | Gpu.SDL_DrawGPUPrimitivesIndirect | GpuRenderPass.DrawPrimitivesIndirect |  |
| SDL_DrawGPUIndexedPrimitivesIndirect | function | Gpu.SDL_DrawGPUIndexedPrimitivesIndirect | GpuRenderPass.DrawIndexedPrimitivesIndirect |  |
| SDL_EndGPURenderPass | function | Gpu.SDL_EndGPURenderPass | GpuRenderPass.End |  |
| SDL_BeginGPUComputePass | function | Gpu.SDL_BeginGPUComputePass | GpuCommandBuffer.BeginComputePass |  |
| SDL_BindGPUComputePipeline | function | Gpu.SDL_BindGPUComputePipeline | GpuComputePass.BindPipeline |  |
| SDL_BindGPUComputeSamplers | function | Gpu.SDL_BindGPUComputeSamplers | GpuComputePass.BindSamplers |  |
| SDL_BindGPUComputeStorageTextures | function | Gpu.SDL_BindGPUComputeStorageTextures | GpuComputePass.BindStorageTextures |  |
| SDL_BindGPUComputeStorageBuffers | function | Gpu.SDL_BindGPUComputeStorageBuffers | GpuComputePass.BindStorageBuffers |  |
| SDL_DispatchGPUCompute | function | Gpu.SDL_DispatchGPUCompute | GpuComputePass.Dispatch |  |
| SDL_DispatchGPUComputeIndirect | function | Gpu.SDL_DispatchGPUComputeIndirect | GpuComputePass.DispatchIndirect |  |
| SDL_EndGPUComputePass | function | Gpu.SDL_EndGPUComputePass | GpuComputePass.End |  |
| SDL_MapGPUTransferBuffer | function | Gpu.SDL_MapGPUTransferBuffer | GpuTransferBuffer.Map | Returns `Span<byte>` sized to the buffer's creation size |
| SDL_UnmapGPUTransferBuffer | function | Gpu.SDL_UnmapGPUTransferBuffer | GpuTransferBuffer.Unmap |  |
| SDL_BeginGPUCopyPass | function | Gpu.SDL_BeginGPUCopyPass | GpuCommandBuffer.BeginCopyPass |  |
| SDL_UploadToGPUTexture | function | Gpu.SDL_UploadToGPUTexture | GpuCopyPass.UploadToTexture |  |
| SDL_UploadToGPUBuffer | function | Gpu.SDL_UploadToGPUBuffer | GpuCopyPass.UploadToBuffer |  |
| SDL_CopyGPUTextureToTexture | function | Gpu.SDL_CopyGPUTextureToTexture | GpuCopyPass.CopyTextureToTexture |  |
| SDL_CopyGPUBufferToBuffer | function | Gpu.SDL_CopyGPUBufferToBuffer | GpuCopyPass.CopyBufferToBuffer |  |
| SDL_DownloadFromGPUTexture | function | Gpu.SDL_DownloadFromGPUTexture | GpuCopyPass.DownloadFromTexture |  |
| SDL_DownloadFromGPUBuffer | function | Gpu.SDL_DownloadFromGPUBuffer | GpuCopyPass.DownloadFromBuffer |  |
| SDL_EndGPUCopyPass | function | Gpu.SDL_EndGPUCopyPass | GpuCopyPass.End |  |
| SDL_GenerateMipmapsForGPUTexture | function | Gpu.SDL_GenerateMipmapsForGPUTexture | GpuCommandBuffer.GenerateMipmaps |  |
| SDL_BlitGPUTexture | function | Gpu.SDL_BlitGPUTexture | GpuCommandBuffer.Blit |  |
| SDL_WindowSupportsGPUSwapchainComposition | function | Gpu.SDL_WindowSupportsGPUSwapchainComposition | GpuDevice.WindowSupportsSwapchainComposition |  |
| SDL_WindowSupportsGPUPresentMode | function | Gpu.SDL_WindowSupportsGPUPresentMode | GpuDevice.WindowSupportsPresentMode |  |
| SDL_ClaimWindowForGPUDevice | function | Gpu.SDL_ClaimWindowForGPUDevice | GpuDevice.ClaimWindow |  |
| SDL_ReleaseWindowFromGPUDevice | function | Gpu.SDL_ReleaseWindowFromGPUDevice | GpuDevice.ReleaseWindow |  |
| SDL_SetGPUSwapchainParameters | function | Gpu.SDL_SetGPUSwapchainParameters | GpuDevice.SetSwapchainParameters |  |
| SDL_SetGPUAllowedFramesInFlight | function | Gpu.SDL_SetGPUAllowedFramesInFlight | GpuDevice.SetAllowedFramesInFlight |  |
| SDL_GetGPUSwapchainTextureFormat | function | Gpu.SDL_GetGPUSwapchainTextureFormat | GpuDevice.GetSwapchainTextureFormat |  |
| SDL_AcquireGPUSwapchainTexture | function | Gpu.SDL_AcquireGPUSwapchainTexture | GpuCommandBuffer.AcquireSwapchainTexture |  |
| SDL_WaitForGPUSwapchain | function | Gpu.SDL_WaitForGPUSwapchain | GpuDevice.WaitForSwapchain |  |
| SDL_WaitAndAcquireGPUSwapchainTexture | function | Gpu.SDL_WaitAndAcquireGPUSwapchainTexture | GpuCommandBuffer.WaitAndAcquireSwapchainTexture |  |
| SDL_SubmitGPUCommandBuffer | function | Gpu.SDL_SubmitGPUCommandBuffer | GpuCommandBuffer.Submit |  |
| SDL_SubmitGPUCommandBufferAndAcquireFence | function | Gpu.SDL_SubmitGPUCommandBufferAndAcquireFence | GpuCommandBuffer.SubmitAndAcquireFence |  |
| SDL_CancelGPUCommandBuffer | function | Gpu.SDL_CancelGPUCommandBuffer | GpuCommandBuffer.Cancel |  |
| SDL_WaitForGPUIdle | function | Gpu.SDL_WaitForGPUIdle | GpuDevice.WaitForIdle |  |
| SDL_WaitForGPUFences | function | Gpu.SDL_WaitForGPUFences | GpuFence.WaitAll / GpuFence.WaitAny |  |
| SDL_QueryGPUFence | function | Gpu.SDL_QueryGPUFence | GpuFence.IsSignaled |  |
| SDL_ReleaseGPUFence | function | Gpu.SDL_ReleaseGPUFence | GpuFence.Dispose |  |
| SDL_GPUTextureFormatTexelBlockSize | function | Gpu.SDL_GPUTextureFormatTexelBlockSize | GpuTextureFormatExtensions.TexelBlockSize |  |
| SDL_GPUTextureSupportsFormat | function | Gpu.SDL_GPUTextureSupportsFormat | GpuDevice.SupportsTextureFormat |  |
| SDL_GPUTextureSupportsSampleCount | function | Gpu.SDL_GPUTextureSupportsSampleCount | GpuDevice.SupportsSampleCount |  |
| SDL_CalculateGPUTextureFormatSize | function | Gpu.SDL_CalculateGPUTextureFormatSize | GpuTextureFormatExtensions.CalculateSize |  |
| SDL_GPUSupportsProperties | function | Gpu.SDL_GPUSupportsProperties | [GpuDevice](src/SdlSharp/Graphics/Gpu/GpuDevice.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetPixelFormatFromGPUTextureFormat | function | Gpu.SDL_GetPixelFormatFromGPUTextureFormat | [GpuTextureFormatExtensions](src/SdlSharp/Graphics/Gpu/GpuTextureFormatExtensions.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetGPUTextureFormatFromPixelFormat | function | Gpu.SDL_GetGPUTextureFormatFromPixelFormat | [GpuTextureFormatExtensions](src/SdlSharp/Graphics/Gpu/GpuTextureFormatExtensions.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GDKSuspendGPU | function | - | - | Platform: Xbox GDK only |
| SDL_GDKResumeGPU | function | - | - | Platform: Xbox GDK only |

## SDL_guid.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_GUID | struct | Guid.SDL_GUID | SdlGuid | |
| SDL_GUIDToString | function | Guid.SDL_GUIDToString | SdlGuid.ToString |  |
| SDL_StringToGUID | function | Guid.SDL_StringToGUID | SdlGuid.Parse |  |

## SDL_haptic.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_HapticID | typedef | Haptic.SDL_HapticID | - | Internal ID type |
| SDL_Haptic | struct | Haptic.SDL_Haptic | Haptic | |
| SDL_HAPTIC_INFINITY | constant | Haptic.SDL_HAPTIC_INFINITY | HapticEffect.Infinity | "repeat forever" length/iterations value |
| SDL_HapticEffectType | typedef | - | - | Raw ushort field in the native structs; managed HapticWaveform / HapticConditionKind enums select the type |
| SDL_HAPTIC_CONSTANT … SDL_HAPTIC_CUSTOM (13 effect-type flag bits) | constant | Haptic.SDL_HAPTIC_CONSTANT … Haptic.SDL_HAPTIC_CUSTOM | HapticFeatures / HapticWaveform / HapticConditionKind | Effect-type bits double as capability bits in HapticFeatures |
| SDL_HAPTIC_RESERVED1/2/3 | constant | - | - | internal — reserved for future use |
| SDL_HAPTIC_GAIN / AUTOCENTER / STATUS / PAUSE (4 feature bits) | constant | Haptic.SDL_HAPTIC_GAIN … Haptic.SDL_HAPTIC_PAUSE | HapticFeatures.Gain/Autocenter/Status/Pause | |
| SDL_HapticDirectionType | typedef | - | - | Raw byte field in the native struct; managed HapticDirectionType enum |
| SDL_HAPTIC_POLAR / CARTESIAN / SPHERICAL / STEERING_AXIS (4 direction encodings) | constant | Haptic.SDL_HAPTIC_POLAR … Haptic.SDL_HAPTIC_STEERING_AXIS | HapticDirectionType | |
| SDL_HapticEffectID | typedef | Haptic.SDL_HapticEffectID | - | Internal effect handle carried by HapticEffect |
| SDL_HapticDirection | struct | Haptic.SDL_HapticDirection | HapticDirection | |
| SDL_HapticConstant | struct | Haptic.SDL_HapticConstant | HapticConstantEffect | |
| SDL_HapticPeriodic | struct | Haptic.SDL_HapticPeriodic | HapticPeriodicEffect | |
| SDL_HapticCondition | struct | Haptic.SDL_HapticCondition | HapticConditionEffect | |
| SDL_HapticRamp | struct | Haptic.SDL_HapticRamp | HapticRampEffect | |
| SDL_HapticLeftRight | struct | Haptic.SDL_HapticLeftRight | HapticLeftRightEffect | |
| SDL_HapticCustom | struct | Haptic.SDL_HapticCustom | HapticCustomEffect | |
| SDL_HapticEffect | union | Haptic.SDL_HapticEffect | - | Explicit-layout union; the managed per-type records convert via ToNative |
| SDL_GetHaptics | function | Haptic.SDL_GetHaptics | Haptic.GetDevices |  |
| SDL_GetHapticNameForID | function | Haptic.SDL_GetHapticNameForID | Haptic.GetName |  |
| SDL_OpenHaptic | function | Haptic.SDL_OpenHaptic | Haptic.Open |  |
| SDL_GetHapticFromID | function | Haptic.SDL_GetHapticFromID | Haptic.FromId | Non-owning wrapper |
| SDL_GetHapticID | function | Haptic.SDL_GetHapticID | Haptic.Id |  |
| SDL_GetHapticName | function | Haptic.SDL_GetHapticName | Haptic.Name |  |
| SDL_IsMouseHaptic | function | Haptic.SDL_IsMouseHaptic | Haptic.IsMouseHaptic |  |
| SDL_OpenHapticFromMouse | function | Haptic.SDL_OpenHapticFromMouse | Haptic.OpenFromMouse |  |
| SDL_IsJoystickHaptic | function | Haptic.SDL_IsJoystickHaptic | Joystick.IsHaptic |  |
| SDL_OpenHapticFromJoystick | function | Haptic.SDL_OpenHapticFromJoystick | Haptic.OpenFromJoystick |  |
| SDL_CloseHaptic | function | Haptic.SDL_CloseHaptic | Haptic.Dispose |  |
| SDL_GetMaxHapticEffects | function | Haptic.SDL_GetMaxHapticEffects | Haptic.MaxEffects |  |
| SDL_GetMaxHapticEffectsPlaying | function | Haptic.SDL_GetMaxHapticEffectsPlaying | Haptic.MaxEffectsPlaying |  |
| SDL_GetHapticFeatures | function | Haptic.SDL_GetHapticFeatures | Haptic.Features |  |
| SDL_GetNumHapticAxes | function | Haptic.SDL_GetNumHapticAxes | Haptic.NumAxes |  |
| SDL_HapticEffectSupported | function | Haptic.SDL_HapticEffectSupported | Haptic.SupportsEffect | Per-effect-type overloads |
| SDL_CreateHapticEffect | function | Haptic.SDL_CreateHapticEffect | Haptic.CreateEffect | Per-effect-type overloads |
| SDL_UpdateHapticEffect | function | Haptic.SDL_UpdateHapticEffect | HapticEffect.Update | Per-effect-type overloads |
| SDL_RunHapticEffect | function | Haptic.SDL_RunHapticEffect | HapticEffect.Run |  |
| SDL_StopHapticEffect | function | Haptic.SDL_StopHapticEffect | HapticEffect.Stop |  |
| SDL_DestroyHapticEffect | function | Haptic.SDL_DestroyHapticEffect | HapticEffect.Dispose |  |
| SDL_GetHapticEffectStatus | function | Haptic.SDL_GetHapticEffectStatus | HapticEffect.IsRunning |  |
| SDL_SetHapticGain | function | Haptic.SDL_SetHapticGain | Haptic.SetGain |  |
| SDL_SetHapticAutocenter | function | Haptic.SDL_SetHapticAutocenter | Haptic.SetAutocenter |  |
| SDL_PauseHaptic | function | Haptic.SDL_PauseHaptic | Haptic.Pause |  |
| SDL_ResumeHaptic | function | Haptic.SDL_ResumeHaptic | Haptic.Resume |  |
| SDL_StopHapticEffects | function | Haptic.SDL_StopHapticEffects | Haptic.StopAllEffects |  |
| SDL_HapticRumbleSupported | function | Haptic.SDL_HapticRumbleSupported | Haptic.RumbleSupported |  |
| SDL_InitHapticRumble | function | Haptic.SDL_InitHapticRumble | Haptic.InitRumble |  |
| SDL_PlayHapticRumble | function | Haptic.SDL_PlayHapticRumble | Haptic.PlayRumble |  |
| SDL_StopHapticRumble | function | Haptic.SDL_StopHapticRumble | Haptic.StopRumble |  |

## SDL_hidapi.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_hid_device | struct | SDL_hid_device | HidDevice | Complete; ownership and regression coverage included |
| SDL_hid_bus_type | enum | SDL_hid_bus_type | HidBusType | Complete; ownership and regression coverage included |
| SDL_hid_device_info | struct | SDL_hid_device_info | HidDeviceInfo | Complete; ownership and regression coverage included |
| SDL_hid_init | function | HidApi.SDL_hid_init | HidApi constructor | Complete; ownership and regression coverage included |
| SDL_hid_exit | function | HidApi.SDL_hid_exit | HidApi.Dispose | Complete; ownership and regression coverage included |
| SDL_hid_device_change_count | function | HidApi.SDL_hid_device_change_count | HidApi.DeviceChangeCount | Complete; ownership and regression coverage included |
| SDL_hid_enumerate | function | HidApi.SDL_hid_enumerate | HidApi.EnumerateDevices | Complete; ownership and regression coverage included |
| SDL_hid_free_enumeration | function | HidApi.SDL_hid_free_enumeration | HidApi.EnumerateDevices (finally) | Complete; ownership and regression coverage included |
| SDL_hid_open | function | HidApi.SDL_hid_open | HidApi.OpenDevice | Complete; ownership and regression coverage included |
| SDL_hid_open_path | function | HidApi.SDL_hid_open_path | HidApi.OpenDevice | Complete; ownership and regression coverage included |
| SDL_hid_get_properties | function | HidApi.SDL_hid_get_properties | HidDevice.Properties | Complete; ownership and regression coverage included |
| SDL_PROP_HIDAPI_LIBUSB_DEVICE_HANDLE_POINTER | constant | HidApi.SDL_PROP_HIDAPI_LIBUSB_DEVICE_HANDLE_POINTER | HidDevice.LibUsbDeviceHandleProperty | Complete; ownership and regression coverage included |
| SDL_hid_write | function | HidApi.SDL_hid_write | HidDevice.Write | Complete; ownership and regression coverage included |
| SDL_hid_read_timeout | function | HidApi.SDL_hid_read_timeout | HidDevice.Read(TimeSpan) | Complete; ownership and regression coverage included |
| SDL_hid_read | function | HidApi.SDL_hid_read | HidDevice.Read | Complete; ownership and regression coverage included |
| SDL_hid_set_nonblocking | function | HidApi.SDL_hid_set_nonblocking | HidDevice.Nonblocking | Complete; ownership and regression coverage included |
| SDL_hid_send_feature_report | function | HidApi.SDL_hid_send_feature_report | HidDevice.SendFeatureReport | Complete; ownership and regression coverage included |
| SDL_hid_get_feature_report | function | HidApi.SDL_hid_get_feature_report | HidDevice.GetFeatureReport | Complete; ownership and regression coverage included |
| SDL_hid_get_input_report | function | HidApi.SDL_hid_get_input_report | HidDevice.GetInputReport | Complete; ownership and regression coverage included |
| SDL_hid_close | function | HidApi.SDL_hid_close | HidDevice.Dispose | Complete; ownership and regression coverage included |
| SDL_hid_get_manufacturer_string | function | HidApi.SDL_hid_get_manufacturer_string | HidDevice.Manufacturer | Complete; ownership and regression coverage included |
| SDL_hid_get_product_string | function | HidApi.SDL_hid_get_product_string | HidDevice.Product | Complete; ownership and regression coverage included |
| SDL_hid_get_serial_number_string | function | HidApi.SDL_hid_get_serial_number_string | HidDevice.SerialNumber | Complete; ownership and regression coverage included |
| SDL_hid_get_indexed_string | function | HidApi.SDL_hid_get_indexed_string | HidDevice.GetIndexedString | Complete; ownership and regression coverage included |
| SDL_hid_get_device_info | function | HidApi.SDL_hid_get_device_info | HidDevice.Info | Complete; ownership and regression coverage included |
| SDL_hid_get_report_descriptor | function | HidApi.SDL_hid_get_report_descriptor | HidDevice.GetReportDescriptor | Complete; ownership and regression coverage included |
| SDL_hid_ble_scan | function | HidApi.SDL_hid_ble_scan | HidApi.BeginBluetoothScan (scoped) | Complete; ownership and regression coverage included |

## SDL_hints.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_HintPriority | enum | Hints.SDL_HintPriority | HintPriority | |
| SDL_SetHintWithPriority | function | Hints.SDL_SetHintWithPriority | SdlHints.Set (priority overload) |  |
| SDL_SetHint | function | Hints.SDL_SetHint | SdlHints.Set |  |
| SDL_ResetHint | function | Hints.SDL_ResetHint | SdlHints.Reset |  |
| SDL_ResetHints | function | Hints.SDL_ResetHints | SdlHints.ResetAll |  |
| SDL_GetHint | function | Hints.SDL_GetHint | SdlHints.Get |  |
| SDL_GetHintBoolean | function | Hints.SDL_GetHintBoolean | SdlHints.GetBoolean |  |
| SDL_HintCallback | callback | - | - | niche: callback-based hint-change notification — skip comment in Native/Hints.cs |
| SDL_AddHintCallback | function | Hints.SDL_AddHintCallback | [SdlHints](src/SdlSharp/SdlHints.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_RemoveHintCallback | function | Hints.SDL_RemoveHintCallback | [SdlHints](src/SdlSharp/SdlHints.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_HINT_* | macro (261) | - | - | String constants passed via SdlHints.Set/Get |

## SDL_init.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_InitFlags | typedef | Init.SDL_InitFlags | InitFlags | |
| SDL_INIT_AUDIO | enum value | Init.SDL_InitFlags.SDL_INIT_AUDIO | InitFlags.Audio | |
| SDL_INIT_VIDEO | enum value | Init.SDL_InitFlags.SDL_INIT_VIDEO | InitFlags.Video | |
| SDL_INIT_JOYSTICK | enum value | Init.SDL_InitFlags.SDL_INIT_JOYSTICK | InitFlags.Joystick | |
| SDL_INIT_HAPTIC | enum value | Init.SDL_InitFlags.SDL_INIT_HAPTIC | InitFlags.Haptic | |
| SDL_INIT_GAMEPAD | enum value | Init.SDL_InitFlags.SDL_INIT_GAMEPAD | InitFlags.Gamepad | |
| SDL_INIT_EVENTS | enum value | Init.SDL_InitFlags.SDL_INIT_EVENTS | InitFlags.Events | |
| SDL_INIT_SENSOR | enum value | Init.SDL_InitFlags.SDL_INIT_SENSOR | InitFlags.Sensor | |
| SDL_INIT_CAMERA | enum value | Init.SDL_InitFlags.SDL_INIT_CAMERA | InitFlags.Camera | |
| SDL_AppResult | enum | - | - | App callbacks model: C# runtime owns main() |
| SDL_AppInit_func | callback | - | - | App callbacks model: C# runtime owns main() |
| SDL_AppIterate_func | callback | - | - | App callbacks model: C# runtime owns main() |
| SDL_AppEvent_func | callback | - | - | App callbacks model: C# runtime owns main() |
| SDL_AppQuit_func | callback | - | - | App callbacks model: C# runtime owns main() |
| SDL_Init | function | Init.SDL_Init | Application |  |
| SDL_InitSubSystem | function | Init.SDL_InitSubSystem | Application.InitSubSystem |  |
| SDL_QuitSubSystem | function | Init.SDL_QuitSubSystem | Application.QuitSubSystem |  |
| SDL_WasInit | function | Init.SDL_WasInit | Application.WasInit |  |
| SDL_Quit | function | Init.SDL_Quit | Application.Dispose |  |
| SDL_IsMainThread | function | Init.SDL_IsMainThread | Application.IsMainThread |  |
| SDL_MainThreadCallback | callback | Init.SDL_RunOnMainThread | Application.RunOnMainThread | Function-pointer parameter; surfaced as Action |
| SDL_RunOnMainThread | function | Init.SDL_RunOnMainThread | Application.RunOnMainThread |  |
| SDL_SetAppMetadata | function | Init.SDL_SetAppMetadata | Application.SetMetadata |  |
| SDL_SetAppMetadataProperty | function | Init.SDL_SetAppMetadataProperty | Application.SetMetadataProperty |  |
| SDL_GetAppMetadataProperty | function | Init.SDL_GetAppMetadataProperty | Application.GetMetadataProperty |  |
| SDL_PROP_APP_METADATA_*_STRING | macro (7) | Init.SDL_PROP_APP_METADATA_*_STRING | - | macro; pass name strings to Set/GetMetadataProperty |

## SDL_iostream.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_IOStream | struct | - | - | .NET has System.IO — header fully deferred (see Native/Deferred.cs); the *_IO loader variants are skip-commented per consuming header |
| SDL_IOStreamInterface | struct | - | - | .NET has System.IO — callback vtable only needed by the skipped SDL_OpenIO |
| SDL_IOStatus | enum | - | - | .NET has System.IO |
| SDL_IOWhence | enum | - | - | .NET has System.IO.SeekOrigin |
| SDL_IOFromFile | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_IOFromMem | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_IOFromConstMem | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_IOFromDynamicMem | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_OpenIO | function | IOStream.SDL_OpenIO | [SdlStreamBridge](src/SdlSharp/SdlStreamBridge.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_CloseIO | function | IOStream.SDL_CloseIO | [SdlStreamBridge](src/SdlSharp/SdlStreamBridge.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetIOProperties | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_GetIOStatus | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_GetIOSize | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_ReadIO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_WriteIO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_SeekIO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_TellIO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_FlushIO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_IOprintf | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_IOvprintf | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_LoadFile | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_LoadFile_IO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_SaveFile | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_SaveFile_IO | function | - | - | System.IO.Stream, FileStream, MemoryStream, BinaryReader/BinaryWriter and BinaryPrimitives; SDL codecs use the managed Stream bridge. |
| SDL_ReadU8 .. SDL_WriteS64BE | function (28) | - | - | .NET has BinaryReader/BinaryWriter |
| SDL_PROP_IOSTREAM_* | macro (9) | - | - | niche: property names for SDL_GetIOProperties |

## SDL_joystick.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Joystick | struct | Joystick.SDL_Joystick | Joystick | |
| SDL_JoystickID | typedef | Joystick.SDL_JoystickID | - | Internal ID type |
| SDL_JoystickType | enum | Joystick.SDL_JoystickType | JoystickType | |
| SDL_JoystickConnectionState | enum | Joystick.SDL_JoystickConnectionState | JoystickConnectionState | |
| SDL_VirtualJoystickTouchpadDesc | struct | - | - | niche: virtual joystick |
| SDL_VirtualJoystickSensorDesc | struct | - | - | niche: virtual joystick |
| SDL_VirtualJoystickDesc | struct | - | - | niche: virtual joystick (contains 8 callback pointers) |
| SDL_JOYSTICK_AXIS_MAX | constant | Joystick.SDL_JOYSTICK_AXIS_MAX | Joystick.AxisMax | |
| SDL_JOYSTICK_AXIS_MIN | constant | Joystick.SDL_JOYSTICK_AXIS_MIN | Joystick.AxisMin | |
| SDL_HAT_* | macro (9) | Joystick.SDL_HAT_* | HatPosition | |
| SDL_PROP_JOYSTICK_CAP_* | constant (5) | Joystick.SDL_PROP_JOYSTICK_CAP_* | JoystickProperties.Cap* | |
| SDL_GetJoysticks | function | Joystick.SDL_GetJoysticks | Joystick.GetDevices |  |
| SDL_GetJoystickNameForID | function | Joystick.SDL_GetJoystickNameForID | Joystick.GetName |  |
| SDL_GetJoystickTypeForID | function | Joystick.SDL_GetJoystickTypeForID | Joystick.GetType |  |
| SDL_OpenJoystick | function | Joystick.SDL_OpenJoystick | Joystick.Open |  |
| SDL_GetJoystickFromID | function | Joystick.SDL_GetJoystickFromID | Joystick.FromId |  |
| SDL_GetJoystickName | function | Joystick.SDL_GetJoystickName | Joystick.Name |  |
| SDL_GetJoystickType | function | Joystick.SDL_GetJoystickType | Joystick.Type |  |
| SDL_GetJoystickID | function | Joystick.SDL_GetJoystickID | Joystick.Id |  |
| SDL_GetNumJoystickAxes | function | Joystick.SDL_GetNumJoystickAxes | Joystick.NumAxes |  |
| SDL_GetNumJoystickBalls | function | Joystick.SDL_GetNumJoystickBalls | Joystick.NumBalls |  |
| SDL_GetNumJoystickHats | function | Joystick.SDL_GetNumJoystickHats | Joystick.NumHats |  |
| SDL_GetNumJoystickButtons | function | Joystick.SDL_GetNumJoystickButtons | Joystick.NumButtons |  |
| SDL_GetJoystickAxis | function | Joystick.SDL_GetJoystickAxis | Joystick.GetAxis |  |
| SDL_GetJoystickHat | function | Joystick.SDL_GetJoystickHat | Joystick.GetHat |  |
| SDL_GetJoystickButton | function | Joystick.SDL_GetJoystickButton | Joystick.GetButton |  |
| SDL_GetJoystickConnectionState | function | Joystick.SDL_GetJoystickConnectionState | Joystick.ConnectionState |  |
| SDL_CloseJoystick | function | Joystick.SDL_CloseJoystick | Joystick.Dispose |  |
| SDL_UpdateJoysticks | function | Joystick.SDL_UpdateJoysticks | Joystick.Update |  |
| SDL_LockJoysticks | function | Joystick.SDL_LockJoysticks | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_UnlockJoysticks | function | Joystick.SDL_UnlockJoysticks | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_HasJoystick | function | Joystick.SDL_HasJoystick | Joystick.HasJoystick |  |
| SDL_JoystickConnected | function | Joystick.SDL_JoystickConnected | Joystick.Connected |  |
| SDL_SetJoystickEventsEnabled | function | Joystick.SDL_SetJoystickEventsEnabled | Joystick.SetEventsEnabled |  |
| SDL_JoystickEventsEnabled | function | Joystick.SDL_JoystickEventsEnabled | Joystick.EventsEnabled |  |
| SDL_GetJoystickAxisInitialState | function | Joystick.SDL_GetJoystickAxisInitialState | Joystick.GetAxisInitialState |  |
| SDL_GetJoystickBall | function | Joystick.SDL_GetJoystickBall | Joystick.GetBall |  |
| SDL_GetJoystickPath | function | Joystick.SDL_GetJoystickPath | Joystick.Path |  |
| SDL_GetJoystickPathForID | function | Joystick.SDL_GetJoystickPathForID | Joystick.GetPathForId |  |
| SDL_GetJoystickPlayerIndex | function | Joystick.SDL_GetJoystickPlayerIndex | Joystick.PlayerIndex (get) |  |
| SDL_SetJoystickPlayerIndex | function | Joystick.SDL_SetJoystickPlayerIndex | Joystick.PlayerIndex (set) |  |
| SDL_GetJoystickPlayerIndexForID | function | Joystick.SDL_GetJoystickPlayerIndexForID | Joystick.GetPlayerIndexForId |  |
| SDL_GetJoystickFromPlayerIndex | function | Joystick.SDL_GetJoystickFromPlayerIndex | Joystick.FromPlayerIndex |  |
| SDL_GetJoystickGUID | function | Joystick.SDL_GetJoystickGUID | Joystick.Guid |  |
| SDL_GetJoystickGUIDForID | function | Joystick.SDL_GetJoystickGUIDForID | Joystick.GetGuidForId |  |
| SDL_GetJoystickGUIDInfo | function | Joystick.SDL_GetJoystickGUIDInfo | [SdlGuid](src/SdlSharp/SdlGuid.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetJoystickVendor | function | Joystick.SDL_GetJoystickVendor | Joystick.Vendor |  |
| SDL_GetJoystickProduct | function | Joystick.SDL_GetJoystickProduct | Joystick.Product |  |
| SDL_GetJoystickProductVersion | function | Joystick.SDL_GetJoystickProductVersion | Joystick.ProductVersion |  |
| SDL_GetJoystickFirmwareVersion | function | Joystick.SDL_GetJoystickFirmwareVersion | Joystick.FirmwareVersion |  |
| SDL_GetJoystickSerial | function | Joystick.SDL_GetJoystickSerial | Joystick.Serial |  |
| SDL_GetJoystickVendorForID | function | Joystick.SDL_GetJoystickVendorForID | Joystick.GetVendorForId |  |
| SDL_GetJoystickProductForID | function | Joystick.SDL_GetJoystickProductForID | Joystick.GetProductForId |  |
| SDL_GetJoystickProductVersionForID | function | Joystick.SDL_GetJoystickProductVersionForID | Joystick.GetProductVersionForId |  |
| SDL_GetJoystickProperties | function | Joystick.SDL_GetJoystickProperties | Joystick.Properties |  |
| SDL_RumbleJoystick | function | Joystick.SDL_RumbleJoystick | Joystick.Rumble |  |
| SDL_RumbleJoystickTriggers | function | Joystick.SDL_RumbleJoystickTriggers | Joystick.RumbleTriggers |  |
| SDL_SetJoystickLED | function | Joystick.SDL_SetJoystickLED | Joystick.SetLed |  |
| SDL_SendJoystickEffect | function | Joystick.SDL_SendJoystickEffect | Joystick.SendEffect |  |
| SDL_GetJoystickPowerInfo | function | Joystick.SDL_GetJoystickPowerInfo | Joystick.GetPowerInfo |  |
| SDL_AttachVirtualJoystick | function | Joystick.SDL_AttachVirtualJoystick | [VirtualJoystick](src/SdlSharp/Input/VirtualJoystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_DetachVirtualJoystick | function | Joystick.SDL_DetachVirtualJoystick | [VirtualJoystick](src/SdlSharp/Input/VirtualJoystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_IsJoystickVirtual | function | Joystick.SDL_IsJoystickVirtual | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetJoystickVirtualAxis | function | Joystick.SDL_SetJoystickVirtualAxis | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetJoystickVirtualBall | function | Joystick.SDL_SetJoystickVirtualBall | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetJoystickVirtualButton | function | Joystick.SDL_SetJoystickVirtualButton | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetJoystickVirtualHat | function | Joystick.SDL_SetJoystickVirtualHat | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetJoystickVirtualTouchpad | function | Joystick.SDL_SetJoystickVirtualTouchpad | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SendJoystickVirtualSensorData | function | Joystick.SDL_SendJoystickVirtualSensorData | [Joystick](src/SdlSharp/Input/Joystick.cs) | Implemented; see managed source for ownership and lifetime contracts. |

## SDL_keyboard.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_HasKeyboard | function | Keyboard.SDL_HasKeyboard | Keyboard.HasKeyboard |  |
| SDL_GetKeyboards | function | Keyboard.SDL_GetKeyboards | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetKeyboardNameForID | function | Keyboard.SDL_GetKeyboardNameForID | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetKeyboardFocus | function | Keyboard.SDL_GetKeyboardFocus | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetKeyboardState | function | Keyboard.SDL_GetKeyboardState | Keyboard.IsKeyPressed | Per-key query; a full key-state span view is niche — IsKeyPressed covers polling |
| SDL_ResetKeyboard | function | Keyboard.SDL_ResetKeyboard | Keyboard.Reset |  |
| SDL_GetModState | function | Keyboard.SDL_GetModState | Keyboard.ModState |  |
| SDL_SetModState | function | Keyboard.SDL_SetModState | Keyboard.SetModState |  |
| SDL_GetKeyFromScancode | function | Keyboard.SDL_GetKeyFromScancode | Keyboard.GetKeyFromScancode |  |
| SDL_GetScancodeFromKey | function | Keyboard.SDL_GetScancodeFromKey | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetScancodeName | function | Keyboard.SDL_SetScancodeName | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetScancodeName | function | Keyboard.SDL_GetScancodeName | Keyboard.GetScancodeName |  |
| SDL_GetScancodeFromName | function | Keyboard.SDL_GetScancodeFromName | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetKeyName | function | Keyboard.SDL_GetKeyName | Keyboard.GetKeyName |  |
| SDL_GetKeyFromName | function | Keyboard.SDL_GetKeyFromName | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_StartTextInput | function | Keyboard.SDL_StartTextInput | Window.StartTextInput() |  |
| SDL_StartTextInputWithProperties | function | Keyboard.SDL_StartTextInputWithProperties | Window.StartTextInput(in TextInputProperties) |  |
| SDL_TextInputActive | function | Keyboard.SDL_TextInputActive | Window.IsTextInputActive |  |
| SDL_StopTextInput | function | Keyboard.SDL_StopTextInput | Window.StopTextInput |  |
| SDL_ClearComposition | function | Keyboard.SDL_ClearComposition | Window.ClearComposition |  |
| SDL_SetTextInputArea | function | Keyboard.SDL_SetTextInputArea | Window.SetTextInputArea, Window.ClearTextInputArea | Clear variant passes NULL rect |
| SDL_GetTextInputArea | function | Keyboard.SDL_GetTextInputArea | Window.GetTextInputArea |  |
| SDL_HasScreenKeyboardSupport | function | Keyboard.SDL_HasScreenKeyboardSupport | Keyboard.HasScreenKeyboardSupport |  |
| SDL_ScreenKeyboardShown | function | Keyboard.SDL_ScreenKeyboardShown | [Keyboard](src/SdlSharp/Input/Keyboard.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_KeyboardID | typedef | - | - | Internal ID type — surfaced as raw uint |
| SDL_TextInputType | enum | Keyboard.SDL_TextInputType | TextInputType | |
| SDL_Capitalization | enum | Keyboard.SDL_Capitalization | Capitalization | |
| SDL_PROP_TEXTINPUT_TYPE_NUMBER/CAPITALIZATION_NUMBER/AUTOCORRECT_BOOLEAN/MULTILINE_BOOLEAN | macro (4) | Keyboard.SDL_PROP_TEXTINPUT_* | TextInputProperties | |
| SDL_PROP_TEXTINPUT_ANDROID_INPUTTYPE_NUMBER | macro | - | - | Platform: Android-specific |

## SDL_keycode.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Keycode | typedef (Uint32) + 256 SDLK_* constants | Keycode.SDL_Keycode | Keycode | Full parity: native enum has all 256 SDLK_* values; managed `Keycode` enum covers all 256, verified by set-diff of native member names against managed cast targets |
| SDLK_EXTENDED_MASK | constant | - | - | niche: needed to classify extended keycodes |
| SDLK_SCANCODE_MASK | constant | - | - | niche: needed to test scancode-derived keycodes |
| SDL_SCANCODE_TO_KEYCODE | macro | - | - | macro; SDL_GetKeyFromScancode (SDL_keyboard.h) is the layout-aware alternative |
| SDL_Keymod | typedef (Uint16) + 18 SDL_KMOD_* flags | Keycode.SDL_Keymod | KeyModifiers | Full parity: all 18 native flags covered — 14 direct casts plus Ctrl/Shift/Alt/Gui expressed as `L*\|R*` composites (matching the header's own `SDL_KMOD_CTRL = SDL_KMOD_LCTRL\|SDL_KMOD_RCTRL` definition); includes Level5 |

## SDL_loadso.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SharedObject | struct | - | - | .NET has NativeLibrary / DllImport |
| SDL_LoadObject | function | - | - | NativeLibrary. |
| SDL_LoadFunction | function | - | - | NativeLibrary. |
| SDL_UnloadObject | function | - | - | NativeLibrary. |

## SDL_locale.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Locale | struct | Locale.SDL_Locale | LocaleInfo | |
| SDL_GetPreferredLocales | function | Locale.SDL_GetPreferredLocales | LocaleInfo.GetPreferred |  |

## SDL_log.h ✅

The printf-style emit family is a documented skip (see Native/Log.cs): C varargs
are not portably callable through fixed-signature P/Invoke — on Apple arm64
variadic arguments pass on the stack while fixed-signature P/Invoke passes
registers (verified experimentally: SDL received garbage bytes). Use .NET
logging, and bridge SDL's own output via SdlLog.SetOutputFunction.

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_LogCategory | enum | Log.SDL_LogCategory | LogCategory | |
| SDL_LogPriority | enum | Log.SDL_LogPriority | LogPriority | |
| SDL_SetLogPriorities | function | Log.SDL_SetLogPriorities | SdlLog.SetAllPriorities |  |
| SDL_SetLogPriority | function | Log.SDL_SetLogPriority | SdlLog.SetPriority |  |
| SDL_GetLogPriority | function | Log.SDL_GetLogPriority | SdlLog.GetPriority |  |
| SDL_ResetLogPriorities | function | Log.SDL_ResetLogPriorities | SdlLog.ResetPriorities |  |
| SDL_SetLogPriorityPrefix | function | Log.SDL_SetLogPriorityPrefix | SdlLog.SetPriorityPrefix |  |
| SDL_LogOutputFunction | callback | Log.SDL_SetLogOutputFunction (delegate* param) | SdlLog.SetOutputFunction (Action delegate) | |
| SDL_SetLogOutputFunction | function | Log.SDL_SetLogOutputFunction | SdlLog.SetOutputFunction |  |
| SDL_GetLogOutputFunction | function | Log.SDL_GetLogOutputFunction | - | Inspect the installed native log callback and userdata |
| SDL_GetDefaultLogOutputFunction | function | Log.SDL_GetDefaultLogOutputFunction | [SdlLog](src/SdlSharp/SdlLog.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Log | function | - | - | Variadic: documented skip (varargs ABI — see header note and Native/Log.cs) |
| SDL_LogTrace | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogVerbose | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogDebug | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogInfo | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogWarn | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogError | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogCritical | function | - | - | Variadic: documented skip (varargs ABI) |
| SDL_LogMessage | function | - | - | Variadic: documented skip — even a fixed "%s" call is not portable (Apple arm64 passes variadic args on the stack, P/Invoke passes registers; verified garbage bytes), so SdlLog has no emit methods |
| SDL_LogMessageV | function | - | - | Variadic: va_list variant, not callable from C# |

## SDL_main.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_main_func | typedef | - | - | Entry point: only used by SDL_RunApp; C# runtime owns main() |
| SDL_main | function | - | - | Entry point: app-supplied main() prototype; C# runtime owns main() |
| SDL_SetMainReady | function | - | - | Entry point: SDL_MAIN_HANDLED handshake; C# runtime owns main() |
| SDL_RunApp | function | - | - | Entry point: platform main() shim; C# runtime owns main() |
| SDL_EnterAppMainCallbacks | function | - | - | App callbacks model: C# runtime owns main() |
| SDL_AppInit / SDL_AppIterate / SDL_AppEvent / SDL_AppQuit | prototype (4) | - | - | App callbacks model: app-defined, not SDL exports — skip documented in Native/Init.cs |
| SDL_RegisterApp | function | - | - | Platform: Windows-specific |
| SDL_UnregisterApp | function | - | - | Platform: Windows-specific |
| SDL_GDKSuspendComplete | function | - | - | Platform: Xbox GDK only |

## SDL_messagebox.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_MessageBoxFlags | typedef | MessageBox.SDL_MessageBoxFlags | MessageBoxType | Managed enum exposes dialog-type bits only |
| SDL_MESSAGEBOX_ERROR | enum value | MessageBox.SDL_MessageBoxFlags.SDL_MESSAGEBOX_ERROR | MessageBoxType.Error | |
| SDL_MESSAGEBOX_WARNING | enum value | MessageBox.SDL_MessageBoxFlags.SDL_MESSAGEBOX_WARNING | MessageBoxType.Warning | |
| SDL_MESSAGEBOX_INFORMATION | enum value | MessageBox.SDL_MessageBoxFlags.SDL_MESSAGEBOX_INFORMATION | MessageBoxType.Information | |
| SDL_MESSAGEBOX_BUTTONS_LEFT_TO_RIGHT | enum value | MessageBox.SDL_MessageBoxFlags.SDL_MESSAGEBOX_BUTTONS_LEFT_TO_RIGHT | - | niche: explicit layout-order override — MessageBox.Show lays buttons out in array order |
| SDL_MESSAGEBOX_BUTTONS_RIGHT_TO_LEFT | enum value | MessageBox.SDL_MessageBoxFlags.SDL_MESSAGEBOX_BUTTONS_RIGHT_TO_LEFT | - | niche: explicit layout-order override — MessageBox.Show lays buttons out in array order |
| SDL_ShowSimpleMessageBox | function | MessageBox.SDL_ShowSimpleMessageBox | MessageBox.Show |  |
| SDL_ShowMessageBox | function | MessageBox.SDL_ShowMessageBox | MessageBox.Show (multi-button overload) | Returns the pressed MessageBoxButton.Id |
| SDL_MessageBoxButtonFlags | typedef | - | MessageBoxButton.IsReturnDefault/IsEscapeDefault | Surfaced as bools on MessageBoxButton |
| SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT | macro | MessageBox.SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT | MessageBoxButton.IsReturnDefault | |
| SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT | macro | MessageBox.SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT | MessageBoxButton.IsEscapeDefault | |
| SDL_MessageBoxButtonData | struct | MessageBox.SDL_MessageBoxButtonData | MessageBoxButton | |
| SDL_MessageBoxColor | struct | MessageBox.SDL_MessageBoxColor | - | Converted from Color inside MessageBox.Show |
| SDL_MessageBoxColorType | enum | - | - | Not bound — the native SDL_MessageBoxColorScheme uses named fields instead of the enum-indexed array |
| SDL_MessageBoxColorScheme | struct | MessageBox.SDL_MessageBoxColorScheme | MessageBoxColorScheme | |
| SDL_MessageBoxData | struct | MessageBox.SDL_MessageBoxData | - | Assembled internally by MessageBox.Show |

## SDL_metal.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_MetalView | typedef | - | - | Platform: Metal-specific (macOS/iOS) |
| SDL_Metal_CreateView | function | Metal.SDL_Metal_CreateView | [MetalView](src/SdlSharp/Graphics/MetalView.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Metal_DestroyView | function | Metal.SDL_Metal_DestroyView | [MetalView](src/SdlSharp/Graphics/MetalView.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Metal_GetLayer | function | Metal.SDL_Metal_GetLayer | [MetalView](src/SdlSharp/Graphics/MetalView.cs) | Implemented; see managed source for ownership and lifetime contracts. |

## SDL_misc.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_OpenURL | function | Misc.SDL_OpenURL | SystemInfo.OpenUrl |  |

## SDL_mouse.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_MouseID | typedef | - | - | Surfaced as raw `uint` in bindings |
| SDL_Cursor | struct | Mouse.SDL_Cursor | Cursor | |
| SDL_SystemCursor | enum | Mouse.SDL_SystemCursor | SystemCursor | |
| SDL_MouseWheelDirection | enum | Mouse.SDL_MouseWheelDirection | MouseWheelDirection | |
| SDL_CursorFrameInfo | struct | - | - | Niche: animated cursors only (SDL 3.4) |
| SDL_MouseButtonFlags | typedef | - | - | Surfaced as raw `uint` bitmask |
| SDL_MouseMotionTransformCallback | callback | - | - | Niche: only used by SDL_SetRelativeMouseTransform |
| SDL_BUTTON_LEFT | macro | Mouse.SDL_BUTTON_LEFT | MouseButton.Left | |
| SDL_BUTTON_MIDDLE | macro | Mouse.SDL_BUTTON_MIDDLE | MouseButton.Middle | |
| SDL_BUTTON_RIGHT | macro | Mouse.SDL_BUTTON_RIGHT | MouseButton.Right | |
| SDL_BUTTON_X1 | macro | Mouse.SDL_BUTTON_X1 | MouseButton.X1 | |
| SDL_BUTTON_X2 | macro | Mouse.SDL_BUTTON_X2 | MouseButton.X2 | |
| SDL_BUTTON_MASK | macro | - | Mouse.IsButtonPressed | Macro; mask math reimplemented |
| SDL_BUTTON_LMASK/MMASK/RMASK/X1MASK/X2MASK | macro (5) | - | - | Macro; use Mouse.IsButtonPressed |
| SDL_HasMouse | function | Mouse.SDL_HasMouse | Mouse.HasMouse |  |
| SDL_GetMice | function | Mouse.SDL_GetMice | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetMouseNameForID | function | Mouse.SDL_GetMouseNameForID | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetMouseFocus | function | Mouse.SDL_GetMouseFocus | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetMouseState | function | Mouse.SDL_GetMouseState | Mouse.GetState |  |
| SDL_GetGlobalMouseState | function | Mouse.SDL_GetGlobalMouseState | Mouse.GetGlobalState |  |
| SDL_GetRelativeMouseState | function | Mouse.SDL_GetRelativeMouseState | Mouse.GetRelativeState |  |
| SDL_WarpMouseInWindow | function | Mouse.SDL_WarpMouseInWindow | Mouse.WarpInWindow |  |
| SDL_WarpMouseGlobal | function | Mouse.SDL_WarpMouseGlobal | Mouse.WarpGlobal |  |
| SDL_SetWindowRelativeMouseMode | function | Mouse.SDL_SetWindowRelativeMouseMode | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetWindowRelativeMouseMode | function | Mouse.SDL_GetWindowRelativeMouseMode | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_CaptureMouse | function | Mouse.SDL_CaptureMouse | Mouse.Capture |  |
| SDL_CreateColorCursor | function | Mouse.SDL_CreateColorCursor | Cursor.CreateColor |  |
| SDL_CreateSystemCursor | function | Mouse.SDL_CreateSystemCursor | Cursor.CreateSystem |  |
| SDL_SetCursor | function | Mouse.SDL_SetCursor | Cursor.Current (setter) |  |
| SDL_GetCursor | function | Mouse.SDL_GetCursor | Cursor.Current (getter) |  |
| SDL_GetDefaultCursor | function | Mouse.SDL_GetDefaultCursor | Cursor.Default |  |
| SDL_DestroyCursor | function | Mouse.SDL_DestroyCursor | Cursor.Dispose |  |
| SDL_ShowCursor | function | Mouse.SDL_ShowCursor | Mouse.ShowCursor |  |
| SDL_HideCursor | function | Mouse.SDL_HideCursor | Mouse.HideCursor |  |
| SDL_CursorVisible | function | Mouse.SDL_CursorVisible | Mouse.IsCursorVisible |  |
| SDL_SetRelativeMouseTransform | function | Mouse.SDL_SetRelativeMouseTransform | [Mouse](src/SdlSharp/Input/Mouse.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_CreateCursor | function | Mouse.SDL_CreateCursor | [Cursor](src/SdlSharp/Input/Cursor.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_CreateAnimatedCursor | function | Mouse.SDL_CreateAnimatedCursor | [Cursor](src/SdlSharp/Input/Cursor.cs) | Implemented; see managed source for ownership and lifetime contracts. |

## SDL_mutex.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_CAPABILITY … SDL_NO_THREAD_SAFETY_ANALYSIS (21 thread-safety annotation macros) | macro | - | - | macro — Clang thread-safety analysis annotations, no-op in C# |
| SDL_Mutex | struct | - | - | .NET has System.Threading.Mutex / lock |
| SDL_CreateMutex | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_LockMutex | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_TryLockMutex | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_UnlockMutex | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_DestroyMutex | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_RWLock | struct | - | - | .NET has ReaderWriterLockSlim |
| SDL_CreateRWLock | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_LockRWLockForReading | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_LockRWLockForWriting | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_TryLockRWLockForReading | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_TryLockRWLockForWriting | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_UnlockRWLock | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_DestroyRWLock | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_Semaphore | struct | - | - | .NET has SemaphoreSlim |
| SDL_CreateSemaphore | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_DestroySemaphore | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_WaitSemaphore | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_TryWaitSemaphore | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_WaitSemaphoreTimeout | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_SignalSemaphore | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_GetSemaphoreValue | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_Condition | struct | - | - | .NET has Monitor.Wait/Pulse |
| SDL_CreateCondition | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_DestroyCondition | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_SignalCondition | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_BroadcastCondition | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_WaitCondition | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_WaitConditionTimeout | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_InitStatus | enum | - | - | .NET has Lazy&lt;T&gt; / LazyInitializer |
| SDL_InitState | struct | - | - | .NET has Lazy&lt;T&gt; / LazyInitializer |
| SDL_ShouldInit | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_ShouldQuit | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |
| SDL_SetInitialized | function | - | - | Monitor/ReaderWriterLockSlim/SemaphoreSlim/Lazy<T>. |

## SDL_pen.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_PenID | typedef | - | - | Internal ID type — passed as raw uint |
| SDL_PenAxis | enum | Pen.SDL_PenAxis | PenAxis | |
| SDL_PenDeviceType | enum | Pen.SDL_PenDeviceType | PenDeviceType | |
| SDL_PenInputFlags | typedef | - | PenInput | Raw uint constants natively |
| SDL_PEN_INPUT_* | macro (8) | Pen.SDL_PEN_INPUT_* | PenInput | |
| SDL_PEN_MOUSEID | macro | Mouse.SDL_PEN_MOUSEID | - | niche: sentinel ID for pen-simulated mouse events; bound natively (Mouse native class) |
| SDL_PEN_TOUCHID | macro | Pen.SDL_PEN_TOUCHID | - | niche: sentinel ID for pen-simulated touch events; bound natively |
| SDL_GetPenDeviceType | function | Pen.SDL_GetPenDeviceType | PenDevice.GetType |  |

## SDL_pixels.h ✅

Pixel format and colorspace enum values omitted — all wrapped 1:1 between native (`Pixels.SDL_PixelFormat.*`) and managed (`PixelFormat.*` / `Colorspace.*`).

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_PixelFormat | enum | Pixels.SDL_PixelFormat | PixelFormat | |
| SDL_Colorspace | enum | Pixels.SDL_Colorspace | Colorspace | |
| SDL_Color | struct | Pixels.SDL_Color | Color | |
| SDL_FColor | struct | Pixels.SDL_FColor | FColor | |
| SDL_Palette | struct | Pixels.SDL_Palette | Palette | |
| SDL_PixelFormatDetails | struct | Pixels.SDL_PixelFormatDetails | PixelFormatDetails | |
| SDL_ALPHA_OPAQUE | constant | Pixels.SDL_ALPHA_OPAQUE | Color.Opaque | |
| SDL_ALPHA_OPAQUE_FLOAT | constant | Pixels.SDL_ALPHA_OPAQUE_FLOAT | FColor.Opaque | |
| SDL_ALPHA_TRANSPARENT | constant | Pixels.SDL_ALPHA_TRANSPARENT | Color.TransparentAlpha | |
| SDL_ALPHA_TRANSPARENT_FLOAT | constant | Pixels.SDL_ALPHA_TRANSPARENT_FLOAT | FColor.Transparent | |
| SDL_PixelType | enum | - | - | Internal: only used to compose pixel format values |
| SDL_BitmapOrder | enum | - | - | Internal: only used to compose pixel format values |
| SDL_PackedOrder | enum | - | - | Internal: only used to compose pixel format values |
| SDL_ArrayOrder | enum | - | - | Internal: only used to compose pixel format values |
| SDL_PackedLayout | enum | - | - | Internal: only used to compose pixel format values |
| SDL_ColorType | enum | - | - | Internal: only used to compose colorspace values |
| SDL_ColorRange | enum | - | - | Internal: only used to compose colorspace values |
| SDL_ColorPrimaries | enum | - | - | Internal: only used to compose colorspace values |
| SDL_TransferCharacteristics | enum | - | - | Internal: only used to compose colorspace values |
| SDL_MatrixCoefficients | enum | - | - | Internal: only used to compose colorspace values |
| SDL_ChromaLocation | enum | - | - | Internal: only used to compose colorspace values |
| SDL_DEFINE_PIXELFOURCC | macro | - | - | macro — pixel-format composition; named SDL_PixelFormat values cover all practical use |
| SDL_DEFINE_PIXELFORMAT | macro | - | - | macro — pixel-format composition; named SDL_PixelFormat values cover all practical use |
| SDL_PIXELFLAG / SDL_PIXELTYPE / SDL_PIXELORDER / SDL_PIXELLAYOUT | macro (4) | - | - | macro — pixel-format bit decomposition |
| SDL_BITSPERPIXEL / SDL_BYTESPERPIXEL | macro (2) | - | - | macro — use PixelFormatDetails.Get(format).BitsPerPixel/BytesPerPixel |
| SDL_ISPIXELFORMAT_* | macro (7) | - | - | macro — format classification bit tests (INDEXED/PACKED/ARRAY/10BIT/FLOAT/ALPHA/FOURCC) |
| SDL_DEFINE_COLORSPACE | macro | - | - | macro — colorspace composition; named SDL_Colorspace values cover all practical use |
| SDL_COLORSPACETYPE / SDL_COLORSPACERANGE / SDL_COLORSPACECHROMA / SDL_COLORSPACEPRIMARIES / SDL_COLORSPACETRANSFER / SDL_COLORSPACEMATRIX | macro (6) | - | - | macro — colorspace bit decomposition |
| SDL_ISCOLORSPACE_* | macro (5) | - | - | macro — colorspace classification bit tests (MATRIX_BT601/MATRIX_BT709/MATRIX_BT2020_NCL/LIMITED_RANGE/FULL_RANGE) |
| SDL_GetPixelFormatName | function | Pixels.SDL_GetPixelFormatName | PixelFormatExtensions.GetName |  |
| SDL_GetMasksForPixelFormat | function | Pixels.SDL_GetMasksForPixelFormat | PixelFormatExtensions.GetMasks |  |
| SDL_GetPixelFormatForMasks | function | Pixels.SDL_GetPixelFormatForMasks | PixelFormatExtensions.FromMasks |  |
| SDL_GetPixelFormatDetails | function | Pixels.SDL_GetPixelFormatDetails | PixelFormatDetails.Get |  |
| SDL_CreatePalette | function | Pixels.SDL_CreatePalette | Palette (constructor) |  |
| SDL_SetPaletteColors | function | Pixels.SDL_SetPaletteColors | Palette.SetColors |  |
| SDL_DestroyPalette | function | Pixels.SDL_DestroyPalette | Palette.Dispose |  |
| SDL_MapRGB | function | Pixels.SDL_MapRGB | PixelFormatDetails.MapRgb |  |
| SDL_MapRGBA | function | Pixels.SDL_MapRGBA | PixelFormatDetails.MapRgba |  |
| SDL_GetRGB | function | Pixels.SDL_GetRGB | PixelFormatDetails.GetRgb |  |
| SDL_GetRGBA | function | Pixels.SDL_GetRGBA | PixelFormatDetails.GetRgba |  |

## SDL_platform.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_GetPlatform | function | - | - | RuntimeInformation. |

## SDL_power.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_PowerState | enum | Events.SDL_PowerState | PowerState | |
| SDL_GetPowerInfo | function | Power.SDL_GetPowerInfo | PowerInfo.Get |  |

## SDL_process.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Process | struct | - | - | .NET has System.Diagnostics.Process |
| SDL_ProcessIO | enum | - | - | .NET has Process.StandardOutput etc. |
| SDL_CreateProcess | function | - | - | System.Diagnostics.Process. |
| SDL_CreateProcessWithProperties | function | - | - | System.Diagnostics.Process. |
| SDL_PROP_PROCESS_CREATE_* | macro (12) | - | - | .NET has ProcessStartInfo |
| SDL_GetProcessProperties | function | - | - | System.Diagnostics.Process. |
| SDL_PROP_PROCESS_* | macro (5) | - | - | .NET has Process properties |
| SDL_ReadProcess | function | - | - | System.Diagnostics.Process. |
| SDL_GetProcessInput | function | - | - | System.Diagnostics.Process. |
| SDL_GetProcessOutput | function | - | - | System.Diagnostics.Process. |
| SDL_KillProcess | function | - | - | System.Diagnostics.Process. |
| SDL_WaitProcess | function | - | - | System.Diagnostics.Process. |
| SDL_DestroyProcess | function | - | - | System.Diagnostics.Process. |

## SDL_properties.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_PropertyType | enum | Properties.SDL_PropertyType | PropertyType | |
| SDL_PropertiesID | typedef | Properties.SDL_PropertiesID | - | Internal ID type |
| SDL_PROP_NAME_STRING | macro | Properties.SDL_PROP_NAME_STRING | - | Property string constant |
| SDL_GetGlobalProperties | function | Properties.SDL_GetGlobalProperties | PropertyGroup.Global |  |
| SDL_CreateProperties | function | Properties.SDL_CreateProperties | PropertyGroup (constructor) |  |
| SDL_CopyProperties | function | Properties.SDL_CopyProperties | PropertyGroup.CopyTo |  |
| SDL_LockProperties | function | Properties.SDL_LockProperties | PropertyGroup.Lock |  |
| SDL_UnlockProperties | function | Properties.SDL_UnlockProperties | PropertyGroup.Unlock |  |
| SDL_CleanupPropertyCallback | callback | - | - | niche — only used by SDL_SetPointerPropertyWithCleanup, which is skipped |
| SDL_SetPointerPropertyWithCleanup | function | Properties.SDL_SetPointerPropertyWithCleanup | [PropertyGroup](src/SdlSharp/PropertyGroup.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetPointerProperty | function | Properties.SDL_SetPointerProperty | PropertyGroup.SetPointer |  |
| SDL_SetStringProperty | function | Properties.SDL_SetStringProperty | PropertyGroup.SetString |  |
| SDL_SetNumberProperty | function | Properties.SDL_SetNumberProperty | PropertyGroup.SetNumber |  |
| SDL_SetFloatProperty | function | Properties.SDL_SetFloatProperty | PropertyGroup.SetFloat |  |
| SDL_SetBooleanProperty | function | Properties.SDL_SetBooleanProperty | PropertyGroup.SetBoolean |  |
| SDL_HasProperty | function | Properties.SDL_HasProperty | PropertyGroup.Has |  |
| SDL_GetPropertyType | function | Properties.SDL_GetPropertyType | PropertyGroup.GetPropertyType |  |
| SDL_GetPointerProperty | function | Properties.SDL_GetPointerProperty | PropertyGroup.GetPointer |  |
| SDL_GetStringProperty | function | Properties.SDL_GetStringProperty | PropertyGroup.GetString |  |
| SDL_GetNumberProperty | function | Properties.SDL_GetNumberProperty | PropertyGroup.GetNumber |  |
| SDL_GetFloatProperty | function | Properties.SDL_GetFloatProperty | PropertyGroup.GetFloat |  |
| SDL_GetBooleanProperty | function | Properties.SDL_GetBooleanProperty | PropertyGroup.GetBoolean |  |
| SDL_ClearProperty | function | Properties.SDL_ClearProperty | PropertyGroup.Clear |  |
| SDL_EnumeratePropertiesCallback | callback | Properties.SDL_EnumerateProperties (unmanaged function pointer parameter) | PropertyGroup.GetNames | Bound inline as `delegate* unmanaged[Cdecl]` in the native signature |
| SDL_EnumerateProperties | function | Properties.SDL_EnumerateProperties | PropertyGroup.GetNames |  |
| SDL_DestroyProperties | function | Properties.SDL_DestroyProperties | PropertyGroup.Dispose |  |

## SDL_rect.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Point | struct | Rect.SDL_Point | Point | |
| SDL_FPoint | struct | Rect.SDL_FPoint | FPoint | |
| SDL_Rect | struct | Rect.SDL_Rect | Rectangle | |
| SDL_FRect | struct | Rect.SDL_FRect | FRectangle | |
| SDL_HasRectIntersection | function | Rect.SDL_HasRectIntersection | Rectangle.IntersectsWith |  |
| SDL_GetRectIntersection | function | Rect.SDL_GetRectIntersection | Rectangle.Intersect |  |
| SDL_GetRectUnion | function | Rect.SDL_GetRectUnion | Rectangle.Union |  |
| SDL_GetRectEnclosingPoints | function | Rect.SDL_GetRectEnclosingPoints | Rectangle.EnclosePoints |  |
| SDL_GetRectAndLineIntersection | function | Rect.SDL_GetRectAndLineIntersection | Rectangle.ClipLine |  |
| SDL_HasRectIntersectionFloat | function | Rect.SDL_HasRectIntersectionFloat | FRectangle.IntersectsWith |  |
| SDL_GetRectIntersectionFloat | function | Rect.SDL_GetRectIntersectionFloat | FRectangle.Intersect |  |
| SDL_GetRectUnionFloat | function | Rect.SDL_GetRectUnionFloat | FRectangle.Union |  |
| SDL_GetRectEnclosingPointsFloat | function | Rect.SDL_GetRectEnclosingPointsFloat | FRectangle.EnclosePoints |  |
| SDL_GetRectAndLineIntersectionFloat | function | Rect.SDL_GetRectAndLineIntersectionFloat | FRectangle.ClipLine |  |
| SDL_RectToFRect | function | - | Rectangle.ToFloat | Inline: reimplemented in C# |
| SDL_PointInRect | function | - | Rectangle.Contains | Inline: reimplemented in C# |
| SDL_RectEmpty | function | - | Rectangle.IsEmpty | Inline: reimplemented in C# |
| SDL_RectsEqual | function | - | - | Inline: C# record struct equality |
| SDL_PointInRectFloat | function | - | FRectangle.Contains | Inline: reimplemented in C# |
| SDL_RectEmptyFloat | function | - | FRectangle.IsEmpty | Inline: reimplemented in C# |
| SDL_RectsEqualFloat | function | - | - | Inline: C# record struct equality |
| SDL_RectsEqualEpsilon | function | - | FRectangle.Equals | Inline: reimplemented in C# |

## SDL_render.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SOFTWARE_RENDERER | macro | Render.SDL_SOFTWARE_RENDERER | Renderer.SoftwareRenderer | String constant |
| SDL_GPU_RENDERER | macro | Render.SDL_GPU_RENDERER | Renderer.GpuRenderer | String constant |
| SDL_Renderer | opaque | Render.SDL_Renderer | Renderer | |
| SDL_Texture | struct | Render.SDL_Texture | Texture | |
| SDL_Vertex | struct | Render.SDL_Vertex | Vertex | |
| SDL_TextureAccess | enum | Render.SDL_TextureAccess | TextureAccess | |
| SDL_TextureAddressMode | enum | Render.SDL_TextureAddressMode | TextureAddressMode | |
| SDL_RendererLogicalPresentation | enum | Render.SDL_RendererLogicalPresentation | LogicalPresentation | |
| SDL_GetNumRenderDrivers | function | Render.SDL_GetNumRenderDrivers | Renderer.NumDrivers |  |
| SDL_GetRenderDriver | function | Render.SDL_GetRenderDriver | Renderer.GetDriver |  |
| SDL_CreateRenderer | function | Render.SDL_CreateRenderer | Renderer.Create |  |
| SDL_CreateRendererWithProperties | function | Render.SDL_CreateRendererWithProperties | Renderer.Create |  |
| SDL_PROP_RENDERER_CREATE_* | macro (15) | Render.SDL_PROP_RENDERER_CREATE_* | Renderer.PropCreate* | 15/15 exposed managed |
| SDL_CreateWindowAndRenderer | function | Render.SDL_CreateWindowAndRenderer | Renderer.CreateWindowAndRenderer |  |
| SDL_CreateGPURenderer | function | Render.SDL_CreateGPURenderer | Renderer.CreateGpu |  |
| SDL_GetGPURendererDevice | function | Render.SDL_GetGPURendererDevice | Renderer.GetGpuDevice | Non-owning GpuDevice |
| SDL_CreateSoftwareRenderer | function | Render.SDL_CreateSoftwareRenderer | Renderer.CreateSoftware |  |
| SDL_GetRenderer | function | Render.SDL_GetRenderer | Renderer.FromWindow |  |
| SDL_GetRenderWindow | function | Render.SDL_GetRenderWindow | Renderer.Window |  |
| SDL_GetRendererName | function | Render.SDL_GetRendererName | Renderer.Name |  |
| SDL_GetRendererProperties | function | Render.SDL_GetRendererProperties | Renderer.Properties |  |
| SDL_PROP_RENDERER_* | macro (25) | Render.SDL_PROP_RENDERER_* | Renderer.Prop* | 25/25 exposed managed (property names are string keys; D3D/Vulkan/GPU interop values remain platform-typed at the point of use through PropertyGroup) |
| SDL_GetRenderOutputSize | function | Render.SDL_GetRenderOutputSize | Renderer.OutputSize |  |
| SDL_GetCurrentRenderOutputSize | function | Render.SDL_GetCurrentRenderOutputSize | Renderer.CurrentOutputSize |  |
| SDL_CreateTexture | function | Render.SDL_CreateTexture | Renderer.CreateTexture |  |
| SDL_CreateTextureFromSurface | function | Render.SDL_CreateTextureFromSurface | Renderer.CreateTextureFromSurface |  |
| SDL_CreateTextureWithProperties | function | Render.SDL_CreateTextureWithProperties | Renderer.CreateTexture(PropertyGroup) |  |
| SDL_PROP_TEXTURE_CREATE_* | macro (29) | Render.SDL_PROP_TEXTURE_CREATE_* | Texture.PropCreate* | 29/29 exposed managed (header prose also mentions three GPU_TEXTURE_U/V/UV_NUMBER names with no corresponding #define — upstream doc artifact; the real defines are the _POINTER variants, all bound) |
| SDL_DestroyTexture | function | Render.SDL_DestroyTexture | Texture.Dispose |  |
| SDL_GetTextureSize | function | Render.SDL_GetTextureSize | Texture.Size |  |
| SDL_GetTextureProperties | function | Render.SDL_GetTextureProperties | Texture.Properties |  |
| SDL_PROP_TEXTURE_* | macro (30) | Render.SDL_PROP_TEXTURE_* | Texture.Prop* | 30/30 exposed managed |
| SDL_GetRendererFromTexture | function | Render.SDL_GetRendererFromTexture | Texture.GetRenderer | Non-owning Renderer |
| SDL_SetTexturePalette | function | Render.SDL_SetTexturePalette | Texture.Palette (set) |  |
| SDL_GetTexturePalette | function | Render.SDL_GetTexturePalette | Texture.Palette (get) |  |
| SDL_SetTextureColorMod | function | Render.SDL_SetTextureColorMod | Texture.ColorMod |  |
| SDL_GetTextureColorMod | function | Render.SDL_GetTextureColorMod | Texture.ColorMod |  |
| SDL_SetTextureColorModFloat | function | Render.SDL_SetTextureColorModFloat | Texture.ColorModFloat (set) |  |
| SDL_GetTextureColorModFloat | function | Render.SDL_GetTextureColorModFloat | Texture.ColorModFloat (get) |  |
| SDL_SetTextureAlphaMod | function | Render.SDL_SetTextureAlphaMod | Texture.AlphaMod |  |
| SDL_GetTextureAlphaMod | function | Render.SDL_GetTextureAlphaMod | Texture.AlphaMod |  |
| SDL_SetTextureAlphaModFloat | function | Render.SDL_SetTextureAlphaModFloat | Texture.AlphaModFloat (set) |  |
| SDL_GetTextureAlphaModFloat | function | Render.SDL_GetTextureAlphaModFloat | Texture.AlphaModFloat (get) |  |
| SDL_SetTextureBlendMode | function | Render.SDL_SetTextureBlendMode | Texture.BlendMode |  |
| SDL_GetTextureBlendMode | function | Render.SDL_GetTextureBlendMode | Texture.BlendMode |  |
| SDL_SetTextureScaleMode | function | Render.SDL_SetTextureScaleMode | Texture.ScaleMode |  |
| SDL_GetTextureScaleMode | function | Render.SDL_GetTextureScaleMode | Texture.ScaleMode |  |
| SDL_UpdateTexture | function | Render.SDL_UpdateTexture | Texture.Update |  |
| SDL_LockTexture | function | Render.SDL_LockTexture | Texture.Lock |  |
| SDL_UnlockTexture | function | Render.SDL_UnlockTexture | Texture.Unlock |  |
| SDL_UpdateYUVTexture | function | Render.SDL_UpdateYUVTexture | Texture.UpdateYuv |  |
| SDL_UpdateNVTexture | function | Render.SDL_UpdateNVTexture | Texture.UpdateNv |  |
| SDL_LockTextureToSurface | function | Render.SDL_LockTextureToSurface | Texture.LockToSurface | Non-owning Surface, freed by UnlockTexture |
| SDL_SetRenderTarget | function | Render.SDL_SetRenderTarget | Renderer.Target |  |
| SDL_GetRenderTarget | function | Render.SDL_GetRenderTarget | Renderer.Target |  |
| SDL_SetRenderLogicalPresentation | function | Render.SDL_SetRenderLogicalPresentation | Renderer.SetLogicalPresentation |  |
| SDL_GetRenderLogicalPresentation | function | Render.SDL_GetRenderLogicalPresentation | Renderer.GetLogicalPresentation |  |
| SDL_GetRenderLogicalPresentationRect | function | Render.SDL_GetRenderLogicalPresentationRect | Renderer.GetLogicalPresentationRect |  |
| SDL_SetRenderViewport | function | Render.SDL_SetRenderViewport | Renderer.Viewport |  |
| SDL_GetRenderViewport | function | Render.SDL_GetRenderViewport | Renderer.Viewport |  |
| SDL_RenderViewportSet | function | Render.SDL_RenderViewportSet | Renderer.IsViewportSet |  |
| SDL_GetRenderSafeArea | function | Render.SDL_GetRenderSafeArea | Renderer.GetSafeArea |  |
| SDL_SetRenderClipRect | function | Render.SDL_SetRenderClipRect | Renderer.ClipRect |  |
| SDL_GetRenderClipRect | function | Render.SDL_GetRenderClipRect | Renderer.ClipRect |  |
| SDL_RenderClipEnabled | function | Render.SDL_RenderClipEnabled | Renderer.ClipEnabled |  |
| SDL_SetRenderScale | function | Render.SDL_SetRenderScale | Renderer.Scale |  |
| SDL_GetRenderScale | function | Render.SDL_GetRenderScale | Renderer.Scale |  |
| SDL_SetRenderDrawColor | function | Render.SDL_SetRenderDrawColor | Renderer.DrawColor |  |
| SDL_SetRenderDrawColorFloat | function | Render.SDL_SetRenderDrawColorFloat | Renderer.DrawColorFloat |  |
| SDL_GetRenderDrawColor | function | Render.SDL_GetRenderDrawColor | Renderer.DrawColor |  |
| SDL_GetRenderDrawColorFloat | function | Render.SDL_GetRenderDrawColorFloat | Renderer.DrawColorFloat |  |
| SDL_SetRenderColorScale | function | Render.SDL_SetRenderColorScale | Renderer.ColorScale (set) |  |
| SDL_GetRenderColorScale | function | Render.SDL_GetRenderColorScale | Renderer.ColorScale (get) |  |
| SDL_SetRenderDrawBlendMode | function | Render.SDL_SetRenderDrawBlendMode | Renderer.DrawBlendMode |  |
| SDL_GetRenderDrawBlendMode | function | Render.SDL_GetRenderDrawBlendMode | Renderer.DrawBlendMode |  |
| SDL_RenderClear | function | Render.SDL_RenderClear | Renderer.Clear |  |
| SDL_RenderPoint | function | Render.SDL_RenderPoint | Renderer.DrawPoint |  |
| SDL_RenderPoints | function | Render.SDL_RenderPoints | Renderer.DrawPoints |  |
| SDL_RenderLine | function | Render.SDL_RenderLine | Renderer.DrawLine |  |
| SDL_RenderLines | function | Render.SDL_RenderLines | Renderer.DrawLines |  |
| SDL_RenderRect | function | Render.SDL_RenderRect | Renderer.DrawRect |  |
| SDL_RenderRects | function | Render.SDL_RenderRects | Renderer.DrawRects |  |
| SDL_RenderFillRect | function | Render.SDL_RenderFillRect | Renderer.FillRect |  |
| SDL_RenderFillRects | function | Render.SDL_RenderFillRects | Renderer.FillRects |  |
| SDL_RenderTexture | function | Render.SDL_RenderTexture | Renderer.RenderTexture |  |
| SDL_RenderTextureRotated | function | Render.SDL_RenderTextureRotated | Renderer.RenderTextureRotated |  |
| SDL_RenderTextureAffine | function | Render.SDL_RenderTextureAffine | Renderer.RenderTextureAffine |  |
| SDL_RenderTextureTiled | function | Render.SDL_RenderTextureTiled | Renderer.RenderTextureTiled |  |
| SDL_RenderTexture9Grid | function | Render.SDL_RenderTexture9Grid | Renderer.RenderTexture9Grid |  |
| SDL_RenderTexture9GridTiled | function | Render.SDL_RenderTexture9GridTiled | Renderer.RenderTexture9GridTiled | New in SDL 3.4.0 |
| SDL_RenderGeometry | function | Render.SDL_RenderGeometry | Renderer.RenderGeometry |  |
| SDL_RenderGeometryRaw | function | Render.SDL_RenderGeometryRaw | Renderer.GeometryRaw | int-index overload; spans pinned with fixed |
| SDL_RenderReadPixels | function | Render.SDL_RenderReadPixels | Renderer.ReadPixels |  |
| SDL_RenderPresent | function | Render.SDL_RenderPresent | Renderer.Present |  |
| SDL_FlushRenderer | function | Render.SDL_FlushRenderer | Renderer.Flush |  |
| SDL_RenderCoordinatesFromWindow | function | Render.SDL_RenderCoordinatesFromWindow | Renderer.CoordinatesFromWindow |  |
| SDL_RenderCoordinatesToWindow | function | Render.SDL_RenderCoordinatesToWindow | Renderer.CoordinatesToWindow |  |
| SDL_ConvertEventToRenderCoordinates | function | Render.SDL_ConvertEventToRenderCoordinates | Renderer.ConvertEventToRenderCoordinates | Mutates the event in place; valid only during a RawEventFilter callback |
| SDL_SetRenderVSync | function | Render.SDL_SetRenderVSync | Renderer.VSync |  |
| SDL_GetRenderVSync | function | Render.SDL_GetRenderVSync | Renderer.VSync |  |
| SDL_RENDERER_VSYNC_DISABLED | macro | - | - | Niche: named constant for Renderer.VSync; int value 0 usable directly |
| SDL_RENDERER_VSYNC_ADAPTIVE | macro | - | - | Niche: named constant for Renderer.VSync; int value -1 usable directly |
| SDL_SetRenderTextureAddressMode | function | Render.SDL_SetRenderTextureAddressMode | Renderer.TextureAddressMode |  |
| SDL_GetRenderTextureAddressMode | function | Render.SDL_GetRenderTextureAddressMode | Renderer.TextureAddressMode |  |
| SDL_DEBUG_TEXT_FONT_CHARACTER_SIZE | macro | - | - | Niche: debug font glyph size constant (value 8), not surfaced |
| SDL_RenderDebugText | function | Render.SDL_RenderDebugText | Renderer.DrawDebugText |  |
| SDL_RenderDebugTextFormat | function | - | - | Variadic: printf-style, use DrawDebugText + C# formatting |
| SDL_DestroyRenderer | function | Render.SDL_DestroyRenderer | Renderer.Dispose |  |
| SDL_GetRenderMetalLayer | function | Render.SDL_GetRenderMetalLayer | [Renderer](src/SdlSharp/Graphics/Renderer.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_GetRenderMetalCommandEncoder | function | Render.SDL_GetRenderMetalCommandEncoder | [Renderer](src/SdlSharp/Graphics/Renderer.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_AddVulkanRenderSemaphores | function | Render.SDL_AddVulkanRenderSemaphores | [Renderer](src/SdlSharp/Graphics/Renderer.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetDefaultTextureScaleMode | function | Render.SDL_SetDefaultTextureScaleMode | Renderer.DefaultTextureScaleMode (set) |  |
| SDL_GetDefaultTextureScaleMode | function | Render.SDL_GetDefaultTextureScaleMode | Renderer.DefaultTextureScaleMode (get) |  |
| SDL_GPURenderStateCreateInfo | struct | - | - | own-design: custom-shader injection into the 2D GPU render path needs a design pass tying into SdlSharp.Graphics.Gpu — skip comment in Native/Render.cs |
| SDL_GPURenderState | opaque | - | - | own-design: GPU render-state group — skip comment in Native/Render.cs |
| SDL_CreateGPURenderState | function | Render.SDL_CreateGPURenderState | [GpuRenderState](src/SdlSharp/Graphics/GpuRenderState.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetGPURenderStateFragmentUniforms | function | Render.SDL_SetGPURenderStateFragmentUniforms | [GpuRenderState](src/SdlSharp/Graphics/GpuRenderState.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SetGPURenderState | function | Render.SDL_SetGPURenderState | [Renderer](src/SdlSharp/Graphics/Renderer.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_DestroyGPURenderState | function | Render.SDL_DestroyGPURenderState | [GpuRenderState](src/SdlSharp/Graphics/GpuRenderState.cs) | Implemented; see managed source for ownership and lifetime contracts. |

## SDL_scancode.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Scancode | enum (249 values) | Scancode.SDL_Scancode | Scancode | Full parity: native enum has 249 members (LOCKING* values commented out upstream, not counted); managed `Scancode` enum covers all 249, verified by set-diff of native member names against managed cast targets |

## SDL_sensor.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Sensor | struct | Sensor.SDL_Sensor | Sensor | |
| SDL_SensorID | typedef | - | - | Mapped to plain uint in bindings and managed API |
| SDL_SensorType | enum | Sensor.SDL_SensorType | SensorType | |
| SDL_STANDARD_GRAVITY | macro | Sensor.SDL_STANDARD_GRAVITY | Sensor.StandardGravity | |
| SDL_GetSensors | function | Sensor.SDL_GetSensors | Sensor.GetDevices |  |
| SDL_GetSensorNameForID | function | Sensor.SDL_GetSensorNameForID | Sensor.GetName |  |
| SDL_GetSensorTypeForID | function | Sensor.SDL_GetSensorTypeForID | Sensor.GetType |  |
| SDL_GetSensorNonPortableTypeForID | function | Sensor.SDL_GetSensorNonPortableTypeForID | [Sensor](src/SdlSharp/Input/Sensor.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_OpenSensor | function | Sensor.SDL_OpenSensor | Sensor.Open |  |
| SDL_GetSensorFromID | function | Sensor.SDL_GetSensorFromID | Sensor.FromId |  |
| SDL_GetSensorProperties | function | Sensor.SDL_GetSensorProperties | Sensor.Properties |  |
| SDL_GetSensorName | function | Sensor.SDL_GetSensorName | Sensor.Name |  |
| SDL_GetSensorType | function | Sensor.SDL_GetSensorType | Sensor.Type |  |
| SDL_GetSensorNonPortableType | function | Sensor.SDL_GetSensorNonPortableType | Sensor.NonPortableType |  |
| SDL_GetSensorID | function | Sensor.SDL_GetSensorID | Sensor.Id |  |
| SDL_GetSensorData | function | Sensor.SDL_GetSensorData | Sensor.GetData |  |
| SDL_CloseSensor | function | Sensor.SDL_CloseSensor | Sensor.Dispose |  |
| SDL_UpdateSensors | function | Sensor.SDL_UpdateSensors | Sensor.Update |  |

## SDL_stdinc.h

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| Sint8/Uint8 ... Sint64/Uint64 | typedef | - | - | .NET — sbyte/byte ... long/ulong |
| SDL_Time / SDL_MAX_TIME / SDL_MIN_TIME | typedef | - | - | .NET — represented as `long` (see Native/Time.cs); long.MaxValue/MinValue |
| SDL_MAX_SINT8 ... SDL_MIN_UINT64 / SDL_FLT_EPSILON / SDL_PI_D / SDL_PI_F / SDL_INVALID_UNICODE_CODEPOINT | constant | - | - | .NET — T.MaxValue, float.Epsilon, Math.PI, Rune.ReplacementChar |
| SDL_FOURCC / SDL_arraysize / SDL_stack_alloc / SDL_min / SDL_max / SDL_clamp / SDL_zero(p/a) | macro | - | - | macro — .NET equivalents (Math.Clamp, stackalloc, default) |
| SDL_malloc / SDL_calloc / SDL_realloc | function | - | - | own-design — only needed if a wrapper ever hands SDL ownership of a caller-allocated buffer (none does today); Marshal.AllocHGlobal would not be a safe substitute then |
| SDL_free | function | Common.SDL_free | [AudioDevice](src/SdlSharp/Audio/AudioDevice.cs); [AudioSamples](src/SdlSharp/Audio/AudioSamples.cs); [AudioStream](src/SdlSharp/Audio/AudioStream.cs); [WavData](src/SdlSharp/Audio/WavData.cs); [Clipboard](src/SdlSharp/Clipboard.cs); [Camera](src/SdlSharp/Graphics/Camera.cs); [Display](src/SdlSharp/Graphics/Display.cs); [Surface](src/SdlSharp/Graphics/Surface.cs); [Window](src/SdlSharp/Graphics/Window.cs); [Gamepad](src/SdlSharp/Input/Gamepad.cs); [Haptic](src/SdlSharp/Input/Haptic.cs); [Joystick](src/SdlSharp/Input/Joystick.cs); [Keyboard](src/SdlSharp/Input/Keyboard.cs); [Mouse](src/SdlSharp/Input/Mouse.cs); [Sensor](src/SdlSharp/Input/Sensor.cs); [TouchDevice](src/SdlSharp/Input/TouchDevice.cs); [LocaleInfo](src/SdlSharp/LocaleInfo.cs); [SystemInfo](src/SdlSharp/SystemInfo.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_aligned_alloc / SDL_aligned_free | function | - | - | .NET — NativeMemory.AlignedAlloc |
| SDL_SetMemoryFunctions / SDL_GetMemoryFunctions / SDL_GetOriginalMemoryFunctions / SDL_GetNumAllocations | function | - | - | niche — replacing SDL's allocator with managed callbacks is a perf/GC hazard |
| SDL_malloc_func / SDL_calloc_func / SDL_realloc_func / SDL_free_func | callback | - | - | niche — only needed for allocator hooks |
| SDL_Environment | struct | - | - | niche — SDL-side environment manipulation; .NET has System.Environment, and hints cover SDL's supported runtime knobs |
| SDL_GetEnvironment | function | - | - | BCL memory, encoding, math and collection operations; SDL_free is separately bound. |
| SDL_CreateEnvironment / SDL_DestroyEnvironment | function | - | - | niche — standalone environment objects only matter to the skipped SDL_CreateProcessWithProperties (SDL_process.h is fully deferred) |
| SDL_GetEnvironmentVariable / SDL_GetEnvironmentVariables / SDL_SetEnvironmentVariable / SDL_UnsetEnvironmentVariable | function | - | - | niche — skipped with the SDL_Environment API; .NET has System.Environment |
| SDL_getenv | function | - | - | BCL memory, encoding, math and collection operations; SDL_free is separately bound. |
| SDL_getenv_unsafe / SDL_setenv_unsafe / SDL_unsetenv_unsafe | function | - | - | niche — thread-unsafe libc variants; SDL_Environment API preferred |
| SDL_qsort / SDL_qsort_r / SDL_bsearch / SDL_bsearch_r | function | - | - | .NET — Array.Sort/MemoryExtensions |
| SDL_CompareCallback / SDL_CompareCallback_r | callback | - | - | .NET — only needed for qsort/bsearch |
| SDL_abs | function | - | - | BCL memory, encoding, math and collection operations; SDL_free is separately bound. |
| ctype family (SDL_isalpha, SDL_isalnum, SDL_isblank, SDL_iscntrl, SDL_isdigit, SDL_isxdigit, SDL_ispunct, SDL_isspace, SDL_isupper, SDL_islower, SDL_isprint, SDL_isgraph, SDL_tolower, SDL_toupper) | function | - | - | .NET — char.IsLetter etc. |
| SDL_memcpy / SDL_memmove / SDL_memset / SDL_memset4 / SDL_memcmp | function | - | - | .NET — Span<T>, Buffer.MemoryCopy, NativeMemory |
| string family (SDL_strlen, SDL_strnlen, SDL_strlcpy, SDL_strlcat, SDL_strdup, SDL_strndup, SDL_strcmp, SDL_strncmp, SDL_strcasecmp, SDL_strncasecmp, SDL_strstr, SDL_strnstr, SDL_strcasestr, SDL_strchr, SDL_strrchr, SDL_strpbrk, SDL_strtok_r, SDL_strrev, SDL_strlwr, SDL_strupr) | function | - | - | .NET — System.String/MemoryExtensions |
| wide-string family (SDL_wcslen, SDL_wcsnlen, SDL_wcslcpy, SDL_wcslcat, SDL_wcsdup, SDL_wcscmp, SDL_wcsncmp, SDL_wcscasecmp, SDL_wcsncasecmp, SDL_wcsstr, SDL_wcsnstr, SDL_wcstol) | function | - | - | .NET — System.String |
| numeric conversion family (SDL_atoi, SDL_atof, SDL_strtol, SDL_strtoul, SDL_strtoll, SDL_strtoull, SDL_strtod, SDL_itoa, SDL_uitoa, SDL_ltoa, SDL_ultoa, SDL_lltoa, SDL_ulltoa) | function | - | - | .NET — int.Parse/ToString |
| printf/scanf family (SDL_snprintf, SDL_vsnprintf, SDL_asprintf, SDL_vasprintf, SDL_swprintf, SDL_vswprintf, SDL_sscanf, SDL_vsscanf) | function | - | - | variadic — .NET string formatting |
| UTF-8 helpers (SDL_StepUTF8, SDL_StepBackUTF8, SDL_UCS4ToUTF8, SDL_utf8strlen, SDL_utf8strnlen, SDL_utf8strlcpy) | function | - | - | .NET — System.Text.Rune |
| SDL_crc16 / SDL_crc32 / SDL_murmur3_32 | function | - | - | .NET — System.IO.Hashing |
| PRNG family (SDL_rand, SDL_srand, SDL_rand_bits, SDL_randf, SDL_rand_r, SDL_rand_bits_r, SDL_randf_r) | function | - | - | .NET — System.Random |
| math family (SDL_acos(f), SDL_asin(f), SDL_atan(f), SDL_atan2(f), SDL_ceil(f), SDL_copysign(f), SDL_cos(f), SDL_exp(f), SDL_fabs(f), SDL_floor(f), SDL_fmod(f), SDL_isinf(f), SDL_isnan(f), SDL_log(f), SDL_log10(f), SDL_lround(f), SDL_modf(f), SDL_pow(f), SDL_round(f), SDL_scalbn(f), SDL_sin(f), SDL_sqrt(f), SDL_tan(f), SDL_trunc(f)) | function | - | - | .NET — Math/MathF |
| SDL_iconv_open / SDL_iconv_close / SDL_iconv / SDL_iconv_string | function | - | - | .NET — System.Text.Encoding |
| SDL_iconv_t | struct | - | - | .NET — skipped with iconv |
| SDL_ICONV_ERROR / SDL_ICONV_E2BIG / SDL_ICONV_EILSEQ / SDL_ICONV_EINVAL | constant | - | - | .NET — skipped with iconv |
| SDL_FunctionPointer | typedef | - | - | .NET — nint/function pointers used directly |
| SDL_size_mul_check_overflow / SDL_size_add_check_overflow | function | - | - | inline — .NET has checked arithmetic |

## SDL_storage.h ✅

Complete native bindings and managed title/user/local/custom backends. See `SdlSharp.IO.StorageContainer` and `StorageBackend`.

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_StorageInterface | struct | SDL_StorageInterface | StorageBackend bridge | Complete; ownership and regression coverage included |
| SDL_Storage | struct | SDL_Storage | StorageContainer | Complete; ownership and regression coverage included |
| SDL_OpenTitleStorage | function | Storage.SDL_OpenTitleStorage | StorageContainer.OpenTitle | Complete; ownership and regression coverage included |
| SDL_OpenUserStorage | function | Storage.SDL_OpenUserStorage | StorageContainer.OpenUser | Complete; ownership and regression coverage included |
| SDL_OpenFileStorage | function | Storage.SDL_OpenFileStorage | StorageContainer.OpenLocal | Complete; ownership and regression coverage included |
| SDL_OpenStorage | function | Storage.SDL_OpenStorage | StorageContainer.Open | Complete; ownership and regression coverage included |
| SDL_CloseStorage | function | Storage.SDL_CloseStorage | StorageContainer.Dispose | Complete; ownership and regression coverage included |
| SDL_StorageReady | function | Storage.SDL_StorageReady | StorageContainer.IsReady | Complete; ownership and regression coverage included |
| SDL_GetStorageFileSize | function | Storage.SDL_GetStorageFileSize | StorageContainer.GetFileSize | Complete; ownership and regression coverage included |
| SDL_ReadStorageFile | function | Storage.SDL_ReadStorageFile | StorageContainer.ReadFile / ReadAllBytes | Complete; ownership and regression coverage included |
| SDL_WriteStorageFile | function | Storage.SDL_WriteStorageFile | StorageContainer.WriteAllBytes | Complete; ownership and regression coverage included |
| SDL_CreateStorageDirectory | function | Storage.SDL_CreateStorageDirectory | StorageContainer.CreateDirectory | Complete; ownership and regression coverage included |
| SDL_EnumerateStorageDirectory | function | Storage.SDL_EnumerateStorageDirectory | StorageContainer.VisitEntries / GetEntries | Complete; ownership and regression coverage included |
| SDL_RemoveStoragePath | function | Storage.SDL_RemoveStoragePath | StorageContainer.Remove | Complete; ownership and regression coverage included |
| SDL_RenameStoragePath | function | Storage.SDL_RenameStoragePath | StorageContainer.Rename | Complete; ownership and regression coverage included |
| SDL_CopyStorageFile | function | Storage.SDL_CopyStorageFile | StorageContainer.CopyFile | Complete; ownership and regression coverage included |
| SDL_GetStoragePathInfo | function | Storage.SDL_GetStoragePathInfo | StorageContainer.GetPathInfo / Exists | Complete; ownership and regression coverage included |
| SDL_GetStorageSpaceRemaining | function | Storage.SDL_GetStorageSpaceRemaining | StorageContainer.SpaceRemaining | Complete; ownership and regression coverage included |
| SDL_GlobStorageDirectory | function | Storage.SDL_GlobStorageDirectory | StorageContainer.Glob | Complete; ownership and regression coverage included |

## SDL_surface.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_SurfaceFlags | enum | Surface.SDL_SurfaceFlags | SurfaceFlags | |
| SDL_SURFACE_* | macro (4) | Surface.SDL_SurfaceFlags | SurfaceFlags | Flag bits bound as native + managed enum members |
| SDL_MUSTLOCK | macro | - | Surface.MustLock | Macro, not an exported function; exposed as a managed property |
| SDL_ScaleMode | enum | Surface.SDL_ScaleMode | ScaleMode | |
| SDL_FlipMode | enum | Surface.SDL_FlipMode | FlipMode | |
| SDL_Surface | struct | Surface.SDL_Surface | Surface | |
| SDL_CreateSurface | function | Surface.SDL_CreateSurface | Surface.Create |  |
| SDL_CreateSurfaceFrom | function | Surface.SDL_CreateSurfaceFrom | Surface.CreateFrom |  |
| SDL_DestroySurface | function | Surface.SDL_DestroySurface | Surface.Dispose |  |
| SDL_GetSurfaceProperties | function | Surface.SDL_GetSurfaceProperties | Surface.Properties |  |
| SDL_PROP_SURFACE_* | macro (6) | Surface.SDL_PROP_SURFACE_* | SurfaceProperties.* | 6/6 exposed managed |
| SDL_SetSurfaceColorspace | function | Surface.SDL_SetSurfaceColorspace | Surface.Colorspace (set) |  |
| SDL_GetSurfaceColorspace | function | Surface.SDL_GetSurfaceColorspace | Surface.Colorspace (get) |  |
| SDL_CreateSurfacePalette | function | Surface.SDL_CreateSurfacePalette | Surface.CreatePalette | Surface-owned palette; non-owning Palette |
| SDL_SetSurfacePalette | function | Surface.SDL_SetSurfacePalette | Surface.SetPalette |  |
| SDL_GetSurfacePalette | function | Surface.SDL_GetSurfacePalette | Surface.GetPalette | Non-owning; null when none |
| SDL_AddSurfaceAlternateImage | function | Surface.SDL_AddSurfaceAlternateImage | Surface.AddAlternateImage |  |
| SDL_SurfaceHasAlternateImages | function | Surface.SDL_SurfaceHasAlternateImages | Surface.HasAlternateImages |  |
| SDL_GetSurfaceImages | function | Surface.SDL_GetSurfaceImages | Surface.GetImages | Non-owning wrappers; array freed via SDL_free |
| SDL_RemoveSurfaceAlternateImages | function | Surface.SDL_RemoveSurfaceAlternateImages | Surface.RemoveAlternateImages |  |
| SDL_SetSurfaceColorMod | function | Surface.SDL_SetSurfaceColorMod | Surface.ColorMod (set) |  |
| SDL_GetSurfaceColorMod | function | Surface.SDL_GetSurfaceColorMod | Surface.ColorMod (get) |  |
| SDL_SetSurfaceAlphaMod | function | Surface.SDL_SetSurfaceAlphaMod | Surface.AlphaMod (set) |  |
| SDL_GetSurfaceAlphaMod | function | Surface.SDL_GetSurfaceAlphaMod | Surface.AlphaMod (get) |  |
| SDL_SetSurfaceBlendMode | function | Surface.SDL_SetSurfaceBlendMode | Surface.BlendMode (set) |  |
| SDL_GetSurfaceBlendMode | function | Surface.SDL_GetSurfaceBlendMode | Surface.BlendMode (get) |  |
| SDL_SetSurfaceClipRect | function | Surface.SDL_SetSurfaceClipRect | Surface.ClipRect (set) | null clears; nullable rect overload |
| SDL_GetSurfaceClipRect | function | Surface.SDL_GetSurfaceClipRect | Surface.ClipRect (get) |  |
| SDL_LockSurface | function | Surface.SDL_LockSurface | Surface.Lock |  |
| SDL_UnlockSurface | function | Surface.SDL_UnlockSurface | Surface.Unlock |  |
| SDL_LoadSurface_IO | function | Surface.SDL_LoadSurface_IO | [Surface](src/SdlSharp/Graphics/Surface.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_LoadSurface | function | Surface.SDL_LoadSurface | Surface.Load |  |
| SDL_LoadBMP_IO | function | Surface.SDL_LoadBMP_IO | [Surface](src/SdlSharp/Graphics/Surface.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_LoadBMP | function | Surface.SDL_LoadBMP | Surface.LoadBmp |  |
| SDL_SaveBMP_IO | function | Surface.SDL_SaveBMP_IO | [Surface](src/SdlSharp/Graphics/Surface.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SaveBMP | function | Surface.SDL_SaveBMP | Surface.SaveBmp |  |
| SDL_LoadPNG_IO | function | Surface.SDL_LoadPNG_IO | [Surface](src/SdlSharp/Graphics/Surface.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_LoadPNG | function | Surface.SDL_LoadPNG | Surface.LoadPng |  |
| SDL_SavePNG_IO | function | Surface.SDL_SavePNG_IO | [Surface](src/SdlSharp/Graphics/Surface.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SavePNG | function | Surface.SDL_SavePNG | Surface.SavePng |  |
| SDL_FillSurfaceRect | function | Surface.SDL_FillSurfaceRect | Surface.FillRect |  |
| SDL_FillSurfaceRects | function | Surface.SDL_FillSurfaceRects | Surface.FillRects |  |
| SDL_BlitSurface | function | Surface.SDL_BlitSurface | Surface.Blit |  |
| SDL_BlitSurfaceScaled | function | Surface.SDL_BlitSurfaceScaled | Surface.BlitScaled |  |
| SDL_DuplicateSurface | function | Surface.SDL_DuplicateSurface | Surface.Duplicate |  |
| SDL_ConvertSurface | function | Surface.SDL_ConvertSurface | Surface.Convert |  |
| SDL_ClearSurface | function | Surface.SDL_ClearSurface | Surface.Clear |  |
| SDL_SetSurfaceRLE | function | Surface.SDL_SetSurfaceRLE | Surface.SetRle |  |
| SDL_SurfaceHasRLE | function | Surface.SDL_SurfaceHasRLE | Surface.HasRle |  |
| SDL_SetSurfaceColorKey | function | Surface.SDL_SetSurfaceColorKey | Surface.SetColorKey / Surface.ClearColorKey | Uint-mapped key, Color convenience overload |
| SDL_SurfaceHasColorKey | function | Surface.SDL_SurfaceHasColorKey | Surface.HasColorKey |  |
| SDL_GetSurfaceColorKey | function | Surface.SDL_GetSurfaceColorKey | Surface.GetColorKey | Null when none; raw key, no reverse-unmap |
| SDL_FlipSurface | function | Surface.SDL_FlipSurface | Surface.Flip | In place |
| SDL_RotateSurface | function | Surface.SDL_RotateSurface | Surface.Rotate | New owning Surface; float-degree arbitrary rotation |
| SDL_ScaleSurface | function | Surface.SDL_ScaleSurface | Surface.Scale | New owning Surface |
| SDL_ConvertSurfaceAndColorspace | function | Surface.SDL_ConvertSurfaceAndColorspace | Surface.ConvertWithColorspace |  |
| SDL_ConvertPixels | function | Surface.SDL_ConvertPixels | [PixelConverter](src/SdlSharp/Graphics/PixelConverter.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_ConvertPixelsAndColorspace | function | Surface.SDL_ConvertPixelsAndColorspace | [PixelConverter](src/SdlSharp/Graphics/PixelConverter.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_PremultiplyAlpha | function | Surface.SDL_PremultiplyAlpha | [PixelConverter](src/SdlSharp/Graphics/PixelConverter.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_PremultiplySurfaceAlpha | function | Surface.SDL_PremultiplySurfaceAlpha | Surface.PremultiplyAlpha |  |
| SDL_BlitSurfaceUnchecked | function | - | - | Niche/unsafe: no bounds clipping; checked Blit/BlitScaled cover the managed use cases |
| SDL_BlitSurfaceUncheckedScaled | function | - | - | Niche/unsafe: no bounds clipping; checked Blit/BlitScaled cover the managed use cases |
| SDL_StretchSurface | function | Surface.SDL_StretchSurface | Surface.Stretch |  |
| SDL_BlitSurfaceTiled | function | Surface.SDL_BlitSurfaceTiled | Surface.BlitTiled |  |
| SDL_BlitSurfaceTiledWithScale | function | Surface.SDL_BlitSurfaceTiledWithScale | Surface.BlitTiledWithScale |  |
| SDL_BlitSurface9Grid | function | Surface.SDL_BlitSurface9Grid | Surface.Blit9Grid |  |
| SDL_MapSurfaceRGB | function | Surface.SDL_MapSurfaceRGB | Surface.MapColorRgb | Alpha ignored |
| SDL_MapSurfaceRGBA | function | Surface.SDL_MapSurfaceRGBA | Surface.MapColor |  |
| SDL_ReadSurfacePixel | function | Surface.SDL_ReadSurfacePixel | Surface.ReadPixel |  |
| SDL_ReadSurfacePixelFloat | function | Surface.SDL_ReadSurfacePixelFloat | Surface.ReadPixelFloat |  |
| SDL_WriteSurfacePixel | function | Surface.SDL_WriteSurfacePixel | Surface.WritePixel |  |
| SDL_WriteSurfacePixelFloat | function | Surface.SDL_WriteSurfacePixelFloat | Surface.WritePixelFloat |  |

## SDL_system.h ✅

Only the three cross-platform queries (and the SDL_Sandbox enum) are bound; the
rest of the header is platform-specific interop — see the skip comment in
Native/SdlSystem.cs.

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_WindowsMessageHook | callback | - | - | Platform: Windows-specific |
| SDL_SetWindowsMessageHook | function | - | - | Platform: Windows-specific |
| SDL_GetDirect3D9AdapterIndex | function | - | - | Platform: Windows Direct3D |
| SDL_GetDXGIOutputInfo | function | - | - | Platform: Windows DXGI |
| SDL_X11EventHook | callback | - | - | Platform: X11/Linux-specific |
| SDL_SetX11EventHook | function | - | - | Platform: X11/Linux-specific |
| SDL_SetLinuxThreadPriority | function | - | - | Platform: Linux-specific |
| SDL_SetLinuxThreadPriorityAndPolicy | function | - | - | Platform: Linux-specific |
| SDL_iOSAnimationCallback | callback | - | - | Platform: iOS-specific |
| SDL_SetiOSAnimationCallback | function | - | - | Platform: iOS-specific |
| SDL_SetiOSEventPump | function | - | - | Platform: iOS-specific |
| SDL_GetAndroidJNIEnv | function | - | - | Platform: Android-specific |
| SDL_GetAndroidActivity | function | - | - | Platform: Android-specific |
| SDL_GetAndroidSDKVersion | function | - | - | Platform: Android-specific |
| SDL_IsChromebook | function | - | - | Platform: Android-specific |
| SDL_IsDeXMode | function | - | - | Platform: Android-specific |
| SDL_SendAndroidBackButton | function | - | - | Platform: Android-specific |
| SDL_ANDROID_EXTERNAL_STORAGE_READ | constant | - | - | Platform: Android-specific |
| SDL_ANDROID_EXTERNAL_STORAGE_WRITE | constant | - | - | Platform: Android-specific |
| SDL_GetAndroidInternalStoragePath | function | - | - | Platform: Android-specific |
| SDL_GetAndroidExternalStorageState | function | - | - | Platform: Android-specific |
| SDL_GetAndroidExternalStoragePath | function | - | - | Platform: Android-specific |
| SDL_GetAndroidCachePath | function | - | - | Platform: Android-specific |
| SDL_RequestAndroidPermissionCallback | callback | - | - | Platform: Android-specific |
| SDL_RequestAndroidPermission | function | - | - | Platform: Android-specific |
| SDL_ShowAndroidToast | function | - | - | Platform: Android-specific |
| SDL_SendAndroidMessage | function | - | - | Platform: Android-specific |
| SDL_IsTablet | function | SdlSystem.SDL_IsTablet | SystemInfo.IsTablet |  |
| SDL_IsTV | function | SdlSystem.SDL_IsTV | SystemInfo.IsTV |  |
| SDL_Sandbox | enum | SdlSystem.SDL_Sandbox | SandboxEnvironment | |
| SDL_GetSandbox | function | SdlSystem.SDL_GetSandbox | SystemInfo.Sandbox |  |
| SDL_OnApplication* | function (7) | - | - | Platform: lifecycle callbacks |
| SDL_GetGDKTaskQueue | function | - | - | Platform: Xbox GDK only |
| SDL_GetGDKDefaultUser | function | - | - | Platform: Xbox GDK only |

## SDL_thread.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Thread | struct | - | - | .NET has System.Threading.Thread |
| SDL_ThreadID | typedef | - | - | .NET has Thread.ManagedThreadId |
| SDL_TLSID | typedef | - | - | .NET has ThreadLocal<T> |
| SDL_ThreadPriority | enum | - | - | .NET has Thread.Priority |
| SDL_ThreadState | enum | - | - | .NET; only meaningful with SDL_GetThreadState |
| SDL_ThreadFunction | callback | - | - | .NET has ThreadStart |
| SDL_TLSDestructorCallback | callback | - | - | .NET has ThreadLocal<T> |
| SDL_CreateThread | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_CreateThreadWithProperties | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_PROP_THREAD_CREATE_* | macro (4) | - | - | .NET; property keys for SDL_CreateThreadWithProperties |
| SDL_CreateThreadRuntime | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_CreateThreadWithPropertiesRuntime | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_GetThreadName | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_GetCurrentThreadID | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_GetThreadID | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_SetCurrentThreadPriority | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_WaitThread | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_GetThreadState | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_DetachThread | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_GetTLS | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_SetTLS | function | - | - | Thread/Task/ThreadLocal<T>. |
| SDL_CleanupTLS | function | - | - | Thread/Task/ThreadLocal<T>. |

## SDL_time.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_DateTime | struct | Time.SDL_DateTime | - | Used internally by SdlDateTime |
| SDL_DateFormat | enum | Time.SDL_DateFormat | DateFormat | |
| SDL_TimeFormat | enum | Time.SDL_TimeFormat | TimeFormat | |
| SDL_GetDateTimeLocalePreferences | function | Time.SDL_GetDateTimeLocalePreferences | SdlDateTime.GetPreferredDateFormat / SdlDateTime.GetPreferredTimeFormat |  |
| SDL_GetCurrentTime | function | Time.SDL_GetCurrentTime | SdlDateTime.GetCurrentTime |  |
| SDL_TimeToDateTime | function | Time.SDL_TimeToDateTime | SdlDateTime.ToDateTime |  |
| SDL_DateTimeToTime | function | Time.SDL_DateTimeToTime | SdlDateTime.FromDateTime |  |
| SDL_TimeToWindows | function | - | - | Platform: Windows FILETIME interop |
| SDL_TimeFromWindows | function | - | - | Platform: Windows FILETIME interop |
| SDL_GetDaysInMonth | function | - | - | .NET has DateTime.DaysInMonth |
| SDL_GetDayOfYear | function | - | - | .NET has DateTime.DayOfYear |
| SDL_GetDayOfWeek | function | - | - | .NET has DateTime.DayOfWeek |

## SDL_timer.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_MS_PER_SECOND / SDL_US_PER_SECOND / SDL_NS_PER_SECOND / SDL_NS_PER_MS / SDL_NS_PER_US | constant | - | - | .NET has TimeSpan (5 unit-conversion constants) |
| SDL_SECONDS_TO_NS / SDL_NS_TO_SECONDS / SDL_MS_TO_NS / SDL_NS_TO_MS / SDL_US_TO_NS / SDL_NS_TO_US | macro | - | - | Macro: unit conversion; .NET has TimeSpan (6 macros) |
| SDL_TimerID | typedef | Timer.SDL_TimerID | - | Bound but only needed by the skipped callback-timer APIs |
| SDL_GetTicks | function | Timer.SDL_GetTicks | SdlTimer.Ticks |  |
| SDL_GetTicksNS | function | Timer.SDL_GetTicksNS | SdlTimer.TicksNS |  |
| SDL_GetPerformanceCounter | function | Timer.SDL_GetPerformanceCounter | SdlTimer.PerformanceCounter |  |
| SDL_GetPerformanceFrequency | function | Timer.SDL_GetPerformanceFrequency | SdlTimer.PerformanceFrequency |  |
| SDL_Delay | function | Timer.SDL_Delay | SdlTimer.Delay |  |
| SDL_DelayNS | function | Timer.SDL_DelayNS | SdlTimer.DelayNS |  |
| SDL_DelayPrecise | function | Timer.SDL_DelayPrecise | SdlTimer.DelayPrecise |  |
| SDL_TimerCallback | callback | - | - | .NET has System.Threading.Timer / System.Timers.Timer (documented skip in Timer.cs) |
| SDL_AddTimer | function | - | - | .NET has System.Threading.Timer / System.Timers.Timer (documented skip in Timer.cs) |
| SDL_NSTimerCallback | callback | - | - | .NET has System.Threading.Timer / System.Timers.Timer (documented skip in Timer.cs) |
| SDL_AddTimerNS | function | - | - | .NET has System.Threading.Timer / System.Timers.Timer (documented skip in Timer.cs) |
| SDL_RemoveTimer | function | - | - | .NET has System.Threading.Timer / System.Timers.Timer (documented skip in Timer.cs) |

## SDL_touch.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_TouchID | typedef | - | - | Raw ulong at both layers |
| SDL_FingerID | typedef | - | - | Raw ulong in bindings; managed Finger.Id is long |
| SDL_TouchDeviceType | enum | Touch.SDL_TouchDeviceType | TouchDeviceType | |
| SDL_Finger | struct | Touch.SDL_Finger | Finger | |
| SDL_TOUCH_MOUSEID | macro | Mouse.SDL_TOUCH_MOUSEID | TouchDevice.MouseId | |
| SDL_MOUSE_TOUCHID | macro | Touch.SDL_MOUSE_TOUCHID | TouchDevice.MouseTouchDeviceId | |
| SDL_GetTouchDevices | function | Touch.SDL_GetTouchDevices | TouchDevice.GetDevices |  |
| SDL_GetTouchDeviceName | function | Touch.SDL_GetTouchDeviceName | TouchDevice.GetName |  |
| SDL_GetTouchDeviceType | function | Touch.SDL_GetTouchDeviceType | TouchDevice.GetType |  |
| SDL_GetTouchFingers | function | Touch.SDL_GetTouchFingers | TouchDevice.GetFingers |  |

## SDL_tray.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Tray | opaque | Tray.SDL_Tray | Tray | |
| SDL_TrayMenu | opaque | Tray.SDL_TrayMenu | TrayMenu | View over tray-owned state |
| SDL_TrayEntry | opaque | Tray.SDL_TrayEntry | TrayEntry | View over tray-owned state |
| SDL_TrayEntryFlags | typedef | Tray.SDL_TRAYENTRY_* (uint constants) | TrayEntryFlags | |
| SDL_TRAYENTRY_BUTTON | constant | Tray.SDL_TRAYENTRY_BUTTON | TrayEntryFlags.Button | |
| SDL_TRAYENTRY_CHECKBOX | constant | Tray.SDL_TRAYENTRY_CHECKBOX | TrayEntryFlags.Checkbox | |
| SDL_TRAYENTRY_SUBMENU | constant | Tray.SDL_TRAYENTRY_SUBMENU | TrayEntryFlags.Submenu | |
| SDL_TRAYENTRY_DISABLED | constant | Tray.SDL_TRAYENTRY_DISABLED | TrayEntryFlags.Disabled | |
| SDL_TRAYENTRY_CHECKED | constant | Tray.SDL_TRAYENTRY_CHECKED | TrayEntryFlags.Checked | |
| SDL_TrayCallback | callback | Tray.SDL_SetTrayEntryCallback (function pointer) | TrayEntry.SetCallback (Action&lt;TrayEntry&gt;) | GCHandle registry per tray |
| SDL_CreateTray | function | Tray.SDL_CreateTray | Tray.Create |  |
| SDL_SetTrayIcon | function | Tray.SDL_SetTrayIcon | Tray.SetIcon |  |
| SDL_SetTrayTooltip | function | Tray.SDL_SetTrayTooltip | Tray.SetTooltip |  |
| SDL_CreateTrayMenu | function | Tray.SDL_CreateTrayMenu | Tray.CreateMenu |  |
| SDL_CreateTraySubmenu | function | Tray.SDL_CreateTraySubmenu | TrayEntry.CreateSubmenu |  |
| SDL_GetTrayMenu | function | Tray.SDL_GetTrayMenu | Tray.Menu | Null when no menu was created |
| SDL_GetTraySubmenu | function | Tray.SDL_GetTraySubmenu | TrayEntry.Submenu | Null for non-submenu entries |
| SDL_GetTrayEntries | function | Tray.SDL_GetTrayEntries | TrayMenu.Entries | Snapshot array |
| SDL_RemoveTrayEntry | function | Tray.SDL_RemoveTrayEntry | TrayEntry.Remove |  |
| SDL_InsertTrayEntryAt | function | Tray.SDL_InsertTrayEntryAt | TrayMenu.InsertEntry | Null label inserts a separator |
| SDL_SetTrayEntryLabel | function | Tray.SDL_SetTrayEntryLabel | TrayEntry.Label (set) |  |
| SDL_GetTrayEntryLabel | function | Tray.SDL_GetTrayEntryLabel | TrayEntry.Label (get) |  |
| SDL_SetTrayEntryChecked | function | Tray.SDL_SetTrayEntryChecked | TrayEntry.IsChecked (set) |  |
| SDL_GetTrayEntryChecked | function | Tray.SDL_GetTrayEntryChecked | TrayEntry.IsChecked (get) |  |
| SDL_SetTrayEntryEnabled | function | Tray.SDL_SetTrayEntryEnabled | TrayEntry.IsEnabled (set) |  |
| SDL_GetTrayEntryEnabled | function | Tray.SDL_GetTrayEntryEnabled | TrayEntry.IsEnabled (get) |  |
| SDL_SetTrayEntryCallback | function | Tray.SDL_SetTrayEntryCallback | TrayEntry.SetCallback |  |
| SDL_ClickTrayEntry | function | Tray.SDL_ClickTrayEntry | TrayEntry.Click |  |
| SDL_DestroyTray | function | Tray.SDL_DestroyTray | Tray.Dispose |  |
| SDL_GetTrayEntryParent | function | Tray.SDL_GetTrayEntryParent | TrayEntry.Parent |  |
| SDL_GetTrayMenuParentEntry | function | Tray.SDL_GetTrayMenuParentEntry | TrayMenu.ParentEntry | Null for a tray root menu |
| SDL_GetTrayMenuParentTray | function | Tray.SDL_GetTrayMenuParentTray | TrayMenu.ParentTray | Null for a submenu |
| SDL_UpdateTrays | function | Tray.SDL_UpdateTrays | Tray.Update |  |

## SDL_version.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_MAJOR_VERSION | macro | - | - | macro — compile-time header version |
| SDL_MINOR_VERSION | macro | - | - | macro — compile-time header version |
| SDL_MICRO_VERSION | macro | - | - | macro — compile-time header version |
| SDL_VERSIONNUM | macro | - | - | macro — packs major/minor/micro into an int |
| SDL_VERSIONNUM_MAJOR | macro | - | - | macro — decodes SDL_GetVersion result |
| SDL_VERSIONNUM_MINOR | macro | - | - | macro — decodes SDL_GetVersion result |
| SDL_VERSIONNUM_MICRO | macro | - | - | macro — decodes SDL_GetVersion result |
| SDL_VERSION | macro | - | - | macro — compile-time header version |
| SDL_VERSION_ATLEAST | macro | - | - | macro — compile-time version check |
| SDL_GetVersion | function | Version.SDL_GetVersion | Sdl.Version | Decoded to System.Version |
| SDL_GetRevision | function | Version.SDL_GetRevision | Sdl.Revision |  |

## SDL_video.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_DisplayID | typedef | Video.SDL_DisplayID | - | Internal ID type |
| SDL_WindowID | typedef | Video.SDL_WindowID | - | Internal ID type |
| SDL_SystemTheme | enum | Video.SDL_SystemTheme | SystemTheme | |
| SDL_DisplayModeData | struct | - | - | Opaque internal data of SDL_DisplayMode |
| SDL_DisplayMode | struct | Video.SDL_DisplayMode | DisplayMode | |
| SDL_DisplayOrientation | enum | Video.SDL_DisplayOrientation | DisplayOrientation | |
| SDL_Window | opaque | Video.SDL_Window | Window | |
| SDL_WindowFlags | typedef | Video.SDL_WindowFlags | WindowFlags | |
| SDL_WINDOWPOS_UNDEFINED_MASK | macro | Video.SDL_WINDOWPOS_UNDEFINED_MASK | - | Niche: per-display positioning, not exposed |
| SDL_WINDOWPOS_UNDEFINED_DISPLAY(X) | macro | - | - | Niche: per-display positioning, not exposed |
| SDL_WINDOWPOS_UNDEFINED | macro | Video.SDL_WINDOWPOS_UNDEFINED | Window.UndefinedPosition | |
| SDL_WINDOWPOS_ISUNDEFINED(X) | macro | - | - | Niche: per-display positioning, not exposed |
| SDL_WINDOWPOS_CENTERED_MASK | macro | Video.SDL_WINDOWPOS_CENTERED_MASK | - | Niche: per-display positioning, not exposed |
| SDL_WINDOWPOS_CENTERED_DISPLAY(X) | macro | - | - | Niche: per-display positioning, not exposed |
| SDL_WINDOWPOS_CENTERED | macro | Video.SDL_WINDOWPOS_CENTERED | Window.CenteredPosition | |
| SDL_WINDOWPOS_ISCENTERED(X) | macro | - | - | Niche: per-display positioning, not exposed |
| SDL_FlashOperation | enum | Video.SDL_FlashOperation | FlashOperation | |
| SDL_GetNumVideoDrivers | function | Video.SDL_GetNumVideoDrivers | Window.NumVideoDrivers |  |
| SDL_GetVideoDriver | function | Video.SDL_GetVideoDriver | Window.GetVideoDriver |  |
| SDL_GetCurrentVideoDriver | function | Video.SDL_GetCurrentVideoDriver | Window.CurrentVideoDriver |  |
| SDL_GetDisplays | function | Video.SDL_GetDisplays | Display.GetAll |  |
| SDL_GetPrimaryDisplay | function | Video.SDL_GetPrimaryDisplay | Display.Primary |  |
| SDL_GetDisplayName | function | Video.SDL_GetDisplayName | Display.Name |  |
| SDL_GetDisplayBounds | function | Video.SDL_GetDisplayBounds | Display.Bounds |  |
| SDL_GetDisplayUsableBounds | function | Video.SDL_GetDisplayUsableBounds | Display.UsableBounds |  |
| SDL_GetDisplayContentScale | function | Video.SDL_GetDisplayContentScale | Display.ContentScale |  |
| SDL_GetDesktopDisplayMode | function | Video.SDL_GetDesktopDisplayMode | Display.DesktopDisplayMode |  |
| SDL_GetCurrentDisplayMode | function | Video.SDL_GetCurrentDisplayMode | Display.CurrentDisplayMode |  |
| SDL_GetDisplayForWindow | function | Video.SDL_GetDisplayForWindow | Window.GetDisplay |  |
| SDL_GetWindowPixelDensity | function | Video.SDL_GetWindowPixelDensity | Window.PixelDensity |  |
| SDL_GetWindowDisplayScale | function | Video.SDL_GetWindowDisplayScale | Window.DisplayScale |  |
| SDL_CreateWindow | function | Video.SDL_CreateWindow | Window.Create |  |
| SDL_CreateWindowWithProperties | function | Video.SDL_CreateWindowWithProperties | Window.Create |  |
| SDL_GetWindowID | function | Video.SDL_GetWindowID | Window.Id |  |
| SDL_GetWindowFromID | function | Video.SDL_GetWindowFromID | Window.FromId | Non-owning; null when not found |
| SDL_GetWindowProperties | function | Video.SDL_GetWindowProperties | Window.Properties | Names in WindowProperties |
| SDL_GetWindowFlags | function | Video.SDL_GetWindowFlags | Window.Flags |  |
| SDL_SetWindowTitle | function | Video.SDL_SetWindowTitle | Window.Title (set) |  |
| SDL_GetWindowTitle | function | Video.SDL_GetWindowTitle | Window.Title (get) |  |
| SDL_SetWindowIcon | function | Video.SDL_SetWindowIcon | Window.SetIcon |  |
| SDL_SetWindowPosition | function | Video.SDL_SetWindowPosition | Window.Position (set) |  |
| SDL_GetWindowPosition | function | Video.SDL_GetWindowPosition | Window.Position (get) |  |
| SDL_SetWindowSize | function | Video.SDL_SetWindowSize | Window.Size (set) |  |
| SDL_GetWindowSize | function | Video.SDL_GetWindowSize | Window.Size (get) |  |
| SDL_GetWindowSizeInPixels | function | Video.SDL_GetWindowSizeInPixels | Window.SizeInPixels |  |
| SDL_SetWindowMinimumSize | function | Video.SDL_SetWindowMinimumSize | Window.MinimumSize (set) |  |
| SDL_GetWindowMinimumSize | function | Video.SDL_GetWindowMinimumSize | Window.MinimumSize (get) |  |
| SDL_SetWindowMaximumSize | function | Video.SDL_SetWindowMaximumSize | Window.MaximumSize (set) |  |
| SDL_GetWindowMaximumSize | function | Video.SDL_GetWindowMaximumSize | Window.MaximumSize (get) |  |
| SDL_SetWindowBordered | function | Video.SDL_SetWindowBordered | Window.SetBordered |  |
| SDL_SetWindowResizable | function | Video.SDL_SetWindowResizable | Window.SetResizable |  |
| SDL_SetWindowFullscreen | function | Video.SDL_SetWindowFullscreen | Window.SetFullscreen |  |
| SDL_ShowWindow | function | Video.SDL_ShowWindow | Window.Show |  |
| SDL_HideWindow | function | Video.SDL_HideWindow | Window.Hide |  |
| SDL_RaiseWindow | function | Video.SDL_RaiseWindow | Window.Raise |  |
| SDL_MaximizeWindow | function | Video.SDL_MaximizeWindow | Window.Maximize |  |
| SDL_MinimizeWindow | function | Video.SDL_MinimizeWindow | Window.Minimize |  |
| SDL_RestoreWindow | function | Video.SDL_RestoreWindow | Window.Restore |  |
| SDL_SetWindowOpacity | function | Video.SDL_SetWindowOpacity | Window.Opacity (set) |  |
| SDL_GetWindowOpacity | function | Video.SDL_GetWindowOpacity | Window.Opacity (get) |  |
| SDL_FlashWindow | function | Video.SDL_FlashWindow | Window.Flash |  |
| SDL_GetWindowSurface | function | Video.SDL_GetWindowSurface | Window.GetSurface |  |
| SDL_UpdateWindowSurface | function | Video.SDL_UpdateWindowSurface | Window.UpdateSurface |  |
| SDL_DestroyWindowSurface | function | Video.SDL_DestroyWindowSurface | Window.DestroyWindowSurface |  |
| SDL_DestroyWindow | function | Video.SDL_DestroyWindow | Window.Dispose |  |
| SDL_GetSystemTheme | function | Video.SDL_GetSystemTheme | Application.SystemTheme |  |
| SDL_GetDisplayProperties | function | Video.SDL_GetDisplayProperties | Display.Properties | Names in DisplayProperties |
| SDL_GetNaturalDisplayOrientation | function | Video.SDL_GetNaturalDisplayOrientation | Display.NaturalOrientation |  |
| SDL_GetCurrentDisplayOrientation | function | Video.SDL_GetCurrentDisplayOrientation | Display.Orientation |  |
| SDL_GetFullscreenDisplayModes | function | Video.SDL_GetFullscreenDisplayModes | Display.GetFullscreenModes | Array freed via SDL_free |
| SDL_GetClosestFullscreenDisplayMode | function | Video.SDL_GetClosestFullscreenDisplayMode | Display.GetClosestFullscreenMode |  |
| SDL_SetWindowFullscreenMode | function | Video.SDL_SetWindowFullscreenMode | Window.SetFullscreenMode | null clears to borderless fullscreen |
| SDL_GetWindowFullscreenMode | function | Video.SDL_GetWindowFullscreenMode | Window.GetFullscreenMode | Null pointer -> null (windowed/borderless) |
| SDL_GetDisplayForPoint | function | Video.SDL_GetDisplayForPoint | Display.GetForPoint |  |
| SDL_GetDisplayForRect | function | Video.SDL_GetDisplayForRect | Display.GetForRect |  |
| SDL_GetWindows | function | Video.SDL_GetWindows | Window.GetWindows | Non-owning wrappers; array freed via SDL_free |
| SDL_GetWindowPixelFormat | function | Video.SDL_GetWindowPixelFormat | Window.PixelFormat |  |
| SDL_GetWindowICCProfile | function | Video.SDL_GetWindowICCProfile | [Window](src/SdlSharp/Graphics/Window.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_CreatePopupWindow | function | Video.SDL_CreatePopupWindow | Window.CreatePopup | Owning wrapper; parent-relative offset |
| SDL_GetWindowParent | function | Video.SDL_GetWindowParent | Window.Parent | Non-owning; null when none |
| SDL_GetWindowSafeArea | function | Video.SDL_GetWindowSafeArea | Window.SafeArea |  |
| SDL_SetWindowAspectRatio | function | Video.SDL_SetWindowAspectRatio | Window.SetAspectRatio |  |
| SDL_GetWindowAspectRatio | function | Video.SDL_GetWindowAspectRatio | Window.GetAspectRatio |  |
| SDL_GetWindowBordersSize | function | Video.SDL_GetWindowBordersSize | Window.GetBordersSize | Throws on platforms without border info |
| SDL_SetWindowAlwaysOnTop | function | Video.SDL_SetWindowAlwaysOnTop | Window.SetAlwaysOnTop |  |
| SDL_SetWindowFillDocument | function | Video.SDL_SetWindowFillDocument | [Window](src/SdlSharp/Graphics/Window.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_SyncWindow | function | Video.SDL_SyncWindow | Window.Sync | Blocks until pending window state is applied |
| SDL_ShowWindowSystemMenu | function | Video.SDL_ShowWindowSystemMenu | Window.ShowSystemMenu |  |
| SDL_SetWindowKeyboardGrab | function | Video.SDL_SetWindowKeyboardGrab | Window.KeyboardGrabbed (set) |  |
| SDL_SetWindowMouseGrab | function | Video.SDL_SetWindowMouseGrab | Window.MouseGrabbed (set) |  |
| SDL_GetWindowKeyboardGrab | function | Video.SDL_GetWindowKeyboardGrab | Window.KeyboardGrabbed (get) |  |
| SDL_GetWindowMouseGrab | function | Video.SDL_GetWindowMouseGrab | Window.MouseGrabbed (get) |  |
| SDL_GetGrabbedWindow | function | Video.SDL_GetGrabbedWindow | Window.GrabbedWindow | Non-owning; null when none |
| SDL_SetWindowMouseRect | function | Video.SDL_SetWindowMouseRect | Window.MouseConfinementRect (set) | null clears |
| SDL_GetWindowMouseRect | function | Video.SDL_GetWindowMouseRect | Window.MouseConfinementRect (get) | Null pointer -> null |
| SDL_SetWindowParent | function | Video.SDL_SetWindowParent | Window.SetParent | null clears |
| SDL_SetWindowModal | function | Video.SDL_SetWindowModal | Window.SetModal | Requires a parent window |
| SDL_SetWindowFocusable | function | Video.SDL_SetWindowFocusable | Window.SetFocusable |  |
| SDL_SetWindowHitTest | function | Video.SDL_SetWindowHitTest | Window.SetHitTest | GCHandle + UnmanagedCallersOnly trampoline; exceptions swallowed to Normal |
| SDL_SetWindowShape | function | Video.SDL_SetWindowShape | Window.SetShape |  |
| SDL_SetWindowProgressState | function | Video.SDL_SetWindowProgressState | Window.ProgressState (set) |  |
| SDL_GetWindowProgressState | function | Video.SDL_GetWindowProgressState | Window.ProgressState (get) |  |
| SDL_SetWindowProgressValue | function | Video.SDL_SetWindowProgressValue | Window.ProgressValue (set) |  |
| SDL_GetWindowProgressValue | function | Video.SDL_GetWindowProgressValue | Window.ProgressValue (get) |  |
| SDL_ScreenSaverEnabled | function | Video.SDL_ScreenSaverEnabled | ScreenSaver.Enabled (get) |  |
| SDL_EnableScreenSaver | function | Video.SDL_EnableScreenSaver | ScreenSaver.Enabled (set) |  |
| SDL_DisableScreenSaver | function | Video.SDL_DisableScreenSaver | ScreenSaver.Enabled (set) |  |
| SDL_WindowHasSurface | function | Video.SDL_WindowHasSurface | Window.HasSurface |  |
| SDL_UpdateWindowSurfaceRects | function | Video.SDL_UpdateWindowSurfaceRects | Window.UpdateSurfaceRects |  |
| SDL_SetWindowSurfaceVSync | function | Video.SDL_SetWindowSurfaceVSync | Window.SurfaceVSyncInterval (set) |  |
| SDL_GetWindowSurfaceVSync | function | Video.SDL_GetWindowSurfaceVSync | Window.SurfaceVSyncInterval (get) |  |
| SDL_GL_LoadLibrary | function | Video.SDL_GL_LoadLibrary | Gl.LoadLibrary |  |
| SDL_GL_GetProcAddress | function | Video.SDL_GL_GetProcAddress | Gl.GetProcAddress | Returns nint |
| SDL_GL_UnloadLibrary | function | Video.SDL_GL_UnloadLibrary | Gl.UnloadLibrary |  |
| SDL_GL_ExtensionSupported | function | Video.SDL_GL_ExtensionSupported | Gl.ExtensionSupported |  |
| SDL_GL_ResetAttributes | function | Video.SDL_GL_ResetAttributes | Gl.ResetAttributes |  |
| SDL_GL_SetAttribute | function | Video.SDL_GL_SetAttribute | Gl.SetAttribute |  |
| SDL_GL_GetAttribute | function | Video.SDL_GL_GetAttribute | Gl.GetAttribute |  |
| SDL_GL_CreateContext | function | Video.SDL_GL_CreateContext | Window.CreateGlContext | Owning GlContext wrapper |
| SDL_GL_MakeCurrent | function | Video.SDL_GL_MakeCurrent | GlContext.MakeCurrent |  |
| SDL_GL_GetCurrentWindow | function | Video.SDL_GL_GetCurrentWindow | GlContext.CurrentWindow | Non-owning; null when none current |
| SDL_GL_GetCurrentContext | function | Video.SDL_GL_GetCurrentContext | GlContext.Current | Non-owning; null when none current |
| SDL_GL_SetSwapInterval | function | Video.SDL_GL_SetSwapInterval | Gl.SwapInterval (set) |  |
| SDL_GL_GetSwapInterval | function | Video.SDL_GL_GetSwapInterval | Gl.SwapInterval (get) |  |
| SDL_GL_SwapWindow | function | Video.SDL_GL_SwapWindow | Window.GlSwap |  |
| SDL_GL_DestroyContext | function | Video.SDL_GL_DestroyContext | GlContext.Dispose |  |
| SDL_EGL_GetProcAddress | function | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_EGL_GetCurrentDisplay | function | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_EGL_GetCurrentConfig | function | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_EGL_GetWindowSurface | function | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_EGL_SetAttributeCallbacks | function | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_ProgressState | enum | Video.SDL_ProgressState | ProgressState | |
| SDL_GLContext | typedef | Video.SDL_GLContextState | GlContext | Opaque pointer struct marker (SDL_GLContextState) |
| SDL_GLAttr | enum | Video.SDL_GLAttr | GlAttribute | |
| SDL_GLProfile | typedef | Video.SDL_GLProfile | GlProfile | |
| SDL_GLContextFlag | typedef | Video.SDL_GLContextFlag | GlContextFlags | [Flags] |
| SDL_GLContextReleaseFlag | typedef | Video.SDL_GLContextReleaseFlag | GlContextReleaseBehavior | |
| SDL_GLContextResetNotification | typedef | Video.SDL_GLContextResetNotification | GlContextResetNotification | |
| SDL_EGLDisplay / SDL_EGLConfig / SDL_EGLSurface / SDL_EGLAttrib / SDL_EGLint | typedef (5) | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_EGLAttribArrayCallback / SDL_EGLIntArrayCallback | callback (2) | - | - | Platform: EGL/mobile-specific, not exposed |
| SDL_HitTestResult | enum | Video.SDL_HitTestResult | HitTestResult | |
| SDL_HitTest | callback | Video.SDL_SetWindowHitTest (delegate* unmanaged param) | Window.HitTestHandler | GCHandle + UnmanagedCallersOnly trampoline |
| SDL_WINDOW_SURFACE_VSYNC_DISABLED / SDL_WINDOW_SURFACE_VSYNC_ADAPTIVE | macro (2) | Video.SDL_WINDOW_SURFACE_VSYNC_DISABLED / SDL_WINDOW_SURFACE_VSYNC_ADAPTIVE | - | Named int constants; usable directly with Window.SurfaceVSyncInterval |
| SDL_PROP_GLOBAL_VIDEO_WAYLAND_WL_DISPLAY_POINTER | macro | - | - | Niche: property string constant; platform |
| SDL_PROP_DISPLAY_* | macro (4) | Video.SDL_PROP_DISPLAY_* | DisplayProperties.* | 4/4 exposed managed |
| SDL_PROP_WINDOW_CREATE_* | macro (38) | Video.SDL_PROP_WINDOW_CREATE_* | WindowProperties.Create* | 38/38 exposed managed |
| SDL_PROP_WINDOW_* | macro (37) | Video.SDL_PROP_WINDOW_* | WindowProperties.* | 37/37 exposed managed (post-create query names) |

## SDL_vulkan.h ✅

| SDL Symbol | Kind | Native Wrapper | Managed Wrapper | Notes |
|---|---|---|---|---|
| SDL_Vulkan_LoadLibrary | function | Vulkan.SDL_Vulkan_LoadLibrary | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_GetVkGetInstanceProcAddr | function | Vulkan.SDL_Vulkan_GetVkGetInstanceProcAddr | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_UnloadLibrary | function | Vulkan.SDL_Vulkan_UnloadLibrary | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_GetInstanceExtensions | function | Vulkan.SDL_Vulkan_GetInstanceExtensions | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_CreateSurface | function | Vulkan.SDL_Vulkan_CreateSurface | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_DestroySurface | function | Vulkan.SDL_Vulkan_DestroySurface | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
| SDL_Vulkan_GetPresentationSupport | function | Vulkan.SDL_Vulkan_GetPresentationSupport | [VulkanLibrary](src/SdlSharp/Graphics/VulkanLibrary.cs) | Implemented; see managed source for ownership and lifetime contracts. |
