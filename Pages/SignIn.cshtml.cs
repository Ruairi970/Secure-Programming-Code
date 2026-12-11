using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace SercLoans.Pages;

[EnableRateLimiting("AccountForms")]
public class SignInModel(SignInManager<IdentityUser> signIn, UserManager<IdentityUser> users) : PageModel
{
    [BindProperty]
    public AccountInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await signIn.PasswordSignInAsync(Input.Username, Input.Password,
            isPersistent: false, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Sign-in failed. Check your details or try again later.");
            return Page();
        }

        IdentityUser user = (await users.FindByNameAsync(Input.Username))!;
        return RedirectToPage(await users.IsInRoleAsync(user, "Staff") ? "/Staff" : "/Requests");
    }
}
