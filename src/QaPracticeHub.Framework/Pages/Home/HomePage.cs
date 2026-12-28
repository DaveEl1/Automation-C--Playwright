using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomePage : BasePage<HomeLocators>
{
    public new HomeLocators Locators => base.Locators;

    protected override string SectionNavButton => AppSection.Home.Label();

    public HomePage(IPage page) : base(page, new HomeLocators(page))
    {
    }
}
