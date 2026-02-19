using LocalExpenses.App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LocalExpenses.App.Pages.Settings;

[Authorize]
public class IndexModel(SettingsService settingsService) : PageModel
{
    [BindProperty] public bool ImportIncome { get; set; }
    public async Task OnGetAsync() => ImportIncome = await settingsService.GetImportIncomeAsync();
    public async Task<IActionResult> OnPostAsync() { await settingsService.SetImportIncomeAsync(ImportIncome); return RedirectToPage(); }
}
