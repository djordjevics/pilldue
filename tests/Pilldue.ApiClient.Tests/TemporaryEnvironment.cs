namespace Pilldue.ApiClient.Tests;

internal sealed class TemporaryEnvironment : IDisposable
{
    private readonly Dictionary<string, string?> _previous = new(StringComparer.Ordinal);

    private TemporaryEnvironment()
    {
    }

    public static TemporaryEnvironment Clear(params string[] names)
    {
        var scope = new TemporaryEnvironment();
        foreach (var name in names)
        {
            scope.Save(name);
            Environment.SetEnvironmentVariable(name, null);
        }

        return scope;
    }

    public static TemporaryEnvironment Set(params (string Name, string? Value)[] values)
    {
        var scope = new TemporaryEnvironment();
        foreach (var (name, value) in values)
        {
            scope.Save(name);
            Environment.SetEnvironmentVariable(name, value);
        }

        return scope;
    }

    public void Dispose()
    {
        foreach (var (name, value) in _previous)
        {
            Environment.SetEnvironmentVariable(name, value);
        }
    }

    private void Save(string name) =>
        _previous[name] = Environment.GetEnvironmentVariable(name);
}