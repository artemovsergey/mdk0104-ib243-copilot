using Sysinfo;

string mode = ModuleInfo.Normalize(args.Length > 0 ? args[0] : null);
Console.WriteLine(ModuleInfo.Describe());
Console.WriteLine($"mode: {mode}");
