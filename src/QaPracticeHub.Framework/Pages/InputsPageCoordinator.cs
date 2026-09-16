using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Inputs;

namespace QaPracticeHub.Framework.Pages;

public class InputsPageCoordinator : BaseCoordinator<InputsPage>
{
    public InputsActor Actor { get; }

    public InputsValidator Validator { get; }

    public InputsPageCoordinator(InputsPage page) : base(page)
    {
        Actor = new InputsActor(Page.Locators);
        Validator = new InputsValidator(Page.Locators);
    }

    public async Task OpenAsync()
    {
        await Page.GoToAsync();
        await Validator.EnsureSectionVisibleAsync();
    }

    public async Task EnterDetailsAsync(string name, string email)
    {
        await Actor.EnterTextAsync(name);
        await Actor.EnterEmailAsync(email);
    }
}
