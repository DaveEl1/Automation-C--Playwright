using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

public class TempNavProbe : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Probe_Nav_Urls()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        sb.AppendLine($"initial url: {page.Url}");

        foreach (var name in new[] { "Products", "Forms", "UI Elements", "Home" })
        {
            await page.GetByRole(AriaRole.Button, new() { Name = name }).ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            sb.AppendLine($"after click '{name}': url={page.Url}");
        }

        File.WriteAllText(@"C:\temp\probe-output\probe_nav_urls.txt", sb.ToString());
    }
}
