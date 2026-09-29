using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsPage : BasePage<UiElementsLocators>
{
    public new UiElementsLocators Locators => base.Locators;

    protected override string SectionNavButton => "UI Elements";

    public UiElementsPage(IPage page) : base(page, new UiElementsLocators(page))
    {
    }
}
