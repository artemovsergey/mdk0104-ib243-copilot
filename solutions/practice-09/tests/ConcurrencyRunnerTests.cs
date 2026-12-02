using Practice09;

namespace Practice09.Tests;

[TestClass]
public sealed class ConcurrencyRunnerTests
{
    [TestMethod]
    public async Task AllExecutionModelsReturnSameCompletedWorkAndSum()
    {
        foreach (var mode in Enum.GetValues<WorkerMode>())
        {
            var result = await ConcurrencyRunner.RunAsync(
                mode,
                8,
                static (index, _) => index + 1);

            Assert.AreEqual(8, result.CompletedOperations);
            Assert.AreEqual(36, result.ResultTotal);
            Assert.AreNotEqual(0, result.DistinctThreadsObserved);
            Assert.IsLessThanOrEqualTo(8, result.DistinctThreadsObserved);
        }
    }

    [TestMethod]
    public async Task CancellationIsObservedByEachExecutionModel()
    {
        foreach (var mode in Enum.GetValues<WorkerMode>())
        {
            using var cancellation = new CancellationTokenSource(
                TimeSpan.FromMilliseconds(100));

            try
            {
                await ConcurrencyRunner.RunAsync(
                    mode,
                    4,
                    static (_, token) =>
                    {
                        token.WaitHandle.WaitOne();
                        token.ThrowIfCancellationRequested();
                        return 0;
                    },
                    cancellation.Token);
                Assert.Fail("Отмена должна прервать операции.");
            }
            catch (OperationCanceledException)
            {
            }
        }
    }

    [TestMethod]
    public async Task WorkerExceptionsArePropagatedByEachExecutionModel()
    {
        foreach (var mode in Enum.GetValues<WorkerMode>())
        {
            var exception =
                await Assert.ThrowsExactlyAsync<AggregateException>(
                    () => ConcurrencyRunner.RunAsync(
                        mode,
                        4,
                        static (_, _) =>
                            throw new InvalidOperationException("ошибка")));

            Assert.IsTrue(
                exception.InnerExceptions.Any(
                    item => item is InvalidOperationException));
        }
    }

    [TestMethod]
    public async Task RejectsInvalidOperationCountAndMode()
    {
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
            () => ConcurrencyRunner.RunAsync(
                WorkerMode.Task,
                0,
                static (_, _) => 0));
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
            () => ConcurrencyRunner.RunAsync(
                (WorkerMode)99,
                1,
                static (_, _) => 0));
    }
}
