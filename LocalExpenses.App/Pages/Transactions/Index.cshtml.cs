using System.Text;
using LocalExpenses.App.Data;
using LocalExpenses.App.Models;
using LocalExpenses.App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Pages.Transactions;

[Authorize]
public class IndexModel(AppDbContext db, FingerprintService fingerprintService) : PageModel
{
    public List<Transaction> Items { get; set; } = new();
    [BindProperty] public TransactionInput Input { get; set; } = new() { OperationDate = DateTime.Today, Currency = "RUB" };
    [BindProperty(SupportsGet = true)] public string? Month { get; set; }
    [BindProperty(SupportsGet = true)] public string? Source { get; set; }
    [BindProperty(SupportsGet = true)] public string? Query { get; set; }
    public List<string> Sources { get; set; } = new();

    public async Task OnGetAsync()
    {
        var q = db.Transactions.AsQueryable();
        if (DateTime.TryParse($"{Month}-01", out var month)) q = q.Where(x => x.OperationDate.Year == month.Year && x.OperationDate.Month == month.Month);
        if (!string.IsNullOrWhiteSpace(Source)) q = q.Where(x => x.Source == Source);
        if (!string.IsNullOrWhiteSpace(Query)) q = q.Where(x => x.Description.Contains(Query));
        Items = await q.OrderByDescending(x => x.OperationDate).Take(200).ToListAsync();
        Sources = await db.Transactions.Select(x => x.Source).Distinct().ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var tx = new Transaction
        {
            OperationDate = Input.OperationDate,
            Amount = Input.Amount,
            Description = Input.Description,
            Currency = Input.Currency,
            Source = "Manual",
            Fingerprint = fingerprintService.Build("Manual", null, Input.OperationDate, Input.Amount, Input.Description, null)
        };
        db.Transactions.Add(tx);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var tx = await db.Transactions.FindAsync(id);
        if (tx != null) { db.Transactions.Remove(tx); await db.SaveChangesAsync(); }
        return RedirectToPage();
    }

    public async Task<FileResult> OnGetExportAsync()
    {
        await OnGetAsync();
        var sb = new StringBuilder("OperationDate,Amount,Currency,Description,Source\n");
        foreach (var t in Items) sb.AppendLine($"{t.OperationDate:yyyy-MM-dd},{t.Amount},{t.Currency},\"{t.Description.Replace("\"", "\"\"")}\",{t.Source}");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "transactions.csv");
    }

    public class TransactionInput
    {
        public DateTime OperationDate { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "RUB";
        public string Description { get; set; } = string.Empty;
    }
}
