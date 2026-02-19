using LocalExpenses.App.Data;
using LocalExpenses.App.Models;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Services;

public class SettingsService(AppDbContext db)
{
    public const string ImportIncomeKey = "ImportIncome";

    public async Task<bool> GetImportIncomeAsync()
    {
        var val = await db.Settings.Where(x => x.Key == ImportIncomeKey).Select(x => x.Value).FirstOrDefaultAsync();
        return string.Equals(val, "true", StringComparison.OrdinalIgnoreCase);
    }

    public async Task SetImportIncomeAsync(bool enabled)
    {
        var item = await db.Settings.FirstOrDefaultAsync(x => x.Key == ImportIncomeKey);
        if (item == null)
        {
            db.Settings.Add(new AppSetting { Key = ImportIncomeKey, Value = enabled.ToString().ToLowerInvariant() });
        }
        else
        {
            item.Value = enabled.ToString().ToLowerInvariant();
        }
        await db.SaveChangesAsync();
    }
}
