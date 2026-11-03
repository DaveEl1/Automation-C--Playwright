using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Basic elements: text field, text area, click counter, checkboxes, radio group and dropdowns.
public partial class UiElementsValidator
{
    public Task<ValidationResult> ValidateTextFieldOutputContainsAsync(string expected) =>
        ValidateOutputContainsAsync(Locators.TextFieldOutput, expected);

    public Task<ValidationResult> ValidateTextAreaCharacterCountAsync(string enteredText) =>
        ValidateOutputEqualsAsync(Locators.TextAreaOutput, $"{enteredText.Length} characters");

    public Task<ValidationResult> ValidateCounterOutputAsync(int clicks)
    {
        string expected = clicks == 1 ? "Clicked 1 time" : $"Clicked {clicks} times";
        return ValidateOutputEqualsAsync(Locators.CounterOutput, expected);
    }

    public Task<ValidationResult> ValidateCheckboxStatusAsync(bool isChecked) =>
        ValidateOutputEqualsAsync(Locators.SingleCheckboxOutput, isChecked ? "Checked" : "Unchecked");

    public Task<ValidationResult> ValidateMultiCheckboxesOutputAsync(IEnumerable<string> selectedOptions) =>
        ValidateOutputEqualsAsync(Locators.MultiCheckboxesOutput, SelectionSummary(selectedOptions));

    public Task<ValidationResult> ValidateRadioGroupOutputAsync(string selectedOption) =>
        ValidateOutputEqualsAsync(Locators.RadioGroupOutput, $"Selected: {selectedOption}");

    public Task<ValidationResult> ValidateSingleDropdownOutputAsync(string? selectedValue) =>
        ValidateOutputEqualsAsync(Locators.SingleDropdownOutput, selectedValue ?? "No option selected");

    public Task<ValidationResult> ValidateMultiSelectOutputAsync(IEnumerable<string> selectedOptions) =>
        ValidateOutputEqualsAsync(Locators.MultiSelectDropdownOutput, SelectionSummary(selectedOptions));

    private static string SelectionSummary(IEnumerable<string> selectedOptions) =>
        selectedOptions.Any() ? $"Selected: {string.Join(", ", selectedOptions)}" : "Nothing selected";
}
