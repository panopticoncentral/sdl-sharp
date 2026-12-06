using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static SdlSharp.Native.Common;
using static SdlSharp.ImGui.Native;

namespace SdlSharp.ImGui;

public static unsafe partial class ImGui
{
    private static ReadOnlySpan<byte> DefaultFloatFormat => "%.3f\0"u8;
    private static ReadOnlySpan<byte> DefaultIntFormat => "%d\0"u8;
    private static ReadOnlySpan<byte> DefaultAngleFormat => "%.0f deg\0"u8;
    private static ReadOnlySpan<byte> DefaultDoubleFormat => "%.6f\0"u8;

    [ThreadStatic] private static TextBuffer? _scratchTextBuffer;
    [ThreadStatic] private static bool _scratchInUse;

    internal static void ValidateTextBuffer(Span<byte> buffer, InputTextFlags flags, bool hasCallback)
    {
        if (buffer.IsEmpty || buffer.IndexOf((byte)0) < 0) throw new ArgumentException("Text buffers must contain a NUL terminator.", nameof(buffer));
        if ((flags & InputTextFlags.CallbackResize) != 0) throw new ArgumentException("A fixed span cannot be resized. Use TextBuffer or a string overload.", nameof(flags));
        const InputTextFlags callbacks = InputTextFlags.CallbackAlways | InputTextFlags.CallbackCharFilter | InputTextFlags.CallbackCompletion | InputTextFlags.CallbackEdit | InputTextFlags.CallbackHistory;
        if (!hasCallback && (flags & callbacks) != 0) throw new ArgumentException("Callback flags require a callback.", nameof(flags));
    }

    private ref struct ScratchTextLease : IDisposable
    {
        public readonly TextBuffer Buffer;
        private readonly bool _pooled;
        private GCHandle _handle;

        public nint HandlePtr => GCHandle.ToIntPtr(_handle);

        public ScratchTextLease(TextBuffer buffer, bool pooled)
        {
            Buffer = buffer;
            _pooled = pooled;
            buffer.BeginEdit(null);
            _handle = GCHandle.Alloc(buffer);
        }

        public void Dispose()
        {
            if (_handle.IsAllocated) _handle.Free();
            Buffer.EndEdit();
            if (_pooled) _scratchInUse = false;
            else Buffer.Dispose();
        }
    }

    private static ScratchTextLease AcquireScratchTextBuffer(string value, int initialBufferSize)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialBufferSize);
        if (!_scratchInUse)
        {
            var buffer = _scratchTextBuffer ??= new TextBuffer(string.Empty, Math.Max(initialBufferSize, 256));
            if (initialBufferSize > buffer.Size) buffer.Resize(initialBufferSize);
            buffer.Text = value;
            _scratchInUse = true;
            return new ScratchTextLease(buffer, pooled: true);
        }
        return new ScratchTextLease(new TextBuffer(value, initialBufferSize), pooled: false);
    }

    // --- Widgets: Drag ---

    /// <summary>Creates a float drag slider.</summary>
    public static bool DragFloat(string label, ref float v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = &v)
            return IGSharp_DragFloat(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float drag slider. The span must contain at least 2 elements.</summary>
    public static bool DragFloat2(string label, Span<float> v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_DragFloat2(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float drag slider bound to a <see cref="Vec2"/>.</summary>
    public static bool DragFloat2(string label, ref Vec2 v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec2* p = &v)
            return IGSharp_DragFloat2(utf8Label.Span, (float*)p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 3-component float drag slider. The span must contain at least 3 elements.</summary>
    public static bool DragFloat3(string label, Span<float> v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_DragFloat3(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float drag slider. The span must contain at least 4 elements.</summary>
    public static bool DragFloat4(string label, Span<float> v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_DragFloat4(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float drag slider bound to a <see cref="Vec4"/>.</summary>
    public static bool DragFloat4(string label, ref Vec4 v, float speed = 1f, float min = 0, float max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec4* p = &v)
            return IGSharp_DragFloat4(utf8Label.Span, (float*)p, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates an int drag slider.</summary>
    public static bool DragInt(string label, ref int v, float speed = 1f, int min = 0, int max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = &v)
            return IGSharp_DragInt(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 2-component int drag slider. The span must contain at least 2 elements.</summary>
    public static bool DragInt2(string label, Span<int> v, float speed = 1f, int min = 0, int max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_DragInt2(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 3-component int drag slider. The span must contain at least 3 elements.</summary>
    public static bool DragInt3(string label, Span<int> v, float speed = 1f, int min = 0, int max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_DragInt3(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 4-component int drag slider. The span must contain at least 4 elements.</summary>
    public static bool DragInt4(string label, Span<int> v, float speed = 1f, int min = 0, int max = 0, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_DragInt4(utf8Label.Span, p, speed, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a two-handle float range drag slider. <paramref name="formatMax"/> null uses <paramref name="format"/> for both handles.</summary>
    public static bool DragFloatRange2(string label, ref float currentMin, ref float currentMax, float speed = 1f, float min = 0, float max = 0, string? format = null, string? formatMax = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        using var utf8FormatMax = Utf8Scratch.Optional(formatMax, stackalloc byte[64], nameof(formatMax));
        fixed (float* pMin = &currentMin)
        fixed (float* pMax = &currentMax)
            return IGSharp_DragFloatRange2(utf8Label.Span, pMin, pMax, speed, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, utf8FormatMax.Span, (int)flags);
    }

    /// <summary>Creates a two-handle int range drag slider. <paramref name="formatMax"/> null uses <paramref name="format"/> for both handles.</summary>
    public static bool DragIntRange2(string label, ref int currentMin, ref int currentMax, float speed = 1f, int min = 0, int max = 0, string? format = null, string? formatMax = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        using var utf8FormatMax = Utf8Scratch.Optional(formatMax, stackalloc byte[64], nameof(formatMax));
        fixed (int* pMin = &currentMin)
        fixed (int* pMax = &currentMax)
            return IGSharp_DragIntRange2(utf8Label.Span, pMin, pMax, speed, min, max, format != null ? utf8Format.Span : DefaultIntFormat, utf8FormatMax.Span, (int)flags);
    }

    // --- Widgets: Slider ---

    /// <summary>Creates a float slider.</summary>
    public static bool SliderFloat(string label, ref float v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = &v)
            return IGSharp_SliderFloat(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates an int slider.</summary>
    public static bool SliderInt(string label, ref int v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = &v)
            return IGSharp_SliderInt(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float slider. The span must contain at least 2 elements.</summary>
    public static bool SliderFloat2(string label, Span<float> v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_SliderFloat2(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float slider bound to a <see cref="Vec2"/>.</summary>
    public static bool SliderFloat2(string label, ref Vec2 v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec2* p = &v)
            return IGSharp_SliderFloat2(utf8Label.Span, (float*)p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 3-component float slider. The span must contain at least 3 elements.</summary>
    public static bool SliderFloat3(string label, Span<float> v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_SliderFloat3(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float slider. The span must contain at least 4 elements.</summary>
    public static bool SliderFloat4(string label, Span<float> v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_SliderFloat4(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float slider bound to a <see cref="Vec4"/>.</summary>
    public static bool SliderFloat4(string label, ref Vec4 v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec4* p = &v)
            return IGSharp_SliderFloat4(utf8Label.Span, (float*)p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component int slider. The span must contain at least 2 elements.</summary>
    public static bool SliderInt2(string label, Span<int> v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_SliderInt2(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 3-component int slider. The span must contain at least 3 elements.</summary>
    public static bool SliderInt3(string label, Span<int> v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_SliderInt3(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a 4-component int slider. The span must contain at least 4 elements.</summary>
    public static bool SliderInt4(string label, Span<int> v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = v)
            return IGSharp_SliderInt4(utf8Label.Span, p, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates an angle slider (value stored in radians, displayed in degrees).</summary>
    public static bool SliderAngle(string label, ref float vRad, float degreesMin = -360f, float degreesMax = 360f, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = &vRad)
            return IGSharp_SliderAngle(utf8Label.Span, p, degreesMin, degreesMax, format != null ? utf8Format.Span : DefaultAngleFormat, (int)flags);
    }

    /// <summary>Creates a vertical float slider of the given size.</summary>
    public static bool VSliderFloat(string label, float width, float height, ref float v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = &v)
            return IGSharp_VSliderFloat(utf8Label.Span, new IGSharp_Vec2(width, height), p, min, max, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a vertical float slider of the given vector size.</summary>
    public static bool VSliderFloat(string label, Vec2 size, ref float v, float min, float max, string? format = null, SliderFlags flags = SliderFlags.None) =>
        VSliderFloat(label, size.X, size.Y, ref v, min, max, format, flags);

    /// <summary>Creates a vertical int slider of the given size.</summary>
    public static bool VSliderInt(string label, float width, float height, ref int v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (int* p = &v)
            return IGSharp_VSliderInt(utf8Label.Span, new IGSharp_Vec2(width, height), p, min, max, format != null ? utf8Format.Span : DefaultIntFormat, (int)flags);
    }

    /// <summary>Creates a vertical int slider of the given vector size.</summary>
    public static bool VSliderInt(string label, Vec2 size, ref int v, int min, int max, string? format = null, SliderFlags flags = SliderFlags.None) =>
        VSliderInt(label, size.X, size.Y, ref v, min, max, format, flags);

    // --- Widgets: Scalar (generic typed; supports any unmanaged numeric T) ---

    /// <summary>Generic drag widget for any unmanaged numeric type (sbyte..ulong, float, double).</summary>
    public static bool Drag<T>(string label, ref T v, float speed = 1f, T? min = null, T? max = null, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        var minValue = min.GetValueOrDefault();
        var maxValue = max.GetValueOrDefault();
        fixed (T* p = &v)
            return IGSharp_DragScalar(utf8Label.Span, dataType, p, speed, min.HasValue ? &minValue : null, max.HasValue ? &maxValue : null, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic N-component drag widget. The span must contain at least 1 element.</summary>
    public static bool Drag<T>(string label, Span<T> values, float speed = 1f, T? min = null, T? max = null, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        RequireLength(values, 1, nameof(values));
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        var minValue = min.GetValueOrDefault();
        var maxValue = max.GetValueOrDefault();
        fixed (T* p = values)
            return IGSharp_DragScalarN(utf8Label.Span, dataType, p, values.Length, speed, min.HasValue ? &minValue : null, max.HasValue ? &maxValue : null, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic slider widget for any unmanaged numeric type.</summary>
    public static bool Slider<T>(string label, ref T v, T min, T max, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (T* p = &v)
            return IGSharp_SliderScalar(utf8Label.Span, dataType, p, &min, &max, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic N-component slider widget. The span must contain at least 1 element.</summary>
    public static bool Slider<T>(string label, Span<T> values, T min, T max, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        RequireLength(values, 1, nameof(values));
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (T* p = values)
            return IGSharp_SliderScalarN(utf8Label.Span, dataType, p, values.Length, &min, &max, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic vertical slider widget.</summary>
    public static bool VSlider<T>(string label, float width, float height, ref T v, T min, T max, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (T* p = &v)
            return IGSharp_VSliderScalar(utf8Label.Span, new IGSharp_Vec2(width, height), dataType, p, &min, &max, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic vertical slider widget with a vector size.</summary>
    public static bool VSlider<T>(string label, Vec2 size, ref T v, T min, T max, string? format = null, SliderFlags flags = SliderFlags.None) where T : unmanaged =>
        VSlider(label, size.X, size.Y, ref v, min, max, format, flags);

    /// <summary>Generic input widget for any unmanaged numeric type, with optional step buttons.</summary>
    public static bool Input<T>(string label, ref T v, T? step = null, T? stepFast = null, string? format = null, InputTextFlags flags = InputTextFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        var stepValue = step.GetValueOrDefault();
        var stepFastValue = stepFast.GetValueOrDefault();
        fixed (T* p = &v)
            return IGSharp_InputScalar(utf8Label.Span, dataType, p, step.HasValue ? &stepValue : null, stepFast.HasValue ? &stepFastValue : null, utf8Format.Span, (int)flags);
    }

    /// <summary>Generic N-component input widget. The span must contain at least 1 element.</summary>
    public static bool Input<T>(string label, Span<T> values, T? step = null, T? stepFast = null, string? format = null, InputTextFlags flags = InputTextFlags.None) where T : unmanaged
    {
        Context.Current.CheckCurrent();
        RequireLength(values, 1, nameof(values));
        var dataType = DataTypeOf<T>();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        var stepValue = step.GetValueOrDefault();
        var stepFastValue = stepFast.GetValueOrDefault();
        fixed (T* p = values)
            return IGSharp_InputScalarN(utf8Label.Span, dataType, p, values.Length, step.HasValue ? &stepValue : null, stepFast.HasValue ? &stepFastValue : null, utf8Format.Span, (int)flags);
    }

    private static int DataTypeOf<T>() where T : unmanaged
    {
        if (typeof(T) == typeof(sbyte))  return (int)DataType.S8;
        if (typeof(T) == typeof(byte))   return (int)DataType.U8;
        if (typeof(T) == typeof(short))  return (int)DataType.S16;
        if (typeof(T) == typeof(ushort)) return (int)DataType.U16;
        if (typeof(T) == typeof(int))    return (int)DataType.S32;
        if (typeof(T) == typeof(uint))   return (int)DataType.U32;
        if (typeof(T) == typeof(long))   return (int)DataType.S64;
        if (typeof(T) == typeof(ulong))  return (int)DataType.U64;
        if (typeof(T) == typeof(float))  return (int)DataType.Float;
        if (typeof(T) == typeof(double)) return (int)DataType.Double;
        throw new NotSupportedException($"Type {typeof(T).Name} is not a supported scalar widget type. Use one of: sbyte, byte, short, ushort, int, uint, long, ulong, float, double.");
    }

    // --- Widgets: Text Input ---

    /// <summary>Creates a single-line text input. <paramref name="buf"/> is used as a fixed-size null-terminated UTF-8 buffer.</summary>
    public static bool InputText(string label, Span<byte> buf, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, false);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (byte* p = buf)
            return IGSharp_InputText(utf8Label.Span, p, (nuint)buf.Length, (int)flags, null, null);
    }

    /// <summary>Creates a multi-line text input backed by a fixed-size null-terminated UTF-8 buffer.</summary>
    public static bool InputTextMultiline(string label, Span<byte> buf, float width = 0, float height = 0, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, false);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (byte* p = buf)
            return IGSharp_InputTextMultiline(utf8Label.Span, p, (nuint)buf.Length, new IGSharp_Vec2(width, height), (int)flags, null, null);
    }

    /// <summary>Creates a multi-line text input backed by a fixed-size buffer with a vector size.</summary>
    public static bool InputTextMultiline(string label, Span<byte> buf, Vec2 size, InputTextFlags flags = InputTextFlags.None) =>
        InputTextMultiline(label, buf, size.X, size.Y, flags);

    /// <summary>Creates a single-line text input that shows <paramref name="hint"/> when empty.</summary>
    public static bool InputTextWithHint(string label, string hint, Span<byte> buf, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, false);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Hint = Utf8Scratch.Require(hint, stackalloc byte[128], nameof(hint));
        fixed (byte* p = buf)
            return IGSharp_InputTextWithHint(utf8Label.Span, utf8Hint.Span, p, (nuint)buf.Length, (int)flags, null, null);
    }

    /// <summary>Creates a single-line text input with a callback. See <see cref="InputTextCallback"/> and <see cref="InputTextFlags"/>.</summary>
    public static bool InputText(string label, Span<byte> buf, InputTextFlags flags, InputTextCallback callback)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, true);
        ArgumentNullException.ThrowIfNull(callback);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        var state = new CallbackState<InputTextCallback>(callback);
        var handle = GCHandle.Alloc(state);
        try
        {
            fixed (byte* p = buf)
            {
                var result = IGSharp_InputText(utf8Label.Span, p, (nuint)buf.Length, (int)flags, &InputTextCallbackThunk, (void*)GCHandle.ToIntPtr(handle));
                state.ThrowIfFailed();
                return result;
            }
        }
        finally { handle.Free(); }
    }

    /// <summary>Creates a multi-line text input with a callback.</summary>
    public static bool InputTextMultiline(string label, Span<byte> buf, float width, float height, InputTextFlags flags, InputTextCallback callback)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, true);
        ArgumentNullException.ThrowIfNull(callback);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        var state = new CallbackState<InputTextCallback>(callback);
        var handle = GCHandle.Alloc(state);
        try
        {
            fixed (byte* p = buf)
            {
                var result = IGSharp_InputTextMultiline(utf8Label.Span, p, (nuint)buf.Length, new IGSharp_Vec2(width, height), (int)flags, &InputTextCallbackThunk, (void*)GCHandle.ToIntPtr(handle));
                state.ThrowIfFailed();
                return result;
            }
        }
        finally { handle.Free(); }
    }

    /// <summary>Creates a single-line text input with a hint and callback.</summary>
    public static bool InputTextWithHint(string label, string hint, Span<byte> buf, InputTextFlags flags, InputTextCallback callback)
    {
        Context.Current.CheckCurrent();
        ValidateTextBuffer(buf, flags, true);
        ArgumentNullException.ThrowIfNull(callback);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Hint = Utf8Scratch.Require(hint, stackalloc byte[128], nameof(hint));
        var state = new CallbackState<InputTextCallback>(callback);
        var handle = GCHandle.Alloc(state);
        try
        {
            fixed (byte* p = buf)
            {
                var result = IGSharp_InputTextWithHint(utf8Label.Span, utf8Hint.Span, p, (nuint)buf.Length, (int)flags, &InputTextCallbackThunk, (void*)GCHandle.ToIntPtr(handle));
                state.ThrowIfFailed();
                return result;
            }
        }
        finally { handle.Free(); }
    }

    /// <summary>Edits a reusable UTF-8 buffer, growing it as needed. Callback data is valid only during the callback.</summary>
    public static bool InputText(string label, TextBuffer buffer, InputTextFlags flags = InputTextFlags.None, InputTextCallback? callback = null)
    {
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(buffer);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        var state = buffer; state.BeginEdit(callback);
        var stateHandle = GCHandle.Alloc(state);
        try
        {
            var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
            var changed = IGSharp_InputText(utf8Label.Span, state.Ptr, (nuint)state.Size, augmented, &GrowingInputCallback, (void*)GCHandle.ToIntPtr(stateHandle));
            state.ThrowIfFailed();
            return changed;
        }
        finally { stateHandle.Free(); state.EndEdit(); }
    }

    /// <summary>Edits a reusable UTF-8 buffer, growing it as needed. Callback data is valid only during the callback.</summary>
    public static bool InputTextMultiline(string label, TextBuffer buffer, float width = 0, float height = 0, InputTextFlags flags = InputTextFlags.None, InputTextCallback? callback = null)
    {
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(buffer);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        var state = buffer; state.BeginEdit(callback);
        var stateHandle = GCHandle.Alloc(state);
        try
        {
            var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
            var changed = IGSharp_InputTextMultiline(utf8Label.Span, state.Ptr, (nuint)state.Size, new IGSharp_Vec2(width, height), augmented, &GrowingInputCallback, (void*)GCHandle.ToIntPtr(stateHandle));
            state.ThrowIfFailed();
            return changed;
        }
        finally { stateHandle.Free(); state.EndEdit(); }
    }

    /// <summary>Edits a reusable UTF-8 buffer with a vector size.</summary>
    public static bool InputTextMultiline(string label, TextBuffer buffer, Vec2 size, InputTextFlags flags = InputTextFlags.None, InputTextCallback? callback = null) =>
        InputTextMultiline(label, buffer, size.X, size.Y, flags, callback);

    /// <summary>Edits a reusable UTF-8 buffer, growing it as needed. Callback data is valid only during the callback.</summary>
    public static bool InputTextWithHint(string label, string hint, TextBuffer buffer, InputTextFlags flags = InputTextFlags.None, InputTextCallback? callback = null)
    {
        Context.Current.CheckCurrent();
        ArgumentNullException.ThrowIfNull(buffer);
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Hint = Utf8Scratch.Require(hint, stackalloc byte[128], nameof(hint));
        var state = buffer; state.BeginEdit(callback);
        var stateHandle = GCHandle.Alloc(state);
        try
        {
            var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
            var changed = IGSharp_InputTextWithHint(utf8Label.Span, utf8Hint.Span, state.Ptr, (nuint)state.Size, augmented, &GrowingInputCallback, (void*)GCHandle.ToIntPtr(stateHandle));
            state.ThrowIfFailed();
            return changed;
        }
        finally { stateHandle.Free(); state.EndEdit(); }
    }

    /// <summary>Edits a string using an automatically growing UTF-8 buffer. Text is updated even when EnterReturnsTrue suppresses the return value.</summary>
    public static bool InputText(string label, ref string value, InputTextFlags flags = InputTextFlags.None, int initialBufferSize = 256)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var scratch = AcquireScratchTextBuffer(value, initialBufferSize);
        var state = scratch.Buffer;
        var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
        var changed = IGSharp_InputText(utf8Label.Span, state.Ptr, (nuint)state.Size, augmented, &GrowingInputCallback, (void*)scratch.HandlePtr);
        state.ThrowIfFailed();
        if (changed || IGSharp_IsItemEdited()) value = state.ReadString();
        return changed;
    }

    /// <summary>Creates a multi-line text input bound to a <see cref="string"/> with auto-growing buffer.</summary>
    public static bool InputTextMultiline(string label, ref string value, float width = 0, float height = 0, InputTextFlags flags = InputTextFlags.None, int initialBufferSize = 1024)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var scratch = AcquireScratchTextBuffer(value, initialBufferSize);
        var state = scratch.Buffer;
        var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
        var changed = IGSharp_InputTextMultiline(utf8Label.Span, state.Ptr, (nuint)state.Size, new IGSharp_Vec2(width, height), augmented, &GrowingInputCallback, (void*)scratch.HandlePtr);
        state.ThrowIfFailed();
        if (changed || IGSharp_IsItemEdited()) value = state.ReadString();
        return changed;
    }

    /// <summary>Creates a multi-line text input bound to a <see cref="string"/> with a vector size.</summary>
    public static bool InputTextMultiline(string label, ref string value, Vec2 size, InputTextFlags flags = InputTextFlags.None, int initialBufferSize = 1024) =>
        InputTextMultiline(label, ref value, size.X, size.Y, flags, initialBufferSize);

    /// <summary>Creates a single-line text input with a hint shown when empty, bound to a <see cref="string"/> with auto-growing buffer.</summary>
    public static bool InputTextWithHint(string label, string hint, ref string value, InputTextFlags flags = InputTextFlags.None, int initialBufferSize = 256)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Hint = Utf8Scratch.Require(hint, stackalloc byte[128], nameof(hint));
        using var scratch = AcquireScratchTextBuffer(value, initialBufferSize);
        var state = scratch.Buffer;
        var augmented = (int)flags | (int)InputTextFlags.CallbackResize;
        var changed = IGSharp_InputTextWithHint(utf8Label.Span, utf8Hint.Span, state.Ptr, (nuint)state.Size, augmented, &GrowingInputCallback, (void*)scratch.HandlePtr);
        state.ThrowIfFailed();
        if (changed || IGSharp_IsItemEdited()) value = state.ReadString();
        return changed;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int GrowingInputCallback(IGSharp_InputTextCallbackData* data)
    {
        try
        {
            if (IGSharp_InputTextCallbackData_GetEventFlag(data) == (int)InputTextFlags.CallbackResize)
            {
                var userData = IGSharp_InputTextCallbackData_GetUserData(data);
                var handle = GCHandle.FromIntPtr((nint)userData);
                var state = (TextBuffer)handle.Target!;
                var newSize = IGSharp_InputTextCallbackData_GetBufSize(data);
                state.Resize(newSize);
                IGSharp_InputTextCallbackData_ResizeBuf(data, state.Ptr, state.Size);
            }
            else
            {
                var state = (TextBuffer)GCHandle.FromIntPtr((nint)IGSharp_InputTextCallbackData_GetUserData(data)).Target!;
                using var guard = Context.Current.EnterCallback();
                return state.Callback?.Invoke(new InputTextCallbackData(data)) ?? 0;
            }
        }
        catch (Exception ex)
        {
            var userData = IGSharp_InputTextCallbackData_GetUserData(data);
            var handle = GCHandle.FromIntPtr((nint)userData);
            ((TextBuffer)handle.Target!).Capture(ex);
        }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int InputTextCallbackThunk(IGSharp_InputTextCallbackData* data)
    {
        var userData = IGSharp_InputTextCallbackData_GetUserData(data);
        var handle = GCHandle.FromIntPtr((nint)userData);
        var state = (CallbackState<InputTextCallback>)handle.Target!;
        try { using var guard = Context.Current.EnterCallback(); return state.Callback(new InputTextCallbackData(data)); }
        catch (Exception ex)
        {
            state.Capture(ex);
            return 0;
        }
    }

    // --- Widgets: Numeric Input ---

    /// <summary>Creates a float input with optional step buttons.</summary>
    public static bool InputFloat(string label, ref float v, float step = 0, float stepFast = 0, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = &v)
            return IGSharp_InputFloat(utf8Label.Span, p, step, stepFast, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float input. The span must contain at least 2 elements.</summary>
    public static bool InputFloat2(string label, Span<float> v, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_InputFloat2(utf8Label.Span, p, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 2-component float input bound to a <see cref="Vec2"/>.</summary>
    public static bool InputFloat2(string label, ref Vec2 v, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec2* p = &v)
            return IGSharp_InputFloat2(utf8Label.Span, (float*)p, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 3-component float input. The span must contain at least 3 elements.</summary>
    public static bool InputFloat3(string label, Span<float> v, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_InputFloat3(utf8Label.Span, p, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float input. The span must contain at least 4 elements.</summary>
    public static bool InputFloat4(string label, Span<float> v, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (float* p = v)
            return IGSharp_InputFloat4(utf8Label.Span, p, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates a 4-component float input bound to a <see cref="Vec4"/>.</summary>
    public static bool InputFloat4(string label, ref Vec4 v, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (Vec4* p = &v)
            return IGSharp_InputFloat4(utf8Label.Span, (float*)p, format != null ? utf8Format.Span : DefaultFloatFormat, (int)flags);
    }

    /// <summary>Creates an int input with optional step buttons.</summary>
    public static bool InputInt(string label, ref int v, int step = 1, int stepFast = 100, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = &v)
            return IGSharp_InputInt(utf8Label.Span, p, step, stepFast, (int)flags);
    }

    /// <summary>Creates a 2-component int input. The span must contain at least 2 elements.</summary>
    public static bool InputInt2(string label, Span<int> v, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 2, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = v)
            return IGSharp_InputInt2(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a 3-component int input. The span must contain at least 3 elements.</summary>
    public static bool InputInt3(string label, Span<int> v, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 3, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = v)
            return IGSharp_InputInt3(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a 4-component int input. The span must contain at least 4 elements.</summary>
    public static bool InputInt4(string label, Span<int> v, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(v, 4, nameof(v));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (int* p = v)
            return IGSharp_InputInt4(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a double input with optional step buttons.</summary>
    public static bool InputDouble(string label, ref double v, double step = 0, double stepFast = 0, string? format = null, InputTextFlags flags = InputTextFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        using var utf8Format = Utf8Scratch.Optional(format, stackalloc byte[64], nameof(format));
        fixed (double* p = &v)
            return IGSharp_InputDouble(utf8Label.Span, p, step, stepFast, format != null ? utf8Format.Span : DefaultDoubleFormat, (int)flags);
    }

    // --- Widgets: Color ---

    /// <summary>Creates a color editor for 3 floats (RGB).</summary>
    public static bool ColorEdit3(string label, ref float r, ref float g, ref float b, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        var col = stackalloc float[3];
        col[0] = r; col[1] = g; col[2] = b;
        var result = IGSharp_ColorEdit3(utf8Label.Span, col, (int)flags);
        r = col[0]; g = col[1]; b = col[2];
        return result;
    }

    /// <summary>Creates a color editor for 3 floats (RGB). The span must contain at least 3 elements.</summary>
    public static bool ColorEdit3(string label, Span<float> rgb, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(rgb, 3, nameof(rgb));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (float* p = rgb) return IGSharp_ColorEdit3(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a color editor for 4 floats (RGBA). The span must contain at least 4 elements.</summary>
    public static bool ColorEdit4(string label, Span<float> rgba, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(rgba, 4, nameof(rgba));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (float* p = rgba) return IGSharp_ColorEdit4(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a color editor for 4 floats (RGBA) bound to a <see cref="Vec4"/>.</summary>
    public static bool ColorEdit4(string label, ref Vec4 rgba, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (Vec4* p = &rgba) return IGSharp_ColorEdit4(utf8Label.Span, (float*)p, (int)flags);
    }

    /// <summary>Creates a color picker for 3 floats (RGB). The span must contain at least 3 elements.</summary>
    public static bool ColorPicker3(string label, Span<float> rgb, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(rgb, 3, nameof(rgb));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (float* p = rgb) return IGSharp_ColorPicker3(utf8Label.Span, p, (int)flags);
    }

    /// <summary>Creates a color picker for 4 floats (RGBA). The span must contain at least 4 elements.</summary>
    public static bool ColorPicker4(string label, Span<float> rgba, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(rgba, 4, nameof(rgba));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (float* p = rgba) return IGSharp_ColorPicker4(utf8Label.Span, p, (int)flags, null);
    }

    /// <summary>Creates a color picker for 4 floats (RGBA) bound to a <see cref="Vec4"/>.</summary>
    public static bool ColorPicker4(string label, ref Vec4 rgba, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (Vec4* p = &rgba) return IGSharp_ColorPicker4(utf8Label.Span, (float*)p, (int)flags, null);
    }

    /// <summary>Creates a color picker for 4 floats (RGBA) with a reference color. Both spans must contain at least 4 elements.</summary>
    public static bool ColorPicker4(string label, Span<float> rgba, ReadOnlySpan<float> refColor, ColorEditFlags flags = ColorEditFlags.None)
    {
        Context.Current.CheckCurrent();
        RequireLength(rgba, 4, nameof(rgba));
        RequireLength(refColor, 4, nameof(refColor));
        using var utf8Label = Utf8Scratch.Require(label, stackalloc byte[128], nameof(label));
        fixed (float* p = rgba)
        fixed (float* r = refColor)
            return IGSharp_ColorPicker4(utf8Label.Span, p, (int)flags, r);
    }

    /// <summary>Creates a color button that displays a color and opens a color picker when clicked.</summary>
    public static bool ColorButton(string descId, float r, float g, float b, float a, ColorEditFlags flags = ColorEditFlags.None, float width = 0, float height = 0)
    {
        Context.Current.CheckCurrent();
        using var utf8Desc = Utf8Scratch.Require(descId, stackalloc byte[128], nameof(descId));
        return IGSharp_ColorButton(utf8Desc.Span, new IGSharp_Vec4(r, g, b, a), (int)flags, new IGSharp_Vec2(width, height));
    }

    /// <summary>Creates a color button from a <see cref="Vec4"/> color and optional vector size.</summary>
    public static bool ColorButton(string descId, Vec4 col, ColorEditFlags flags = ColorEditFlags.None, Vec2 size = default) =>
        ColorButton(descId, col.X, col.Y, col.Z, col.W, flags, size.X, size.Y);
}
