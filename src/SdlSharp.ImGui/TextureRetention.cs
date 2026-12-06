using static SdlSharp.ImGui.Native;
namespace SdlSharp.ImGui;

// QueueUserData prevents ImGui from recycling never-uploaded textures while a
// snapshot still refers to them. The managed backend also defers GPU destruction.
internal static unsafe class TextureRetention
{
    private sealed class Entry(nint pointer, Context? context)
    {
        internal readonly nint Pointer = pointer;
        internal readonly Context? Context = context;
        internal int Count = 1;
    }

    private static readonly Lock Sync = new();
    private static readonly Dictionary<nint, Entry> Entries = [];

    internal static bool IsRetained(IGSharp_TextureData* pointer)
    {
        lock (Sync) return Entries.ContainsKey((nint)pointer);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "Each lease transfers to its returned ReleaseAction, or is released if registration fails.")]
    internal static IDisposable Retain(IGSharp_TextureData* pointer, Lifetime owner)
    {
        var key = (nint)pointer;
        var lease = SdlSharp.ImGui.Lifetime.Capture(pointer).RetainFor(owner);
        Entry entry;
        try
        {
            lock (Sync)
            {
                if (Entries.TryGetValue(key, out var existing))
                {
                    existing.Count++;
                    entry = existing;
                }
                else
                {
                    if (IGSharp_TextureData_GetQueueUserData(pointer) != null)
                        throw new InvalidOperationException("The texture already belongs to a different render queue.");
                    entry = new(key, owner.Context);
                    Entries.Add(key, entry);
                    IGSharp_TextureData_SetQueueUserData(pointer, (void*)1);
                }
            }
        }
        catch { lease.Dispose(); throw; }
        return new ReleaseAction(() =>
        {
            var remove = false;
            lock (Sync)
            {
                if (--entry.Count == 0)
                {
                    Entries.Remove(entry.Pointer);
                    remove = true;
                }
            }
            if (remove) IGSharp_TextureData_SetQueueUserData((IGSharp_TextureData*)entry.Pointer, null);
            lease.Dispose();
        });
    }

    internal static IDisposable DeferDestruction(Context? context = null)
    {
        context ??= Context.TryGetCurrent();
        List<nint>? pending = null;
        lock (Sync)
        {
            if (Entries.Count == 0) return NoOpDisposable.Instance;
            foreach (var entry in Entries.Values)
            {
                if (context != null && entry.Context != null && !ReferenceEquals(entry.Context, context)) continue;
                var pointer = (IGSharp_TextureData*)entry.Pointer;
                if (IGSharp_TextureData_GetStatus(pointer) != (int)TextureStatus.WantDestroy) continue;
                (pending ??= []).Add(entry.Pointer);
                IGSharp_TextureData_SetStatus(pointer, (int)TextureStatus.OK);
            }
        }
        if (pending == null) return NoOpDisposable.Instance;
        return new ReleaseAction(() =>
        {
            foreach (var pointer in pending) IGSharp_TextureData_SetStatus((IGSharp_TextureData*)pointer, (int)TextureStatus.WantDestroy);
        });
    }
}
