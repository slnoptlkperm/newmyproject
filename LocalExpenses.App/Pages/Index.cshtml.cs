using LocalExpenses.App.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Pages;

[Authorize]
public class IndexModel(AppDbContext db) : PageModel
{
    public decimal MonthExpense { get; set; }
    public decimal MonthIncome { get; set; }
    public int Count { get; set; }

    public async Task OnGetAsync()
    {
        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var end = start.AddMonths(1);
        var q = db.Transactions.Where(x => x.OperationDate >= start && x.OperationDate < end);
        MonthExpense = await q.Where(x => x.Amount < 0).SumAsync(x => x.Amount);
        MonthIncome = await q.Where(x => x.Amount > 0).SumAsync(x => x.Amount);
        Count = await db.Transactions.CountAsync();
    }
}
