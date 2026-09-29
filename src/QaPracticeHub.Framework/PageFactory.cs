namespace QaPracticeHub.Framework;

/// <summary>
/// Single entry point for obtaining framework pages from Playwright objects.
/// Tests and fixtures never construct PlaywrightPage directly.
/// </summary>
public static class PageFactory
{
    /// <summary>Wraps an existing Playwright page (e.g. one created by a test fixture).</summary>
    public static IPage Wrap(Microsoft.Playwright.IPage playwrightPage) => new PlaywrightPage(playwrightPage);

    /// <summary>Opens a fresh page in the given context and wraps it.</summary>
    public static async Task<IPage> CreateAsync(Microsoft.Playwright.IBrowserContext context)
        => Wrap(await context.NewPageAsync());

    /// <summary>Opens a fresh page on the given browser and wraps it.</summary>
    public static async Task<IPage> CreateAsync(Microsoft.Playwright.IBrowser browser)
        => Wrap(await browser.NewPageAsync());
}
