using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Basic elements: text field, text area, click counter, checkboxes, radio group and dropdowns.
public partial class UiElementsActor
{
    public Task PopulateTextFieldAsync(string text) => TypeTextAction.TypeAsync(Locators.TextFieldInput, text);

    public Task PopulateTextAreaAsync(string text) => TypeTextAction.TypeAsync(Locators.TextAreaInput, text);

    public Task ClickCounterButtonAsync() => ClickAction.ClickAsync(Locators.CounterButton);

    public Task CheckSingleCheckboxAsync() => ToggleAction.CheckAsync(Locators.SingleCheckbox);

    public Task UncheckSingleCheckboxAsync() => ToggleAction.UncheckAsync(Locators.SingleCheckbox);

    public Task CheckMultiCheckboxAsync(string option) => ToggleAction.CheckAsync(Locators.MultiCheckbox(option));

    public Task UncheckMultiCheckboxAsync(string option) => ToggleAction.UncheckAsync(Locators.MultiCheckbox(option));

    public Task SelectRadioAsync(string option) => ToggleAction.CheckAsync(Locators.Radio(option));

    public Task SelectSingleDropdownAsync(string value) => SelectAction.SelectOptionAsync(Locators.SingleDropdown, value);

    public Task SelectMultiSelectOptionsAsync(IEnumerable<string> options) =>
        SelectAction.SelectOptionsAsync(Locators.MultiSelectDropdown, options);
}
