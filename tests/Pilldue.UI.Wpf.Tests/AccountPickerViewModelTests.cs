using Pilldue.Business;
using Pilldue.UI.Localization;
using Pilldue.UI.Wpf;

namespace Pilldue.UI.Wpf.Tests;

public sealed class AccountPickerViewModelTests : IDisposable
{
    public AccountPickerViewModelTests()
    {
        UiLocalizer.Apply(new AppConfig { UiLanguage = AppConfig.EnglishLanguage, UiTheme = AppConfig.ThemeLight });
    }

    public void Dispose()
    {
        UiLocalizer.Apply(new AppConfig { UiLanguage = AppConfig.EnglishLanguage, UiTheme = AppConfig.ThemeLight });
    }

    [Fact]
    public async Task Load_sets_loaded_account_when_selected()
    {
        var sessions = new InMemoryAccountSessionStore();
        var account = new SignedInAccount { Email = "user@example.com", AccessToken = "token" };
        await sessions.UpsertAsync(account);
        var interaction = new FakeUiInteraction();
        var vm = new AccountPickerViewModel(sessions, new FakeCognitoAccountAuth(sessions), interaction);
        await Task.Delay(50);
        vm.SelectedAccount = account;
        vm.LoadCommand.Execute(null);

        Assert.Equal(true, vm.CloseResult);
        Assert.Equal(account.Email, vm.LoadedAccount?.Email);
    }
}