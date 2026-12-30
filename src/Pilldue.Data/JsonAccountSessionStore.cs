using System.Text.Json;
using Pilldue.Business;

namespace Pilldue.Data;

public sealed class JsonAccountSessionStore : IAccountSessionStore
{
    public const string FileName = "accounts.json";

    private readonly string _path;
    private readonly JsonSerializerOptions _json = new() { WriteIndented = true };

    public JsonAccountSessionStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _path = filePath;
    }

    public static JsonAccountSessionStore CreateDefault() =>
        new(Path.Combine(Path.GetDirectoryName(SqliteDatabasePaths.GetDefaultConfigPath())!, FileName));

    public async Task<IReadOnlyList<SignedInAccount>> ListAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path))
        {
            return [];
        }

        await using var stream = File.OpenRead(_path);
        var accounts = await JsonSerializer.DeserializeAsync<List<SignedInAccount>>(stream, _json, cancellationToken)
            .ConfigureAwait(false);
        return accounts ?? [];
    }

    public async Task UpsertAsync(SignedInAccount account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        var accounts = (await ListAsync(cancellationToken).ConfigureAwait(false)).ToList();
        var index = accounts.FindIndex(existing => existing.Id == account.Id);
        if (index >= 0)
        {
            accounts[index] = account;
        }
        else
        {
            accounts.Add(account);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        await using var stream = File.Create(_path);
        await JsonSerializer.SerializeAsync(stream, accounts, _json, cancellationToken).ConfigureAwait(false);
    }
}