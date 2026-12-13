using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PurchaseRequests.Domain;
using PurchaseRequests.Infrastructure;
using PurchaseRequests.Web;
using Microsoft.AspNetCore.Identity;

namespace PurchaseRequests.Tests;

public sealed class DomainChecks
{
    [Fact] public void FoundationalValuesAndTotal()
    {
        Assert.Throws<RuleViolation>(() => PurchaseRequest.Create("alice", "Equipment", [new("Monitor", 0, 125.50m)]));
        Assert.Throws<RuleViolation>(() => PurchaseRequest.Create("alice", "Equipment", []));
        Assert.Equal(251m, PurchaseRequest.Create("alice", "Equipment", [new("Monitor", 2, 125.50m)]).Total);
    }
    [Fact] public void LimitAndInvalidTransitionLeaveAuditAndVersionUnchanged()
    {
        var request = PurchaseRequest.Create("alice", "Equipment", [new("Monitor", 2, 125.50m)]);
        Assert.Throws<RuleViolation>(() => request.Transition("approve", "bob", true, "Reviewed", 1000));
        request.Transition("submit", "alice", false, "Ready", 1000);
        var version = request.Version;
        Assert.Throws<RuleViolation>(() => request.Transition("approve", "bob", true, "Reviewed", 250));
        Assert.Equal("Submitted", request.Status);
        Assert.Equal(version, request.Version);
        Assert.Equal(2, request.History.Count);
    }
}

public sealed partial class LearnerChecks
{
    private sealed class Lab : WebApplicationFactory<Program>
    {
        private readonly string path = Path.Combine(Path.GetTempPath(), $"purchase-training-{Guid.NewGuid():N}.db");
        private string IdentityPath => path + ".identity.db";
        private readonly bool migrate;
        private readonly string limit;
        public Lab(bool migrate = true, string limit = "10000") { this.migrate = migrate; this.limit = limit; }
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("Lab:Enabled", "true");
            builder.UseSetting("Purchase:ApprovalLimit", limit);
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={path};Pooling=False");
            builder.UseSetting("ConnectionStrings:LabIdentity", $"Data Source={IdentityPath};Pooling=False");
        }
        public async Task Initialize()
        {
            if (!migrate) return;
            using var scope = Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
            await scope.ServiceProvider.GetRequiredService<LabIdentityDbContext>().Database.MigrateAsync();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            foreach (var name in new[] { "alice", "bob", "carol", "dana" })
            {
                var email = Email(name);
                var result = await users.CreateAsync(new IdentityUser { UserName = email, Email = email }, FixturePassword);
                Assert.True(result.Succeeded);
            }
            await LocalIdentity.GrantReviewerAsync(scope.ServiceProvider, Email("bob"));
            await LocalIdentity.GrantReviewerAsync(scope.ServiceProvider, Email("carol"));
        }
        public HttpClient Client() => CreateClient(new() { AllowAutoRedirect = false });
        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            foreach (var db in new[] { path, IdentityPath })
                foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(db + suffix);
        }
    }
    private static readonly string FixturePassword = $"Aa!1{Guid.NewGuid():N}";
    private static string Email(string name) => $"{name}@example.test";
    private static string FormToken(string html) => Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
    private static async Task Login(HttpClient client, string name)
    {
        var token = FormToken(await client.GetStringAsync("/Login"));
        Assert.NotEmpty(token);
        using var response = await client.PostAsync("/Login", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["Email"] = Email(name), ["Password"] = FixturePassword, ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
    }
    private static async Task<HttpResponseMessage> Post(HttpClient client, string route, object value, string tokenPath = "/api/token")
    {
        var csrf = await client.GetFromJsonAsync<JsonElement>(tokenPath);
        using var message = new HttpRequestMessage(HttpMethod.Post, route) { Content = JsonContent.Create(value) };
        message.Headers.Add("RequestVerificationToken", csrf.GetProperty("token").GetString());
        return await client.SendAsync(message);
    }
    private static async Task<(string Route, Guid Version)> Submitted(HttpClient client)
    {
        using var created = await Post(client, "/api/requests", new { title = "Equipment", lines = new[] { new { description = "Monitor", quantity = 2, unitPrice = 125.50m } } });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var route = created.Headers.Location!.ToString();
        var draft = await created.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(251m, draft.GetProperty("total").GetDecimal());
        using var submitted = await Post(client, route + "/submit", new { version = draft.GetProperty("version").GetGuid(), reason = "Ready" });
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        var current = await client.GetFromJsonAsync<JsonElement>(route);
        Assert.Equal("Submitted", current.GetProperty("status").GetString());
        return (route, current.GetProperty("version").GetGuid());
    }
    [Fact] public async Task ApproveAndRejectWithPersistedAudit()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); using var reviewer = lab.Client();
        await Login(requester, "alice"); await Login(reviewer, "bob");
        foreach (var (action, expected) in new[] { ("approve", "Approved"), ("reject", "Rejected") })
        {
            var (route, version) = await Submitted(requester);
            using var result = await Post(reviewer, route + "/" + action, new { version, reason = "Compared with budget" });
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            var saved = await requester.GetFromJsonAsync<JsonElement>(route);
            Assert.Equal(expected, saved.GetProperty("status").GetString());
            var entry = Assert.Single(saved.GetProperty("history").EnumerateArray(), h => h.GetProperty("action").GetString() == action);
            Assert.Equal(await UserId(reviewer), entry.GetProperty("actor").GetString());
            Assert.Equal("Compared with budget", entry.GetProperty("reason").GetString());
            Assert.InRange(entry.GetProperty("at").GetDateTimeOffset(), DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddSeconds(1));
            using var stale = await Post(reviewer, route + "/" + action, new { version, reason = "Old view" });
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
            using var repeat = await Post(reviewer, route + "/" + action, new { version = saved.GetProperty("version").GetGuid(), reason = "Already decided" });
            Assert.Equal(HttpStatusCode.BadRequest, repeat.StatusCode);
            Assert.Equal(3, (await requester.GetFromJsonAsync<JsonElement>(route)).GetProperty("history").GetArrayLength());
        }
    }
    [Fact] public async Task ValidationRoleAndSameRequesterPolicy()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); using var reviewer = lab.Client(); using var anonymous = lab.Client();
        await Login(requester, "alice"); await Login(reviewer, "bob");
        using var unauth = await anonymous.GetAsync("/api/token"); Assert.Equal(HttpStatusCode.Unauthorized, unauth.StatusCode);
        using var invalid = await Post(requester, "/api/requests", new { title = " ", lines = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Contains("title", await invalid.Content.ReadAsStringAsync());
        var (route, version) = await Submitted(requester);
        var page = "/Admin/Requests/Review/" + route.Split('/')[^1];
        using var deniedPage = await requester.GetAsync(page); Assert.Equal(HttpStatusCode.Forbidden, deniedPage.StatusCode);
        using var denied = await Post(requester, route + "/approve", new { version, reason = "Review" });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var noSession = await anonymous.PostAsJsonAsync(route + "/approve", new { version, reason = "Review" });
        Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
        using var nonReviewerDirectPage = await requester.PostAsync(page + "?handler=Approve", new FormUrlEncodedContent(new Dictionary<string,string>
        { ["Reason"] = "Review", ["Version"] = version.ToString() }));
        Assert.Equal(HttpStatusCode.Forbidden, nonReviewerDirectPage.StatusCode);
        await Unchanged(requester, route, version);
        using var noToken = await reviewer.PostAsJsonAsync(route + "/approve", new { version, reason = "Review" });
        Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);
        var (own, ownVersion) = await Submitted(reviewer);
        using var self = await Post(reviewer, own + "/approve", new { version = ownVersion, reason = "Review" });
        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        var ownPage = "/Admin/Requests/Review/" + own.Split('/')[^1];
        Assert.DoesNotContain("Approve request", await reviewer.GetStringAsync(ownPage));
        await Unchanged(reviewer, own, ownVersion);
        using var other = lab.Client(); await Login(other, "dana");
        using var hidden = await other.GetAsync(route); Assert.Equal(HttpStatusCode.Forbidden, hidden.StatusCode);
        using var visible = await reviewer.GetAsync(route); Assert.Equal(HttpStatusCode.OK, visible.StatusCode);
        var list = await reviewer.GetStringAsync("/Admin/Requests?Search=Equipment");
        Assert.Contains(route.Split('/')[^1], list);
        Assert.Contains((await UserId(requester))!, list);
        Assert.Contains("251.00", list);
        Assert.Contains("No submitted requests match.", await reviewer.GetStringAsync("/Admin/Requests?Search=NoSuchTitle"));
    }
    [Fact] public async Task RazorReviewPostAndValidationRoundTrip()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); using var reviewer = lab.Client();
        await Login(requester, "alice"); await Login(reviewer, "bob");
        var (route, version) = await Submitted(requester);
        var page = "/Admin/Requests/Review/" + route.Split('/')[^1];
        var html = await reviewer.GetStringAsync(page);
        Assert.Contains("Decision reason", html); Assert.Contains("aria-describedby=\"hint reason-error\"", html);
        var token = FormToken(html); Assert.NotEmpty(token);
        var fields = new Dictionary<string, string> { ["Reason"] = "", ["Version"] = version.ToString(), ["__RequestVerificationToken"] = token };
        using var invalid = await reviewer.PostAsync(page + "?handler=Approve", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.OK, invalid.StatusCode); Assert.Contains("id=\"errors\"", await invalid.Content.ReadAsStringAsync());
        fields["Reason"] = "Checked <draft> & totals";
        var noTokenFields = fields.Where(x => x.Key != "__RequestVerificationToken");
        using var noToken = await reviewer.PostAsync(page + "?handler=Approve", new FormUrlEncodedContent(noTokenFields));
        Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);
        await Unchanged(requester, route, version);
        using var saved = await reviewer.PostAsync(page + "?handler=Approve", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.Found, saved.StatusCode);
        var completed = await reviewer.GetStringAsync(page);
        Assert.Contains($"Request {route.Split('/')[^1]} approved.", completed);
        Assert.Contains("Checked &lt;draft&gt; &amp; totals", completed);
        Assert.DoesNotContain("Checked <draft>", completed);
        Assert.DoesNotContain("Approve request", completed);
    }
    [Fact] public async Task DatabaseRejectsCompetingTrackedUpdateAndDoesNotAddLosingAudit()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); await Login(requester, "alice");
        var (route, _) = await Submitted(requester); var id = Guid.Parse(route.Split('/')[^1]);
        using var a = lab.Services.CreateScope(); using var b = lab.Services.CreateScope();
        var db1 = a.ServiceProvider.GetRequiredService<AppDbContext>(); var db2 = b.ServiceProvider.GetRequiredService<AppDbContext>();
        var winner = (await db1.Load(id))!; var loser = (await db2.Load(id))!;
        Assert.Equal(winner.Version, loser.Version);
        var users = a.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var bob = (await users.FindByEmailAsync(Email("bob")))!.Id;
        var carol = (await users.FindByEmailAsync(Email("carol")))!.Id;
        winner.Transition("approve", bob, true, "First", 10000);
        loser.Transition("reject", carol, true, "Second", 10000);
        await db1.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db2.SaveChangesAsync());
        using var c = lab.Services.CreateScope();
        var current = (await c.ServiceProvider.GetRequiredService<AppDbContext>().Load(id))!;
        Assert.Equal("Approved", current.Status); Assert.Equal(3, current.History.Count);
        Assert.DoesNotContain(current.History, h => h.Actor == carol);
    }
    [Fact] public async Task ReadinessReflectsMigrationAndVersionIsReported()
    {
        await using var lab = new Lab(migrate: false); using var client = lab.Client();
        using var before = await client.GetAsync("/health/ready"); Assert.Equal(HttpStatusCode.ServiceUnavailable, before.StatusCode);
        using var scope = lab.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.Database.GetPendingMigrationsAsync());
        await db.Database.MigrateAsync();
        Assert.Single(await db.Database.GetAppliedMigrationsAsync()); Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        using var partial = await client.GetAsync("/health/ready"); Assert.Equal(HttpStatusCode.ServiceUnavailable, partial.StatusCode);
        var identity = scope.ServiceProvider.GetRequiredService<LabIdentityDbContext>();
        Assert.Single(await identity.Database.GetPendingMigrationsAsync());
        await identity.Database.MigrateAsync();
        Assert.Single(await identity.Database.GetAppliedMigrationsAsync());
        using var after = await client.GetAsync("/health/ready"); Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.True(after.Headers.Contains("X-Correlation-ID"));
        var version = await client.GetFromJsonAsync<JsonElement>("/version");
        Assert.Equal("Development", version.GetProperty("environment").GetString());
        Assert.False(string.IsNullOrWhiteSpace(version.GetProperty("version").GetString()));
    }
    private static async Task<string?> UserId(HttpClient client) =>
        (await client.GetFromJsonAsync<JsonElement>("/auth/whoami")).GetProperty("userId").GetString();

    private static async Task Unchanged(HttpClient client, string route, Guid version)
    {
        var row = await client.GetFromJsonAsync<JsonElement>(route);
        Assert.Equal("Submitted", row.GetProperty("status").GetString());
        Assert.Equal(version, row.GetProperty("version").GetGuid());
        Assert.Equal(2, row.GetProperty("history").GetArrayLength());
    }

    [Fact] public async Task RegisteredIdentityRequiresPasswordAndSessionAndCanSignOut()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var client = lab.Client(); using var separate = lab.Client();
        const string auth = "/auth/token", who = "/auth/whoami";
        const string register = "/demo-identity/register", login = "/demo-identity/login?useCookies=true";
        using var anonymous = await client.GetAsync(who); Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        var input = new { email = Email("new-learner"), password = FixturePassword, role = "Reviewer" };
        using var bare = await client.PostAsJsonAsync(register, input); Assert.Equal(HttpStatusCode.BadRequest, bare.StatusCode);
        using var weak = await Post(client, register, new { email = Email("weak"), password = "weak" }, auth);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        using var outside = await Post(client, register, new { email = "person@example.com", password = FixturePassword }, auth);
        Assert.Equal(HttpStatusCode.BadRequest, outside.StatusCode);
        using var created = await Post(client, register, input, auth); Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        using var duplicate = await Post(client, register, input, auth); Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        using var wrong = await Post(client, login, new { input.email, password = "Aa!1-not-the-fixture-password" }, auth);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        using var noSession = await client.GetAsync(who); Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
        using var signedIn = await Post(client, login, input, auth); Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        var first = await client.GetFromJsonAsync<JsonElement>(who);
        Assert.False(first.GetProperty("reviewer").GetBoolean());
        var id = first.GetProperty("userId").GetString(); Assert.False(string.IsNullOrWhiteSpace(id));
        Assert.Equal(id, await UserId(client));
        using var noCookie = await separate.GetAsync(who); Assert.Equal(HttpStatusCode.Unauthorized, noCookie.StatusCode);
        using var signOut = await Post(client, "/demo-identity/logout", new { }, auth);
        Assert.Equal(HttpStatusCode.NoContent, signOut.StatusCode);
        using var ended = await client.GetAsync(who); Assert.Equal(HttpStatusCode.Unauthorized, ended.StatusCode);
        using var again = await Post(client, login, input, auth); Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(id, await UserId(client));
        using var scope = lab.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var stored = await users.FindByEmailAsync(input.email);
        Assert.NotNull(stored);
        Assert.NotNull(stored.PasswordHash);
        Assert.NotEqual(FixturePassword, stored.PasswordHash);
        Assert.True(await users.CheckPasswordAsync(stored, FixturePassword));
        Assert.Empty(await users.GetRolesAsync(stored));
        var count = await users.Users.CountAsync();
        await LocalIdentity.GrantReviewerAsync(scope.ServiceProvider, input.email);
        await LocalIdentity.GrantReviewerAsync(scope.ServiceProvider, input.email);
        Assert.Equal(count, await users.Users.CountAsync());
        Assert.Single(await users.GetRolesAsync(stored));
        // Existing cookie has no newly granted role; obtain a new authenticated ticket.
        Assert.False((await client.GetFromJsonAsync<JsonElement>(who)).GetProperty("reviewer").GetBoolean());
        using var logout = await Post(client, "/demo-identity/logout", new { }, auth);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        using var fresh = await Post(client, login, input, auth);
        Assert.Equal(HttpStatusCode.OK, fresh.StatusCode);
        Assert.True((await client.GetFromJsonAsync<JsonElement>(who)).GetProperty("reviewer").GetBoolean());
    }

    [Fact] public async Task ReviewerWhoOwnsRequestCannotDecideThroughPageButDifferentReviewerCan()
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var owner = lab.Client(); using var carol = lab.Client(); using var alice = lab.Client();
        await Login(owner, "bob"); await Login(carol, "carol"); await Login(alice, "alice");
        var (route, version) = await Submitted(owner);
        var (control, _) = await Submitted(alice);
        string Page(string api) => "/Admin/Requests/Review/" + api.Split('/')[^1];
        // Same Identity session gets a real page token from a different reviewable request.
        var ownerToken = FormToken(await owner.GetStringAsync(Page(control))); Assert.NotEmpty(ownerToken);
        var fields = new Dictionary<string, string> { ["Reason"] = "Reviewed", ["Version"] = version.ToString(), ["__RequestVerificationToken"] = ownerToken };
        using var self = await owner.PostAsync(Page(route) + "?handler=Approve", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        await Unchanged(owner, route, version);
        fields["__RequestVerificationToken"] = FormToken(await carol.GetStringAsync(Page(route)));
        using var allowed = await carol.PostAsync(Page(route) + "?handler=Approve", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.Found, allowed.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(route);
        Assert.Equal("Approved", saved.GetProperty("status").GetString());
        Assert.Equal(await UserId(carol), saved.GetProperty("history")[2].GetProperty("actor").GetString());
    }

    [Fact] public async Task InvalidApprovalLimitFailsAtStartup()
    {
        await using var lab = new Lab(limit: "0");
        var error = Assert.Throws<InvalidOperationException>(() => lab.Client());
        Assert.Contains("ApprovalLimit must be positive", error.ToString());
    }
}
