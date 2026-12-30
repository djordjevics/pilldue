namespace Pilldue.ApiClient;

public static class PilldueMedicationApiClientFactory
{
    public static IPilldueMedicationApiClient Create(
        PilldueApiConnectionSettings settings,
        HttpClient? httpClient = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.Mode switch
        {
            PilldueApiTransportMode.Local =>
                throw new InvalidOperationException("Local transport does not use a remote medication API client."),
            PilldueApiTransportMode.Fake => new FakePilldueMedicationApiClient(),
            PilldueApiTransportMode.Http => new HttpPilldueMedicationApiClient(
                settings,
                httpClient ?? new HttpClient()),
            _ => throw new ArgumentOutOfRangeException(nameof(settings), settings.Mode, "Unknown API transport mode."),
        };
    }
}