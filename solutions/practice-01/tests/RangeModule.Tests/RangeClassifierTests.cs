using RangeModule;
using Xunit;

namespace RangeModule.Tests;

public sealed class RangeClassifierTests
{
    [Theory]
    [InlineData(9, RangePosition.Below)]
    [InlineData(10, RangePosition.Inside)]
    [InlineData(15, RangePosition.Inside)]
    [InlineData(20, RangePosition.Inside)]
    [InlineData(21, RangePosition.Above)]
    public void Classify_UsesInclusiveBounds(
        int value,
        RangePosition expected)
    {
        Assert.Equal(expected, RangeClassifier.Classify(value, 10, 20));
    }

    [Fact]
    public void Classify_AcceptsSingleValueRange()
    {
        Assert.Equal(
            RangePosition.Inside,
            RangeClassifier.Classify(7, 7, 7));
    }

    [Fact]
    public void Classify_RejectsReversedBounds()
    {
        Assert.Throws<ArgumentException>(
            () => RangeClassifier.Classify(5, 8, 3));
    }
}
