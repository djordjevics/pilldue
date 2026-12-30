using Pilldue.Business;
using Pilldue.UI.Localization;
using Pilldue.UI.Wpf;

namespace Pilldue.UI.Wpf.Tests;

public sealed class AboutViewModelTests : IDisposable
{
    public AboutViewModelTests()
    {
        UiLocalizer.Apply(new AppConfig { UiLanguage = AppConfig.EnglishLanguage, UiTheme = AppConfig.ThemeLight });
    }

    public void Dispose()
    {
        UiLocalizer.Apply(new AppConfig { UiLanguage = AppConfig.EnglishLanguage, UiTheme = AppConfig.ThemeLight });
    }

    [Fact]
    public void Constructor_exposes_version_platform_and_localized_environment()
    {
        var vm = new AboutViewModel("2.4.1", AppBuildInfo.Staging, "Windows desktop test");

        Assert.Equal("2.4.1", vm.VersionValue);
        Assert.Equal("Windows desktop test", vm.PlatformValue);
        Assert.Equal("Staging", vm.EnvironmentValue);
        Assert.Equal("Pilldue", vm.AppNameValue);
    }

    [Fact]
    public void Close_sets_close_result()
    {
        var vm = new AboutViewModel("1.0", AppBuildInfo.Sandbox, "Windows");
        vm.CloseCommand.Execute(null);
        Assert.Equal(true, vm.CloseResult);
    }

    [Fact]
    public void Main_about_command_opens_about_dialog()
    {
        var session = new TestSession();
        var interaction = new FakeUiInteraction();
        var main = new MainViewModel(session.App, interaction);
        main.AboutCommand.Execute(null);

        Assert.NotNull(interaction.AboutShown);
        Assert.Equal("Windows desktop", interaction.AboutShown.PlatformValue);
    }
}