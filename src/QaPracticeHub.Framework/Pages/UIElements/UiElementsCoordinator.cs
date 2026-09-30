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

    public async Task<ValidationResult> RunCounterWorkflowAsync(int clicks)
    {
        await Page.GoToAsync();
        for (int i = 0; i < clicks; i++)
        {
            await _actor.ClickCounterButtonAsync();
        }
        return await _validator.ValidateCounterOutputAsync(clicks);
    }

    public async Task<ValidationResult> RunSingleCheckboxWorkflowAsync()
    {
        await Page.GoToAsync();
        await _actor.CheckSingleCheckboxAsync();
        ValidationResult checkedResult = await _validator.ValidateCheckboxStatusAsync(true);
        if (!checkedResult.Passed)
        {
            return checkedResult;
        }
        await _actor.UncheckSingleCheckboxAsync();
        return await _validator.ValidateCheckboxStatusAsync(false);
    }
}
