using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

public class FormsLocators : BaseLocators
{
    public ILocator SignInSection { get; }
    public ILocator LoginEmailInput { get; }
    public ILocator LoginPasswordInput { get; }
    public ILocator SignInButton { get; }
    public ILocator SignInSuccessAlert { get; }
    public ILocator SignInErrorAlert { get; }

    public ILocator CreateAccountSection { get; }
    public ILocator RegNameInput { get; }
    public ILocator RegEmailInput { get; }
    public ILocator RegPasswordInput { get; }
    public ILocator RegConfirmInput { get; }
    public ILocator CreateAccountButton { get; }
    public ILocator CreateAccountSuccessAlert { get; }
    public ILocator CreateAccountErrorAlert { get; }

    public FormsLocators(IPage page) : base(page)
    {
        SignInSection = Page.Locator("section.ui-element-block:has(h3:text-is('Sign in'))");
        LoginEmailInput = SignInSection.Locator("#login-email");
        LoginPasswordInput = SignInSection.Locator("#login-password");
        SignInButton = SignInSection.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
        SignInSuccessAlert = SignInSection.Locator(".output-box.success");
        SignInErrorAlert = SignInSection.Locator(".output-box.error");

        CreateAccountSection = Page.Locator("section.ui-element-block:has(h3:text-is('Create an account'))");
        RegNameInput = CreateAccountSection.Locator("#reg-name");
        RegEmailInput = CreateAccountSection.Locator("#reg-email");
        RegPasswordInput = CreateAccountSection.Locator("#reg-password");
        RegConfirmInput = CreateAccountSection.Locator("#reg-confirm");
        CreateAccountButton = CreateAccountSection.GetByRole(AriaRole.Button, new() { Name = "Create account" });
        CreateAccountSuccessAlert = CreateAccountSection.Locator(".output-box.success");
        CreateAccountErrorAlert = CreateAccountSection.Locator(".output-box.error");
    }
}
