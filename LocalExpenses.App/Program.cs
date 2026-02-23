using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using LocalExpenses.App.Data;
using LocalExpenses.App.Parsers;
using LocalExpenses.App.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

const int port = 8808;
if (!PortChecker.IsPortAvailable(port))
{
    Console.Error.WriteLine($"Порт {port} занят. Закройте приложение, использующее порт, и повторите запуск.");
    return;
}

var builder = WebApplication.CreateBuilder(args);

var appDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LocalExpensesTracker");
Directory.CreateDirectory(appDataDir);
var dbPath = Path.Combine(appDataDir, "data.db");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddRazorPages();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<FingerprintService>();
builder.Services.AddScoped<ImportService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<IStatementParser, AlfaExcelStatementParser>();
builder.Services.AddScoped<IStatementParser, OzonPdfStatementParser>();
builder.Services.AddScoped<IStatementParser, TinkoffStatementParser>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
    });

builder.Services.AddAuthorization();

builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, port));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try { db.Database.Migrate(); }
    catch (InvalidOperationException) { db.Database.EnsureCreated(); }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

var launchUrl = $"http://localhost:{port}";
try
{
    Process.Start(new ProcessStartInfo { FileName = launchUrl, UseShellExecute = true });
}
catch
{
    Console.WriteLine($"Откройте браузер вручную: {launchUrl}");
}

app.Run();

public static class PortChecker
{
    public static bool IsPortAvailable(int port)
    {
        try
        {
            using var listener = new TcpListener(IPAddress.Loopback, port);
            listener.Start();
            listener.Stop();
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
