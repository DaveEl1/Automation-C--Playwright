using Microsoft.Playwright;
using Xunit;

namespace QaPracticeHub.Tests;

public abstract class PlaywrightTestBase : IAsyncLifetime
{
    protected IPlaywright _playwright = null!;
    protected IBrowser _browser = null!;

    protected virtual bool Headless => false;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = Headless,
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}
