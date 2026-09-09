using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class SelectAction
{
    public static Task SelectOptionAsync(ILocator element, string value) => element.SelectOptionAsync(value);
}
