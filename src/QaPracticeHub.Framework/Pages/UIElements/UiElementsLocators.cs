using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsLocators : BaseLocators
{
    public ILocator TextFieldInput { get; }
    public ILocator TextFieldOutput { get; }
    public ILocator TextAreaInput { get; }
    public ILocator TextAreaOutput { get; }
    public ILocator CounterButton { get; }
    public ILocator CounterOutput { get; }
    public ILocator SingleCheckbox { get; }
    public ILocator SingleCheckboxOutput { get; }

    public UiElementsLocators(IPage page) : base(page)
    {
        TextFieldInput = Page.Locator("[data-testid=ui-text-field]");
        TextFieldOutput = Page.Locator("[data-testid=ui-output-text-field]");
        TextAreaInput = ElementBlock("Text area").Locator("textarea");
        TextAreaOutput = ElementBlock("Text area").Locator(".output-box");
        CounterButton = ElementBlock("Click counter button").Locator("button");
        CounterOutput = ElementBlock("Click counter button").Locator(".output-box");
        SingleCheckbox = Page.Locator("[data-testid=ui-single-checkbox]");
        SingleCheckboxOutput = Page.Locator("[data-testid=ui-output-single-checkbox]");
    }

    private ILocator ElementBlock(string title) =>
        Page.Locator("section.ui-element-block", new() { Has = Page.Locator("h3", new() { HasTextString = title }) });
}
