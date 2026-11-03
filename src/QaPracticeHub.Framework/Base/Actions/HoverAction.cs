using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class HoverAction
{
    public static Task HoverAsync(ILocator element) => element.HoverAsync();
}
