using LocalExpenses.App.Data;
using LocalExpenses.App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Pages.Categories;

[Authorize]
public class IndexModel(AppDbContext db) : PageModel
{
    public List<Category> Items { get; set; } = new();
    [BindProperty] public Category Input { get; set; } = new();
    public async Task OnGetAsync() => Items = await db.Categories.OrderBy(x => x.Name).ToListAsync();
    public async Task<IActionResult> OnPostAsync() { db.Categories.Add(Input); await db.SaveChangesAsync(); return RedirectToPage(); }
    public async Task<IActionResult> OnPostDeleteAsync(Guid id) { var c = await db.Categories.FindAsync(id); if (c!=null){db.Categories.Remove(c); await db.SaveChangesAsync();} return RedirectToPage(); }
}
