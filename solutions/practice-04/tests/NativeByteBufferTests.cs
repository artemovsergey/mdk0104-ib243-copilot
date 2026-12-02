using Practice04;

namespace Practice04.Tests;

[TestClass]
public sealed class NativeByteBufferTests
{
    [TestMethod]
    public void WritesAndReadsEveryPosition()
    {
        using var buffer = new NativeByteBuffer(3);

        buffer.Write(0, 0x00);
        buffer.Write(1, 0x7F);
        buffer.Write(2, 0xFF);

        CollectionAssert.AreEqual(
            new byte[] { 0x00, 0x7F, 0xFF },
            Enumerable.Range(0, buffer.Length)
                .Select(buffer.Read)
                .ToArray());
    }

    [TestMethod]
    public void AcceptsMinimumAndMaximumLengths()
    {
        using var smallest = new NativeByteBuffer(1);
        using var largest = new NativeByteBuffer(NativeByteBuffer.MaxLength);

        Assert.AreEqual(1, smallest.Length);
        Assert.AreEqual(NativeByteBuffer.MaxLength, largest.Length);
    }

    [TestMethod]
    public void CopiesPinnedManagedBytesIntoUnmanagedStorage()
    {
        using var buffer = new NativeByteBuffer(3);

        buffer.CopyFrom([0x12, 0x34, 0x56]);

        CollectionAssert.AreEqual(
            new byte[] { 0x12, 0x34, 0x56 },
            Enumerable.Range(0, buffer.Length)
                .Select(buffer.Read)
                .ToArray());
    }

    [TestMethod]
    public void RejectsNullOrWrongSizedCopy()
    {
        using var buffer = new NativeByteBuffer(2);

        Assert.Throws<ArgumentNullException>(
            () => buffer.CopyFrom(null!));
        Assert.Throws<ArgumentException>(
            () => buffer.CopyFrom([1]));
    }

    [TestMethod]
    public void RejectsUnsupportedLengths()
    {
        foreach (var length in new[]
        {
            0, -1, NativeByteBuffer.MaxLength + 1
        })
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new NativeByteBuffer(length));
        }
    }

    [TestMethod]
    public void RejectsIndexesOutsideTheBuffer()
    {
        using var buffer = new NativeByteBuffer(2);

        foreach (var index in new[] { -1, 2 })
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => buffer.Read(index));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => buffer.Write(index, 1));
        }
    }

    [TestMethod]
    public void DisposeIsIdempotentAndClosesAccess()
    {
        var buffer = new NativeByteBuffer(1);

        buffer.Dispose();
        buffer.Dispose();

        Assert.Throws<ObjectDisposedException>(
            () => buffer.Read(0));
        Assert.Throws<ObjectDisposedException>(
            () => buffer.Write(0, 1));
    }

    [TestMethod]
    public void PinnedArrayKeepsTheContentsReachableUntilDisposed()
    {
        byte[] bytes = [0x12, 0x34, 0x56];
        var pin = new PinnedByteArray(bytes);

        Assert.AreEqual(0x34, System.Runtime.InteropServices.Marshal
            .ReadByte(pin.Address, 1));
        pin.Dispose();
        pin.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _ = pin.Address);
    }

    [TestMethod]
    public void RejectsEmptyPinnedArrays()
    {
        Assert.Throws<ArgumentException>(
            () => new PinnedByteArray([]));
    }
}
