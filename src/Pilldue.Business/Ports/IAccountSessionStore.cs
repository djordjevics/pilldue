namespace Pilldue.Business;

public interface IAccountSessionStore
{
    Task<IReadOnlyList<SignedInAccount>> ListAsync(CancellationToken cancellationToken = default);

    Task UpsertAsync(SignedInAccount account, CancellationToken cancellationToken = default);
}