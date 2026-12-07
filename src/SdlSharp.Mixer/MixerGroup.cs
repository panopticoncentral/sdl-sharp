using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SdlSharp.Audio;
using SdlSharp.Mixer.Native;
using SDL_AudioSpec = SdlSharp.Native.SDL_AudioSpec;
using static SdlSharp.Native.Common;
using static SdlSharp.Mixer.Native.Mixer;

namespace SdlSharp.Mixer;

/// <summary>
/// A managed wrapper around an SDL3_mixer track mixing group (<c>MIX_Group</c>).
/// </summary>
public sealed unsafe class MixerGroup : IDisposable, IEquatable<MixerGroup>
{
    private readonly bool _ownsHandle;
    internal readonly NativeLifetime Lifetime;
    internal readonly NativeLifetime MixerLifetime;
    private readonly NativeLifetime? _viewParent;

    private sealed record PostMixHolder(MixerGroup Group, MixerGroupMixCallback Callback);

    private sealed class PostMixSlot
    {
        internal readonly Lock Sync = new();
        internal CallbackHandle Handle;

        internal void Free()
        {
            CallbackHandle handle;
            lock (Sync)
            {
                handle = Handle;
                Handle = default;
            }

            handle.Free();
        }
    }

    internal MIX_Group* Handle
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == null, this);
            Lifetime.Check();
            _viewParent?.Check();
            return _handle;
        }
    }

    private MIX_Group* _handle;

    internal MixerGroup(Mixer mixer, MIX_Group* handle, bool ownsHandle = true)
    {
        _handle = handle;
        MixerLifetime = mixer.Lifetime;
        Lifetime = NativeLifetime.Get(typeof(MixerGroup), (nint)handle, ownsHandle, threadAffine: false, parent: mixer.Lifetime);
        _ownsHandle = ownsHandle;
        _viewParent = ownsHandle ? null : mixer.Lifetime;
        if (ownsHandle)
        {
            mixer.Lifetime.AddLease();
            Lifetime.AddCleanup(mixer.Lifetime.RemoveLease);
        }
    }

    /// <summary>Gets the owning <see cref="Mixer"/> as a borrowed view.</summary>
    public Mixer Mixer => new(Check(MIX_GetGroupMixer(Handle)), ownsHandle: false, parent: MixerLifetime);

    /// <summary>Gets the properties associated with this group (borrowed view).</summary>
    public PropertyGroup Properties =>
        new(CheckId(MIX_GetGroupProperties(Handle)), ownsHandle: false, parent: Lifetime);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void PostMixTrampoline(void* userdata, MIX_Group* group, SDL_AudioSpec* spec, float* pcm, int samples)
    {
        try
        {
            using var scope = CallbackErrors.Enter();
            if (CallbackHandle.FromIntPtr((nint)userdata).Target is PostMixHolder holder)
            {
                var managedSpec = AudioSpec.FromNative(*spec);
                holder.Callback(holder.Group, in managedSpec, new Span<float>(pcm, samples));
            }
        }
        catch (Exception ex)
        {
            CallbackErrors.Capture(ex);
        }
    }

    /// <summary>Installs or clears (<c>null</c>) a post-mix callback for tracks in this group.</summary>
    public void SetPostMixCallback(MixerGroupMixCallback? callback)
    {
        CallbackErrors.EnsureOutsideCallback();
        var handle = Handle;
        var created = false;
        var slot = Lifetime.GetOrCreateAttachment(() => { created = true; return new PostMixSlot(); });
        if (created) Lifetime.AddCleanup(slot.Free);

        CallbackHandle previous;
        lock (slot.Sync)
        {
            previous = slot.Handle;
            if (callback is null)
            {
                Check(MIX_SetGroupPostMixCallback(handle, null, null));
                slot.Handle = default;
            }
            else
            {
                var next = CallbackHandle.Alloc(new PostMixHolder(this, callback));
                if (!MIX_SetGroupPostMixCallback(handle, &PostMixTrampoline, (void*)CallbackHandle.ToIntPtr(next)))
                {
                    next.Free();
                    throw new SdlException();
                }

                slot.Handle = next;
            }
        }

        previous.Free();
    }

    /// <inheritdoc/>
    public bool Equals(MixerGroup? other) => other is not null && ReferenceEquals(Lifetime, other.Lifetime);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is MixerGroup other && Equals(other);
    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Lifetime);
    /// <summary>Compares two group wrappers by underlying native identity.</summary>
    public static bool operator ==(MixerGroup? left, MixerGroup? right) => Equals(left, right);
    /// <summary>Compares two group wrappers by underlying native identity.</summary>
    public static bool operator !=(MixerGroup? left, MixerGroup? right) => !Equals(left, right);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsHandle && _handle != null)
        {
            Lifetime.Release(() => MIX_DestroyGroup(_handle));
        }

        _handle = null;
    }
}
