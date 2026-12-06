namespace SdlSharp.Graphics;

/// <summary>A pixel mapping valid until disposed. Spans obtained from it must not outlive the mapping.</summary>
public sealed unsafe class PixelLock : IDisposable
{
    private nint _pixels;
    private int _disposed;
    private readonly SdlScope _release;
    private readonly int _thread = Environment.CurrentManagedThreadId;

    /// <summary>Bytes between row starts.</summary>
    public int Pitch { get; }
    /// <summary>Accessible bytes in each row, excluding padding.</summary>
    public int RowBytes { get; }
    /// <summary>The number of rows.</summary>
    public int Height { get; }

    internal PixelLock(nint pixels, int pitch, int rowBytes, int height, Action release)
    {
        _pixels = pixels;
        Pitch = pitch;
        RowBytes = rowBytes;
        Height = height;
        _release = new SdlScope(() =>
        {
            Volatile.Write(ref _disposed, 1);
            _pixels = 0;
            release();
        });
    }

    /// <summary>Returns one row without exposing padding beyond the locked rectangle.</summary>
    public Span<byte> GetRowSpan(int row)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        if (_thread != Environment.CurrentManagedThreadId) throw new InvalidOperationException("Use the mapping on its acquiring thread.");
        if ((uint)row >= (uint)Height) throw new ArgumentOutOfRangeException(nameof(row));
        if (_pixels == 0)
            return RowBytes == 0 ? Span<byte>.Empty : throw new InvalidOperationException("This surface has no backing pixel buffer.");
        return new Span<byte>((byte*)_pixels + checked((nint)row * Pitch), RowBytes);
    }

    /// <summary>Releases this mapping exactly once.</summary>
    public void Dispose() => _release.Dispose();
}
