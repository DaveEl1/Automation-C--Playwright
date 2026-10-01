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

    public Task<ValidationResult> ValidateCreateAccountSuccessAsync(string name) =>
        ValidateAlertTextAsync(Locators.CreateAccountSuccessAlert, $"Account created for {name}.");

    public Task<ValidationResult> ValidateCreateAccountErrorAsync(string expectedMessage) =>
        ValidateAlertTextAsync(Locators.CreateAccountErrorAlert, expectedMessage);

    private async Task<ValidationResult> ValidateAlertTextAsync(ILocator alert, string expectedText)
    {
        if (!await alert.IsVisibleAsync())
        {
            return new ValidationResult(false, $"Expected an alert with text '{expectedText}' but no alert was visible.");
        }

        string actualText = await ReadTextAction.GetInnerTextAsync(alert);
        bool passed = actualText == expectedText;
        return new ValidationResult(
            passed,
            $"Expected alert text '{expectedText}', but found '{actualText}'.");
    }
}
