using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

// The browser is shared by the class, but tests stay isolated: each page a test opens from it gets its own
// context (cookies, storage), which closes with the page.
public abstract class PlaywrightTestBase : IClassFixture<BrowserFixture>
{
    protected readonly IBrowser _browser;

    protected PlaywrightTestBase(BrowserFixture fixture)
    {
        _browser = fixture.Browser;
    }
}
