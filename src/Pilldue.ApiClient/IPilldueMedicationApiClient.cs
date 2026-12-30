namespace Pilldue.ApiClient;

public interface IPilldueMedicationApiClient
{
    Task<IReadOnlyList<Medication>> ListMedicationsAsync(
        string accessToken,
        CancellationToken cancellationToken = default);
}