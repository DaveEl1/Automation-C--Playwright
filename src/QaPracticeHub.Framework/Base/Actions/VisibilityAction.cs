using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class VisibilityAction
{
    // Does not wait: reports the state right now, so it is safe for asserting absence.
    public static Task<bool> IsVisibleAsync(ILocator element) => element.IsVisibleAsync();
}
