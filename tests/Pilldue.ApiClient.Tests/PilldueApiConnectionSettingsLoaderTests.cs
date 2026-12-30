namespace Pilldue.ApiClient.Tests;

public sealed class PilldueApiConnectionSettingsLoaderTests
{
    [Fact]
    public void Load_defaults_to_fake_transport_without_env()
    {
        using var env = TemporaryEnvironment.Clear(
            PilldueApiConnectionSettingsLoader.ModeVariableName,
            PilldueApiConnectionSettingsLoader.BaseUrlVariableName);

        var settings = PilldueApiConnectionSettingsLoader.Load();

        Assert.Equal(PilldueApiTransportMode.Local, settings.Mode);
        Assert.Null(settings.ApiBaseUrl);
    }

    [Fact]
    public void Load_http_mode_requires_base_url()
    {
        using var env = TemporaryEnvironment.Set(
            (PilldueApiConnectionSettingsLoader.ModeVariableName, "http"));

        Assert.Throws<InvalidOperationException>(PilldueApiConnectionSettingsLoader.Load);
    }
}