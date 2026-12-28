using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Authentication: sign in and create account.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidateSignInSuccessAsync(string email) =>
        ValidateSuccessAsync(Locators.SignInSection, $"Signed in as {email}.");

    public Task<ValidationResult> ValidateSignInErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SignInSection, expectedMessage);

    public Task<ValidationResult> ValidateCreateAccountSuccessAsync(string name) =>
        ValidateSuccessAsync(Locators.CreateAccountSection, $"Account created for {name}.");

    public Task<ValidationResult> ValidateCreateAccountErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.CreateAccountSection, expectedMessage);
}
