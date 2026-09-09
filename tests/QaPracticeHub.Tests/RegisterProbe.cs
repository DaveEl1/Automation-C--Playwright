using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

// TEMPORARY: capture live site structure for Phase 2 step 13. Delete after use.
public class RegisterProbe : IAsyncLifetime
{
    private const string OutDir = @"C:\temp\probe-output";

    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Dump_Site_Structure_V2()
    {
        IPage page = await _browser.NewPageAsync();
        var log = new List<string>();

        // Home: full content + nav links + fragment targets
        IResponse? homeResp = await page.GotoAsync("https://qapracticehub.com", new PageGotoOptions { WaitUntil = WaitUntilState.Load });
        log.Add($"HOME status={homeResp?.Status} url={page.Url}");
        File.WriteAllText(Path.Combine(OutDir, "home2.html"), await page.ContentAsync());

        var links = new List<string>();
        foreach (var a in await page.Locator("a").AllAsync())
        {
            string href = await a.GetAttributeAsync("href") ?? "";
            string text = ((await a.InnerTextAsync()) ?? "").Trim().Replace("\n", " ");
            links.Add($"'{text}' => {href}");
        }
        File.WriteAllLines(Path.Combine(OutDir, "home2-links.txt"), links);

        log.Add($"HOME #login-form count={await page.Locator("#login-form").CountAsync()}");
        log.Add($"HOME #register-form count={await page.Locator("#register-form").CountAsync()}");

        // /login and /register statuses
        foreach (string path in new[] { "/login", "/register" })
        {
            IResponse? resp = await page.GotoAsync("https://qapracticehub.com" + path, new PageGotoOptions { WaitUntil = WaitUntilState.Load });
            log.Add($"{path} status={resp?.Status} finalUrl={page.Url}");
            if (resp is { Status: 200 })
            {
                File.WriteAllText(Path.Combine(OutDir, "probe-" + path.TrimStart('/') + ".html"), await page.ContentAsync());
            }
        }

        File.WriteAllLines(Path.Combine(OutDir, "probe-log.txt"), log);
        await page.CloseAsync();
    }
}
