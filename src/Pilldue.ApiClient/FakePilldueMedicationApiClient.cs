using System.Collections.Concurrent;

namespace Pilldue.ApiClient;

/// <summary>
/// In-memory medication API used for local UI development without AWS.
/// The access token selects the account partition.
/// </summary>
public sealed class FakePilldueMedicationApiClient : IPilldueMedicationApiClient
{
    private readonly ConcurrentDictionary<string, List<Medication>> _byAccount = new(StringComparer.Ordinal);

    public void ReplaceMedications(string accountKey, IEnumerable<Medication> medications)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountKey);
        ArgumentNullException.ThrowIfNull(medications);
        _byAccount[accountKey] = medications.Select(Clone).ToList();
    }

    public Task<IReadOnlyList<Medication>> ListMedicationsAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new PilldueApiException("Api.Error.Unauthorized");
        }

        var list = _byAccount.GetOrAdd(accessToken, _ => []);
        return Task.FromResult<IReadOnlyList<Medication>>(list.Select(Clone).ToList());
    }

    private static Medication Clone(Medication medication) => new()
    {
        Id = medication.Id,
        Name = medication.Name,
        PackageSizePills = medication.PackageSizePills,
        PrescribedPackageCount = medication.PrescribedPackageCount,
        DailyDosagePills = medication.DailyDosagePills,
        DoseIntervalDays = medication.DoseIntervalDays,
        CurrentStockPills = medication.CurrentStockPills,
        RefillDayOfMonthOverride = medication.RefillDayOfMonthOverride,
        PrescriptionStartDate = medication.PrescriptionStartDate,
        PrescriptionDurationMonths = medication.PrescriptionDurationMonths,
    };
}