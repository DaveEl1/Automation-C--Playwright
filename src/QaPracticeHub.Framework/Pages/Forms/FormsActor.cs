using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

public class FormsActor : BaseActor<FormsLocators>
{
    public FormsActor(FormsLocators locators) : base(locators)
    {
    }

    public async Task PopulateCredentialsAsync(string email, string password)
    {
        await TypeTextAction.TypeAsync(Locators.LoginEmailInput, email);
        await TypeTextAction.TypeAsync(Locators.LoginPasswordInput, password);
    }

    public Task SubmitSignInAsync() => ClickAction.ClickAsync(Locators.SignInButton);

    public async Task PopulateRegistrationAsync(string name, string email, string password, string confirm)
    {
        await TypeTextAction.TypeAsync(Locators.RegNameInput, name);
        await TypeTextAction.TypeAsync(Locators.RegEmailInput, email);
        await TypeTextAction.TypeAsync(Locators.RegPasswordInput, password);
        await TypeTextAction.TypeAsync(Locators.RegConfirmInput, confirm);
    }

    public Task SubmitCreateAccountAsync() => ClickAction.ClickAsync(Locators.CreateAccountButton);
}
