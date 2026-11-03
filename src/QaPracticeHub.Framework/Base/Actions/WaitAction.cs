using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class WaitAction
{
    public static Task WaitForVisibleAsync(ILocator element) =>
        element.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

    public static Task WaitForHiddenAsync(ILocator element) =>
        element.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden });

    // For state changed by timers, hover or native listeners, which React renders asynchronously.
    // Returns whether the state was reached instead of throwing, so validators can report it.
    public static async Task<bool> WaitForVisibilityAsync(ILocator element, bool visible, float timeoutMs)
    {
        try
        {
            await element.WaitForAsync(new LocatorWaitForOptions
            {
                State = visible ? WaitForSelectorState.Visible : WaitForSelectorState.Hidden,
                Timeout = timeoutMs,
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    public static Task WaitForTextAsync(ILocator element, string text, float timeoutMs) =>
        element.Filter(new LocatorFilterOptions { HasTextString = text })
            .WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
}
