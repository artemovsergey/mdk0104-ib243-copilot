using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

[StructLayout(LayoutKind.Sequential)]
public struct SystemTime
{
    public ushort Year;
    public ushort Month;
    public ushort DayOfWeek;
    public ushort Day;
    public ushort Hour;
    public ushort Minute;
    public ushort Second;
    public ushort Milliseconds;
}

public static class NativeInterop
{
    [DllImport(
        "kernel32.dll",
        EntryPoint = "GetCurrentProcessId",
        ExactSpelling = true)]
    private static extern uint GetCurrentProcessId();

    [DllImport(
        "kernel32.dll",
        EntryPoint = "GetEnvironmentVariableW",
        CharSet = CharSet.Unicode,
        ExactSpelling = true,
        SetLastError = true)]
    private static extern uint GetEnvironmentVariable(
        string name,
        StringBuilder? buffer,
        uint size);

    [DllImport(
        "kernel32.dll",
        EntryPoint = "GetSystemTime",
        ExactSpelling = true)]
    private static extern void GetSystemTime(out SystemTime systemTime);

    public static uint? TryGetCurrentProcessId()
    {
        return OperatingSystem.IsWindows()
            ? GetCurrentProcessId()
            : null;
    }

    public static string ReadEnvironmentVariable(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "This native call is available only on Windows.");
        }

        var requiredSize = GetEnvironmentVariable(name, null, 0);
        if (requiredSize == 0)
        {
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        }

        var buffer = new StringBuilder(checked((int)requiredSize));
        var charactersCopied = GetEnvironmentVariable(
            name,
            buffer,
            checked((uint)buffer.Capacity));

        if (charactersCopied == 0)
        {
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        }

        if (charactersCopied >= buffer.Capacity)
        {
            throw new InvalidOperationException(
                "The environment variable changed while it was read.");
        }

        return buffer.ToString();
    }

    public static SystemTime ReadSystemTime()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "This native call is available only on Windows.");
        }

        GetSystemTime(out var systemTime);
        return systemTime;
    }

    public static string RunDemo()
    {
        if (!OperatingSystem.IsWindows())
        {
            return "native-call=skipped platform-not-supported";
        }

        var processId = GetCurrentProcessId();
        const string variableName = "MDK_P11_SAMPLE";
        const string expectedValue = "PInvoke-check";
        var previousValue = Environment.GetEnvironmentVariable(variableName);

        try
        {
            Environment.SetEnvironmentVariable(variableName, expectedValue);
            var actualValue = ReadEnvironmentVariable(variableName);
            var systemTime = ReadSystemTime();
            var validDate = systemTime.Month is >= 1 and <= 12
                && systemTime.Day is >= 1 and <= 31;
            var matches = processId == Environment.ProcessId
                && actualValue == expectedValue
                && validDate
                && Marshal.SizeOf<SystemTime>() == 16;

            return $"native-call=ok match={matches}";
        }
        finally
        {
            Environment.SetEnvironmentVariable(variableName, previousValue);
        }
    }
}
