using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class PressKeyAction
{
    // Focuses the element, then presses the key (Playwright key names, e.g. "Escape", "Enter").
    public static Task PressAsync(ILocator element, string key) => element.PressAsync(key);
}
