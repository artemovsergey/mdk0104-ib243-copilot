using System.Collections.Concurrent;

namespace Practice09;

public enum WorkerMode
{
    Thread,
    ThreadPool,
    Task
}

public sealed record WorkerRunResult(
    int CompletedOperations,
    long ResultTotal,
    int DistinctThreadsObserved);

public static class ConcurrencyRunner
{
    public static async Task<WorkerRunResult> RunAsync(
        WorkerMode mode,
        int operationCount,
        Func<int, CancellationToken, int> operation,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(operationCount);
        ArgumentNullException.ThrowIfNull(operation);

        var results = new int[operationCount];
        var observedThreads = new ConcurrentDictionary<int, byte>();

        void Execute(int index)
        {
            cancellationToken.ThrowIfCancellationRequested();
            observedThreads.TryAdd(
                Environment.CurrentManagedThreadId,
                0);
            results[index] = operation(index, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
        }

        switch (mode)
        {
            case WorkerMode.Thread:
                await Task.Run(
                    () => RunDedicatedThreads(
                        operationCount,
                        Execute,
                        cancellationToken));
                break;

            case WorkerMode.ThreadPool:
                await RunOnThreadPool(
                    operationCount,
                    Execute,
                    cancellationToken);
                break;

            case WorkerMode.Task:
                await RunAsTasks(operationCount, Execute, cancellationToken);
                break;
        }

        return new WorkerRunResult(
            operationCount,
            results.Sum(value => (long)value),
            observedThreads.Count);
    }

    private static void RunDedicatedThreads(
        int operationCount,
        Action<int> execute,
        CancellationToken cancellationToken)
    {
        var exceptions = new Exception?[operationCount];
        var threads = new Thread[operationCount];

        for (var index = 0; index < operationCount; index++)
        {
            var workerIndex = index;
            threads[index] = new Thread(() =>
            {
                try
                {
                    execute(workerIndex);
                }
                catch (Exception exception)
                {
                    exceptions[workerIndex] = exception;
                }
            })
            {
                IsBackground = true
            };
            threads[index].Start();
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        if (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }

        var failures = exceptions
            .Where(exception => exception is not null)
            .Cast<Exception>()
            .ToArray();
        if (failures.Length > 0)
        {
            throw new AggregateException(failures);
        }
    }

    private static async Task RunOnThreadPool(
        int operationCount,
        Action<int> execute,
        CancellationToken cancellationToken)
    {
        var completions = new TaskCompletionSource<bool>[operationCount];
        for (var index = 0; index < operationCount; index++)
        {
            var workerIndex = index;
            var completion = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            completions[index] = completion;

            var queued = ThreadPool.QueueUserWorkItem(
                state =>
                {
                    var work = (QueuedWork)state!;
                    try
                    {
                        work.Execute(work.Index);
                        work.Completion.SetResult(true);
                    }
                    catch (OperationCanceledException)
                        when (work.CancellationToken.IsCancellationRequested)
                    {
                        work.Completion.SetCanceled(work.CancellationToken);
                    }
                    catch (Exception exception)
                    {
                        work.Completion.SetException(exception);
                    }
                },
                new QueuedWork(
                    workerIndex,
                    execute,
                    completion,
                    cancellationToken));

            if (!queued)
            {
                throw new InvalidOperationException(
                    "Не удалось поставить операцию в пул потоков.");
            }
        }

        await AwaitAll(completions.Select(item => item.Task).ToArray());
    }

    private static async Task RunAsTasks(
        int operationCount,
        Action<int> execute,
        CancellationToken cancellationToken)
    {
        var tasks = new Task[operationCount];
        for (var index = 0; index < operationCount; index++)
        {
            var workerIndex = index;
            tasks[index] = Task.Run(
                () => execute(workerIndex),
                cancellationToken);
        }

        await AwaitAll(tasks);
    }

    private static async Task AwaitAll(Task[] tasks)
    {
        var all = Task.WhenAll(tasks);
        try
        {
            await all;
        }
        catch (OperationCanceledException) when (all.IsCanceled)
        {
            throw;
        }
        catch
        {
            throw all.Exception!;
        }
    }

    private sealed record QueuedWork(
        int Index,
        Action<int> Execute,
        TaskCompletionSource<bool> Completion,
        CancellationToken CancellationToken);
}
