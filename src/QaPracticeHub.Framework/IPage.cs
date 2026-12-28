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

    /// <summary>Goes one step back in the browser history, like the Back button.</summary>
    Task GoBackAsync();

    /// <summary>Goes one step forward in the browser history, like the Forward button.</summary>
    Task GoForwardAsync();

    /// <summary>Returns the document title.</summary>
    Task<string> TitleAsync();

    /// <summary>Creates an element locator from a CSS/XPath selector. Actions operate on Playwright locators directly.</summary>
    Microsoft.Playwright.ILocator Locator(string selector);

    /// <summary>Locates an input by its associated label text (e.g. &lt;label&gt; or aria-label).</summary>
    Microsoft.Playwright.ILocator ByLabel(string label, bool exact = true);

    /// <summary>Locates an element by ARIA role and accessible name.</summary>
    Microsoft.Playwright.ILocator ByRole(Microsoft.Playwright.AriaRole role, string name, bool exact = true);

    /// <summary>Locates an element by its data-testid attribute (fallback when label/role are unstable).</summary>
    Microsoft.Playwright.ILocator ByTestId(string testId);

    /// <summary>Closes the page.</summary>
    Task CloseAsync();
}
