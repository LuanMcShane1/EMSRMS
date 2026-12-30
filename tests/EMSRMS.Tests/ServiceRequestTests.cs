using EMSRMS.Repositories;
using System.Net;

namespace EMSRMS.Tests;

public sealed class ServiceRequestTests : IDisposable
{
    private readonly TestApp _app = new();
    private readonly HttpClient _browser;

    public ServiceRequestTests() => _browser = _app.Browser();

    public void Dispose() => _app.Dispose();

    private int Count() => _app.WithDb(db => db.ServiceRequests.Count());

    [Theory]
    [InlineData("/")]
    [InlineData("/ServiceRequests")]
    [InlineData("/ServiceRequests/Create")]
    [InlineData("/ServiceRequests/Details/1")]
    [InlineData("/ServiceRequests/Edit/1")]
    [InlineData("/ServiceRequests/Delete/1")]
    public async Task Pages_load(string url)
    {
        var response = await _browser.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_saves_the_request()
    {
        var response = await TestApp.Submit(_browser, "/ServiceRequests/Create", TestApp.ValidRequest());

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(1, _app.WithDb(db => db.ServiceRequests.Count(r => r.EquipmentName == "Water Pump")));
    }

    [Theory]
    [InlineData("EquipmentName", "")]
    [InlineData("ContactEmail", "not-an-email")]
    [InlineData("Priority", "Urgent")] // not in the dropdown, so the form was tampered with
    [InlineData("Status", "Lost")]
    public async Task Create_rejects_bad_values(string field, string value)
    {
        var fields = TestApp.ValidRequest();
        fields[field] = value;

        var response = await TestApp.Submit(_browser, "/ServiceRequests/Create", fields);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode); // form shown again
        Assert.Equal(10, Count());
    }

    [Fact]
    public async Task Create_ignores_an_id_sent_by_the_browser()
    {
        var fields = TestApp.ValidRequest();
        fields["Id"] = "1"; // already used

        var response = await TestApp.Submit(_browser, "/ServiceRequests/Create", fields);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(11, Count());
    }

    [Fact]
    public async Task Create_without_an_antiforgery_token_is_refused()
    {
        var response = await _browser.PostAsync("/ServiceRequests/Create", new FormUrlEncodedContent(TestApp.ValidRequest()));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(10, Count());
    }

    [Fact]
    public async Task Edit_updates_the_request()
    {
        var fields = TestApp.ValidRequest();
        fields["Id"] = "1";
        fields["Status"] = "Completed";

        await TestApp.Submit(_browser, "/ServiceRequests/Edit/1", fields);

        Assert.Equal("Completed", _app.WithDb(db => db.ServiceRequests.Find(1)!.Status));
    }

    [Fact]
    public async Task Delete_removes_the_request()
    {
        await TestApp.Submit(_browser, "/ServiceRequests/Delete/1", []);

        Assert.Null(_app.WithDb(db => db.ServiceRequests.Find(1)));
    }

    [Fact]
    public async Task Missing_requests_show_a_404_page()
    {
        var response = await _browser.GetAsync("/ServiceRequests/Details/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Stored_text_is_never_run_as_html()
    {
        var fields = TestApp.ValidRequest();
        fields["EquipmentName"] = "<script>alert(1)</script>";
        await TestApp.Submit(_browser, "/ServiceRequests/Create", fields);

        Assert.DoesNotContain("<script>alert(1)", await _browser.GetStringAsync("/ServiceRequests"));
    }

    [Fact]
    public async Task Security_headers_are_sent()
    {
        var response = await _browser.GetAsync("/");

        Assert.Contains("frame-ancestors 'none'", response.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Theory]
    [InlineData("generator", null, null, 1)]
    [InlineData("eqp-11230", null, null, 1)]
    [InlineData("sarah", "Logged", null, 3)]
    [InlineData(null, null, "Critical", 2)]
    [InlineData("nothing like this", null, null, 0)]
    [InlineData(null, null, null, 10)]
    public void Find_searches_and_filters(string? search, string? status, string? priority, int expected)
    {
        Assert.Equal(expected, _app.WithDb(db => new ServiceRequestRepository(db).Find(search, status, priority).Count));
    }

    [Fact]
    public void Summary_counts_the_example_requests()
    {
        var summary = _app.WithDb(db => new ServiceRequestRepository(db).GetSummary());

        Assert.Equal((10, 7, 2, 2), (summary.Total, summary.Open, summary.CriticalOpen, summary.Completed));
    }
}
