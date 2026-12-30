namespace Pilldue.Business;

public sealed class InMemoryAccountSessionStore : IAccountSessionStore
{
    private readonly List<SignedInAccount> _accounts = [];

    public Task<IReadOnlyList<SignedInAccount>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SignedInAccount>>(_accounts.Select(Clone).ToList());

    public Task UpsertAsync(SignedInAccount account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        var index = _accounts.FindIndex(existing => existing.Id == account.Id);
        if (index >= 0)
        {
            _accounts[index] = Clone(account);
        }
        else
        {
            _accounts.Add(Clone(account));
        }

        return Task.CompletedTask;
    }

    private static SignedInAccount Clone(SignedInAccount account) => new()
    {
        Id = account.Id,
        Email = account.Email,
        AccessToken = account.AccessToken,
    };
}