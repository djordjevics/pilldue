using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pilldue.ApiClient;

public sealed class HttpPilldueMedicationApiClient : IPilldueMedicationApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(), new DateOnlyJsonConverter() },
    };

    private readonly HttpClient _httpClient;
    private readonly PilldueApiConnectionSettings _settings;

    public HttpPilldueMedicationApiClient(PilldueApiConnectionSettings settings, HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(httpClient);
        if (settings.Mode != PilldueApiTransportMode.Http)
        {
            throw new ArgumentException("HTTP client requires http transport mode.", nameof(settings));
        }

        if (string.IsNullOrWhiteSpace(settings.ApiBaseUrl))
        {
            throw new ArgumentException("ApiBaseUrl is required for HTTP transport.", nameof(settings));
        }

        _settings = settings;
        _httpClient = httpClient;
        if (_httpClient.BaseAddress is null)
        {
            _httpClient.BaseAddress = new Uri(settings.ApiBaseUrl.TrimEnd('/') + "/");
        }
    }

    public async Task<IReadOnlyList<Medication>> ListMedicationsAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new PilldueApiException("Api.Error.Unauthorized");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "medications");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new PilldueApiException("Api.Error.Unreachable", ex);
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new PilldueApiException("Api.Error.Unauthorized");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new PilldueApiException("Api.Error.Server");
            }

            var medications = await response.Content
                .ReadFromJsonAsync<List<Medication>>(JsonOptions, cancellationToken)
                .ConfigureAwait(false);
            return medications ?? [];
        }
    }

    private sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            DateOnly.Parse(reader.GetString()!, System.Globalization.CultureInfo.InvariantCulture);

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }
}