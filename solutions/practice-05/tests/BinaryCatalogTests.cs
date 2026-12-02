using System.Buffers.Binary;
using Practice05;

namespace Practice05.Tests;

[TestClass]
public sealed class BinaryCatalogTests
{
    [TestMethod]
    public void RoundTripsMultipleRecordsAndEmptyCatalog()
    {
        DeviceRecord[] expected =
        [
            new(17, -215, 2),
            new(42, 0, 0)
        ];
        using var stream = new MemoryStream();

        BinaryCatalog.Write(stream, expected);
        stream.Position = 0;
        var actual = BinaryCatalog.Read(stream);

        CollectionAssert.AreEqual(expected, actual.ToArray());

        using var empty = new MemoryStream();
        BinaryCatalog.Write(empty, []);
        empty.Position = 0;
        Assert.IsEmpty(BinaryCatalog.Read(empty));
    }

    [TestMethod]
    public void WritesAnExplicitLittleEndianFormat()
    {
        using var stream = new MemoryStream();
        BinaryCatalog.Write(
            stream, [new DeviceRecord(0x01020304, -2, 3)]);

        CollectionAssert.AreEqual(
            Convert.FromHexString("4D444B31010100000004030201FEFF03"),
            stream.ToArray());
    }

    [TestMethod]
    public void RejectsTruncatedHeaders()
    {
        foreach (var length in new[] { 0, 1, 8 })
        {
            using var stream = new MemoryStream(new byte[length]);
            Assert.Throws<EndOfStreamException>(
                () => BinaryCatalog.Read(stream));
        }
    }

    [TestMethod]
    public void RejectsTruncatedRecords()
    {
        using var complete = new MemoryStream();
        BinaryCatalog.Write(complete, [new DeviceRecord(1, 2, 3)]);
        var truncated = complete.ToArray()[..^1];

        Assert.Throws<EndOfStreamException>(
            () => BinaryCatalog.Read(new MemoryStream(truncated)));
    }

    [TestMethod]
    public void RejectsBadSignatureVersionAndExcessiveCount()
    {
        var badSignature = new byte[9];
        var badVersion = Header();
        badVersion[4] = 2;
        var excessiveCount = Header();
        BinaryPrimitives.WriteUInt32LittleEndian(
            excessiveCount.AsSpan(5), BinaryCatalog.MaxRecords + 1u);

        Assert.Throws<InvalidDataException>(
            () => BinaryCatalog.Read(new MemoryStream(badSignature)));
        Assert.Throws<InvalidDataException>(
            () => BinaryCatalog.Read(new MemoryStream(badVersion)));
        Assert.Throws<InvalidDataException>(
            () => BinaryCatalog.Read(new MemoryStream(excessiveCount)));
    }

    [TestMethod]
    public void RejectsInvalidRecordAndTrailingBytes()
    {
        using var stream = new MemoryStream();
        BinaryCatalog.Write(stream, [new DeviceRecord(1, 2, 3)]);
        var bytes = stream.ToArray();
        bytes[^1] = 4;

        Assert.Throws<InvalidDataException>(
            () => BinaryCatalog.Read(new MemoryStream(bytes)));

        using var withTrailingByte = new MemoryStream();
        BinaryCatalog.Write(
            withTrailingByte, [new DeviceRecord(1, 2, 3)]);
        withTrailingByte.WriteByte(0);
        withTrailingByte.Position = 0;
        Assert.Throws<InvalidDataException>(
            () => BinaryCatalog.Read(withTrailingByte));
    }

    [TestMethod]
    public void RejectsInvalidOrDuplicateRecordsBeforeWriting()
    {
        using var stream = new MemoryStream();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCatalog.Write(
                stream, [new DeviceRecord(0, 1, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BinaryCatalog.Write(
                stream, [new DeviceRecord(1, 1, 4)]));
        Assert.Throws<ArgumentException>(
            () => BinaryCatalog.Write(
                stream,
                [new DeviceRecord(1, 1, 0), new DeviceRecord(1, 2, 0)]));
        Assert.AreEqual(0, stream.Length);
    }

    [TestMethod]
    public void RejectsStreamsWithoutRequiredCapabilities()
    {
        var closed = new MemoryStream();
        closed.Dispose();

        Assert.Throws<ArgumentException>(
            () => BinaryCatalog.Read(closed));
        Assert.Throws<ArgumentException>(
            () => BinaryCatalog.Write(closed, []));
    }

    private static byte[] Header()
    {
        byte[] header = [0x4D, 0x44, 0x4B, 0x31, 1, 0, 0, 0, 0];
        return header;
    }
}
