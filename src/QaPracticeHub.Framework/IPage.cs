namespace QaPracticeHub.Framework;

/// <summary>
/// Decoupled browser page abstraction. All journey code (pages, actors, validators,
/// coordinators) depends on this interface only — never on Playwright's IPage directly.
/// </summary>
public interface IPage
{
    /// <summary>Current URL of the page.</summary>
    string Url { get; }

    /// <summary>Navigates to a URL and waits for load.</summary>
    Task GotoAsync(string url);

    /// <summary>Returns the document title.</summary>
    Task<string> TitleAsync();

    /// <summary>Creates an element locator. Actions operate on Playwright locators directly.</summary>
    Microsoft.Playwright.ILocator Locator(string selector);

    /// <summary>Closes the page.</summary>
    Task CloseAsync();
}
