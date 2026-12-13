using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PurchaseRequests.Domain;
using PurchaseRequests.Infrastructure;

namespace PurchaseRequests.Web.Pages.Admin.Requests;

public sealed class IndexModel(AppDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public List<PurchaseRequest> Requests { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Requests.AsNoTracking().Include(x => x.Lines).Where(x => x.Status == "Submitted");
        var term = Search?.Trim();
        if (!string.IsNullOrEmpty(term)) query = query.Where(x => x.Title.Contains(term));
        Requests = await query.OrderBy(x => x.Title).ThenBy(x => x.Id).Take(100).ToListAsync();
    }
}
