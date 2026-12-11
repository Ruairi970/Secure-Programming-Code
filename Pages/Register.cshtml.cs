using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace SercLoans.Pages;

[EnableRateLimiting("AccountForms")]
public class RegisterModel(UserManager<IdentityUser> users, LoanDatabase database) : PageModel
{
    [BindProperty]
    public AccountInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        if (Input.Password.Length < 12)
        {
            ModelState.AddModelError("Input.Password", "Use at least 12 characters.");
            return Page();
        }

        using var transaction = await database.Database.BeginTransactionAsync();
        IdentityUser user = new() { UserName = Input.Username };
        IdentityResult created = await users.CreateAsync(user, Input.Password);
        if (!created.Succeeded || !(await users.AddToRoleAsync(user, "Borrower")).Succeeded)
        {
            ModelState.AddModelError("", "Registration failed. Try another username and check the password rules.");
            return Page();
        }

        await transaction.CommitAsync();
        return RedirectToPage("/SignIn");
    }
}
