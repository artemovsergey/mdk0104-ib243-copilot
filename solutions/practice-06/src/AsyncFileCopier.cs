namespace Practice06;

public static class AsyncFileCopier
{
    public const int MaxBufferSize = 1_048_576;

    public static async Task<long> CopyAsync(
        Stream source,
        Stream destination,
        int bufferSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        ValidateBufferSize(bufferSize);

        if (ReferenceEquals(source, destination))
        {
            throw new ArgumentException(
                "Source and destination must be different streams.",
                nameof(destination));
        }

        if (!source.CanRead)
        {
            throw new ArgumentException(
                "The source stream must support reading.", nameof(source));
        }

        if (!destination.CanWrite)
        {
            throw new ArgumentException(
                "The destination stream must support writing.",
                nameof(destination));
        }

        cancellationToken.ThrowIfCancellationRequested();
        var buffer = GC.AllocateUninitializedArray<byte>(bufferSize);
        long total = 0;
        while (true)
        {
            var read = await source.ReadAsync(
                buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                return total;
            }

            await destination.WriteAsync(
                buffer.AsMemory(0, read), cancellationToken)
                .ConfigureAwait(false);
            total = checked(total + read);
        }
    }

    public static async Task<long> CopyFileAsync(
        string sourcePath,
        string destinationPath,
        int bufferSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);
        ValidateBufferSize(bufferSize);
        cancellationToken.ThrowIfCancellationRequested();

        var sourceFullPath = Path.GetFullPath(sourcePath);
        var destinationFullPath = Path.GetFullPath(destinationPath);
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (string.Equals(
            sourceFullPath, destinationFullPath, comparison))
        {
            throw new ArgumentException(
                "Source and destination must be different files.",
                nameof(destinationPath));
        }

        await using var source = new FileStream(
            sourceFullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        await using var destination = new FileStream(
            destinationFullPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize,
            FileOptions.Asynchronous | FileOptions.SequentialScan);

        return await CopyAsync(
            source, destination, bufferSize, cancellationToken)
            .ConfigureAwait(false);
    }

    private static void ValidateBufferSize(int bufferSize)
    {
        if (bufferSize is < 1 or > MaxBufferSize)
        {
            throw new ArgumentOutOfRangeException(nameof(bufferSize));
        }
    }
}
