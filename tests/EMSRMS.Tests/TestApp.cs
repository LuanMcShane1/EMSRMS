using EMSRMS.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace EMSRMS.Tests;

/// <summary>Runs the whole app against its own temporary database, filled with the 10 example requests.</summary>
public sealed class TestApp : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"emsrms-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");

    public HttpClient Browser() => CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost")
    });

    public T WithDb<T>(Func<AppDbContext, T> use)
    {
        using var scope = Services.CreateScope();
        return use(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Loads a form, then submits it with its anti-forgery token, as a browser would.</summary>
    public static async Task<HttpResponseMessage> Submit(HttpClient browser, string url, Dictionary<string, string> fields)
    {
        var page = await browser.GetStringAsync(url);
        var token = Regex.Match(page, "name=\"__RequestVerificationToken\".*?value=\"([^\"]+)\"").Groups[1].Value;
        return await browser.PostAsync(url, new FormUrlEncodedContent(
            new Dictionary<string, string>(fields) { ["__RequestVerificationToken"] = token }));
    }

    public static Dictionary<string, string> ValidRequest() => new()
    {
        ["EquipmentName"] = "Water Pump",
        ["AssetId"] = "EQP-00001",
        ["Location"] = "Basement",
        ["FaultDescription"] = "Leaking",
        ["Priority"] = "High",
        ["RequestDate"] = "2026-12-01",
        ["Status"] = "Logged",
        ["AssignedTechnician"] = "Sam Lee",
        ["ContactEmail"] = "s.lee@example.com"
    };

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }
}
