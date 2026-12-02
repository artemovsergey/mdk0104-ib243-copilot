using System.IO.MemoryMappedFiles;

namespace Practice07;

public sealed record ScanResult(long ByteCount, long ByteSum);

public static class MappedFileScanner
{
    private const int BufferSize = 64 * 1024;

    public static byte[] ReadRange(string path, long offset, long length)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        if (length > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        var fileLength = new FileInfo(path).Length;
        if (offset > fileLength || length > fileLength - offset)
        {
            throw new ArgumentOutOfRangeException(
                nameof(length),
                "Запрошенная область выходит за пределы файла.");
        }

        if (length == 0)
        {
            return [];
        }

        using var mappedFile = MemoryMappedFile.CreateFromFile(
            path,
            FileMode.Open,
            mapName: null,
            capacity: 0,
            MemoryMappedFileAccess.Read);
        using var view = mappedFile.CreateViewAccessor(
            offset,
            length,
            MemoryMappedFileAccess.Read);

        var result = new byte[(int)length];
        var bytesRead = view.ReadArray(0, result, 0, result.Length);
        if (bytesRead != result.Length)
        {
            throw new EndOfStreamException(
                "Файл изменился во время чтения отображённой области.");
        }

        return result;
    }

    public static ScanResult ScanWithStream(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return Scan(stream);
    }

    public static ScanResult ScanWithMemoryMap(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var length = new FileInfo(path).Length;
        if (length == 0)
        {
            return new ScanResult(0, 0);
        }

        using var mappedFile = MemoryMappedFile.CreateFromFile(
            path,
            FileMode.Open,
            mapName: null,
            capacity: 0,
            MemoryMappedFileAccess.Read);
        using var view = mappedFile.CreateViewStream(
            0,
            length,
            MemoryMappedFileAccess.Read);

        return Scan(view);
    }

    private static ScanResult Scan(Stream stream)
    {
        var buffer = new byte[BufferSize];
        long byteCount = 0;
        long byteSum = 0;

        int count;
        while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            byteCount += count;
            for (var index = 0; index < count; index++)
            {
                byteSum += buffer[index];
            }
        }

        return new ScanResult(byteCount, byteSum);
    }
}
