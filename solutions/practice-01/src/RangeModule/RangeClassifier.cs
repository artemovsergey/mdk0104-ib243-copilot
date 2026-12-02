namespace RangeModule;

public enum RangePosition
{
    Below,
    Inside,
    Above
}

public static class RangeClassifier
{
    public static RangePosition Classify(
        int value,
        int lowerInclusive,
        int upperInclusive)
    {
        if (lowerInclusive > upperInclusive)
        {
            throw new ArgumentException(
                "The lower bound must not exceed the upper bound.");
        }

        if (value < lowerInclusive)
        {
            return RangePosition.Below;
        }

        return value > upperInclusive
            ? RangePosition.Above
            : RangePosition.Inside;
    }
}
