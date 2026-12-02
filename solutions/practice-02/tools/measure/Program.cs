using MemoryLayout;

PrintLayout<StandardPacket>("StandardPacket");
PrintLayout<PackedPacket>("PackedPacket");

var packet = new StandardPacket { Kind = 1, Sequence = 42, Status = 1 };
var copy = packet;
copy.Sequence = 99;
Console.WriteLine($"Array value: {packet.Sequence}");
Console.WriteLine($"Local copy: {copy.Sequence}");

static void PrintLayout<T>(string name) where T : struct
{
    Console.WriteLine($"{name}: size={LayoutInspector.GetSize<T>()}");
    foreach (var field in LayoutInspector.GetFieldOffsets<T>())
    {
        Console.WriteLine($"  {field.Name}={field.Offset}");
    }
}
