using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace SercLoans.Pages;

[Authorize(Roles = "Borrower")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class RequestsModel(LoanStore store) : PageModel
{
    [BindProperty]
    public RequestInput Input { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public List<Equipment> Equipment { get; private set; } = [];
    public List<LoanRequest> Requests { get; private set; } = [];
    public LoanRequest? Selected { get; private set; }
    private string BorrowerId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await Load();
        if (id.HasValue)
        {
            Selected = await store.RequestsFor(BorrowerId).SingleOrDefaultAsync(request => request.Id == id);
            if (Selected == null)
                return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.BorrowerName))
            ModelState.AddModelError("Input.BorrowerName", "Enter a borrower name.");

        if (ModelState.IsValid)
        {
            int iChanged = await store.Submit(Input.EquipmentId, BorrowerId,
                Input.BorrowerName.Trim(), Input.Note?.Trim() ?? "");
            if (iChanged == 1)
            {
                Message = "Request sent. You can track its status in Request history.";
                return RedirectToPage();
            }
            ModelState.AddModelError("Input.EquipmentId", "Choose an available equipment item.");
        }

        await Load();
        return Page();
    }

    private async Task Load()
    {
        Equipment = await store.Available();
        Requests = await store.RequestsFor(BorrowerId).OrderByDescending(request => request.Id).ToListAsync();
    }

    public class RequestInput
    {
        [Range(1, int.MaxValue)]
        public int EquipmentId { get; set; }

        [Required, StringLength(80)]
        public string BorrowerName { get; set; } = "";

        [StringLength(240)]
        public string? Note { get; set; }
    }
}
