using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// Authentication: sign in and create account.
public partial class FormsActor
{
    public async Task PopulateCredentialsAsync(string email, string password)
    {
        await TypeTextAction.TypeAsync(Locators.LoginEmailInput, email);
        await TypeTextAction.TypeAsync(Locators.LoginPasswordInput, password);
    }

    public Task SubmitSignInAsync() => ClickAction.ClickAsync(Locators.SignInButton);

    public async Task PopulateRegistrationAsync(RegistrationDetails registration)
    {
        await TypeTextAction.TypeAsync(Locators.RegNameInput, registration.Name);
        await TypeTextAction.TypeAsync(Locators.RegEmailInput, registration.Email);
        await TypeTextAction.TypeAsync(Locators.RegPasswordInput, registration.Password);
        await TypeTextAction.TypeAsync(Locators.RegConfirmInput, registration.ConfirmPassword);
    }

    public Task SubmitCreateAccountAsync() => ClickAction.ClickAsync(Locators.CreateAccountButton);
}
