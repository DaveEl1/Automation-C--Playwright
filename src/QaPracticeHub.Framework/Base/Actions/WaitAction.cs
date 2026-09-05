using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class WaitAction
{
    public static Task WaitForVisibleAsync(ILocator element) =>
        element.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

    public static Task WaitForHiddenAsync(ILocator element) =>
        element.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden });
}
