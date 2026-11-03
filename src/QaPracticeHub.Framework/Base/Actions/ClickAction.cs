using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ClickAction
{
    public static Task ClickAsync(ILocator element) => element.ClickAsync();

    // Clicks at an offset from the element's top-left corner, e.g. on a backdrop outside its dialog.
    public static Task ClickAtAsync(ILocator element, float x, float y) =>
        element.ClickAsync(new LocatorClickOptions { Position = new Position { X = x, Y = y } });
}
