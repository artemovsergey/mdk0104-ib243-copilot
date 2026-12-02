using SpanBuffer;
using Xunit;

namespace SpanBuffer.Tests;

public sealed class BufferTransformTests
{
    [Fact]
    public void ApplyXor_WritesTransformedPrefixAndPreservesTail()
    {
        byte[] source = [0x00, 0x0F, 0xF0];
        byte[] destination = [0xAA, 0xAA, 0xAA, 0xBB];

        var written = BufferTransform.ApplyXor(source, destination, 0x0F);

        Assert.Equal(3, written);
        Assert.Equal(new byte[] { 0x0F, 0x00, 0xFF, 0xBB }, destination);
    }

    [Fact]
    public void ApplyXor_RejectsShortDestination()
    {
        byte[] source = [1, 2, 3];
        byte[] destination = [0, 0];

        Assert.Throws<ArgumentException>(
            () => BufferTransform.ApplyXor(source, destination, 0x01));
    }

    [Fact]
    public void Sum_AccumulatesValuesWithoutIntOverflow()
    {
        int[] values = [int.MaxValue, int.MaxValue, -1];

        Assert.Equal(4_294_967_293L, BufferTransform.Sum(values));
    }

    [Fact]
    public void ApplyXor_AcceptsStackAllocatedDestination()
    {
        byte[] source = [0x10, 0x20, 0x30];
        Span<byte> destination = stackalloc byte[3];

        BufferTransform.ApplyXor(source, destination, 0x01);

        Assert.Equal(new byte[] { 0x11, 0x21, 0x31 }, destination.ToArray());
    }
}
