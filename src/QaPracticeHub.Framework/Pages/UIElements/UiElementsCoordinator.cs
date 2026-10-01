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

    public async Task<ValidationResult> RunMultiCheckboxWorkflowAsync()
    {
        await Page.GoToAsync();

        ValidationResult result = await _validator.ValidateMultiCheckboxesOutputAsync(Array.Empty<string>());
        if (!result.Passed)
        {
            return result;
        }

        await _actor.CheckMultiCheckboxAsync("Email");
        await _actor.CheckMultiCheckboxAsync("SMS");
        result = await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email", "SMS" });
        if (!result.Passed)
        {
            return result;
        }

        await _actor.UncheckMultiCheckboxAsync("SMS");
        result = await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email" });
        if (!result.Passed)
        {
            return result;
        }

        await _actor.CheckMultiCheckboxAsync("Push notifications");
        result = await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email", "Push notifications" });
        if (!result.Passed)
        {
            return result;
        }

        await _actor.UncheckMultiCheckboxAsync("Email");
        await _actor.UncheckMultiCheckboxAsync("Push notifications");
        return await _validator.ValidateMultiCheckboxesOutputAsync(Array.Empty<string>());
    }

    public async Task<ValidationResult> RunRadioGroupWorkflowAsync()
    {
        await Page.GoToAsync();

        ValidationResult result = await _validator.ValidateRadioGroupOutputAsync("Monthly");
        if (!result.Passed)
        {
            return result;
        }

        await _actor.SelectRadioAsync("Quarterly");
        result = await _validator.ValidateRadioGroupOutputAsync("Quarterly");
        if (!result.Passed)
        {
            return result;
        }

        await _actor.SelectRadioAsync("Annual");
        result = await _validator.ValidateRadioGroupOutputAsync("Annual");
        if (!result.Passed)
        {
            return result;
        }

        await _actor.SelectRadioAsync("Monthly");
        return await _validator.ValidateRadioGroupOutputAsync("Monthly");
    }
}
