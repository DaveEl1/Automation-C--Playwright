using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ToggleAction
{
    public static Task CheckAsync(ILocator element) => element.CheckAsync();
    public static Task UncheckAsync(ILocator element) => element.UncheckAsync();

    // For state that comes from test data: checks or unchecks, and does nothing if already in that state.
    public static Task SetAsync(ILocator element, bool isChecked) => element.SetCheckedAsync(isChecked);
}
