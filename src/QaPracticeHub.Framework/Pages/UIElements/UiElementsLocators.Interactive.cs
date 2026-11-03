using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Interactive elements: toggle switch, slider, date input, file upload, search input and password input.
public partial class UiElementsLocators
{
    // The checkbox is a transparent 16px input under the styled slider, which intercepts clicks,
    // so target the visible switch label; check/uncheck still read state from its input.
    public ILocator ToggleSwitch => Page.Locator("label.switch").Filter(new() { Has = Page.Locator("[data-testid=ui-toggle-switch]") });
    public ILocator ToggleSwitchOutput => Page.Locator("[data-testid=ui-output-toggle-switch]");
    public ILocator Slider => Page.Locator("[data-testid=ui-slider]");
    public ILocator SliderOutput => Page.Locator("[data-testid=ui-slider-output]");
    public ILocator DateInput => Page.Locator("[data-testid=ui-date-input]");
    public ILocator DateOutput => Page.Locator("[data-testid=ui-date-output]");
    public ILocator FileUploadInput => Page.Locator("[data-testid=ui-file-upload]");
    public ILocator FileUploadList => Page.Locator("[data-testid=ui-file-upload-list]");
    public ILocator FileUploadItems => Page.Locator("[data-testid^='ui-file-upload-item-']");
    public ILocator FileUploadClearButton => Page.Locator("[data-testid=ui-file-upload-clear-button]");
    public ILocator SearchInput => Page.Locator("[data-testid=ui-search-input]");
    public ILocator SearchResults => Page.Locator("[data-testid=ui-search-results]");
    public ILocator SearchResultItems => SearchResults.Locator("li");
    public ILocator PasswordInput => Page.Locator("[data-testid=ui-password-input]");
    public ILocator PasswordVisibilityToggle => Page.Locator("[data-testid=ui-password-toggle-visibility]");
}
