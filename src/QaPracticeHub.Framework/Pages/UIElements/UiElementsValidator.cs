using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// One partial file per page group (Basic, Interactive, Complex, Advanced); helpers shared across groups live here.
public partial class UiElementsValidator : BaseValidator<UiElementsLocators>
{
    public UiElementsValidator(UiElementsLocators locators) : base(locators)
    {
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
