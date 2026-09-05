using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ClickAction
{
    public static Task ClickAsync(ILocator element) => element.ClickAsync();
}
