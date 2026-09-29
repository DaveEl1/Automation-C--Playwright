using Microsoft.Playwright;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Base;

public abstract class BasePage<TLocators> where TLocators : BaseLocators
{
    public const string BaseUrl = "http://localhost:5173/";

    protected IPage Page { get; }
    protected TLocators Locators { get; }

    protected abstract string SectionNavButton { get; }

    public BasePage(IPage page, TLocators locators)
    {
        Page = page ?? throw new ArgumentNullException(nameof(page));
        Locators = locators ?? throw new ArgumentNullException(nameof(locators));
    }

    public async Task GoToAsync()
    {
        await Page.GotoAsync(BaseUrl);
        ILocator navButton = Page.ByRole(AriaRole.Button, SectionNavButton);
        await ClickAction.ClickAsync(navButton);
    }
}
