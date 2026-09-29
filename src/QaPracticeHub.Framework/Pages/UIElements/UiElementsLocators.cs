using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsLocators : BaseLocators
{
    public ILocator TextFieldInput { get; }
    public ILocator TextFieldOutput { get; }

    public UiElementsLocators(IPage page) : base(page)
    {
        TextFieldInput = Page.Locator("[data-testid=ui-text-field]");
        TextFieldOutput = Page.Locator("[data-testid=ui-output-text-field]");
    }
}
