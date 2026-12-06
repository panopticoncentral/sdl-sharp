using System.Buffers;
using System.Text;

namespace SdlSharp.ImGui;

internal static unsafe partial class Native
{
    internal static byte[] ToUtf8Range(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Length == 0 ? [] : Encoding.UTF8.GetBytes(text);
    }

    internal ref struct Utf8StringList
    {
        private byte[]? _rentedBytes;
        private int[]? _rentedOffsets;
        public byte* Bytes { get; private set; }
        public int Count { get; private set; }
        public ReadOnlySpan<int> Offsets { get; private set; }

        public static Utf8StringList Encode(ReadOnlySpan<string> items, Span<byte> byteStack, Span<int> offsetStack, out byte[]? pinnedBytes, out bool usesStack, string paramName)
        {
            var count = items.Length;
            var totalBytes = 0;
            for (var i = 0; i < count; i++)
            {
                var item = items[i] ?? throw new ArgumentNullException(paramName, $"Item at index {i} cannot be null.");
                if (item.Contains('\0'))
                    throw new ArgumentException("Strings cannot contain embedded null characters.", paramName);
                totalBytes = checked(totalBytes + Encoding.UTF8.GetByteCount(item) + 1);
            }

            byte[]? rentedBytes = null;
            Span<byte> bytesDest;
            if (totalBytes <= byteStack.Length)
            {
                bytesDest = byteStack[..totalBytes];
                usesStack = true;
            }
            else
            {
                rentedBytes = ArrayPool<byte>.Shared.Rent(totalBytes);
                bytesDest = rentedBytes.AsSpan(0, totalBytes);
                usesStack = false;
            }

            int[]? rentedOffsets = null;
            Span<int> offsetsDest = count <= offsetStack.Length
                ? offsetStack[..count]
                : (rentedOffsets = ArrayPool<int>.Shared.Rent(count)).AsSpan(0, count);

            var offset = 0;
            for (var i = 0; i < count; i++)
            {
                offsetsDest[i] = offset;
                var written = Encoding.UTF8.GetBytes(items[i], bytesDest[offset..]);
                bytesDest[offset + written] = 0;
                offset += written + 1;
            }

            pinnedBytes = rentedBytes;
            return new Utf8StringList
            {
                _rentedBytes = rentedBytes,
                _rentedOffsets = rentedOffsets,
                Count = count,
                Offsets = offsetsDest,
            };
        }

        public void Dispose()
        {
            if (_rentedBytes is not null)
            {
                ArrayPool<byte>.Shared.Return(_rentedBytes);
                _rentedBytes = null;
            }
            if (_rentedOffsets is not null)
            {
                ArrayPool<int>.Shared.Return(_rentedOffsets);
                _rentedOffsets = null;
            }
        }
    }
}
