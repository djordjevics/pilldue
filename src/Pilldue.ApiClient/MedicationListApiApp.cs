namespace Pilldue.ApiClient;

/// <summary>
/// <see cref="IPilldueApp"/> facade that loads medications from the HTTP/fake API.
/// Mutations are not implemented until the API client grows.
/// </summary>
public sealed class MedicationListApiApp : IPilldueApp
{
    private readonly IPilldueMedicationApiClient _api;
    private readonly string _accessToken;
    private readonly IAppConfigStore _config;

    public MedicationListApiApp(
        IPilldueMedicationApiClient api,
        string accessToken,
        IAppConfigStore config)
    {
        ArgumentNullException.ThrowIfNull(api);
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        ArgumentNullException.ThrowIfNull(config);
        _api = api;
        _accessToken = accessToken;
        _config = config;
    }

    public Task<AppConfig> GetConfigAsync(CancellationToken cancellationToken = default) =>
        _config.LoadAsync(cancellationToken);

    public Task SaveConfigAsync(AppConfig config, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        return _config.SaveAsync(config, cancellationToken);
    }

    public Task<IReadOnlyList<Medication>> ListMedicationsAsync(CancellationToken cancellationToken = default) =>
        _api.ListMedicationsAsync(_accessToken, cancellationToken);

    public Task<Medication> AddMedicationAsync(Medication medication, CancellationToken cancellationToken = default) =>
        NotImplementedYet<Medication>();

    public Task<Medication> UpdateMedicationAsync(Medication medication, CancellationToken cancellationToken = default) =>
        NotImplementedYet<Medication>();

    public Task RemoveMedicationAsync(Guid medicationId, CancellationToken cancellationToken = default) =>
        NotImplementedYet();

    public Task<IReadOnlyList<StockCoverageResult>> GetStockCoverageAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default) =>
        NotImplementedYet<IReadOnlyList<StockCoverageResult>>();

    public Task<IReadOnlyList<StockCoverageResult>> ListShortBeforeNextRefillAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default) =>
        NotImplementedYet<IReadOnlyList<StockCoverageResult>>();

    public Task<IReadOnlyList<ExtraPackagesNeeded>> ListNeedExtraForSecondRefillAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default) =>
        NotImplementedYet<IReadOnlyList<ExtraPackagesNeeded>>();

    public Task RefillAsync(Guid medicationId, int packageCount, DateOnly date, CancellationToken cancellationToken = default) =>
        NotImplementedYet();

    public Task SkipDoseAsync(Guid medicationId, int pillsReturned, DateOnly date, CancellationToken cancellationToken = default) =>
        NotImplementedYet();

    public Task FlagMissedDoseAsync(Guid medicationId, DateOnly date, CancellationToken cancellationToken = default) =>
        NotImplementedYet();

    public Task<IReadOnlyList<MissedDoseEvent>> ListMissedDosesAsync(CancellationToken cancellationToken = default) =>
        NotImplementedYet<IReadOnlyList<MissedDoseEvent>>();

    public Task<CalendarView> GetCalendarAsync(DateOnly asOfDate, CancellationToken cancellationToken = default) =>
        NotImplementedYet<CalendarView>();

    private static Task NotImplementedYet() =>
        Task.FromException(new PilldueApiException("Api.Error.NotImplementedYet"));

    private static Task<T> NotImplementedYet<T>() =>
        Task.FromException<T>(new PilldueApiException("Api.Error.NotImplementedYet"));
}