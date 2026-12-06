namespace SdlSharp.Graphics;

/// <summary>A camera-owned frame. Its surface is valid only until this lease is disposed.</summary>
public sealed unsafe class CameraFrame : IDisposable
{
    private readonly SdlScope _release;
    /// <summary>The frame's SDL timestamp in nanoseconds.</summary>
    public ulong TimestampNanoseconds { get; }
    /// <summary>The borrowed image, invalidated when this lease is released.</summary>
    public Surface Surface { get; }

    internal CameraFrame(NativeLifetime camera, Native.SDL_Surface* surface, ulong timestamp, Action releaseFrame)
    {
        camera.AddLease();
        try
        {
            Surface = new Surface(surface, ownsHandle: false, parent: camera);
        }
        catch
        {
            camera.RemoveLease();
            throw;
        }

        TimestampNanoseconds = timestamp;
        _release = new SdlScope(() =>
        {
            Surface.Lifetime.EnsureCanDestroy();
            releaseFrame();
            Surface.Lifetime.Invalidate();
            camera.RemoveLease();
        }, threadAffine: false);
    }

    /// <summary>Returns this frame to the camera exactly once.</summary>
    public void Dispose() => _release.Dispose();
}
