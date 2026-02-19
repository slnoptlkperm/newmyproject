using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace LocalExpenses.App.Parsers;

public class OzonPdfStatementParser : IStatementParser
{
    private readonly OzonTextTableParser _tableParser = new();
    public string Source => "Ozon";

    public bool CanParse(Stream file, string fileName, out string reason)
    {
        reason = string.Empty;
        if (!fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            reason = "Требуется .pdf";
            return false;
        }

        var text = ExtractText(file);
        file.Position = 0;
        var ok = text.Contains("Период выписки") && text.Contains("Номер лицевого сч") && text.Contains("Дата операции");
        if (!ok) reason = "Не похоже на PDF выписку Ozon";
        return ok;
    }

    public Task<ParsedStatement> ParseAsync(Stream file, string fileName, CancellationToken ct)
    {
        var text = ExtractText(file);
        if (text.Length < 50)
        {
            throw new InvalidOperationException("Сканированный PDF не поддерживается, выгрузите текстовую выписку");
        }

        var statement = new ParsedStatement { Source = Source, Currency = "RUB" };
        var acc = Regex.Match(text, @"Номер лицевого сч[её]та:\s*№\s*([^\r\n]+)");
        if (acc.Success) statement.AccountNumber = acc.Groups[1].Value.Trim();

        var period = Regex.Match(text, @"Период выписки:\s*(\d{2}\.\d{2}\.\d{4})\s*[—-]\s*(\d{2}\.\d{2}\.\d{4})");
        if (period.Success)
        {
            statement.PeriodStart = DateTime.ParseExact(period.Groups[1].Value, "dd.MM.yyyy", null);
            statement.PeriodEnd = DateTime.ParseExact(period.Groups[2].Value, "dd.MM.yyyy", null);
        }

        statement.Operations = _tableParser.Parse(text);
        return Task.FromResult(statement);
    }

    private static string ExtractText(Stream file)
    {
        file.Position = 0;
        var sb = new StringBuilder();
        using var doc = PdfDocument.Open(file);
        foreach (var page in doc.GetPages())
        {
            sb.AppendLine(page.Text);
        }
        return sb.ToString();
    }
}
