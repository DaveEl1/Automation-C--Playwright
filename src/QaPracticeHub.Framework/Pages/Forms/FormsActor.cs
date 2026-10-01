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
}
