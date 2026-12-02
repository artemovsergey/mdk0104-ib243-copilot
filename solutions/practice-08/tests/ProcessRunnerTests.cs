using System.ComponentModel;
using Practice08;

namespace Practice08.Tests;

[TestClass]
public sealed class ProcessRunnerTests
{
    [TestMethod]
    public async Task CapturesStandardOutputAndExitCode()
    {
        var result = await RunChild(
            ["echo", "строка с пробелами"],
            TimeSpan.FromSeconds(10));

        Assert.IsFalse(result.TimedOut);
        Assert.AreEqual(0, result.ExitCode);
        Assert.AreEqual("строка с пробелами" + Environment.NewLine,
            result.StandardOutput);
        Assert.AreEqual(string.Empty, result.StandardError);
    }

    [TestMethod]
    public async Task CapturesStandardErrorAndNonzeroExitCode()
    {
        var result = await RunChild(
            ["fail", "7", "ошибка проверки"],
            TimeSpan.FromSeconds(10));

        Assert.IsFalse(result.TimedOut);
        Assert.AreEqual(7, result.ExitCode);
        Assert.AreEqual(string.Empty, result.StandardOutput);
        Assert.AreEqual("ошибка проверки" + Environment.NewLine,
            result.StandardError);
    }

    [TestMethod]
    public async Task StopsChildWhenTimeoutExpires()
    {
        var result = await RunChild(
            ["sleep", "5000"],
            TimeSpan.FromSeconds(2));

        Assert.IsTrue(result.TimedOut);
        Assert.IsNull(result.ExitCode);
    }

    [TestMethod]
    public async Task CallerCancellationStopsChildAndRemainsVisible()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            () => RunChild(
                ["sleep", "5000"],
                TimeSpan.FromSeconds(10),
                cancellation.Token));
    }

    [TestMethod]
    public async Task MissingExecutableIsNotReportedAsSuccess()
    {
        await Assert.ThrowsExactlyAsync<Win32Exception>(
            () => ProcessRunner.RunAsync(
                $"missing-program-{Guid.NewGuid():N}",
                [],
                TimeSpan.FromSeconds(1)));
    }

    [TestMethod]
    public async Task RejectsNonPositiveTimeout()
    {
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
            () => ProcessRunner.RunAsync(
                "dotnet",
                [],
                TimeSpan.Zero));
    }

    private static Task<ProcessResult> RunChild(
        IReadOnlyList<string> arguments,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        var childArguments = new List<string>
        {
            typeof(ProcessRunner).Assembly.Location,
            "child"
        };
        childArguments.AddRange(arguments);

        return ProcessRunner.RunAsync(
            "dotnet",
            childArguments,
            timeout,
            cancellationToken);
    }
}
