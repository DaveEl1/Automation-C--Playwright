using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class TypeTextAction
{
    public static Task TypeAsync(ILocator element, string text) => element.FillAsync(text);
}
