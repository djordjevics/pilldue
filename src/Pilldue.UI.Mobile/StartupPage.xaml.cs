using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Mobile;

public partial class StartupPage : ContentPage
{
    private readonly IPilldueApp _app;

    public StartupPage(IPilldueApp app)
    {
        _app = app ?? throw new ArgumentNullException(nameof(app));
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var config = await _app.GetConfigAsync();
            UiLocalizer.Apply(config);
            ApplyCaptions();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = UiLocalizer.Format("Mobile.StartupFailed", ex.Message);
        }
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage(_app));
    }

    private async void OnAboutClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AboutPage());
    }

    private void ApplyCaptions()
    {
        Title = UiLocalizer.Get("Mobile.Ready");
        StatusLabel.Text = UiLocalizer.Get("Mobile.Ready");
        SettingsButton.Text = UiLocalizer.Get("Desktop.Settings");
        AboutButton.Text = UiLocalizer.Get("Desktop.About");
    }
}
