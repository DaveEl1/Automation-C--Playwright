using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class SelectAction
{
    public static Task SelectOptionAsync(ILocator element, string value) => element.SelectOptionAsync(value);

    // For <select multiple>: replaces the whole selection; an empty list deselects everything.
    public static Task SelectOptionsAsync(ILocator element, IEnumerable<string> values) => element.SelectOptionAsync(values);
}
