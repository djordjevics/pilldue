using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Mobile;

public partial class SettingsPage : ContentPage
{
    private readonly IPilldueApp _app;
    private AppConfig _config = new();
    private readonly List<string> _languageValues = ["", AppConfig.EnglishLanguage, AppConfig.SerbianLanguage];

    public SettingsPage(IPilldueApp app)
    {
        _app = app ?? throw new ArgumentNullException(nameof(app));
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _config = await _app.GetConfigAsync();
            UiLocalizer.Apply(_config);
            ApplyCaptions();
            SelectSavedLanguage();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = UiLocalizer.Format("Mobile.StartupFailed", ex.Message);
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        try
        {
            var index = LanguagePicker.SelectedIndex;
            if (index < 0 || index >= _languageValues.Count)
            {
                return;
            }

            _config.UiLanguage = _languageValues[index];
            await _app.SaveConfigAsync(_config);
            UiLocalizer.Apply(_config);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = UiLocalizer.Format("Mobile.StartupFailed", ex.Message);
        }
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void ApplyCaptions()
    {
        Title = UiLocalizer.Get("Desktop.Settings");
        LanguageLabel.Text = UiLocalizer.Get("Lang.Title");
        LanguagePicker.Title = UiLocalizer.Get("Lang.Prompt");
        SaveButton.Text = UiLocalizer.Get("Desktop.Save");
        CancelButton.Text = UiLocalizer.Get("Common.Cancel");
        LanguagePicker.Items.Clear();
        LanguagePicker.Items.Add(UiLocalizer.Get("Settings.System"));
        LanguagePicker.Items.Add(UiLocalizer.Get("Lang.English"));
        LanguagePicker.Items.Add(UiLocalizer.Get("Lang.Serbian"));
    }

    private void SelectSavedLanguage()
    {
        var stored = AppConfig.LanguageToStore(_config.UiLanguage);
        var index = _languageValues.FindIndex(value =>
            string.Equals(value, stored, StringComparison.OrdinalIgnoreCase));
        LanguagePicker.SelectedIndex = index < 0 ? 0 : index;
    }
}
