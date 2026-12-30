using System.Reflection;

namespace Pilldue.Business;

/// <summary>Build-time and runtime metadata shown on Info/About screens.</summary>
public static class AppBuildInfo
{
    public const string EnvironmentVariableName = "PILLDUE_TARGET_ENVIRONMENT";

    public const string Sandbox = "sandbox";

    public const string Staging = "staging";

    public const string Production = "prod";

    /// <summary>
    /// Reads the application version from assembly metadata (informational or assembly version).
    /// Pass the host entry assembly so the stamped product version matches the running app.
    /// </summary>
    public static string ReadAppVersion(Assembly? assembly)
    {
        assembly ??= typeof(AppBuildInfo).Assembly;
        var informational = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
        {
            var plus = informational.IndexOf('+', StringComparison.Ordinal);
            return plus >= 0 ? informational[..plus] : informational;
        }

        var version = assembly.GetName().Version;
        return version is null ? "0.0.0" : $"{version.Major}.{version.Minor}.{version.Build}";
    }

    /// <summary>
    /// Resolves the active deployment environment from <see cref="EnvironmentVariableName"/>
    /// or an explicit override (for tests).
    /// </summary>
    public static string ResolveTargetEnvironment(string? raw = null)
    {
        raw ??= Environment.GetEnvironmentVariable(EnvironmentVariableName);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return Sandbox;
        }

        var normalized = raw.Trim().ToLowerInvariant();
        return normalized switch
        {
            Staging => Staging,
            Production => Production,
            Sandbox => Sandbox,
            _ => Sandbox,
        };
    }
}