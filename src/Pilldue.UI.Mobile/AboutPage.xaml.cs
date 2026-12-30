using System.Reflection;
using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Mobile;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        ApplyContent();
    }

    private void ApplyContent()
    {
        Title = UiLocalizer.Get("About.Title");
        AppNameLabel.Text = UiLocalizer.Get("About.AppName");
        AppNameValue.Text = UiLocalizer.Get("About.ProductName");
        VersionLabel.Text = UiLocalizer.Get("About.Version");
        VersionValue.Text = AppBuildInfo.ReadAppVersion(Assembly.GetEntryAssembly());
        PlatformLabel.Text = UiLocalizer.Get("About.Platform");
        PlatformValue.Text = UiLocalizer.Get("About.Platform.Android");
        EnvironmentLabel.Text = UiLocalizer.Get("About.Environment");
        EnvironmentValue.Text = LocalizeEnvironment(AppBuildInfo.ResolveTargetEnvironment());
        CloseButton.Text = UiLocalizer.Get("About.Close");
    }

    private async void OnCloseClicked(object? sender, EventArgs e) => await Navigation.PopAsync();

    private static string LocalizeEnvironment(string environment) =>
        environment switch
        {
            AppBuildInfo.Staging => UiLocalizer.Get("About.Env.Staging"),
            AppBuildInfo.Production => UiLocalizer.Get("About.Env.Prod"),
            _ => UiLocalizer.Get("About.Env.Sandbox"),
        };
}