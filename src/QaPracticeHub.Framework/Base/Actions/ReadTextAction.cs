using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ReadTextAction
{
    public static Task<string> GetInnerTextAsync(ILocator element) => element.InnerTextAsync();

    public static Task<IReadOnlyList<string>> GetAllInnerTextsAsync(ILocator elements) => elements.AllInnerTextsAsync();
}
