namespace QaPracticeHub.Framework;

/// <summary>
/// Playwright-backed implementation of IPage. The only class in the framework that
/// knows about Microsoft.Playwright.IPage — everything else sees IPage only.
/// </summary>
public sealed class PlaywrightPage : IPage
{
    private readonly Microsoft.Playwright.IPage _page;

    public PlaywrightPage(Microsoft.Playwright.IPage page) => _page = page;

    public string Url => _page.Url;

    public Task GotoAsync(string url) => _page.GotoAsync(url);

    public Task<string> TitleAsync() => _page.TitleAsync();

    public Microsoft.Playwright.ILocator Locator(string selector) => _page.Locator(selector);

    public Task CloseAsync() => _page.CloseAsync();
}
