namespace LocalExpenses.App.Parsers;

public class TinkoffStatementParser : IStatementParser
{
    public string Source => "Tinkoff";

    public bool CanParse(Stream file, string fileName, out string reason)
    {
        reason = "TODO детект формата Тинькофф";
        return fileName.Contains("tinkoff", StringComparison.OrdinalIgnoreCase);
    }

    public Task<ParsedStatement> ParseAsync(Stream file, string fileName, CancellationToken ct)
    {
        throw new NotSupportedException("Нужен пример формата выгрузки Тинькофф (CSV/XLSX/PDF)");
    }
}
