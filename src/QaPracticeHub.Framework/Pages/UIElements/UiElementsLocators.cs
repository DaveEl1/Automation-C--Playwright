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
    public ILocator MultiSelectDropdown { get; }
    public ILocator MultiSelectDropdownOutput { get; }
    public ILocator PasswordInput { get; }
    public ILocator PasswordVisibilityToggle { get; }
    public ILocator SearchInput { get; }
    public ILocator SearchResults { get; }
    public ILocator SearchResultItems { get; }
    public ILocator AccordionHeaders { get; }
    public ILocator AccordionContents { get; }
    public ILocator SelectedTabs { get; }
    public ILocator TabsOutput { get; }
    public ILocator DataTableNameCells { get; }
    public ILocator PaginationPreviousButton { get; }
    public ILocator PaginationNextButton { get; }
    public ILocator PaginationOutput { get; }
    public ILocator FileUploadInput { get; }
    public ILocator FileUploadList { get; }
    public ILocator FileUploadItems { get; }
    public ILocator FileUploadClearButton { get; }
    public ILocator ProgressStartButton { get; }
    public ILocator ProgressBar { get; }
    public ILocator ProgressValue { get; }
    public ILocator ModalOpenButton { get; }
    public ILocator ModalOverlay { get; }
    public ILocator ModalDialog { get; }
    public ILocator ModalCloseButton { get; }
    public ILocator TooltipTrigger { get; }
    public ILocator Tooltip { get; }
    public ILocator TooltipBlockTitle { get; }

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
        MultiSelectDropdown = Page.Locator("[data-testid=ui-multi-select-dropdown]");
        MultiSelectDropdownOutput = Page.Locator("[data-testid=ui-multi-select-dropdown-output]");
        PasswordInput = Page.Locator("[data-testid=ui-password-input]");
        PasswordVisibilityToggle = Page.Locator("[data-testid=ui-password-toggle-visibility]");
        SearchInput = Page.Locator("[data-testid=ui-search-input]");
        SearchResults = Page.Locator("[data-testid=ui-search-results]");
        SearchResultItems = SearchResults.Locator("li");
        AccordionHeaders = Page.Locator("[data-testid^='ui-accordion-header-']");
        AccordionContents = Page.Locator("[data-testid^='ui-accordion-content-']");
        SelectedTabs = Page.Locator("[data-testid^='ui-tab-'][aria-selected=true]");
        TabsOutput = Page.Locator("[data-testid=ui-tabs-output]");
        DataTableNameCells = Page.Locator("[data-testid^='ui-data-table-row-'] td:first-child");
        PaginationPreviousButton = Page.Locator("[data-testid=ui-pagination-prev-button]");
        PaginationNextButton = Page.Locator("[data-testid=ui-pagination-next-button]");
        PaginationOutput = Page.Locator("[data-testid=ui-pagination-output]");
        FileUploadInput = Page.Locator("[data-testid=ui-file-upload]");
        FileUploadList = Page.Locator("[data-testid=ui-file-upload-list]");
        FileUploadItems = Page.Locator("[data-testid^='ui-file-upload-item-']");
        FileUploadClearButton = Page.Locator("[data-testid=ui-file-upload-clear-button]");
        ProgressStartButton = Page.Locator("[data-testid=ui-progress-start-button]");
        ProgressBar = Page.Locator("[data-testid=ui-progress-bar]");
        ProgressValue = Page.Locator("[data-testid=ui-progress-value]");
        ModalOpenButton = Page.Locator("[data-testid=ui-modal-open-button]");
        ModalOverlay = Page.Locator("[data-testid=ui-modal-overlay]");
        ModalDialog = Page.Locator("[data-testid=ui-modal-dialog]");
        ModalCloseButton = Page.Locator("[data-testid=ui-modal-close-button]");
        TooltipTrigger = Page.Locator("[data-testid=ui-tooltip-trigger]");
        // The tooltip and its block title have no testids; scope them from the trigger's wrapper and block.
        Tooltip = Page.Locator(".tooltip-wrapper").Filter(new() { Has = TooltipTrigger }).Locator(".tooltip");
        TooltipBlockTitle = Page.Locator("section.ui-element-block").Filter(new() { Has = TooltipTrigger }).Locator("h3");
    }

    public ILocator MultiCheckbox(string option) =>
        Page.Locator($"[data-testid=ui-multi-checkbox-{Slug(option)}]");

    public ILocator Radio(string option) =>
        Page.Locator($"[data-testid=ui-radio-{Slug(option)}]");

    public ILocator Star(int rating) =>
        Page.Locator($"[data-testid=ui-star-{rating}]");

    public ILocator AccordionHeader(int index) =>
        Page.Locator($"[data-testid=ui-accordion-header-{index}]");

    public ILocator AccordionContent(int index) =>
        Page.Locator($"[data-testid=ui-accordion-content-{index}]");

    public ILocator Tab(string tabId) =>
        Page.Locator($"[data-testid=ui-tab-{tabId}]");

    public ILocator DataTableSortButton(DataTableColumn column) =>
        Page.Locator($"[data-testid=ui-data-table-sort-{column.ToString().ToLowerInvariant()}]");

    // aria-sort lives on the <th>, which has no testid; scope it from the sort button inside it.
    public ILocator DataTableHeader(DataTableColumn column) =>
        Page.Locator("th").Filter(new() { Has = DataTableSortButton(column) });

    public ILocator PaginationPage(int page) =>
        Page.Locator($"[data-testid=ui-pagination-page-{page}]");

    private static string Slug(string option) =>
        string.Join('-', option.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
