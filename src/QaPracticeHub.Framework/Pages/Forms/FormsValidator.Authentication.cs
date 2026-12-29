using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Authentication: sign in and create account.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidateSignInSuccessAsync(string email) =>
        ValidateSuccessAsync(Locators.SignInResult, $"Signed in as {email}.");

    public Task<ValidationResult> ValidateSignInErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SignInResult, expectedMessage);

    public Task<ValidationResult> ValidateCreateAccountSuccessAsync(string name) =>
        ValidateSuccessAsync(Locators.CreateAccountResult, $"Account created for {name}.");

    public Task<ValidationResult> ValidateCreateAccountErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.CreateAccountResult, expectedMessage);
}
