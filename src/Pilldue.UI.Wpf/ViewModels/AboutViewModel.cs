using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Wpf;

public sealed partial class AboutViewModel : ObservableObject
{
    public AboutViewModel()
        : this(
            AppBuildInfo.ReadAppVersion(Assembly.GetEntryAssembly()),
            AppBuildInfo.ResolveTargetEnvironment(),
            UiLocalizer.Get("About.Platform.Windows"))
    {
    }

    public AboutViewModel(string appVersion, string targetEnvironment, string platformDisplay)
    {
        VersionValue = appVersion;
        PlatformValue = platformDisplay;
        EnvironmentValue = LocalizeEnvironment(targetEnvironment);
    }

    [ObservableProperty]
    private bool? _closeResult;

    public string WindowTitle => UiLocalizer.Get("About.Title");

    public string AppNameLabel => UiLocalizer.Get("About.AppName");

    public string AppNameValue => UiLocalizer.Get("About.ProductName");

    public string VersionLabel => UiLocalizer.Get("About.Version");

    public string VersionValue { get; }

    public string PlatformLabel => UiLocalizer.Get("About.Platform");

    public string PlatformValue { get; }

    public string EnvironmentLabel => UiLocalizer.Get("About.Environment");

    public string EnvironmentValue { get; }

    [RelayCommand]
    private void Close() => CloseResult = true;

    private static string LocalizeEnvironment(string environment) =>
        environment switch
        {
            AppBuildInfo.Staging => UiLocalizer.Get("About.Env.Staging"),
            AppBuildInfo.Production => UiLocalizer.Get("About.Env.Prod"),
            _ => UiLocalizer.Get("About.Env.Sandbox"),
        };
}