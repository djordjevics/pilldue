using System.Net;
using System.Net.Http.Json;

namespace Pilldue.ApiClient.Tests;

public sealed class HttpPilldueMedicationApiClientTests
{
    [Fact]
    public async Task ListMedicationsAsync_deserializes_success_response()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new[]
            {
                new Medication
                {
                    Name = "Metformin",
                    PackageSizePills = 60,
                    PrescribedPackageCount = 1,
                    DailyDosagePills = 1,
                    CurrentStockPills = 40,
                    PrescriptionStartDate = new DateOnly(2026, 3, 1),
                },
            }),
        });
        var settings = new PilldueApiConnectionSettings
        {
            Mode = PilldueApiTransportMode.Http,
            ApiBaseUrl = "https://api.example.test",
        };
        var client = new HttpPilldueMedicationApiClient(settings, new HttpClient(handler));

        var medications = await client.ListMedicationsAsync("token-1");

        Assert.Single(medications);
        Assert.Equal("Metformin", medications[0].Name);
    }

    [Fact]
    public async Task ListMedicationsAsync_maps_network_failure_to_unreachable_key()
    {
        var handler = new StubHandler(_ => throw new HttpRequestException("offline"));
        var settings = new PilldueApiConnectionSettings
        {
            Mode = PilldueApiTransportMode.Http,
            ApiBaseUrl = "https://api.example.test",
        };
        var client = new HttpPilldueMedicationApiClient(settings, new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PilldueApiException>(() => client.ListMedicationsAsync("token-1"));

        Assert.Equal("Api.Error.Unreachable", ex.LocalizationKey);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}