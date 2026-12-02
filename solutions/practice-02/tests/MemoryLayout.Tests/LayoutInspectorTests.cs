using MemoryLayout;
using Xunit;

namespace MemoryLayout.Tests;

public sealed class LayoutInspectorTests
{
    [Fact]
    public void GetSize_ReportsSequentialAndPackedSizes()
    {
        Assert.Equal(12, LayoutInspector.GetSize<StandardPacket>());
        Assert.Equal(7, LayoutInspector.GetSize<PackedPacket>());
    }

    [Fact]
    public void GetFieldOffsets_ReportsStandardLayout()
    {
        Assert.Equal(
            new[]
            {
                new FieldOffset(nameof(StandardPacket.Kind), 0),
                new FieldOffset(nameof(StandardPacket.Sequence), 4),
                new FieldOffset(nameof(StandardPacket.Status), 8)
            },
            LayoutInspector.GetFieldOffsets<StandardPacket>());
    }

    [Fact]
    public void GetFieldOffsets_ReportsPackedLayout()
    {
        Assert.Equal(
            new[]
            {
                new FieldOffset(nameof(PackedPacket.Kind), 0),
                new FieldOffset(nameof(PackedPacket.Sequence), 1),
                new FieldOffset(nameof(PackedPacket.Status), 5)
            },
            LayoutInspector.GetFieldOffsets<PackedPacket>());
    }

    [Fact]
    public void AssigningStructElementCreatesIndependentCopy()
    {
        var source = new StandardPacket { Sequence = 42 };
        var copy = source;

        copy.Sequence = 99;

        Assert.Equal(42, source.Sequence);
        Assert.Equal(99, copy.Sequence);
    }
}
