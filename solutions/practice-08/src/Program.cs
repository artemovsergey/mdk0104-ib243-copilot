using System.Globalization;
using Practice08;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "child")
        {
            return await RunChildAsync(args[1..]);
        }

        if (args.Length != 1 || args[0] != "demo")
        {
            Console.Error.WriteLine(
                "Использование: Practice08 demo | child <режим> ...");
            return 2;
        }

        var assemblyPath = typeof(Program).Assembly.Location;
        var success = await ProcessRunner.RunAsync(
            "dotnet",
            [assemblyPath, "child", "echo", "ответ дочернего процесса"],
            TimeSpan.FromSeconds(5));
        Console.WriteLine(
            $"Успех: код={success.ExitCode}, вывод={success.StandardOutput.Trim()}");

        var failure = await ProcessRunner.RunAsync(
            "dotnet",
            [assemblyPath, "child", "fail", "7", "ошибка примера"],
            TimeSpan.FromSeconds(5));
        Console.WriteLine(
            $"Ошибка: код={failure.ExitCode}, stderr={failure.StandardError.Trim()}");

        var timeout = await ProcessRunner.RunAsync(
            "dotnet",
            [assemblyPath, "child", "sleep", "5000"],
            TimeSpan.FromSeconds(2));
        Console.WriteLine(
            $"Таймаут: превышен={timeout.TimedOut}, код={timeout.ExitCode?.ToString() ?? "нет"}");

        return success.ExitCode == 0
            && failure.ExitCode == 7
            && timeout.TimedOut
                ? 0
                : 1;
    }

    private static async Task<int> RunChildAsync(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Не указан режим дочернего процесса.");
            return 2;
        }

        switch (args[0])
        {
            case "echo" when args.Length >= 2:
                Console.WriteLine(string.Join(" ", args[1..]));
                return 0;

            case "fail" when args.Length == 3
                && int.TryParse(
                    args[1],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var exitCode)
                && exitCode is > 0 and <= 255:
                Console.Error.WriteLine(args[2]);
                return exitCode;

            case "sleep" when args.Length == 2
                && int.TryParse(
                    args[1],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var delayMilliseconds)
                && delayMilliseconds is >= 0 and <= 60000:
                await Task.Delay(delayMilliseconds);
                Console.WriteLine("Задержка завершена.");
                return 0;

            default:
                Console.Error.WriteLine("Некорректные аргументы дочернего процесса.");
                return 2;
        }
    }
}
