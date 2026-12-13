using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PurchaseRequests.Tests;

public sealed partial class LearnerChecks
{
    [Theory]
    [InlineData("", "Enter a decision reason.")]
    [InlineData("overlength", "Keep the decision reason to 500 characters or fewer.")]
    public async Task RazorFeedback_InvalidReasonShowsUsefulSummaryAndPreservesRequest(string input, string expectedError)
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); using var reviewer = lab.Client();
        await Login(requester, "alice"); await Login(reviewer, "bob");
        var (route, version) = await Submitted(requester);
        var page = "/Admin/Requests/Review/" + route.Split('/')[^1];
        var html = await reviewer.GetStringAsync(page);
        var reason = input == "overlength" ? new string('x', 501) : input;
        using var invalid = await reviewer.PostAsync(page + "?handler=Approve", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Reason"] = reason, ["Version"] = version.ToString(), ["__RequestVerificationToken"] = FormToken(html)
        }));
        Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
        html = await invalid.Content.ReadAsStringAsync();
        var summary = Regex.Match(html, "<div id=\"errors\"[^>]*>(.*?)</div></div>", RegexOptions.Singleline).Groups[1].Value;
        Assert.NotEmpty(summary);
        Assert.Contains(expectedError, WebUtility.HtmlDecode(summary));
        Assert.Contains("Correct the following before submitting:", summary);
        Assert.Contains("tabindex=\"-1\"", html);
        Assert.Contains("document.getElementById('errors').focus()", html);
        Assert.Contains("aria-describedby=\"hint reason-error\"", html);
        Assert.Contains("name=\"Version\"", html);
        Assert.NotEmpty(FormToken(html));
        Assert.Contains(expectedError, WebUtility.HtmlDecode(Regex.Match(html,
            "<span[^>]*id=\"reason-error\"[^>]*>(.*?)</span>", RegexOptions.Singleline).Groups[1].Value));
        await Unchanged(requester, route, version);
    }

    [Theory]
    [InlineData("Approve", "approved", "Approved")]
    [InlineData("Reject", "rejected", "Rejected")]
    public async Task RazorFeedback_SuccessRedirectNamesActionAndRequest(string handler, string verb, string state)
    {
        await using var lab = new Lab(); await lab.Initialize();
        using var requester = lab.Client(); using var reviewer = lab.Client();
        await Login(requester, "alice"); await Login(reviewer, "bob");
        var (route, version) = await Submitted(requester);
        var id = route.Split('/')[^1]; var page = "/Admin/Requests/Review/" + id;
        var html = await reviewer.GetStringAsync(page);
        using var response = await reviewer.PostAsync(page + "?handler=" + handler, new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Reason"] = "Checked <draft> & totals", ["Version"] = version.ToString(), ["__RequestVerificationToken"] = FormToken(html)
        }));
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal(page, response.Headers.Location!.OriginalString);
        html = await reviewer.GetStringAsync(response.Headers.Location);
        var status = Regex.Match(html, "<p role=\"status\">(.*?)</p>", RegexOptions.Singleline).Groups[1].Value;
        Assert.Equal($"Request {id} {verb}.", WebUtility.HtmlDecode(status));
        Assert.Contains("Checked &lt;draft&gt; &amp; totals", html);
        var row = await requester.GetFromJsonAsync<JsonElement>(route);
        Assert.Equal(state, row.GetProperty("status").GetString());
        Assert.NotEqual(version, row.GetProperty("version").GetGuid());
        Assert.Equal(3, row.GetProperty("history").GetArrayLength());
        Assert.Equal(await UserId(reviewer), row.GetProperty("history")[2].GetProperty("actor").GetString());
        Assert.DoesNotContain("Approve request", html);
        Assert.DoesNotContain("role=\"status\"", await reviewer.GetStringAsync(page));
    }
}
