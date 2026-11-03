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
    public ILocator SingleDropdown { get; }
    public ILocator SingleDropdownOutput { get; }
    public ILocator ToggleSwitch { get; }
    public ILocator ToggleSwitchOutput { get; }
    public ILocator Slider { get; }
    public ILocator SliderOutput { get; }
    public ILocator DateInput { get; }
    public ILocator DateOutput { get; }
    public ILocator ToastButton { get; }
    public ILocator ToastOutput { get; }
    public ILocator Toast { get; }
    public ILocator StarRatingOutput { get; }
    public ILocator ActiveStars { get; }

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
        SingleDropdown = Page.Locator("[data-testid=ui-single-dropdown]");
        SingleDropdownOutput = Page.Locator("[data-testid=ui-output-single-dropdown]");
        // The checkbox is a transparent 16px input under the styled slider, which intercepts clicks,
        // so target the visible switch label; check/uncheck still read state from its input.
        ToggleSwitch = Page.Locator("label.switch").Filter(new() { Has = Page.Locator("[data-testid=ui-toggle-switch]") });
        ToggleSwitchOutput = Page.Locator("[data-testid=ui-output-toggle-switch]");
        Slider = Page.Locator("[data-testid=ui-slider]");
        SliderOutput = Page.Locator("[data-testid=ui-slider-output]");
        DateInput = Page.Locator("[data-testid=ui-date-input]");
        DateOutput = Page.Locator("[data-testid=ui-date-output]");
        ToastButton = Page.Locator("[data-testid=ui-toast-button]");
        ToastOutput = Page.Locator("[data-testid=ui-output-toast]");
        // The toast itself has no testid, so scope it to the block that owns the toast button.
        Toast = Page.Locator("section.ui-element-block").Filter(new() { Has = ToastButton }).GetByRole(AriaRole.Alert);
        StarRatingOutput = Page.Locator("[data-testid=ui-output-star-rating]");
        ActiveStars = Page.Locator("[data-testid^='ui-star-'].active");
    }

    public ILocator MultiCheckbox(string option) =>
        Page.Locator($"[data-testid=ui-multi-checkbox-{Slug(option)}]");

    public ILocator Radio(string option) =>
        Page.Locator($"[data-testid=ui-radio-{Slug(option)}]");

    public ILocator Star(int rating) =>
        Page.Locator($"[data-testid=ui-star-{rating}]");

    private static string Slug(string option) =>
        string.Join('-', option.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
