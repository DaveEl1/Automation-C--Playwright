using System.Globalization;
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

    public Task<ValidationResult> ValidateSingleDropdownOutputAsync(string? selectedValue) =>
        ValidateOutputEqualsAsync(Locators.SingleDropdownOutput, selectedValue ?? "No option selected");

    public Task<ValidationResult> ValidateToggleSwitchOutputAsync(bool isOn) =>
        ValidateOutputEqualsAsync(Locators.ToggleSwitchOutput, isOn ? "On" : "Off");

    public Task<ValidationResult> ValidateSliderOutputAsync(int value) =>
        ValidateOutputEqualsAsync(Locators.SliderOutput, $"Value: {value}");

    public Task<ValidationResult> ValidateDateOutputAsync(DateOnly? date) =>
        ValidateOutputEqualsAsync(
            Locators.DateOutput,
            date is { } selected
                ? $"Selected date: {selected.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}"
                : "No date selected");

    public async Task<ValidationResult> ValidateToastShownAsync(string message)
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, message);
        if (!output.Passed)
        {
            return output;
        }
        string toastText = await ReadTextAction.GetInnerTextAsync(Locators.Toast);
        return new ValidationResult(toastText == message, $"Expected toast '{message}' but found '{toastText}'.");
    }

    public async Task<ValidationResult> ValidateNoToastAsync()
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, "No toast shown");
        if (!output.Passed)
        {
            return output;
        }
        int toasts = await CountAction.CountAsync(Locators.Toast);
        return new ValidationResult(toasts == 0, $"Expected no toast but found {toasts}.");
    }

    public async Task<ValidationResult> ValidateStarRatingAsync(int rating)
    {
        string expected = rating switch
        {
            0 => "No rating",
            1 => "1 star",
            _ => $"{rating} stars",
        };
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.StarRatingOutput, expected);
        if (!output.Passed)
        {
            return output;
        }
        int highlighted = await CountAction.CountAsync(Locators.ActiveStars);
        return new ValidationResult(highlighted == rating, $"Expected {rating} highlighted stars but found {highlighted}.");
    }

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
