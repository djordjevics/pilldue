namespace Pilldue.Business;

public sealed class SignedInAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Email { get; set; } = string.Empty;

    /// <summary>Bearer access token used for API calls (fake tokens are fine in sandbox mode).</summary>
    public string AccessToken { get; set; } = string.Empty;
}