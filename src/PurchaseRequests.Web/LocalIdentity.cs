using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PurchaseRequests.Web;

public sealed class LabIdentityDbContext(DbContextOptions<LabIdentityDbContext> options)
    : IdentityDbContext<IdentityUser>(options);

public static class LocalIdentity
{
    public const string Reviewer = "Reviewer";

    // Roles are assigned by the local operator, never by a form or API input.
    public static async Task GrantReviewerAsync(IServiceProvider services, string email)
    {
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var user = await users.FindByEmailAsync(email) ?? throw new InvalidOperationException("Register this local account first.");
        if (!await roles.RoleExistsAsync(Reviewer)) Check(await roles.CreateAsync(new IdentityRole(Reviewer)));
        if (!await users.IsInRoleAsync(user, Reviewer)) Check(await users.AddToRoleAsync(user, Reviewer));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }

    public static bool IsFixtureEmail(string? email) => email is { Length: > 0 and <= 254 } &&
        email.EndsWith("@example.test", StringComparison.OrdinalIgnoreCase) &&
        System.Net.Mail.MailAddress.TryCreate(email, out var address) && address.Address == email;

    public static void MapLocalIdentity(this WebApplication app)
    {
        app.MapGet("/auth/token", (HttpContext ctx, IAntiforgery af) =>
            Results.Ok(new { token = af.GetAndStoreTokens(ctx).RequestToken }));
        var exercise = app.MapGroup("/demo-identity");
        exercise.MapPost("/register", async (Credentials input, UserManager<IdentityUser> users) =>
        {
            if (!IsFixtureEmail(input.Email) || input.Password is not { Length: >= 12 and <= 128 })
                return Results.Problem("Use an @example.test address and a 12–128 character lab-only password.", statusCode: 400);
            var result = await users.CreateAsync(new IdentityUser { UserName = input.Email, Email = input.Email }, input.Password);
            return result.Succeeded ? Results.Ok() : Results.ValidationProblem(result.Errors.GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));
        });
        exercise.MapPost("/login", async (Credentials input, SignInManager<IdentityUser> signIn) =>
        {
            var result = await PasswordLogin(input, signIn);
            return result.Succeeded ? Results.Ok() : Results.Unauthorized();
        });
        exercise.MapPost("/logout", async (SignInManager<IdentityUser> signIn) =>
        {
            await signIn.SignOutAsync();
            return Results.NoContent();
        }).RequireAuthorization();
        app.MapGet("/auth/whoami", (HttpContext ctx, UserManager<IdentityUser> users) =>
        {
            ctx.Response.Headers.CacheControl = "no-store";
            var id = users.GetUserId(ctx.User);
            return id is null ? Results.Unauthorized() : Results.Ok(new { userId = id, reviewer = ctx.User.IsInRole(Reviewer) });
        }).RequireAuthorization();
    }

    internal static Task<SignInResult> PasswordLogin(Credentials input, SignInManager<IdentityUser> signIn) =>
        IsFixtureEmail(input.Email) && input.Password is { Length: >= 12 and <= 128 }
            ? signIn.PasswordSignInAsync(input.Email!, input.Password, isPersistent: false, lockoutOnFailure: true)
            : Task.FromResult(SignInResult.Failed);
}

public sealed record Credentials(string? Email, string? Password);
