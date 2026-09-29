using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ToggleAction
{
    public static Task CheckAsync(ILocator element) => element.CheckAsync();
    public static Task UncheckAsync(ILocator element) => element.UncheckAsync();
}
