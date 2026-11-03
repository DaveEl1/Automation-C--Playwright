using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Basic elements: text field, text area, click counter, checkboxes, radio group and dropdowns.
public partial class UiElementsLocators
{
    public ILocator TextFieldInput => Page.Locator("[data-testid=ui-text-field]");
    public ILocator TextFieldOutput => Page.Locator("[data-testid=ui-output-text-field]");
    public ILocator TextAreaInput => Page.Locator("[data-testid=ui-text-area]");
    public ILocator TextAreaOutput => Page.Locator("[data-testid=ui-text-area-output]");
    public ILocator CounterButton => Page.Locator("[data-testid=ui-click-counter-button]");
    public ILocator CounterOutput => Page.Locator("[data-testid=ui-click-counter-output]");
    public ILocator SingleCheckbox => Page.Locator("[data-testid=ui-single-checkbox]");
    public ILocator SingleCheckboxOutput => Page.Locator("[data-testid=ui-output-single-checkbox]");
    public ILocator MultiCheckboxesOutput => Page.Locator("[data-testid=ui-multi-checkboxes-output]");
    public ILocator RadioGroupOutput => Page.Locator("[data-testid=ui-radio-group-output]");
    public ILocator SingleDropdown => Page.Locator("[data-testid=ui-single-dropdown]");
    public ILocator SingleDropdownOutput => Page.Locator("[data-testid=ui-output-single-dropdown]");
    public ILocator MultiSelectDropdown => Page.Locator("[data-testid=ui-multi-select-dropdown]");
    public ILocator MultiSelectDropdownOutput => Page.Locator("[data-testid=ui-multi-select-dropdown-output]");

    public ILocator MultiCheckbox(string option) =>
        Page.Locator($"[data-testid=ui-multi-checkbox-{Slug(option)}]");

    public ILocator Radio(string option) =>
        Page.Locator($"[data-testid=ui-radio-{Slug(option)}]");
}
