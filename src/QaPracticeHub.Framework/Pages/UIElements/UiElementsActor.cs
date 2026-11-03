using System.Globalization;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsActor : BaseActor<UiElementsLocators>
{
    public UiElementsActor(UiElementsLocators locators) : base(locators)
    {
    }

    public Task PopulateTextFieldAsync(string text) => TypeTextAction.TypeAsync(Locators.TextFieldInput, text);

    public Task PopulateTextAreaAsync(string text) => TypeTextAction.TypeAsync(Locators.TextAreaInput, text);

    public Task ClickCounterButtonAsync() => ClickAction.ClickAsync(Locators.CounterButton);

    public Task CheckSingleCheckboxAsync() => ToggleAction.CheckAsync(Locators.SingleCheckbox);

    public Task UncheckSingleCheckboxAsync() => ToggleAction.UncheckAsync(Locators.SingleCheckbox);

    public Task CheckMultiCheckboxAsync(string option) => ToggleAction.CheckAsync(Locators.MultiCheckbox(option));

    public Task UncheckMultiCheckboxAsync(string option) => ToggleAction.UncheckAsync(Locators.MultiCheckbox(option));

    public Task SelectRadioAsync(string option) => ToggleAction.CheckAsync(Locators.Radio(option));

    public Task SelectSingleDropdownAsync(string value) => SelectAction.SelectOptionAsync(Locators.SingleDropdown, value);

    public Task TurnToggleSwitchOnAsync() => ToggleAction.CheckAsync(Locators.ToggleSwitch);

    public Task TurnToggleSwitchOffAsync() => ToggleAction.UncheckAsync(Locators.ToggleSwitch);

    // Playwright's fill accepts range and date inputs, so these reuse the text action.
    public Task SetSliderAsync(int value) =>
        TypeTextAction.TypeAsync(Locators.Slider, value.ToString(CultureInfo.InvariantCulture));

    public Task SetDateAsync(DateOnly date) =>
        TypeTextAction.TypeAsync(Locators.DateInput, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

    public Task ClearDateAsync() => TypeTextAction.TypeAsync(Locators.DateInput, string.Empty);

    public Task ClickShowToastAsync() => ClickAction.ClickAsync(Locators.ToastButton);

    public Task RateAsync(int stars) => ClickAction.ClickAsync(Locators.Star(stars));

    public Task SelectMultiSelectOptionsAsync(IEnumerable<string> options) =>
        SelectAction.SelectOptionsAsync(Locators.MultiSelectDropdown, options);

    public Task PopulatePasswordAsync(string password) => TypeTextAction.TypeAsync(Locators.PasswordInput, password);

    public Task TogglePasswordVisibilityAsync() => ClickAction.ClickAsync(Locators.PasswordVisibilityToggle);

    public Task SearchAsync(string query) => TypeTextAction.TypeAsync(Locators.SearchInput, query);

    public Task ClickAccordionHeaderAsync(int index) => ClickAction.ClickAsync(Locators.AccordionHeader(index));

    public Task OpenTabAsync(string tabId) => ClickAction.ClickAsync(Locators.Tab(tabId));

    public Task SortDataTableAsync(DataTableColumn column) => ClickAction.ClickAsync(Locators.DataTableSortButton(column));

    public Task GoToNextPageAsync() => ClickAction.ClickAsync(Locators.PaginationNextButton);

    public Task GoToPreviousPageAsync() => ClickAction.ClickAsync(Locators.PaginationPreviousButton);

    public Task GoToPageAsync(int page) => ClickAction.ClickAsync(Locators.PaginationPage(page));

    public Task UploadFilesAsync(IEnumerable<string> filePaths) => UploadFilesAction.UploadAsync(Locators.FileUploadInput, filePaths);

    public Task ClearUploadedFilesAsync() => ClickAction.ClickAsync(Locators.FileUploadClearButton);

    public Task StartProgressAsync() => ClickAction.ClickAsync(Locators.ProgressStartButton);

    public Task WaitForProgressToFinishAsync(float timeoutMs) => WaitAction.WaitForTextAsync(Locators.ProgressValue, "100%", timeoutMs);

    public Task OpenModalAsync() => ClickAction.ClickAsync(Locators.ModalOpenButton);

    public Task CloseModalAsync(ModalCloseMethod method) => method switch
    {
        ModalCloseMethod.CloseButton => ClickAction.ClickAsync(Locators.ModalCloseButton),
        // The app listens for Escape on window, so the key can be pressed from inside the dialog.
        ModalCloseMethod.EscapeKey => PressKeyAction.PressAsync(Locators.ModalDialog, "Escape"),
        // The overlay covers the viewport; its top-left corner is outside the centred dialog.
        ModalCloseMethod.OverlayClick => ClickAction.ClickAtAsync(Locators.ModalOverlay, 5, 5),
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null),
    };

    public Task HoverTooltipTriggerAsync() => HoverAction.HoverAsync(Locators.TooltipTrigger);

    public Task MoveAwayFromTooltipTriggerAsync() => HoverAction.HoverAsync(Locators.TooltipBlockTitle);

    public Task FocusTooltipTriggerAsync() => FocusAction.FocusAsync(Locators.TooltipTrigger);

    public Task BlurTooltipTriggerAsync() => FocusAction.BlurAsync(Locators.TooltipTrigger);
}
