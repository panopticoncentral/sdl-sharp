using SdlSharp.Graphics.Gpu;
using static SdlSharp.ImGui.Native;
namespace SdlSharp.ImGui;

/// <summary>A backend ID or a guarded deferred ImGui texture reference. Borrowed atlas references expire on the next frame.</summary>
public readonly unsafe struct TextureReference
{
    private readonly IGSharp_TextureRef _value;
    private readonly Lifetime? _dataLifetime;
    private readonly Lifetime? _snapshotLifetime;
    internal readonly GpuTextureReference? GpuTexture;
    private readonly Context? _frameContext;
    private readonly int _frame;
    private readonly int _frameVersion;

    internal IGSharp_TextureRef Value
    {
        get
        {
            _dataLifetime?.Check();
            _snapshotLifetime?.Check();
            if (_dataLifetime != null &&
                ((_frameVersion >= 0 && _dataLifetime.EffectiveFrameVersion != _frameVersion) ||
                 (_frame >= 0 && (_frameContext is not { IsCurrent: true } || IGSharp_GetFrameCount() != _frame))))
                throw new InvalidOperationException("The atlas texture reference expired. Query it again for this frame.");
            GpuTexture?.Check();
            return _value;
        }
    }

    /// <summary>Resolves the backend ID, or zero before upload.</summary>
    public ulong Id { get { var value = Value; return value.Data == null ? value.ID : IGSharp_TextureData_GetTexID(value.Data); } }

    internal TextureReference(IGSharp_TextureData* data) : this(new IGSharp_TextureRef(data)) { }

    internal TextureReference(IGSharp_TextureRef value, Lifetime? snapshot = null, GpuTextureReference? gpuTexture = null)
    {
        _value = value;
        _snapshotLifetime = snapshot;
        GpuTexture = gpuTexture;
        _dataLifetime = value.Data == null ? null : Lifetime.Capture(value.Data,
            Context.TryGetCurrent() is null ? null : Lifetime.Capture(IGSharp_GetIO()->Fonts));
        var isBorrowedFrameRef = _dataLifetime != null && !_dataLifetime.Owned && snapshot == null;
        _frameVersion = isBorrowedFrameRef ? _dataLifetime!.EffectiveFrameVersion : -1;
        _frameContext = isBorrowedFrameRef ? Context.TryGetCurrent() : null;
        _frame = _frameContext != null ? IGSharp_GetFrameCount() : -1;
    }

    /// <summary>Creates a reference to an application-owned backend ID. Keep the GPU resource alive through rendering.</summary>
    public TextureReference(ulong id) { _value = new(id); _dataLifetime = null; _snapshotLifetime = null; GpuTexture = null; _frameContext = null; _frame = -1; _frameVersion = -1; }

    private TextureReference(GpuTexture texture) : this((ulong)texture.NativeHandle) => GpuTexture = new(texture);

    /// <summary>Converts an application-owned backend ID.</summary>
    public static implicit operator TextureReference(ulong id) => new(id);

    /// <summary>Converts a GPU texture. Recording it retains its native lifetime through the draw list and its snapshots.</summary>
    public static implicit operator TextureReference(GpuTexture texture) { ArgumentNullException.ThrowIfNull(texture); return new(texture); }

    /// <summary>Converts a guarded texture view.</summary>
    public static implicit operator TextureReference(TextureData texture) => texture.Reference;
}
