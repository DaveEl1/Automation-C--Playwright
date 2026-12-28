using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

public class SmokeTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
{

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
        IResponse? response = await page.GotoAsync("http://localhost:5173/");
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        await page.CloseAsync();
    }
}
