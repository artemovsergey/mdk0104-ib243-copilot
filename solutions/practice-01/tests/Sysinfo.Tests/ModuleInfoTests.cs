using Sysinfo;

namespace Sysinfo.Tests;

public class ModuleInfoTests
{
    [Theory]
    [InlineData(null, "summary")]
    [InlineData("", "summary")]
    [InlineData("os", "os")]
    [InlineData(" OS ", "os")]
    [InlineData("runtime", "runtime")]
    [InlineData("memory", "memory")]
    [InlineData("unknown", "summary")]
    public void Normalize_returns_known_mode_or_summary(
        string? raw, string expected)
    {
        Assert.Equal(expected, ModuleInfo.Normalize(raw));
    }

    [Fact]
    public void Describe_reports_name_and_three_part_version()
    {
        string text = ModuleInfo.Describe();

        Assert.Matches(@"^sysinfo \d+\.\d+\.\d+$", text);
    }
}
