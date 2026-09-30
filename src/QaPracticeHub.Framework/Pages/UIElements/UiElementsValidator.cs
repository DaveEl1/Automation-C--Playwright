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

    private async Task<ValidationResult> ValidateOutputEqualsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(actual == expected, $"Expected '{expected}' but found '{actual}'.");
    }

    private async Task<ValidationResult> ValidateOutputContainsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(actual.Contains(expected), actual);
    }
}
