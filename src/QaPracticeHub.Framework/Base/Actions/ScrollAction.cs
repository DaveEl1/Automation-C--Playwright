using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ScrollAction
{
    public static Task ScrollIntoViewAsync(ILocator element) => element.ScrollIntoViewIfNeededAsync();
}
