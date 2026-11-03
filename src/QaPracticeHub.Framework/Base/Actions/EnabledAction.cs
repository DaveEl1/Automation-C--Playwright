using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class EnabledAction
{
    public static Task<bool> IsEnabledAsync(ILocator element) => element.IsEnabledAsync();
}
