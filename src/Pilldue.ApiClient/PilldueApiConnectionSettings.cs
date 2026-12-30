namespace Pilldue.ApiClient;

/// <summary>
/// Non-secret API connection settings for the active target environment.
/// Secrets (tokens) are never stored here.
/// </summary>
public sealed class PilldueApiConnectionSettings
{
    public PilldueApiTransportMode Mode { get; init; } = PilldueApiTransportMode.Local;

    public string TargetEnvironment { get; init; } = AppBuildInfo.Sandbox;

    /// <summary>HTTP API root URL (trailing slash optional). Required when <see cref="Mode"/> is <see cref="PilldueApiTransportMode.Http"/>.</summary>
    public string? ApiBaseUrl { get; init; }

    /// <summary>Cognito app client id for the target environment (public id, not a secret).</summary>
    public string? CognitoAppClientId { get; init; }
}