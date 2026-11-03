using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class GetAttributeAction
{
    public static Task<string?> GetAttributeAsync(ILocator element, string name) => element.GetAttributeAsync(name);
}
