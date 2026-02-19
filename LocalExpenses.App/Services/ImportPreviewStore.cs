using System.Collections.Concurrent;
using LocalExpenses.App.Parsers;

namespace LocalExpenses.App.Services;

public static class ImportPreviewStore
{
    private static readonly ConcurrentDictionary<string, ParsedStatement> Store = new();
    public static string Save(ParsedStatement statement)
    {
        var key = Guid.NewGuid().ToString("N");
        Store[key] = statement;
        return key;
    }
    public static ParsedStatement? Get(string key) => Store.TryGetValue(key, out var s) ? s : null;
    public static void Remove(string key) => Store.TryRemove(key, out _);
}
