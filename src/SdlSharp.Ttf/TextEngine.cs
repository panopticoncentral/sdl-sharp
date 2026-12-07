using System.Runtime.CompilerServices;
using SdlSharp.Graphics;
using SdlSharp.Graphics.Gpu;
using SdlSharp.Ttf.Native;
using SDL_FPoint = SdlSharp.Native.SDL_FPoint;
using static SdlSharp.Native.Common;
using static SdlSharp.Ttf.Native.Ttf;

namespace SdlSharp.Ttf;

/// <summary>
/// Base class for SDL3_ttf text engines (<c>TTF_TextEngine</c>) that render <see cref="TtfText"/> objects.
/// </summary>
public abstract unsafe class TextEngine : IDisposable, IEquatable<TextEngine>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    private readonly NativeLifetime? _viewParent;
    private TTF_TextEngine* _handle;

    internal TTF_TextEngine* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    internal TextEngine(TTF_TextEngine* handle, bool ownsHandle, bool threadAffine, NativeLifetime? parent = null)
    {
        _handle = handle;
        Lifetime = NativeLifetime.Get(typeof(TextEngine), (nint)handle, ownsHandle, threadAffine: threadAffine, parent: parent);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : parent;
    }

    /// <summary>Creates a new <see cref="TtfText"/> bound to this text engine.</summary>
    public TtfText CreateText(Font font, string? text = null) => TtfText.Create(this, font, text);

    /// <summary>Creates a new <see cref="TtfText"/> bound to this text engine from UTF-8 bytes.</summary>
    public TtfText CreateText(Font font, ReadOnlySpan<byte> utf8Text) => TtfText.Create(this, font, utf8Text);

    /// <summary>Destroys the underlying native text engine.</summary>
    protected abstract void DestroyNative(TTF_TextEngine* handle);

    /// <inheritdoc/>
    public bool Equals(TextEngine? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is TextEngine other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two text engine wrappers by underlying native identity.</summary>
    public static bool operator ==(TextEngine? left, TextEngine? right) => Equals(left, right);
    /// <summary>Compares two text engine wrappers by underlying native identity.</summary>
    public static bool operator !=(TextEngine? left, TextEngine? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            var handle = _handle;
            Lifetime.Release(() => DestroyNative(handle));
        }

        _handle = null;
        GC.SuppressFinalize(this);
    }
}

/// <summary>Borrowed view of an existing <see cref="TextEngine"/> returned by <see cref="TtfText.Engine"/>.</summary>
internal sealed unsafe class BorrowedTextEngine : TextEngine
{
    internal BorrowedTextEngine(TTF_TextEngine* handle, NativeLifetime? parent)
        : base(handle, ownsHandle: false, threadAffine: false, parent: parent)
    {
    }

    protected override void DestroyNative(TTF_TextEngine* handle) { }
}

/// <summary>
/// A text engine that draws <see cref="TtfText"/> objects directly onto <see cref="Surface"/> targets.
/// </summary>
public sealed unsafe class SurfaceTextEngine : TextEngine
{
    private SurfaceTextEngine(TTF_TextEngine* handle)
        : base(handle, ownsHandle: true, threadAffine: false)
    {
    }

    /// <summary>Creates a new surface text engine.</summary>
    public static SurfaceTextEngine Create() => new(Check(TTF_CreateSurfaceTextEngine()));

    /// <summary>Draws <paramref name="text"/> onto <paramref name="destination"/> at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public void Draw(TtfText text, int x, int y, Surface destination)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(destination);
        _ = Handle;
        Check(TTF_DrawSurfaceText(text.Handle, x, y, destination.Handle));
    }

    /// <inheritdoc/>
    protected override void DestroyNative(TTF_TextEngine* handle) => TTF_DestroySurfaceTextEngine(handle);
}

/// <summary>
/// A text engine backed by an SDL 2D <see cref="Renderer"/> and glyph texture atlas.
/// Must be disposed before its associated <see cref="Renderer"/>.
/// </summary>
public sealed unsafe class RendererTextEngine : TextEngine
{
    /// <summary>Property: the <c>SDL_Renderer*</c> pointer (pointer).</summary>
    public const string PropCreateRenderer = TTF_PROP_RENDERER_TEXT_ENGINE_RENDERER;
    /// <summary>Property: atlas texture dimension in pixels (number).</summary>
    public const string PropCreateAtlasTextureSize = TTF_PROP_RENDERER_TEXT_ENGINE_ATLAS_TEXTURE_SIZE;

    private RendererTextEngine(TTF_TextEngine* handle, NativeLifetime? rendererLifetime)
        : base(handle, ownsHandle: true, threadAffine: true, parent: rendererLifetime)
    {
        if (rendererLifetime != null)
        {
            rendererLifetime.AddLease();
            Lifetime.AddCleanup(rendererLifetime.RemoveLease);
        }
    }

    /// <summary>Creates a renderer text engine attached to <paramref name="renderer"/>.</summary>
    public static RendererTextEngine Create(Renderer renderer, int? atlasTextureSize = null)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        var rendererHandle = renderer.Handle;
        TTF_TextEngine* native;
        if (atlasTextureSize is { } size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size, nameof(atlasTextureSize));
            using var props = new PropertyGroup();
            props.SetPointer(PropCreateRenderer, (nint)rendererHandle);
            props.SetNumber(PropCreateAtlasTextureSize, size);
            native = Check(TTF_CreateRendererTextEngineWithProperties(props.Id));
        }
        else
        {
            native = Check(TTF_CreateRendererTextEngine(rendererHandle));
        }

        return new RendererTextEngine(native, renderer.Lifetime);
    }

    /// <summary>Creates a renderer text engine configured via SDL properties.</summary>
    public static RendererTextEngine Create(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        var rendererPtr = properties.GetPointer(PropCreateRenderer);
        NativeLifetime? rendererLifetime = rendererPtr != 0
            ? NativeLifetime.Get(typeof(Renderer), rendererPtr, owns: false, threadAffine: true)
            : null;
        return new RendererTextEngine(Check(TTF_CreateRendererTextEngineWithProperties(properties.Id)), rendererLifetime);
    }

    /// <summary>Draws <paramref name="text"/> using the associated 2D renderer at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public void Draw(TtfText text, float x, float y)
    {
        ArgumentNullException.ThrowIfNull(text);
        _ = Handle;
        Check(TTF_DrawRendererText(text.Handle, x, y));
    }

    /// <inheritdoc/>
    protected override void DestroyNative(TTF_TextEngine* handle) => TTF_DestroyRendererTextEngine(handle);
}

/// <summary>
/// A single draw sequence in a GPU text atlas linked list (<c>TTF_GPUAtlasDrawSequence</c>).
/// Valid only while the source <see cref="TtfText"/> is not modified or destroyed.
/// </summary>
public readonly unsafe ref struct GpuTextDrawSequence
{
    private readonly GpuDevice _device;
    private readonly NativeLifetime _engineLifetime;
    private readonly TTF_GPUAtlasDrawSequence* _native;

    internal GpuTextDrawSequence(GpuDevice device, NativeLifetime engineLifetime, TTF_GPUAtlasDrawSequence* native)
    {
        _device = device;
        _engineLifetime = engineLifetime;
        _native = native;
    }

    /// <summary>Gets the atlas <see cref="GpuTexture"/> as a borrowed view owned by the GPU text engine.</summary>
    public GpuTexture AtlasTexture =>
        new(_device, _native->atlas_texture, ownsHandle: false, parent: _engineLifetime);

    /// <summary>Gets the vertex XY positions (positive X right, positive Y up in SDL GPU convention).</summary>
    public ReadOnlySpan<FPoint> Positions =>
        new(Unsafe.AsPointer(ref Unsafe.AsRef<FPoint>(_native->xy)), _native->num_vertices);

    /// <summary>Gets the normalized UV texture coordinates matching <see cref="Positions"/>.</summary>
    public ReadOnlySpan<FPoint> TexCoords =>
        new(Unsafe.AsPointer(ref Unsafe.AsRef<FPoint>(_native->uv)), _native->num_vertices);

    /// <summary>Gets the triangle index buffer for this atlas sequence.</summary>
    public ReadOnlySpan<int> Indices => new(_native->indices, _native->num_indices);

    /// <summary>Gets the glyph image type stored in <see cref="AtlasTexture"/>.</summary>
    public GlyphImageType ImageType => (GlyphImageType)_native->image_type;

    /// <summary>Gets whether another sequence follows this one.</summary>
    public bool HasNext => _native->next != null;

    /// <summary>Gets the next sequence in the linked list, or throws if <see cref="HasNext"/> is <c>false</c>.</summary>
    public GpuTextDrawSequence Next
    {
        get
        {
            if (_native->next == null) throw new InvalidOperationException("No next GPU draw sequence.");
            return new GpuTextDrawSequence(_device, _engineLifetime, _native->next);
        }
    }
}

/// <summary>
/// Zero-allocation enumerable over the <see cref="GpuTextDrawSequence"/> linked list returned by <see cref="GpuTextEngine.GetDrawData"/>.
/// </summary>
public readonly unsafe ref struct GpuTextDrawData
{
    private readonly GpuDevice _device;
    private readonly NativeLifetime _engineLifetime;
    private readonly TTF_GPUAtlasDrawSequence* _head;

    internal GpuTextDrawData(GpuDevice device, NativeLifetime engineLifetime, TTF_GPUAtlasDrawSequence* head)
    {
        _device = device;
        _engineLifetime = engineLifetime;
        _head = head;
    }

    /// <summary>Gets whether there are no draw sequences (for example, empty text).</summary>
    public bool IsEmpty => _head == null;

    /// <summary>Returns a struct enumerator for <c>foreach</c> iteration.</summary>
    public Enumerator GetEnumerator() => new(_device, _engineLifetime, _head);

    /// <summary>Ref-struct enumerator over <see cref="GpuTextDrawSequence"/> nodes.</summary>
    public ref struct Enumerator
    {
        private readonly GpuDevice _device;
        private readonly NativeLifetime _engineLifetime;
        private TTF_GPUAtlasDrawSequence* _next;
        private TTF_GPUAtlasDrawSequence* _current;

        internal Enumerator(GpuDevice device, NativeLifetime engineLifetime, TTF_GPUAtlasDrawSequence* head)
        {
            _device = device;
            _engineLifetime = engineLifetime;
            _next = head;
            _current = null;
        }

        /// <summary>Gets the current draw sequence.</summary>
        public readonly GpuTextDrawSequence Current => new(_device, _engineLifetime, _current);

        /// <summary>Advances to the next draw sequence.</summary>
        public bool MoveNext()
        {
            if (_next == null) return false;
            _current = _next;
            _next = _next->next;
            return true;
        }
    }
}

/// <summary>
/// A text engine backed by an SDL <see cref="GpuDevice"/> that produces textured glyph geometry via <see cref="GetDrawData"/>.
/// Must be disposed before its associated <see cref="GpuDevice"/>.
/// </summary>
public sealed unsafe class GpuTextEngine : TextEngine
{
    /// <summary>Property: the <c>SDL_GPUDevice*</c> pointer (pointer).</summary>
    public const string PropCreateDevice = TTF_PROP_GPU_TEXT_ENGINE_DEVICE;
    /// <summary>Property: atlas texture dimension in pixels (number).</summary>
    public const string PropCreateAtlasTextureSize = TTF_PROP_GPU_TEXT_ENGINE_ATLAS_TEXTURE_SIZE;

    private readonly GpuDevice _device;

    private GpuTextEngine(TTF_TextEngine* handle, GpuDevice device)
        : base(handle, ownsHandle: true, threadAffine: false, parent: device.Lifetime)
    {
        _device = device;
        device.Lifetime.AddLease();
        Lifetime.AddCleanup(device.Lifetime.RemoveLease);
    }

    /// <summary>Creates a GPU text engine attached to <paramref name="device"/>.</summary>
    public static GpuTextEngine Create(GpuDevice device, int? atlasTextureSize = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        var deviceHandle = device.Handle;
        TTF_TextEngine* native;
        if (atlasTextureSize is { } size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size, nameof(atlasTextureSize));
            using var props = new PropertyGroup();
            props.SetPointer(PropCreateDevice, (nint)deviceHandle);
            props.SetNumber(PropCreateAtlasTextureSize, size);
            native = Check(TTF_CreateGPUTextEngineWithProperties(props.Id));
        }
        else
        {
            native = Check(TTF_CreateGPUTextEngine(deviceHandle));
        }

        return new GpuTextEngine(native, device);
    }

    /// <summary>Creates a GPU text engine configured via SDL properties alongside its owning <see cref="GpuDevice"/>.</summary>
    public static GpuTextEngine Create(GpuDevice device, PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(properties);
        if (properties.GetPointer(PropCreateDevice) == 0)
        {
            properties.SetPointer(PropCreateDevice, (nint)device.Handle);
        }

        return new GpuTextEngine(Check(TTF_CreateGPUTextEngineWithProperties(properties.Id)), device);
    }

    /// <summary>Gets or sets the vertex winding order of generated triangle geometry.</summary>
    public GpuTextEngineWinding Winding
    {
        get => (GpuTextEngineWinding)TTF_GetGPUTextEngineWinding(Handle);
        set => TTF_SetGPUTextEngineWinding(Handle, (TTF_GPUTextEngineWinding)value);
    }

    /// <summary>
    /// Gets the atlas textures, vertex positions/UVs, and indices needed to render <paramref name="text"/> via SDL GPU.
    /// The returned data remains valid until <paramref name="text"/> is modified, updated, or disposed.
    /// </summary>
    public GpuTextDrawData GetDrawData(TtfText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _ = Handle;
        var head = TTF_GetGPUTextDrawData(text.Handle);
        return new GpuTextDrawData(_device, Lifetime, head);
    }

    /// <inheritdoc/>
    protected override void DestroyNative(TTF_TextEngine* handle) => TTF_DestroyGPUTextEngine(handle);
}
