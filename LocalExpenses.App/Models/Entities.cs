using System.ComponentModel.DataAnnotations;

namespace LocalExpenses.App.Models;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OperationDate { get; set; }
    public DateTime? PostingDate { get; set; }
    public decimal Amount { get; set; }
    [MaxLength(16)] public string Currency { get; set; } = "RUB";
    [MaxLength(1000)] public string Description { get; set; } = string.Empty;
    [MaxLength(256)] public string? BankCategory { get; set; }
    public Guid? UserCategoryId { get; set; }
    public Category? UserCategory { get; set; }
    [MaxLength(32)] public string Source { get; set; } = "Manual";
    [MaxLength(128)] public string? ExternalCode { get; set; }
    [MaxLength(128)] public string? Status { get; set; }
    [MaxLength(128)] public string Fingerprint { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(200)] public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string? Keywords { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public class ImportBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(32)] public string Source { get; set; } = string.Empty;
    public DateTime ImportedAt { get; set; } = DateTime.UtcNow;
    [MaxLength(256)] public string FileName { get; set; } = string.Empty;
    public int AddedCount { get; set; }
    public int SkippedDuplicatesCount { get; set; }
    public int ErrorsCount { get; set; }
    [MaxLength(1000)] public string? Notes { get; set; }
}

public class AppSetting
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(100)] public string Key { get; set; } = string.Empty;
    [MaxLength(2000)] public string Value { get; set; } = string.Empty;
}

public class UserCredential
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public byte[] Salt { get; set; } = Array.Empty<byte>();
    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public int Iterations { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
