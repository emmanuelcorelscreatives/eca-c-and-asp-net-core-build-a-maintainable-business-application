using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PurchaseRequests.Domain;
using PurchaseRequests.Infrastructure;
namespace PurchaseRequests.Web.Pages.Admin.Requests;
public sealed class ReviewModel(AppDbContext db, Workflow workflow, IAuthorizationService auth) : PageModel
{
    public PurchaseRequest Purchase { get; private set; } = null!;
    public bool ShowDecision { get; private set; }
    [TempData] public string? StatusMessage { get; set; }
    [BindProperty, Required(ErrorMessage = "Enter a decision reason."), StringLength(500, ErrorMessage = "Keep the decision reason to 500 characters or fewer.")] public string Reason { get; set; } = "";
    [BindProperty] public Guid Version { get; set; }
    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var request = await db.Load(id); if (request is null) return NotFound();
        Purchase = request;
        Version = request.Version;
        if (!(await auth.AuthorizeAsync(User, request, "CanViewRequest")).Succeeded) return NotFound();
        ShowDecision = request.Status == "Submitted" && await CanDecide(request);
        return Page();
    }
    public Task<IActionResult> OnPostApproveAsync(Guid id) => Decide(id, "approve");
    public Task<IActionResult> OnPostRejectAsync(Guid id) => Decide(id, "reject");
    private async Task<IActionResult> Decide(Guid id, string action)
    {
        var request = await db.Load(id);
        if (request is null) return NotFound();
        Purchase = request;
        if (!await CanDecide(request)) return Forbid();
        ShowDecision = request.Status == "Submitted";
        if (!ModelState.IsValid) return Page();
        var result = await workflow.Execute(id, action, Version, Reason, User);
        if (result.Status == 200)
        {
            StatusMessage = $"Request {id} {(action == "approve" ? "approved" : "rejected")}.";
            return RedirectToPage(new { id });
        }
        if (result.Status == 403) return Forbid();
        if (result.Status == 409) ShowDecision = false;
        ModelState.AddModelError("", result.Message);
        Response.StatusCode = result.Status;
        return Page();
    }
    private async Task<bool> CanDecide(PurchaseRequest request) =>
        (await auth.AuthorizeAsync(User, request, "CanApprove")).Succeeded;
}
