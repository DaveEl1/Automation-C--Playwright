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
    public ILocator MultiCheckboxesOutput { get; }
    public ILocator RadioGroupOutput { get; }

    public UiElementsLocators(IPage page) : base(page)
    {
        TextFieldInput = Page.Locator("[data-testid=ui-text-field]");
        TextFieldOutput = Page.Locator("[data-testid=ui-output-text-field]");
        TextAreaInput = Page.Locator("[data-testid=ui-text-area]");
        TextAreaOutput = Page.Locator("[data-testid=ui-text-area-output]");
        CounterButton = Page.Locator("[data-testid=ui-click-counter-button]");
        CounterOutput = Page.Locator("[data-testid=ui-click-counter-output]");
        SingleCheckbox = Page.Locator("[data-testid=ui-single-checkbox]");
        SingleCheckboxOutput = Page.Locator("[data-testid=ui-output-single-checkbox]");
        MultiCheckboxesOutput = Page.Locator("[data-testid=ui-multi-checkboxes-output]");
        RadioGroupOutput = Page.Locator("[data-testid=ui-radio-group-output]");
    }

    public ILocator MultiCheckbox(string option) =>
        Page.Locator($"[data-testid=ui-multi-checkbox-{Slug(option)}]");

    public ILocator Radio(string option) =>
        Page.Locator($"[data-testid=ui-radio-{Slug(option)}]");

    private static string Slug(string option) =>
        string.Join('-', option.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
