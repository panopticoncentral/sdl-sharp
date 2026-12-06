using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

using static SdlSharp.Native.Common;
using static SdlSharp.Native.Hints;

namespace SdlSharp;

/// <summary>
/// Provides access to SDL configuration hints.
/// </summary>
public static unsafe class SdlHints
{
    private sealed class HintObservation(Action<string?, string?> changed)
    {
        internal readonly Action<string?, string?> Changed = changed;
        internal bool InitialCall = true;
        internal ExceptionDispatchInfo? InitialError;
    }

    /// <summary>
    /// Sets a hint with normal priority.
    /// </summary>
    /// <param name="name">The hint name.</param>
    /// <param name="value">The hint value.</param>
    /// <returns>true if the hint was set, false otherwise.</returns>
    public static bool Set(string name, string? value)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        using var valUtf8 = Utf8Scratch.Optional(value, stackalloc byte[256], nameof(value));
        return SDL_SetHint(nameUtf8.Span, valUtf8.Span);
    }

    /// <summary>
    /// Sets a hint with a specific priority. Higher-priority values override lower ones.
    /// </summary>
    /// <param name="name">The hint name.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="priority">The priority to set it with.</param>
    /// <returns>True if the hint was set.</returns>
    public static bool Set(string name, string? value, HintPriority priority)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        using var valUtf8 = Utf8Scratch.Optional(value, stackalloc byte[256], nameof(value));
        return SDL_SetHintWithPriority(nameUtf8.Span, valUtf8.Span, (Native.SDL_HintPriority)priority);
    }

    /// <summary>
    /// Gets the value of a hint.
    /// </summary>
    /// <param name="name">The hint name.</param>
    /// <returns>The hint value, or null if not set.</returns>
    public static string? Get(string name)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return Marshal.PtrToStringUTF8((nint)SDL_GetHint(nameUtf8.Span));
    }

    /// <summary>
    /// Gets the boolean value of a hint.
    /// </summary>
    /// <param name="name">The hint name.</param>
    /// <param name="defaultValue">The default value if the hint is not set.</param>
    public static bool GetBoolean(string name, bool defaultValue = false)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_GetHintBoolean(nameUtf8.Span, defaultValue);
    }

    /// <summary>
    /// Resets a hint to its default value.
    /// </summary>
    /// <param name="name">The hint name.</param>
    /// <returns>true if the hint was reset, false otherwise.</returns>
    public static bool Reset(string name)
    {
        using var nameUtf8 = Utf8Scratch.Require(name, stackalloc byte[128], nameof(name));
        return SDL_ResetHint(nameUtf8.Span);
    }

    /// <summary>
    /// Resets all hints to their default values.
    /// </summary>
    public static void ResetAll() => SDL_ResetHints();

    /// <summary>Observes hint changes, including an immediate notification of the current value. Dispose to unregister.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000", Justification = "The lease is transferred to the returned scope or lifetime cleanup, which releases it exactly once.")]
    public static IDisposable Observe(string name, Action<string?, string?> changed)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(changed);
        var state = new HintObservation(changed);
        var registration = CallbackHandle.Alloc(state);
        var operation = Application.BeginOperation();
        var nameBytes = RequireUtf8(name, nameof(name));
        try
        {
            Check(SDL_AddHintCallback(nameBytes, &HintChanged, (void*)(nint)registration));
            state.InitialCall = false;
            if (state.InitialError is not null)
            {
                SDL_RemoveHintCallback(nameBytes, &HintChanged, (void*)(nint)registration);
                registration.Free();
                operation.Dispose();
                state.InitialError.Throw();
            }
        }
        catch
        {
            if (registration.IsAllocated)
            {
                registration.Free();
                operation.Dispose();
            }
            throw;
        }
        return new SdlScope(() =>
        {
            CallbackErrors.EnsureOutsideCallback();
            SDL_RemoveHintCallback(nameBytes, &HintChanged, (void*)(nint)registration);
            registration.Free();
            operation.Dispose();
        }, threadAffine: false);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void HintChanged(void* data, byte* name, byte* previous, byte* current)
    {
        if (CallbackHandle.FromIntPtr((nint)data).Target is not HintObservation state) return;
        try
        {
            using var scope = CallbackErrors.Enter();
            state.Changed(Marshal.PtrToStringUTF8((nint)previous), Marshal.PtrToStringUTF8((nint)current));
        }
        catch (Exception error)
        {
            if (state.InitialCall) state.InitialError = ExceptionDispatchInfo.Capture(error);
            else CallbackErrors.Capture(error);
        }
    }
}
