using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Wpf;

public sealed partial class AccountPickerViewModel : DialogViewModel
{
    private readonly IAccountSessionStore _sessions;
    private readonly ICognitoAccountAuth _auth;
    private readonly IUiInteraction _interaction;

    public AccountPickerViewModel(
        IAccountSessionStore sessions,
        ICognitoAccountAuth auth,
        IUiInteraction interaction)
    {
        _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        _interaction = interaction ?? throw new ArgumentNullException(nameof(interaction));
        _ = RefreshAsync();
    }

    [ObservableProperty]
    private IReadOnlyList<SignedInAccount> _accounts = Array.Empty<SignedInAccount>();

    [ObservableProperty]
    private SignedInAccount? _selectedAccount;

    [ObservableProperty]
    private string _emptyText = UiLocalizer.Get("Account.Empty");

    public string WindowTitle => UiLocalizer.Get("Account.PickerTitle");

    public SignedInAccount? LoadedAccount { get; private set; }

    [RelayCommand]
    private void Load()
    {
        if (SelectedAccount is null)
        {
            return;
        }

        LoadedAccount = SelectedAccount;
        CloseResult = true;
    }

    [RelayCommand]
    private async Task SignInAsync()
    {
        if (!await ShowCredentialDialogAsync(isSignUp: false))
        {
            return;
        }

        await RefreshAsync();
    }

    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (!await ShowCredentialDialogAsync(isSignUp: true))
        {
            return;
        }

        await RefreshAsync();
    }

    private async Task<bool> ShowCredentialDialogAsync(bool isSignUp)
    {
        var dialog = new SignInAccountViewModel(_auth, _interaction, isSignUp);
        if (!_interaction.ShowSignInAccount(dialog) || dialog.SignedInAccount is null)
        {
            return false;
        }

        await _sessions.UpsertAsync(dialog.SignedInAccount);
        SelectedAccount = dialog.SignedInAccount;
        LoadedAccount = dialog.SignedInAccount;
        CloseResult = true;
        return true;
    }

    private async Task RefreshAsync()
    {
        Accounts = await _sessions.ListAsync();
        SelectedAccount = Accounts.FirstOrDefault();
        EmptyText = Accounts.Count == 0
            ? UiLocalizer.Get("Account.Empty")
            : string.Empty;
    }
}