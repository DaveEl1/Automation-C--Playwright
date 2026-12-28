using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// One partial file per page group (Authentication, DataEntry, Transactions, Preferences); helpers shared across groups live here.
public partial class FormsValidator : BaseValidator<FormsLocators>
{
    public FormsValidator(FormsLocators locators) : base(locators)
    {
    }

    private Task<ValidationResult> ValidateSuccessAsync(ILocator formSection, string expectedMessage) =>
        ValidateAlertTextAsync(Locators.SuccessAlert(formSection), expectedMessage);

    private Task<ValidationResult> ValidateErrorAsync(ILocator formSection, string expectedMessage) =>
        ValidateAlertTextAsync(Locators.ErrorAlert(formSection), expectedMessage);

    private static async Task<ValidationResult> ValidateAlertTextAsync(ILocator alert, string expectedText)
    {
        if (!await VisibilityAction.IsVisibleAsync(alert))
        {
            return new ValidationResult(false, $"Expected an alert with text '{expectedText}' but no alert was visible.");
        }

        string actualText = await ReadTextAction.GetInnerTextAsync(alert);
        return new ValidationResult(actualText == expectedText, $"Expected alert text '{expectedText}', but found '{actualText}'.");
    }
}
