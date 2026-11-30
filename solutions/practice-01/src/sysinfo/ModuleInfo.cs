namespace Sysinfo;

public static class ModuleInfo
{
    private static readonly string[] Known = ["summary", "os", "runtime", "memory"];

    public static string Describe()
    {
        Version version = typeof(ModuleInfo).Assembly.GetName().Version!;
        return $"sysinfo {version.ToString(3)}";
    }

    public static string Normalize(string? raw)
    {
        string mode = (raw ?? "").Trim().ToLowerInvariant();
        foreach (string known in Known)
        {
            if (mode == known)
            {
                return known;
            }
        }

        return "summary";
    }
}
