using LocalExpenses.App.Models;
using LocalExpenses.App.Parsers;
using LocalExpenses.App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LocalExpenses.App.Pages.Import;

[Authorize]
public class IndexModel(ImportService importService, SettingsService settingsService) : PageModel
{
    public ParsedStatement? Preview { get; set; }
    public string? Key { get; set; }
    public string? Error { get; set; }
    public ImportBatch? Result { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostPreviewAsync(IFormFile upload, CancellationToken ct)
    {
        if (upload == null || upload.Length == 0) { Error = "Файл не выбран"; return Page(); }
        await using var ms = new MemoryStream();
        await upload.CopyToAsync(ms, ct);
        ms.Position = 0;
        try
        {
            var (statement, _) = await importService.ParseAsync(ms, upload.FileName, ct);
            Preview = statement;
            Key = ImportPreviewStore.Save(statement);
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostImportAsync(string key, CancellationToken ct)
    {
        var statement = ImportPreviewStore.Get(key);
        if (statement == null) { Error = "Предпросмотр устарел"; return Page(); }
        var importIncome = await settingsService.GetImportIncomeAsync();
        Result = await importService.SaveAsync(statement, "uploaded", importIncome, ct);
        ImportPreviewStore.Remove(key);
        return Page();
    }
}
