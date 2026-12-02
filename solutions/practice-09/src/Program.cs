using System.Diagnostics;
using Practice09;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length != 1 || args[0] != "demo")
        {
            Console.Error.WriteLine("Использование: Practice09 demo");
            return 2;
        }

        const int operationCount = 12;
        foreach (var mode in Enum.GetValues<WorkerMode>())
        {
            var timer = Stopwatch.StartNew();
            var result = await ConcurrencyRunner.RunAsync(
                mode,
                operationCount,
                static (index, _) => index + 1);
            timer.Stop();

            Console.WriteLine(
                $"{mode}: операций={result.CompletedOperations}, " +
                $"сумма={result.ResultTotal}, " +
                $"потоков наблюдалось={result.DistinctThreadsObserved}, " +
                $"время={timer.ElapsedMilliseconds} мс");
        }

        using var cancellation = new CancellationTokenSource(
            TimeSpan.FromMilliseconds(100));
        try
        {
            await ConcurrencyRunner.RunAsync(
                WorkerMode.Task,
                4,
                static (_, token) =>
                {
                    token.WaitHandle.WaitOne();
                    token.ThrowIfCancellationRequested();
                    return 0;
                },
                cancellation.Token);
            Console.WriteLine("Отмена: не сработала");
            return 1;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Отмена: операция прервана");
        }

        return 0;
    }
}
