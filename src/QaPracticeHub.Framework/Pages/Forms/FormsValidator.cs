using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

public class FormsValidator : BaseValidator<FormsLocators>
{
    public FormsValidator(FormsLocators locators) : base(locators)
    {
    }

    public Task<ValidationResult> ValidateSignInSuccessAsync(string email) =>
        ValidateAlertTextAsync(Locators.SignInSuccessAlert, $"Signed in as {email}.");

    public Task<ValidationResult> ValidateSignInErrorAsync(string expectedMessage) =>
        ValidateAlertTextAsync(Locators.SignInErrorAlert, expectedMessage);

    private async Task<ValidationResult> ValidateAlertTextAsync(ILocator alert, string expectedText)
    {
        if (!await alert.IsVisibleAsync())
        {
            return new ValidationResult(false, $"Expected a sign-in alert with text '{expectedText}' but no alert was visible.");
        }

        string actualText = await ReadTextAction.GetInnerTextAsync(alert);
        bool passed = actualText == expectedText;
        return new ValidationResult(
            passed,
            $"Expected sign-in alert text '{expectedText}', but found '{actualText}'.");
    }
}
