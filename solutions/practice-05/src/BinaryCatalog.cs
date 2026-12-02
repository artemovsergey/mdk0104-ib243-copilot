using System.Buffers.Binary;

namespace Practice05;

public readonly record struct DeviceRecord(
    int Id,
    short TemperatureTenths,
    byte Status);

public static class BinaryCatalog
{
    public const int MaxRecords = 100_000;

    private static readonly byte[] Magic = "MDK1"u8.ToArray();
    private const byte Version = 1;
    private const int HeaderLength = 9;
    private const int RecordLength = 7;

    public static void Write(
        Stream destination,
        IReadOnlyList<DeviceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(records);

        if (!destination.CanWrite)
        {
            throw new ArgumentException(
                "The stream must support writing.", nameof(destination));
        }

        if (records.Count > MaxRecords)
        {
            throw new ArgumentOutOfRangeException(nameof(records));
        }

        var identifiers = new HashSet<int>();
        foreach (var record in records)
        {
            ValidateRecord(record);
            if (!identifiers.Add(record.Id))
            {
                throw new ArgumentException(
                    "Record identifiers must be unique.", nameof(records));
            }
        }

        Span<byte> header = stackalloc byte[HeaderLength];
        Magic.CopyTo(header);
        header[4] = Version;
        BinaryPrimitives.WriteUInt32LittleEndian(
            header[5..], (uint)records.Count);
        destination.Write(header);

        Span<byte> bytes = stackalloc byte[RecordLength];
        foreach (var record in records)
        {
            BinaryPrimitives.WriteInt32LittleEndian(
                bytes, record.Id);
            BinaryPrimitives.WriteInt16LittleEndian(
                bytes[4..], record.TemperatureTenths);
            bytes[6] = record.Status;
            destination.Write(bytes);
        }
    }

    public static IReadOnlyList<DeviceRecord> Read(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.CanRead)
        {
            throw new ArgumentException(
                "The stream must support reading.", nameof(source));
        }

        Span<byte> header = stackalloc byte[HeaderLength];
        source.ReadExactly(header);
        if (!header[..Magic.Length].SequenceEqual(Magic))
        {
            throw new InvalidDataException("The file signature is invalid.");
        }

        if (header[4] != Version)
        {
            throw new InvalidDataException("The file version is unsupported.");
        }

        var count = BinaryPrimitives.ReadUInt32LittleEndian(header[5..]);
        if (count > MaxRecords)
        {
            throw new InvalidDataException("The record count is too large.");
        }

        var records = new DeviceRecord[(int)count];
        var identifiers = new HashSet<int>();
        Span<byte> bytes = stackalloc byte[RecordLength];
        for (var index = 0; index < records.Length; index++)
        {
            source.ReadExactly(bytes);
            var record = new DeviceRecord(
                BinaryPrimitives.ReadInt32LittleEndian(bytes),
                BinaryPrimitives.ReadInt16LittleEndian(bytes[4..]),
                bytes[6]);
            if (record.Id <= 0 || record.Status > 3
                || !identifiers.Add(record.Id))
            {
                throw new InvalidDataException(
                    "A record contains invalid or duplicate values.");
            }

            records[index] = record;
        }

        if (source.ReadByte() != -1)
        {
            throw new InvalidDataException("Unexpected trailing bytes.");
        }

        return records;
    }

    private static void ValidateRecord(DeviceRecord record)
    {
        if (record.Id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(record), "Identifiers must be positive.");
        }

        if (record.Status > 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(record), "Status must be between 0 and 3.");
        }
    }
}
