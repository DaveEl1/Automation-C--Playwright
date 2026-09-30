using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsCoordinator : BaseCoordinator<UiElementsPage>
{
    private readonly UiElementsActor _actor;
    private readonly UiElementsValidator _validator;

    public UiElementsCoordinator(UiElementsPage page) : base(page)
    {
        _actor = new UiElementsActor(page.Locators);
        _validator = new UiElementsValidator(page.Locators);
    }

    public async Task<ValidationResult> RunTextFieldWorkflowAsync(string text)
    {
        await Page.GoToAsync();
        await _actor.PopulateTextFieldAsync(text);
        return await _validator.ValidateTextFieldOutputContainsAsync(text);
    }

    public async Task<ValidationResult> RunTextAreaWorkflowAsync(string text)
    {
        await Page.GoToAsync();
        await _actor.PopulateTextAreaAsync(text);
        return await _validator.ValidateTextAreaCharacterCountAsync(text);
    }
}
