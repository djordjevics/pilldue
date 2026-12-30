namespace Pilldue.ApiClient.Tests;

public sealed class FakePilldueMedicationApiClientTests
{
    [Fact]
    public async Task ListMedicationsAsync_partitions_by_access_token()
    {
        var client = new FakePilldueMedicationApiClient();
        client.ReplaceMedications(
            "account-a",
            [new() { Name = "Aspirin", PackageSizePills = 30, PrescribedPackageCount = 1, DailyDosagePills = 1, CurrentStockPills = 10, PrescriptionStartDate = new DateOnly(2026, 1, 1) }]);
        client.ReplaceMedications(
            "account-b",
            [new() { Name = "Ibuprofen", PackageSizePills = 20, PrescribedPackageCount = 1, DailyDosagePills = 1, CurrentStockPills = 5, PrescriptionStartDate = new DateOnly(2026, 2, 1) }]);

        var a = await client.ListMedicationsAsync("account-a");
        var b = await client.ListMedicationsAsync("account-b");

        Assert.Single(a);
        Assert.Equal("Aspirin", a[0].Name);
        Assert.Single(b);
        Assert.Equal("Ibuprofen", b[0].Name);
    }

    [Fact]
    public async Task ListMedicationsAsync_rejects_missing_token()
    {
        var client = new FakePilldueMedicationApiClient();
        var ex = await Assert.ThrowsAsync<PilldueApiException>(() => client.ListMedicationsAsync(""));
        Assert.Equal("Api.Error.Unauthorized", ex.LocalizationKey);
    }
}