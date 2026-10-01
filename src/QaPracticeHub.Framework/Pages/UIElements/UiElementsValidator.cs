using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsValidator : BaseValidator<UiElementsLocators>
{
    public UiElementsValidator(UiElementsLocators locators) : base(locators)
    {
    }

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

    public Task<ValidationResult> ValidateMultiCheckboxesOutputAsync(IEnumerable<string> selectedOptions)
    {
        string expected = selectedOptions.Any()
            ? $"Selected: {string.Join(", ", selectedOptions)}"
            : "Nothing selected";
        return ValidateOutputEqualsAsync(Locators.MultiCheckboxesOutput, expected);
    }

    public Task<ValidationResult> ValidateRadioGroupOutputAsync(string selectedOption) =>
        ValidateOutputEqualsAsync(Locators.RadioGroupOutput, $"Selected: {selectedOption}");

    private async Task<ValidationResult> ValidateOutputEqualsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(NormalizeOutput(actual) == expected, $"Expected '{expected}' but found '{actual}'.");
    }

    private static string NormalizeOutput(string text)
    {
        const string prefix = "Output:";
        if (text.StartsWith(prefix, StringComparison.Ordinal))
        {
            text = text.Substring(prefix.Length).TrimStart();
        }
        return text;
    }

    private async Task<ValidationResult> ValidateOutputContainsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(actual.Contains(expected), actual);
    }
}
