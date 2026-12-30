namespace Pilldue.ApiClient;

public static class PilldueApiConnectionSettingsLoader
{
    public const string ModeVariableName = "PILLDUE_API_MODE";

    public const string BaseUrlVariableName = "PILLDUE_API_BASE_URL";

    public const string CognitoClientIdVariableName = "PILLDUE_COGNITO_APP_CLIENT_ID";

    public static PilldueApiConnectionSettings Load()
    {
        var mode = ReadMode(Environment.GetEnvironmentVariable(ModeVariableName));
        var environment = AppBuildInfo.ResolveTargetEnvironment();
        var baseUrl = TrimToNull(Environment.GetEnvironmentVariable(BaseUrlVariableName));
        var clientId = TrimToNull(Environment.GetEnvironmentVariable(CognitoClientIdVariableName));

        if (mode == PilldueApiTransportMode.Http && baseUrl is null)
        {
            throw new InvalidOperationException(
                $"{BaseUrlVariableName} is required when {ModeVariableName}=http.");
        }

        return new PilldueApiConnectionSettings
        {
            Mode = mode,
            TargetEnvironment = environment,
            ApiBaseUrl = baseUrl,
            CognitoAppClientId = clientId,
        };
    }

    private static PilldueApiTransportMode ReadMode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return PilldueApiTransportMode.Local;
        }

        var trimmed = raw.Trim();
        if (trimmed.Equals("http", StringComparison.OrdinalIgnoreCase))
        {
            return PilldueApiTransportMode.Http;
        }

        if (trimmed.Equals("fake", StringComparison.OrdinalIgnoreCase))
        {
            return PilldueApiTransportMode.Fake;
        }

        if (trimmed.Equals("local", StringComparison.OrdinalIgnoreCase))
        {
            return PilldueApiTransportMode.Local;
        }

        return PilldueApiTransportMode.Local;
    }

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}