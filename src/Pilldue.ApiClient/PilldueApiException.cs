namespace Pilldue.ApiClient;

/// <summary>API call failed; <see cref="LocalizationKey"/> maps to <c>UiLocalizer</c>.</summary>
public sealed class PilldueApiException : Exception
{
    public PilldueApiException(string localizationKey)
        : base(localizationKey)
    {
        LocalizationKey = localizationKey;
    }

    public PilldueApiException(string localizationKey, Exception innerException)
        : base(localizationKey, innerException)
    {
        LocalizationKey = localizationKey;
    }

    public string LocalizationKey { get; }
}