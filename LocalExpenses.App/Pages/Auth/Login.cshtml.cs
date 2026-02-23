using System.Security.Claims;
using LocalExpenses.App.Data;
using LocalExpenses.App.Models;
using LocalExpenses.App.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Pages.Auth;

public class LoginModel(AppDbContext db, PasswordService passwords) : PageModel
{
    [BindProperty] public string Password { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public bool IsSetupRequired { get; set; }

    public async Task OnGetAsync() => IsSetupRequired = !await db.UserCredentials.AnyAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        var cred = await db.UserCredentials.FirstOrDefaultAsync();
        if (cred == null)
        {
            var (salt, hash, iters) = passwords.HashPassword(Password);
            db.UserCredentials.Add(new UserCredential { Salt = salt, PasswordHash = hash, Iterations = iters });
            await db.SaveChangesAsync();
        }
        else if (!passwords.Verify(Password, cred.Salt, cred.PasswordHash, cred.Iterations))
        {
            IsSetupRequired = false;
            Error = "Неверный пароль";
            return Page();
        }

        var claims = new[] { new Claim(ClaimTypes.Name, "local-user") };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return RedirectToPage("/Index");
    }
}
