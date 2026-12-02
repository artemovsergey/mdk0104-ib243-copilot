using Practice07;

namespace Practice07.Tests;

[TestClass]
public sealed class MappedFileScannerTests
{
    [TestMethod]
    public void ReadsRequestedRangeWithoutChangingOtherBytes()
    {
        WithFile([10, 20, 30, 40, 50], path =>
        {
            CollectionAssert.AreEqual(
                new byte[] { 20, 30, 40 },
                MappedFileScanner.ReadRange(path, 1, 3));
        });
    }

    [TestMethod]
    public void ReadsEmptyRangesAtBeginningAndEnd()
    {
        WithFile([1, 2, 3], path =>
        {
            Assert.IsEmpty(MappedFileScanner.ReadRange(path, 0, 0));
            Assert.IsEmpty(MappedFileScanner.ReadRange(path, 3, 0));
        });

        WithFile([], path =>
        {
            Assert.IsEmpty(MappedFileScanner.ReadRange(path, 0, 0));
        });
    }

    [TestMethod]
    public void RejectsNegativeAndOutOfBoundsRanges()
    {
        WithFile([1, 2, 3], path =>
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => MappedFileScanner.ReadRange(path, -1, 1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => MappedFileScanner.ReadRange(path, 0, -1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => MappedFileScanner.ReadRange(path, 4, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => MappedFileScanner.ReadRange(path, 2, 2));
        });
    }

    [TestMethod]
    public void RejectsRangesLargerThanAnArrayCanRepresent()
    {
        WithFile([1], path =>
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => MappedFileScanner.ReadRange(
                    path, 0, (long)int.MaxValue + 1));
        });
    }

    [TestMethod]
    public void StreamAndMappedScansProduceSameCountsAndByteSums()
    {
        byte[] bytes = [0, 1, 2, 127, 128, 254, 255];
        WithFile(bytes, path =>
        {
            var streamResult = MappedFileScanner.ScanWithStream(path);
            var mappedResult = MappedFileScanner.ScanWithMemoryMap(path);

            Assert.AreEqual(bytes.Length, streamResult.ByteCount);
            Assert.AreEqual(bytes.Sum(value => (long)value), streamResult.ByteSum);
            Assert.AreEqual(streamResult, mappedResult);
        });
    }

    [TestMethod]
    public void ScansEmptyFileWithBothApproaches()
    {
        WithFile([], path =>
        {
            Assert.AreEqual(
                new ScanResult(0, 0),
                MappedFileScanner.ScanWithStream(path));
            Assert.AreEqual(
                new ScanResult(0, 0),
                MappedFileScanner.ScanWithMemoryMap(path));
        });
    }

    [TestMethod]
    public void MissingFileIsReported()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            $"practice-07-missing-{Guid.NewGuid():N}.bin");

        Assert.ThrowsExactly<FileNotFoundException>(
            () => MappedFileScanner.ReadRange(path, 0, 1));
        Assert.ThrowsExactly<FileNotFoundException>(
            () => MappedFileScanner.ScanWithStream(path));
        Assert.ThrowsExactly<FileNotFoundException>(
            () => MappedFileScanner.ScanWithMemoryMap(path));
    }

    private static void WithFile(byte[] bytes, Action<string> action)
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"practice-07-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "input.bin");

        try
        {
            File.WriteAllBytes(path, bytes);
            action(path);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
