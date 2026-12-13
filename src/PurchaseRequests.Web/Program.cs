using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PurchaseRequests.Domain;
using PurchaseRequests.Infrastructure;
using PurchaseRequests.Web;

var builder = WebApplication.CreateBuilder(args);
// Real framework Identity with controlled local fixtures, not a hosted identity deployment.
if (!builder.Environment.IsDevelopment() || !builder.Configuration.GetValue<bool>("Lab:Enabled"))
    throw new InvalidOperationException("Local learner lab requires Development and Lab__Enabled=true. Do not deploy this local identity lab.");
var port = builder.Configuration.GetValue<int?>("Lab:Port") ?? 0;
if (port is < 0 or > 65535) throw new InvalidOperationException("Lab:Port must be 0–65535.");
builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("ConnectionStrings__DefaultConnection is required (disposable SQLite file).");
if (builder.Configuration.GetValue<decimal>("Purchase:ApprovalLimit") <= 0)
    throw new InvalidOperationException("Purchase:ApprovalLimit must be positive.");
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(connection));
builder.Services.AddScoped<Workflow>();
var identityConnection = builder.Configuration.GetConnectionString("LabIdentity");
if (string.IsNullOrWhiteSpace(identityConnection)) throw new InvalidOperationException("ConnectionStrings__LabIdentity is required (separate disposable SQLite file).");
builder.Services.AddDbContext<LabIdentityDbContext>(o => o.UseSqlite(identityConnection));
// The fixture role/account databases persist; session keys do not survive a process restart.
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o => {
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 12;
}).AddEntityFrameworkStores<LabIdentityDbContext>();
builder.Services.ConfigureApplicationCookie(o => {
    o.LoginPath = "/Login"; o.Cookie.SameSite = SameSiteMode.Strict;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization(o => {
    o.AddPolicy("CanReview", p => p.RequireAuthenticatedUser().RequireRole(LocalIdentity.Reviewer));
    o.AddPolicy("CanViewRequest", p => p.RequireAuthenticatedUser().AddRequirements(new ViewRequest()));
    o.AddPolicy("CanApprove", p => p.RequireAuthenticatedUser().RequireRole(LocalIdentity.Reviewer).AddRequirements(new DifferentRequester()));
});
builder.Services.AddSingleton<IAuthorizationHandler, DifferentRequesterHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ViewRequestHandler>();
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");
builder.Services.AddRazorPages(o => o.Conventions.AuthorizeFolder("/Admin", "CanReview"));
builder.Services.AddProblemDetails();
var app = builder.Build();
if (args is ["--grant-reviewer", var reviewerEmail])
{
    using var scope = app.Services.CreateScope();
    await LocalIdentity.GrantReviewerAsync(scope.ServiceProvider, reviewerEmail);
    Console.WriteLine("Reviewer role assigned. Sign out and back in for a fresh cookie.");
    return;
}
if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<LabIdentityDbContext>().Database.MigrateAsync();
    return;
}
app.UseExceptionHandler();
app.UseRouting();
app.Use(async (ctx, next) => {
    // TestServer has no remote address. Real network clients must be loopback.
    if (ctx.Connection.RemoteIpAddress is { } ip && !System.Net.IPAddress.IsLoopback(ip)) { ctx.Response.StatusCode = 403; return; }
    ctx.Response.Headers["X-Correlation-ID"] = ctx.TraceIdentifier;
    await next();
});
app.UseAuthentication(); app.UseAuthorization();
app.Use(async (ctx, next) => {
    if (ctx.Request.Method == "POST" && (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/demo-identity")))
    {
        try { await ctx.RequestServices.GetRequiredService<IAntiforgery>().ValidateRequestAsync(ctx); }
        catch (AntiforgeryValidationException) { ctx.Response.StatusCode = 400; return; }
    }
    await next();
});
app.UseAntiforgery(); app.MapRazorPages();
app.MapLocalIdentity();
app.MapGet("/", () => Results.Redirect("/Login"));
app.MapGet("/version", () => new { version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion, environment = app.Environment.EnvironmentName });
app.MapGet("/health/ready", async (AppDbContext db, LabIdentityDbContext identity) => {
    try
    {
        if ((await db.Database.GetPendingMigrationsAsync()).Any() || (await identity.Database.GetPendingMigrationsAsync()).Any()) return Results.StatusCode(503);
        await db.Requests.AsNoTracking().Take(1).ToListAsync();
        await identity.Users.AsNoTracking().Select(u => u.Id).Take(1).ToListAsync();
        return Results.Ok(new { status = "ready" });
    }
    catch (System.Data.Common.DbException) { return Results.StatusCode(503); }
});
app.MapGet("/api/token", (HttpContext ctx, IAntiforgery af) => Results.Ok(new { token = af.GetAndStoreTokens(ctx).RequestToken })).RequireAuthorization();
app.MapPost("/api/requests", async (CreateInput input, ClaimsPrincipal user, AppDbContext db) => {
    try {
        var request = PurchaseRequest.Create(user.FindFirstValue(ClaimTypes.NameIdentifier)!, input.Title, input.Lines);
        db.Requests.Add(request); await db.SaveChangesAsync();
        return Results.Created($"/api/requests/{request.Id}", request);
    } catch (RuleViolation e) { return Results.Problem(e.Message, statusCode:400); }
}).RequireAuthorization();
app.MapGet("/api/requests/{id:guid}", async (Guid id, ClaimsPrincipal user, AppDbContext db, IAuthorizationService auth) => {
    var request = await db.Load(id);
    if (request is null) return Results.NotFound();
    if (!(await auth.AuthorizeAsync(user, request, "CanViewRequest")).Succeeded) return Results.Forbid();
    return Results.Ok(request);
}).RequireAuthorization();
app.MapPost("/api/requests/{id:guid}/submit", (Guid id, DecisionInput input, ClaimsPrincipal user, Workflow workflow) =>
    Apply(id, "submit", input, user, workflow)).RequireAuthorization();
app.MapPost("/api/requests/{id:guid}/approve", (Guid id, DecisionInput input, ClaimsPrincipal user, Workflow workflow) =>
    Apply(id, "approve", input, user, workflow)).RequireAuthorization("CanReview");
app.MapPost("/api/requests/{id:guid}/reject", (Guid id, DecisionInput input, ClaimsPrincipal user, Workflow workflow) =>
    Apply(id, "reject", input, user, workflow)).RequireAuthorization("CanReview");
app.Run();

static async Task<IResult> Apply(Guid id, string action, DecisionInput input, ClaimsPrincipal user, Workflow workflow)
{
    var result = await workflow.Execute(id, action, input.Version, input.Reason, user);
    return result.Status == 200 ? Results.Ok(new { result.Message }) : Results.Problem(result.Message, statusCode: result.Status);
}
public sealed record CreateInput(string? Title, List<LineInput>? Lines);
public sealed record DecisionInput(Guid Version, string? Reason);
public partial class Program { }
