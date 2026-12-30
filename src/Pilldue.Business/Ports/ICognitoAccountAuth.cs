namespace Pilldue.Business;

public interface ICognitoAccountAuth
{
    Task<SignedInAccount> SignInAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<SignedInAccount> SignUpAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}