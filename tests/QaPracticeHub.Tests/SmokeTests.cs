using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

public class SmokeTests : IAsyncLifetime
{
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
    public async Task Chromium_Launches_Headless()
    {
        IBrowserContext context = await _browser.NewContextAsync();
        Assert.NotNull(context);
        await context.CloseAsync();
    }

    [Fact]
    public async Task Practice_Hub_Homepage_Loads()
    {
        IPage page = await _browser.NewPageAsync();
        IResponse? response = await page.GotoAsync("https://qapracticehub.com");
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        await page.CloseAsync();
    }
}
