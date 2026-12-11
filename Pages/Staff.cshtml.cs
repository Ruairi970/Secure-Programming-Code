using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SercLoans.Pages;

[Authorize(Roles = "Staff")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class StaffModel(LoanStore store) : PageModel
{
    public List<LoanRequest> Pending { get; private set; } = [];
    public List<Loan> Active { get; private set; } = [];

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Pending = await store.Pending();
        Active = await store.Active();
    }

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        if (!ModelState.IsValid || id <= 0)
            return BadRequest();

        Message = await store.Approve(id);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeclineAsync(int id)
    {
        if (!ModelState.IsValid || id <= 0)
            return BadRequest();

        Message = await store.Decline(id);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReturnAsync(int id)
    {
        if (!ModelState.IsValid || id <= 0)
            return BadRequest();

        Message = await store.Return(id);
        return RedirectToPage();
    }
}
