using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace LocalExpenses.App.Parsers;

public class AlfaExcelStatementParser : IStatementParser
{
    public string Source => "Alfa";

    public bool CanParse(Stream file, string fileName, out string reason)
    {
        reason = string.Empty;
        if (!fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            reason = "Требуется .xlsx";
            return false;
        }
        return true;
    }

    public Task<ParsedStatement> ParseAsync(Stream file, string fileName, CancellationToken ct)
    {
        using var wb = new XLWorkbook(file);
        var ws = wb.Worksheets.First();
        var statement = new ParsedStatement { Source = Source };

        foreach (var row in ws.RowsUsed())
        {
            var text = row.Cell(1).GetString();
            if (text.Contains("Номер счета", StringComparison.OrdinalIgnoreCase)) statement.AccountNumber = text.Split(':').Last().Trim();
            if (text.Contains("Валюта счета", StringComparison.OrdinalIgnoreCase)) statement.Currency = text.Split(':').Last().Trim().Replace("RUR", "RUB");
            if (text.Contains("За период с", StringComparison.OrdinalIgnoreCase))
            {
                var m = Regex.Match(text, @"(\d{2}\.\d{2}\.\d{4}).*(\d{2}\.\d{2}\.\d{4})");
                if (m.Success)
                {
                    statement.PeriodStart = DateTime.ParseExact(m.Groups[1].Value, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                    statement.PeriodEnd = DateTime.ParseExact(m.Groups[2].Value, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                }
            }
        }

        var rows = ws.RowsUsed().ToList();
        var startRowIndex = rows.FindIndex(r => Normalize(r.Cell(1).GetString()).Contains("ОПЕРАЦИИ ПО СЧЕТУ"));
        var headerRow = rows.Skip(startRowIndex + 1).First(r => Normalize(r.Cell(1).GetString()).Contains("ДАТА ОПЕРАЦИИ"));

        var headers = headerRow.CellsUsed().Select((c, i) => new { i = i + 1, name = Normalize(c.GetString()) }).ToDictionary(x => x.name, x => x.i);
        int opDateCol = headers[Normalize("Дата операции")];
        int postingCol = headers.GetValueOrDefault(Normalize("Дата проводки"));
        int codeCol = headers.GetValueOrDefault(Normalize("Код"));
        int catCol = headers.GetValueOrDefault(Normalize("Категория"));
        int descCol = headers.GetValueOrDefault(Normalize("Описание"));
        int amountCol = headers.GetValueOrDefault(Normalize("Сумма в валюте счета"));
        int statusCol = headers.GetValueOrDefault(Normalize("Статус"));

        foreach (var row in ws.Rows(headerRow.RowNumber() + 1, ws.LastRowUsed().RowNumber()))
        {
            var opDateStr = row.Cell(opDateCol).GetString();
            if (string.IsNullOrWhiteSpace(opDateStr)) break;
            if (!DateTime.TryParse(opDateStr, out var opDate)) break;

            statement.Operations.Add(new ParsedOperation
            {
                OperationDate = opDate,
                PostingDate = ParseDate(row.Cell(postingCol).GetString()),
                ExternalCode = row.Cell(codeCol).GetString(),
                BankCategory = row.Cell(catCol).GetString(),
                Description = row.Cell(descCol).GetString(),
                Amount = ParseAmount(row.Cell(amountCol).GetString()),
                Currency = statement.Currency,
                Status = row.Cell(statusCol).GetString()
            });
        }

        return Task.FromResult(statement);
    }

    private static DateTime? ParseDate(string val) => DateTime.TryParse(val, out var d) ? d : null;

    private static decimal ParseAmount(string value)
    {
        var cleaned = value.Replace("\u00A0", " ").Replace(" ", "").Replace(",", ".");
        return decimal.Parse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture);
    }

    private static string Normalize(string value) => Regex.Replace(value.Trim(), "\\s+", " ").ToUpperInvariant();
}
