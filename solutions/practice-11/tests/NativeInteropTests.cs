using System.ComponentModel;
using System.Runtime.InteropServices;

[TestClass]
public sealed class NativeInteropTests
{
    [TestMethod]
    public void Demo_RespectsPlatformBoundary()
    {
        var result = NativeInterop.RunDemo();

        if (OperatingSystem.IsWindows())
        {
            Assert.AreEqual("native-call=ok match=True", result);
        }
        else
        {
            Assert.AreEqual(
                "native-call=skipped platform-not-supported",
                result);
        }
    }

    [TestMethod]
    public void ProcessId_IsAvailableOnlyThroughWindowsImport()
    {
        var processId = NativeInterop.TryGetCurrentProcessId();

        if (OperatingSystem.IsWindows())
        {
            Assert.AreEqual((uint)Environment.ProcessId, processId);
        }
        else
        {
            Assert.IsNull(processId);
        }
    }

    [TestMethod]
    public void SystemTime_UsesEightSequentialWords()
    {
        Assert.AreEqual(16, Marshal.SizeOf<SystemTime>());
    }

    [TestMethod]
    public void EnvironmentString_RoundTripsOnWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            Assert.Inconclusive(
                "The native environment call is Windows-only.");
        }

        var name = $"MDK_P11_{Guid.NewGuid():N}";
        var previousValue = Environment.GetEnvironmentVariable(name);

        try
        {
            Environment.SetEnvironmentVariable(name, "Проверка-строки");

            Assert.AreEqual(
                "Проверка-строки",
                NativeInterop.ReadEnvironmentVariable(name));
        }
        finally
        {
            Environment.SetEnvironmentVariable(name, previousValue);
        }
    }

    [TestMethod]
    public void MissingEnvironmentVariableReturnsNativeErrorOnWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            Assert.Inconclusive(
                "The native environment call is Windows-only.");
        }

        var name = $"MDK_P11_MISSING_{Guid.NewGuid():N}";

        var error = Assert.ThrowsExactly<Win32Exception>(
            () => NativeInterop.ReadEnvironmentVariable(name));

        Assert.AreNotEqual(0, error.NativeErrorCode);
    }

    [TestMethod]
    public void NativeStringCallRejectsUnsupportedPlatform()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        Assert.ThrowsExactly<PlatformNotSupportedException>(
            () => NativeInterop.ReadEnvironmentVariable("PATH"));
    }
}
