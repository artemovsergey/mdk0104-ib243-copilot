namespace SpanBuffer;

public static class BufferTransform
{
    public static int ApplyXor(
        ReadOnlySpan<byte> source,
        Span<byte> destination,
        byte mask)
    {
        if (destination.Length < source.Length)
        {
            throw new ArgumentException(
                "The destination must fit the source.",
                nameof(destination));
        }

        for (var index = 0; index < source.Length; index++)
        {
            destination[index] = (byte)(source[index] ^ mask);
        }

        return source.Length;
    }

    public static long Sum(ReadOnlySpan<int> values)
    {
        long total = 0;
        foreach (var value in values)
        {
            total += value;
        }

        return total;
    }
}
