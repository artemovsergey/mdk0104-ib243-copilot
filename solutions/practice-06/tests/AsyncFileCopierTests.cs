using Practice06;

namespace Practice06.Tests;

[TestClass]
public sealed class AsyncFileCopierTests
{
    [TestMethod]
    public async Task CopiesAcrossBufferBoundaries()
    {
        byte[] input = [0, 1, 2, 3, 4, 5, 6];
        using var source = new MemoryStream(input);
        using var destination = new MemoryStream();

        var count = await AsyncFileCopier.CopyAsync(
            source, destination, bufferSize: 3);

        Assert.AreEqual(input.Length, count);
        CollectionAssert.AreEqual(input, destination.ToArray());
    }

    [TestMethod]
    public async Task CopiesEmptyAndExactBufferSizedInputs()
    {
        using var emptySource = new MemoryStream();
        using var emptyDestination = new MemoryStream();
        using var exactSource = new MemoryStream([1, 2, 3, 4]);
        using var exactDestination = new MemoryStream();

        Assert.AreEqual(
            0,
            await AsyncFileCopier.CopyAsync(
                emptySource, emptyDestination, 4));
        Assert.AreEqual(
            4,
            await AsyncFileCopier.CopyAsync(
                exactSource, exactDestination, 4));
        CollectionAssert.AreEqual(
            new byte[] { 1, 2, 3, 4 }, exactDestination.ToArray());
    }

    [TestMethod]
    public async Task AcceptsLargestBufferSize()
    {
        using var source = new MemoryStream([0x5A]);
        using var destination = new MemoryStream();

        var count = await AsyncFileCopier.CopyAsync(
            source, destination, AsyncFileCopier.MaxBufferSize);

        Assert.AreEqual(1, count);
        CollectionAssert.AreEqual(
            new byte[] { 0x5A }, destination.ToArray());
    }

    [TestMethod]
    public async Task RejectsUnsupportedBufferSizes()
    {
        foreach (var bufferSize in new[]
        {
            0, -1, AsyncFileCopier.MaxBufferSize + 1
        })
        {
            using var source = new MemoryStream();
            using var destination = new MemoryStream();
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
                () => AsyncFileCopier.CopyAsync(
                    source, destination, bufferSize));
        }
    }

    [TestMethod]
    public async Task RejectsStreamsWithWrongAccess()
    {
        var closed = new MemoryStream();
        closed.Dispose();
        using var readOnlyDestination =
            new MemoryStream([1], writable: false);

        await Assert.ThrowsAsync<ArgumentException>(
            () => AsyncFileCopier.CopyAsync(
                closed, new MemoryStream(), 2));
        await Assert.ThrowsAsync<ArgumentException>(
            () => AsyncFileCopier.CopyAsync(
                new MemoryStream([1]), readOnlyDestination, 2));
    }

    [TestMethod]
    public async Task RejectsTheSameStreamAsSourceAndDestination()
    {
        using var stream = new MemoryStream([1, 2, 3]);

        await Assert.ThrowsAsync<ArgumentException>(
            () => AsyncFileCopier.CopyAsync(stream, stream, 2));

        CollectionAssert.AreEqual(
            new byte[] { 1, 2, 3 }, stream.ToArray());
    }

    [TestMethod]
    public async Task CancellationBeforeCopyLeavesDestinationUntouched()
    {
        using var source = new MemoryStream([1, 2, 3]);
        using var destination = new MemoryStream();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => AsyncFileCopier.CopyAsync(
                source, destination, 2, cancellation.Token));

        Assert.AreEqual(0, destination.Length);
    }

    [TestMethod]
    public async Task CopiesFilesAndReplacesExistingDestination()
    {
        var root = NewTemporaryDirectory();
        try
        {
            var source = Path.Combine(root, "source.bin");
            var destination = Path.Combine(root, "copy.bin");
            byte[] expected = [10, 20, 30, 40, 50];
            await File.WriteAllBytesAsync(source, expected);
            await File.WriteAllBytesAsync(destination, [99, 98]);

            var count = await AsyncFileCopier.CopyFileAsync(
                source, destination, bufferSize: 2);

            Assert.AreEqual(expected.Length, count);
            CollectionAssert.AreEqual(
                expected, await File.ReadAllBytesAsync(destination));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public async Task RejectsSamePathBeforeChangingTheFile()
    {
        var root = NewTemporaryDirectory();
        try
        {
            var path = Path.Combine(root, "same.bin");
            byte[] original = [9, 8, 7];
            await File.WriteAllBytesAsync(path, original);

            await Assert.ThrowsAsync<ArgumentException>(
                () => AsyncFileCopier.CopyFileAsync(path, path, 2));

            CollectionAssert.AreEqual(
                original, await File.ReadAllBytesAsync(path));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestMethod]
    public async Task CancellationDoesNotCreateDestinationFile()
    {
        var root = NewTemporaryDirectory();
        try
        {
            var source = Path.Combine(root, "source.bin");
            var destination = Path.Combine(root, "copy.bin");
            await File.WriteAllBytesAsync(source, [1]);
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();

            await Assert.ThrowsAsync<OperationCanceledException>(
                () => AsyncFileCopier.CopyFileAsync(
                    source, destination, 1, cancellation.Token));

            Assert.IsFalse(File.Exists(destination));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string NewTemporaryDirectory()
    {
        var path = Path.Combine(
            Path.GetTempPath(), $"practice06-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }
}
