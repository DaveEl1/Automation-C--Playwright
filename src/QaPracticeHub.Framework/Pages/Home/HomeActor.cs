using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomeActor : BaseActor<HomeLocators>
{
    public HomeActor(HomeLocators locators) : base(locators)
    {
    }

    public Task OpenSectionAsync(AppSection section) => ClickAction.ClickAsync(Locators.NavButton(section));

    public Task ClickBrandAsync() => ClickAction.ClickAsync(Locators.BrandButton);

    public Task OpenProductManagerAsync() => ClickAction.ClickAsync(Locators.OpenProductManagerButton);
}
