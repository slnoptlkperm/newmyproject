using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace LocalExpenses.App.Services;

public class FingerprintService
{
    public string Build(string source, string? accountNumber, DateTime operationDate, decimal amount, string description, string? externalCode)
    {
        var payload = string.Join("|",
            source,
            accountNumber ?? string.Empty,
            operationDate.ToString("O"),
            amount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            Normalize(description),
            externalCode ?? string.Empty);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }

    public static string Normalize(string? text)
    {
        var trimmed = (text ?? string.Empty).Trim();
        var collapsed = Regex.Replace(trimmed, "\\s+", " ");
        return collapsed.ToUpperInvariant();
    }
}
