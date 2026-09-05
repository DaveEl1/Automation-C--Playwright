using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base;

public abstract class BasePage<TLocators> where TLocators : BaseLocators
{
    protected IPage Page { get; }

    public TLocators Locators { get; }

    public abstract string Url { get; }

    protected BasePage(IPage page, TLocators locators)
    {
        Page = page;
        Locators = locators;
    }

    public Task<IResponse?> GoToAsync() => Page.GotoAsync(Url);
}
