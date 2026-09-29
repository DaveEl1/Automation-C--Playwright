using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class GetValueAction
{
    public static Task<string> GetValueAsync(ILocator element) => element.InputValueAsync();
}
