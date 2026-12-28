using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomePage : BasePage<HomeLocators>
{
    public new HomeLocators Locators => base.Locators;

    protected override string SectionNavButton => AppSection.Home.Label();

    public HomePage(IPage page) : base(page, new HomeLocators(page))
    {
    }

    // Opens the section's own address, like a bookmark, instead of clicking through from Home.
    public Task OpenDirectlyAsync(AppSection section) => Page.GotoAsync(new Uri(new Uri(BaseUrl), section.Path()).ToString());

    public Task GoBackAsync() => Page.GoBackAsync();

    public Task GoForwardAsync() => Page.GoForwardAsync();
}
