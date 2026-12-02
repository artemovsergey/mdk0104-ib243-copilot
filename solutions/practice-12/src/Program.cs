using System.Threading;

if (args.Length != 1 || args[0] is not ("demo" or "serve"))
{
    Console.Error.WriteLine("usage: Practice12 demo|serve");
    return 2;
}

var workload = new DiagnosticWorkload();

if (args[0] == "demo")
{
    var (records, keys) = DiagnosticWorkload.CreateDemoInput();
    var baseline = workload.CountMatchesBaseline(records, keys);
    var optimized = workload.CountMatchesIndexed(records, keys);

    Console.WriteLine($"records={records.Length} keys={keys.Length}");
    Console.WriteLine(
        $"baseline.matches={baseline} optimized.matches={optimized}");
    return 0;
}

using var stop = new ManualResetEventSlim();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    stop.Set();
};

Console.WriteLine($"pid={Environment.ProcessId}");
Console.WriteLine("press Ctrl+C to stop");

var input = DiagnosticWorkload.CreateDemoInput();
while (!stop.Wait(250))
{
    workload.CountMatchesBaseline(input.Records, input.Keys);
    workload.CountMatchesIndexed(input.Records, input.Keys);
}

return 0;
