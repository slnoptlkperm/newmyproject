namespace LocalExpenses.App.Parsers;

public interface IStatementParser
{
    string Source { get; }
    bool CanParse(Stream file, string fileName, out string reason);
    Task<ParsedStatement> ParseAsync(Stream file, string fileName, CancellationToken ct);
}

public class ParsedStatement
{
    public string Source { get; set; } = string.Empty;
    public string? AccountNumber { get; set; }
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
    public string? Currency { get; set; }
    public List<ParsedOperation> Operations { get; set; } = new();
}

public class ParsedOperation
{
    public DateTime OperationDate { get; set; }
    public DateTime? PostingDate { get; set; }
    public string? ExternalCode { get; set; }
    public string? BankCategory { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public string? Status { get; set; }
}
