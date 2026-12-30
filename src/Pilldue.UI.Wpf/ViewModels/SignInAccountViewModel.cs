using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pilldue.Business;
using Pilldue.UI.Localization;

namespace Pilldue.UI.Wpf;

public sealed partial class SignInAccountViewModel : DialogViewModel
{
    private readonly ICognitoAccountAuth _auth;
    private readonly IUiInteraction _interaction;

    public SignInAccountViewModel(ICognitoAccountAuth auth, IUiInteraction interaction, bool isSignUp)
    {
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        _interaction = interaction ?? throw new ArgumentNullException(nameof(interaction));
        IsSignUp = isSignUp;
    }

    public bool IsSignUp { get; }

    public string WindowTitle => UiLocalizer.Get(IsSignUp ? "Account.SignUpTitle" : "Account.SignInTitle");

    public string SubmitCaption => UiLocalizer.Get(IsSignUp ? "Account.SignUp" : "Account.SignIn");

    public string EmailLabel => UiLocalizer.Get("Account.Email");

    public string PasswordLabel => UiLocalizer.Get("Account.Password");

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    public SignedInAccount? SignedInAccount { get; private set; }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        try
        {
            SignedInAccount = IsSignUp
                ? await _auth.SignUpAsync(Email, Password)
                : await _auth.SignInAsync(Email, Password);
            CloseResult = true;
        }
        catch (InvalidOperationException ex) when (ex.Message.StartsWith("Account.", StringComparison.Ordinal))
        {
            _interaction.ShowMessage(UiLocalizer.Get(ex.Message), WindowTitle, UiMessageKind.Warning);
        }
    }
}