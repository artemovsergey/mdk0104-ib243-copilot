using System.Runtime;
using System.Runtime.InteropServices;

string mode = args.Length > 0 ? args[0] : "summary";

switch (mode)
{
    case "os":
        Console.WriteLine(RuntimeInformation.OSDescription);
        Console.WriteLine($"arch: {RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine($"logical CPUs: {Environment.ProcessorCount}");
        break;

    case "runtime":
        Console.WriteLine(RuntimeInformation.FrameworkDescription);
        Console.WriteLine($"runtime: {Environment.Version}");
        Console.WriteLine($"64-bit process: {Environment.Is64BitProcess}");
        break;

    case "memory":
        Console.WriteLine($"max generation: {GC.MaxGeneration}");
        Console.WriteLine($"server GC: {GCSettings.IsServerGC}");
        Console.WriteLine($"total memory: {GC.GetTotalMemory(false):N0}");
        break;

    default:
        Console.WriteLine("usage: demo os | runtime | memory");
        break;
}
