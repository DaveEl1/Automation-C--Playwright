using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsValidator : BaseValidator<UiElementsLocators>
{
    public UiElementsValidator(UiElementsLocators locators) : base(locators)
    {
    }

    public async Task<ValidationResult> ValidateOutputContainsAsync(string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(Locators.TextFieldOutput);
        return new ValidationResult(actual.Contains(expected), actual);
    }
}
