using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.Forms;

// Authentication: sign in and create account.
public partial class FormsLocators
{
    public ILocator SignInSection => FormSection("Sign in");
    public ILocator LoginEmailInput => SignInSection.Locator("#login-email");
    public ILocator LoginPasswordInput => SignInSection.Locator("#login-password");
    public ILocator SignInButton => SignInSection.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    public ILocator SignInResult => SignInSection.GetByTestId("login-result");

    public ILocator CreateAccountSection => FormSection("Create an account");
    public ILocator RegNameInput => CreateAccountSection.Locator("#reg-name");
    public ILocator RegEmailInput => CreateAccountSection.Locator("#reg-email");
    public ILocator RegPasswordInput => CreateAccountSection.Locator("#reg-password");
    public ILocator RegConfirmInput => CreateAccountSection.Locator("#reg-confirm");
    public ILocator CreateAccountButton => CreateAccountSection.GetByRole(AriaRole.Button, new() { Name = "Create account" });
    public ILocator CreateAccountResult => CreateAccountSection.GetByTestId("registration-result");
}
