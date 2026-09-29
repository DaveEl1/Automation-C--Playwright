using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsPage : BasePage<UiElementsLocators>
{
    public override string Url => "http://localhost:5173/ui-elements";

    public UiElementsPage(IPage page, UiElementsLocators locators) : base(page, locators)
    {
    }

    public Task<string> GetTextBoxValueAsync() => GetValueAction.GetValueAsync(Locators.TextFieldInput);
}
