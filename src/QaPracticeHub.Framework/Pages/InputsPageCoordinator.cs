using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages;

public class InputsPageCoordinator : BaseCoordinator<InputsPage>
{
    public InputsPageActor Actor { get; }

    public InputsPageValidator Validator { get; }

    public InputsPageCoordinator(InputsPage page) : base(page)
    {
        Actor = new InputsPageActor(Page.Locators);
        Validator = new InputsPageValidator(Page.Locators);
    }

    public async Task OpenAsync()
    {
        await Page.GoToAsync();
        await Validator.EnsureSectionVisibleAsync();
    }

    public async Task EnterDetailsAsync(string name, string email)
    {
        await Actor.TypeNameAsync(name);
        await Actor.TypeEmailAsync(email);
    }
}
