using System.Security.Claims;
using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PurchaseRequests.Domain;
using PurchaseRequests.Infrastructure;
namespace PurchaseRequests.Web;
public sealed class DifferentRequester : IAuthorizationRequirement;
public sealed class DifferentRequesterHandler : AuthorizationHandler<DifferentRequester, PurchaseRequest>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DifferentRequester requirement, PurchaseRequest resource)
    {
        if (context.User.FindFirstValue(ClaimTypes.NameIdentifier) is string id && id != resource.RequesterId) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
public sealed record Outcome(int Status, string Message);
public sealed class Workflow(AppDbContext db, IAuthorizationService auth, IConfiguration config, ILogger<Workflow> logger)
{
    private static readonly Meter Meter = new("PurchaseRequests.Workflow");
    private static readonly Counter<long> Decisions = Meter.CreateCounter<long>("purchase.workflow.transitions");
    public async Task<Outcome> Execute(Guid id, string action, Guid version, string? reason, ClaimsPrincipal user)
    {
        if (action != "submit" && !user.IsInRole("Reviewer")) return new(403, "A reviewer is required.");
        var request = await db.Load(id);
        if (request is null) return new(404, "Request not found.");
        var actor = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (action == "submit" ? request.RequesterId != actor : !(await auth.AuthorizeAsync(user, request, "CanApprove")).Succeeded)
            return new(403, "This identity cannot perform that action.");
        if (request.Version != version) return new(409, "Stale version: reload and review before retrying.");
        try
        {
            request.Transition(action, actor, user.IsInRole("Reviewer"), reason, config.GetValue<decimal>("Purchase:ApprovalLimit"));
            await db.SaveChangesAsync();
            Decisions.Add(1, new KeyValuePair<string, object?>("action", action));
            logger.LogInformation("Request {RequestId} action {Action} persisted", id, action);
            return new(200, "Decision saved.");
        }
        catch (RuleViolation e) { return new(400, e.Message); }
        catch (DbUpdateConcurrencyException) { return new(409, "Competing update: reload and review before retrying."); }
    }
}

public sealed class ViewRequest : IAuthorizationRequirement;
public sealed class ViewRequestHandler : AuthorizationHandler<ViewRequest, PurchaseRequest>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ViewRequest requirement, PurchaseRequest resource)
    {
        if (context.User.FindFirstValue(ClaimTypes.NameIdentifier) is string id &&
            (id == resource.RequesterId || context.User.IsInRole(LocalIdentity.Reviewer)))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
