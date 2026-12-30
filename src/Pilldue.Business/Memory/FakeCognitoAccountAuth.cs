namespace Pilldue.Business;

/// <summary>Local stand-in for Cognito sign-in while AWS is not configured.</summary>
public sealed class FakeCognitoAccountAuth(IAccountSessionStore sessions) : ICognitoAccountAuth
{
    private readonly IAccountSessionStore _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));

    public async Task<SignedInAccount> SignInAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        ValidateCredentials(email, password);
        var normalized = NormalizeEmail(email);
        var existing = (await _sessions.ListAsync(cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(account => string.Equals(account.Email, normalized, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        return await RegisterAsync(normalized, cancellationToken).ConfigureAwait(false);
    }

    public Task<SignedInAccount> SignUpAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        ValidateCredentials(email, password);
        return RegisterAsync(NormalizeEmail(email), cancellationToken);
    }

    private async Task<SignedInAccount> RegisterAsync(string email, CancellationToken cancellationToken)
    {
        var account = new SignedInAccount
        {
            Email = email,
            AccessToken = Guid.NewGuid().ToString("N"),
        };
        await _sessions.UpsertAsync(account, cancellationToken).ConfigureAwait(false);
        return account;
    }

    private static void ValidateCredentials(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Account.EmailInvalid");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            throw new InvalidOperationException("Account.PasswordTooShort");
        }
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}