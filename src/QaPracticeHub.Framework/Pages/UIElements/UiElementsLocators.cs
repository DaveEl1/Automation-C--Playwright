using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsLocators : BaseLocators
{
    public ILocator TextFieldInput { get; }
    public ILocator TextFieldOutput { get; }

    public UiElementsLocators(IPage page) : base(page)
    {
        TextFieldInput = Page.ByTestId("ui-text-field");
        TextFieldOutput = Page.ByTestId("ui-output-text-field");
    }
}
