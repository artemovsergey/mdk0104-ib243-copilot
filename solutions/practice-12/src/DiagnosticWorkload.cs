using System.Diagnostics;
using System.Diagnostics.Metrics;

public sealed class DiagnosticWorkload
{
    private static readonly Meter Meter = new("MDK.Practice12");
    private static readonly ActivitySource ActivitySource =
        new("MDK.Practice12");
    private static readonly Counter<long> MatchCounter =
        Meter.CreateCounter<long>("mdk.practice12.matches");
    private static readonly Histogram<double> Duration =
        Meter.CreateHistogram<double>(
            "mdk.practice12.duration",
            unit: "ms");

    public long CountMatchesBaseline(
        IEnumerable<int> records,
        IEnumerable<int> keys)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(keys);

        var keyList = keys.ToArray();
        using var activity =
            ActivitySource.StartActivity("CountMatchesBaseline");
        var stopwatch = Stopwatch.StartNew();
        long matches = 0;

        foreach (var record in records)
        {
            if (keyList.Contains(record))
            {
                matches++;
            }
        }

        RecordMeasurement(matches, stopwatch);
        return matches;
    }

    public long CountMatchesIndexed(
        IEnumerable<int> records,
        IEnumerable<int> keys)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(keys);

        var keySet = new HashSet<int>(keys);
        using var activity =
            ActivitySource.StartActivity("CountMatchesIndexed");
        var stopwatch = Stopwatch.StartNew();
        long matches = 0;

        foreach (var record in records)
        {
            if (keySet.Contains(record))
            {
                matches++;
            }
        }

        RecordMeasurement(matches, stopwatch);
        return matches;
    }

    public static (int[] Records, int[] Keys) CreateDemoInput()
    {
        var records = Enumerable.Range(0, 1000)
            .SelectMany(value => Enumerable.Repeat(value, 20))
            .ToArray();
        var keys = Enumerable.Range(0, 1000)
            .Where(value => value % 2 == 0)
            .ToArray();

        return (records, keys);
    }

    private static void RecordMeasurement(
        long matches,
        Stopwatch stopwatch)
    {
        stopwatch.Stop();
        MatchCounter.Add(matches);
        Duration.Record(stopwatch.Elapsed.TotalMilliseconds);
    }
}
