using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class CountAction
{
    public static Task<int> CountAsync(ILocator elements) => elements.CountAsync();
}
