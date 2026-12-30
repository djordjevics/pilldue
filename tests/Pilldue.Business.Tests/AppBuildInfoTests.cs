using System.Reflection;

namespace Pilldue.Business.Tests;

public sealed class AppBuildInfoTests
{
    [Theory]
    [InlineData(null, AppBuildInfo.Sandbox)]
    [InlineData("", AppBuildInfo.Sandbox)]
    [InlineData("sandbox", AppBuildInfo.Sandbox)]
    [InlineData("STAGING", AppBuildInfo.Staging)]
    [InlineData("prod", AppBuildInfo.Production)]
    [InlineData("unknown", AppBuildInfo.Sandbox)]
    public void ResolveTargetEnvironment_maps_known_values(string? raw, string expected) =>
        Assert.Equal(expected, AppBuildInfo.ResolveTargetEnvironment(raw));

    [Fact]
    public void ReadAppVersion_returns_non_empty_from_entry_assembly()
    {
        var version = AppBuildInfo.ReadAppVersion(Assembly.GetExecutingAssembly());
        Assert.False(string.IsNullOrWhiteSpace(version));
    }
}