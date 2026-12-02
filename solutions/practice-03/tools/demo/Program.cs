using System.Buffers;
using SpanBuffer;

byte[] source = [0x10, 0x20, 0x30];
const byte mask = 0x01;

byte[] arrayDestination = new byte[source.Length];
BufferTransform.ApplyXor(source, arrayDestination, mask);
Print("Array", arrayDestination);

Span<byte> stackDestination = stackalloc byte[3];
BufferTransform.ApplyXor(source, stackDestination, mask);
Print("stackalloc", stackDestination);

byte[] rented = ArrayPool<byte>.Shared.Rent(source.Length);
try
{
    Span<byte> pooledDestination = rented.AsSpan(0, source.Length);
    BufferTransform.ApplyXor(source, pooledDestination, mask);
    Print("ArrayPool", pooledDestination);
}
finally
{
    ArrayPool<byte>.Shared.Return(rented, clearArray: true);
}

static void Print(string label, ReadOnlySpan<byte> values)
{
    Console.WriteLine(
        $"{label}: {string.Join(' ', values.ToArray().Select(value => value.ToString("X2")))}");
}
