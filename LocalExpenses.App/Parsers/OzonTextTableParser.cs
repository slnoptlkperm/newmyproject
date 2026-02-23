using System.Globalization;
using System.Text.RegularExpressions;

namespace LocalExpenses.App.Parsers;

public class OzonTextTableParser
{
    private static readonly Regex StartRegex = new(@"^(\d{2}\.\d{2}\.\d{4})(?:\s+(\d{2}:\d{2}:\d{2}))?\s+([^\s]+)\s+(.*)$", RegexOptions.Compiled);
    private static readonly Regex AmountRegex = new(@"([+-])\s*([\d\s\u00A0]+(?:\.\d{2})?)\s*₽", RegexOptions.Compiled);

    public List<ParsedOperation> Parse(string text)
    {
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        var idx = lines.FindIndex(l => l.Contains("Дата операции") && l.Contains("Документ") && l.Contains("Назначение платежа"));
        if (idx < 0) return new();

        var result = new List<ParsedOperation>();
        ParsedOperation? current = null;

        for (int i = idx + 1; i < lines.Count; i++)
        {
            var line = lines[i];
            if (line.StartsWith("Итого", StringComparison.OrdinalIgnoreCase)) break;

            var match = StartRegex.Match(line);
            if (match.Success)
            {
                if (current != null) result.Add(current);

                var datePart = match.Groups[1].Value;
                var timePart = match.Groups[2].Success ? match.Groups[2].Value : "00:00:00";
                var doc = match.Groups[3].Value;
                var tail = match.Groups[4].Value;
                var amountMatch = AmountRegex.Match(tail);
                var description = amountMatch.Success ? tail[..amountMatch.Index].Trim() : tail.Trim();
                var amount = amountMatch.Success ? ParseAmount(amountMatch.Groups[1].Value, amountMatch.Groups[2].Value) : 0m;

                current = new ParsedOperation
                {
                    OperationDate = DateTime.ParseExact($"{datePart} {timePart}", "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                    ExternalCode = doc,
                    Description = description,
                    Amount = amount,
                    Currency = "RUB"
                };
            }
            else if (current != null)
            {
                var amountMatch = AmountRegex.Match(line);
                if (amountMatch.Success)
                {
                    current.Amount = ParseAmount(amountMatch.Groups[1].Value, amountMatch.Groups[2].Value);
                    var prefix = line[..amountMatch.Index].Trim();
                    if (!string.IsNullOrWhiteSpace(prefix)) current.Description = $"{current.Description} {prefix}".Trim();
                }
                else
                {
                    current.Description = $"{current.Description} {line}".Trim();
                }
            }
        }

        if (current != null) result.Add(current);
        return result.Where(x => x.Amount != 0m).ToList();
    }

    private static decimal ParseAmount(string sign, string number)
    {
        var cleaned = number.Replace("\u00A0", " ").Replace(" ", "");
        var value = decimal.Parse(cleaned, CultureInfo.InvariantCulture);
        return sign == "-" ? -value : value;
    }
}
