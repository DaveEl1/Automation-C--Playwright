using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Basic elements: text field, text area, click counter, checkboxes, radio group and dropdowns.
public partial class UiElementsCoordinator
{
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
        return await RunStepsAsync(
            async () =>
            {
                await _actor.CheckSingleCheckboxAsync();
                return await _validator.ValidateCheckboxStatusAsync(true);
            },
            async () =>
            {
                await _actor.UncheckSingleCheckboxAsync();
                return await _validator.ValidateCheckboxStatusAsync(false);
            });
    }

    public async Task<ValidationResult> RunMultiCheckboxWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateMultiCheckboxesOutputAsync(Array.Empty<string>()),
            async () =>
            {
                await _actor.CheckMultiCheckboxAsync("Email");
                await _actor.CheckMultiCheckboxAsync("SMS");
                return await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email", "SMS" });
            },
            async () =>
            {
                await _actor.UncheckMultiCheckboxAsync("SMS");
                return await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email" });
            },
            async () =>
            {
                await _actor.CheckMultiCheckboxAsync("Push notifications");
                return await _validator.ValidateMultiCheckboxesOutputAsync(new[] { "Email", "Push notifications" });
            },
            async () =>
            {
                await _actor.UncheckMultiCheckboxAsync("Email");
                await _actor.UncheckMultiCheckboxAsync("Push notifications");
                return await _validator.ValidateMultiCheckboxesOutputAsync(Array.Empty<string>());
            });
    }

    public async Task<ValidationResult> RunRadioGroupWorkflowAsync()
    {
        await Page.GoToAsync();

        async Task<ValidationResult> SelectAndValidate(string option)
        {
            await _actor.SelectRadioAsync(option);
            return await _validator.ValidateRadioGroupOutputAsync(option);
        }

        return await RunStepsAsync(
            () => _validator.ValidateRadioGroupOutputAsync("Monthly"),
            () => SelectAndValidate("Quarterly"),
            () => SelectAndValidate("Annual"),
            () => SelectAndValidate("Monthly"));
    }

    public async Task<ValidationResult> RunSingleDropdownWorkflowAsync(string country)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateSingleDropdownOutputAsync(null),
            async () =>
            {
                await _actor.SelectSingleDropdownAsync(country);
                return await _validator.ValidateSingleDropdownOutputAsync(country);
            },
            async () =>
            {
                // The placeholder option has an empty value and resets the selection.
                await _actor.SelectSingleDropdownAsync(string.Empty);
                return await _validator.ValidateSingleDropdownOutputAsync(null);
            });
    }

    public async Task<ValidationResult> RunMultiSelectWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateMultiSelectOutputAsync(Array.Empty<string>()),
            async () =>
            {
                await _actor.SelectMultiSelectOptionsAsync(new[] { "Engineering", "Sales" });
                return await _validator.ValidateMultiSelectOutputAsync(new[] { "Engineering", "Sales" });
            },
            async () =>
            {
                // The output follows option order, not the order the options were picked in.
                await _actor.SelectMultiSelectOptionsAsync(new[] { "Support", "Accounting" });
                return await _validator.ValidateMultiSelectOutputAsync(new[] { "Accounting", "Support" });
            },
            async () =>
            {
                await _actor.SelectMultiSelectOptionsAsync(Array.Empty<string>());
                return await _validator.ValidateMultiSelectOutputAsync(Array.Empty<string>());
            });
    }
}
