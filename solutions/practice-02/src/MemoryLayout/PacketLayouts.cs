using System.Runtime.InteropServices;

namespace MemoryLayout;

[StructLayout(LayoutKind.Sequential)]
public struct StandardPacket
{
    public byte Kind;
    public int Sequence;
    public short Status;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PackedPacket
{
    public byte Kind;
    public int Sequence;
    public short Status;
}
