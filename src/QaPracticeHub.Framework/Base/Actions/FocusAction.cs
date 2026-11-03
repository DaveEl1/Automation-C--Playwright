using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class FocusAction
{
    public static Task FocusAsync(ILocator element) => element.FocusAsync();

    public static Task BlurAsync(ILocator element) => element.BlurAsync();
}
