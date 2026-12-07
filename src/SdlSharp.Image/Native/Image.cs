using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Native;
// ReSharper disable InconsistentNaming

[assembly: DisableRuntimeMarshalling]

namespace SdlSharp.Image.Native;

public struct IMG_AnimationEncoder;
public struct IMG_AnimationDecoder;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct IMG_Animation
{
    public int w;
    public int h;
    public int count;
    public SDL_Surface** frames;
    public int* delays;
}

public enum IMG_AnimationDecoderStatus : int
{
    IMG_DECODER_STATUS_INVALID = -1,
    IMG_DECODER_STATUS_OK = 0,
    IMG_DECODER_STATUS_FAILED = 1,
    IMG_DECODER_STATUS_COMPLETE = 2,
}

public static unsafe partial class Image
{
    public const string Sdl3Image = "SDL3_image";

    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING = "SDL_image.animation_encoder.create.filename";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER = "SDL_image.animation_encoder.create.iostream";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN = "SDL_image.animation_encoder.create.iostream.autoclose";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_TYPE_STRING = "SDL_image.animation_encoder.create.type";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_QUALITY_NUMBER = "SDL_image.animation_encoder.create.quality";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_NUMERATOR_NUMBER = "SDL_image.animation_encoder.create.timebase.numerator";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER = "SDL_image.animation_encoder.create.timebase.denominator";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_AVIF_MAX_THREADS_NUMBER = "SDL_image.animation_encoder.create.avif.max_threads";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_AVIF_KEYFRAME_INTERVAL_NUMBER = "SDL_image.animation_encoder.create.avif.keyframe_interval";
    public const string IMG_PROP_ANIMATION_ENCODER_CREATE_GIF_USE_LUT_BOOLEAN = "SDL_image.animation_encoder.create.gif.use_lut";

    public const string IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING = "SDL_image.animation_decoder.create.filename";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER = "SDL_image.animation_decoder.create.iostream";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN = "SDL_image.animation_decoder.create.iostream.autoclose";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_TYPE_STRING = "SDL_image.animation_decoder.create.type";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_NUMERATOR_NUMBER = "SDL_image.animation_decoder.create.timebase.numerator";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER = "SDL_image.animation_decoder.create.timebase.denominator";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_MAX_THREADS_NUMBER = "SDL_image.animation_decoder.create.avif.max_threads";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_ALLOW_INCREMENTAL_BOOLEAN = "SDL_image.animation_decoder.create.avif.allow_incremental";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_AVIF_ALLOW_PROGRESSIVE_BOOLEAN = "SDL_image.animation_decoder.create.avif.allow_progressive";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_GIF_TRANSPARENT_COLOR_INDEX_NUMBER = "SDL_image.animation_encoder.create.gif.transparent_color_index";
    public const string IMG_PROP_ANIMATION_DECODER_CREATE_GIF_NUM_COLORS_NUMBER = "SDL_image.animation_encoder.create.gif.num_colors";

    public const string IMG_PROP_METADATA_IGNORE_PROPS_BOOLEAN = "SDL_image.metadata.ignore_props";
    public const string IMG_PROP_METADATA_DESCRIPTION_STRING = "SDL_image.metadata.description";
    public const string IMG_PROP_METADATA_COPYRIGHT_STRING = "SDL_image.metadata.copyright";
    public const string IMG_PROP_METADATA_TITLE_STRING = "SDL_image.metadata.title";
    public const string IMG_PROP_METADATA_AUTHOR_STRING = "SDL_image.metadata.author";
    public const string IMG_PROP_METADATA_CREATION_TIME_STRING = "SDL_image.metadata.creation_time";
    public const string IMG_PROP_METADATA_FRAME_COUNT_NUMBER = "SDL_image.metadata.frame_count";
    public const string IMG_PROP_METADATA_LOOP_COUNT_NUMBER = "SDL_image.metadata.loop_count";

    // Version

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_Version")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int IMG_Version();

    // Generic surface / texture / GPU texture loading

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_Load")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_Load(ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_Load_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_Load_IO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadTyped_IO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Texture* IMG_LoadTexture(SDL_Renderer* renderer, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTexture_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Texture* IMG_LoadTexture_IO(SDL_Renderer* renderer, SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTextureTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Texture* IMG_LoadTextureTyped_IO(SDL_Renderer* renderer, SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_GPUTexture* IMG_LoadGPUTexture(SDL_GPUDevice* device, SDL_GPUCopyPass* copy_pass, ReadOnlySpan<byte> file, int* width, int* height);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadGPUTexture_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_GPUTexture* IMG_LoadGPUTexture_IO(SDL_GPUDevice* device, SDL_GPUCopyPass* copy_pass, SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, int* width, int* height);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadGPUTextureTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_GPUTexture* IMG_LoadGPUTextureTyped_IO(SDL_GPUDevice* device, SDL_GPUCopyPass* copy_pass, SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type, int* width, int* height);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_GetClipboardImage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_GetClipboardImage();

    // Format probing

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isANI")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isANI(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isAVIF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isAVIF(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isCUR")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isCUR(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isBMP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isBMP(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isGIF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isGIF(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isICO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isICO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isJPG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isJPG(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isJXL")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isJXL(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isLBM")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isLBM(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isPCX")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isPCX(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isPNG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isPNG(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isPNM")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isPNM(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isSVG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isSVG(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isQOI")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isQOI(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isTIF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isTIF(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isWEBP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isWEBP(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isXCF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isXCF(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isXPM")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isXPM(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_isXV")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_isXV(SDL_IOStream* src);

    // Format-specific surface loading

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAVIF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadAVIF_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadBMP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadBMP_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadCUR_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadCUR_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadGIF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadGIF_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadICO_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadICO_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadJPG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadJPG_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadJXL_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadJXL_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadLBM_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadLBM_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadPCX_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadPCX_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadPNG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadPNG_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadPNM_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadPNM_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadSVG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadSVG_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadSizedSVG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadSizedSVG_IO(SDL_IOStream* src, int width, int height);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadQOI_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadQOI_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTGA_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadTGA_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadTIF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadTIF_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadWEBP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadWEBP_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadXCF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadXCF_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadXPM_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadXPM_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadXV_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_LoadXV_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_ReadXPMFromArray")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_ReadXPMFromArray(byte** xpm);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_ReadXPMFromArrayToRGB888")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Surface* IMG_ReadXPMFromArrayToRGB888(byte** xpm);

    // Surface saving

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_Save")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_Save(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveTyped_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAVIF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAVIF(SDL_Surface* surface, ReadOnlySpan<byte> file, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAVIF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAVIF_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveBMP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveBMP(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveBMP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveBMP_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveCUR")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveCUR(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveCUR_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveCUR_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveGIF")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveGIF(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveGIF_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveGIF_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveICO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveICO(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveICO_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveICO_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveJPG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveJPG(SDL_Surface* surface, ReadOnlySpan<byte> file, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveJPG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveJPG_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SavePNG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SavePNG(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SavePNG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SavePNG_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveTGA")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveTGA(SDL_Surface* surface, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveTGA_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveTGA_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveWEBP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveWEBP(SDL_Surface* surface, ReadOnlySpan<byte> file, float quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveWEBP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveWEBP_IO(SDL_Surface* surface, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, float quality);

    // Whole animations

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAnimation")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadAnimation(ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadAnimation_IO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAnimationTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadAnimationTyped_IO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadANIAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadANIAnimation_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAPNGAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadAPNGAnimation_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadAVIFAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadAVIFAnimation_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadGIFAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadGIFAnimation_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_LoadWEBPAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_Animation* IMG_LoadWEBPAnimation_IO(SDL_IOStream* src);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAnimation")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAnimation(IMG_Animation* anim, ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAnimationTyped_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAnimationTyped_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveANIAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveANIAnimation_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAPNGAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAPNGAnimation_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveAVIFAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveAVIFAnimation_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveGIFAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveGIFAnimation_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_SaveWEBPAnimation_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_SaveWEBPAnimation_IO(IMG_Animation* anim, SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, int quality);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimatedCursor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_Cursor* IMG_CreateAnimatedCursor(IMG_Animation* anim, int hot_x, int hot_y);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_FreeAnimation")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void IMG_FreeAnimation(IMG_Animation* anim);

    // Streaming animation encoder

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationEncoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoder(ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationEncoder_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoder_IO(SDL_IOStream* dst, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationEncoderWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoderWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_AddAnimationEncoderFrame")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_AddAnimationEncoderFrame(IMG_AnimationEncoder* encoder, SDL_Surface* surface, ulong duration);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CloseAnimationEncoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_CloseAnimationEncoder(IMG_AnimationEncoder* encoder);

    // Streaming animation decoder

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoder(ReadOnlySpan<byte> file);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationDecoder_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoder_IO(SDL_IOStream* src, [MarshalAs(UnmanagedType.U1)] bool closeio, ReadOnlySpan<byte> type);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CreateAnimationDecoderWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoderWithProperties(SDL_PropertiesID props);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_GetAnimationDecoderProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SDL_PropertiesID IMG_GetAnimationDecoderProperties(IMG_AnimationDecoder* decoder);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_GetAnimationDecoderFrame")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_GetAnimationDecoderFrame(IMG_AnimationDecoder* decoder, SDL_Surface** frame, ulong* duration);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_GetAnimationDecoderStatus")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IMG_AnimationDecoderStatus IMG_GetAnimationDecoderStatus(IMG_AnimationDecoder* decoder);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_ResetAnimationDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_ResetAnimationDecoder(IMG_AnimationDecoder* decoder);

    [LibraryImport(Sdl3Image, EntryPoint = "IMG_CloseAnimationDecoder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool IMG_CloseAnimationDecoder(IMG_AnimationDecoder* decoder);
}
