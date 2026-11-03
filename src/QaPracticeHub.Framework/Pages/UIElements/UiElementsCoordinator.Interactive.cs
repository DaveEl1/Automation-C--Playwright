using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Interactive elements: toggle switch, slider, date input, file upload, search input and password input.
public partial class UiElementsCoordinator
{
    private const int DefaultSliderValue = 50;

    public async Task<ValidationResult> RunToggleSwitchWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateToggleSwitchOutputAsync(false),
            async () =>
            {
                await _actor.TurnToggleSwitchOnAsync();
                return await _validator.ValidateToggleSwitchOutputAsync(true);
            },
            async () =>
            {
                await _actor.TurnToggleSwitchOffAsync();
                return await _validator.ValidateToggleSwitchOutputAsync(false);
            });
    }

    public async Task<ValidationResult> RunSliderWorkflowAsync(int value)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateSliderOutputAsync(DefaultSliderValue),
            async () =>
            {
                await _actor.SetSliderAsync(value);
                return await _validator.ValidateSliderOutputAsync(value);
            });
    }

    public async Task<ValidationResult> RunDateInputWorkflowAsync(DateOnly date)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateDateOutputAsync(null),
            async () =>
            {
                await _actor.SetDateAsync(date);
                return await _validator.ValidateDateOutputAsync(date);
            },
            async () =>
            {
                await _actor.ClearDateAsync();
                return await _validator.ValidateDateOutputAsync(null);
            });
    }

    public async Task<ValidationResult> RunFileUploadWorkflowAsync(IReadOnlyList<string> filePaths)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateUploadedFilesAsync(Array.Empty<string>()),
            async () =>
            {
                await _actor.UploadFilesAsync(filePaths);
                return await _validator.ValidateUploadedFilesAsync(filePaths);
            },
            async () =>
            {
                await _actor.ClearUploadedFilesAsync();
                return await _validator.ValidateUploadedFilesAsync(Array.Empty<string>());
            });
    }

    public async Task<ValidationResult> RunSearchWorkflowAsync(string query, IReadOnlyList<string> expectedResults)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateSearchResultsAsync(Array.Empty<string>()),
            async () =>
            {
                await _actor.SearchAsync(query);
                return await _validator.ValidateSearchResultsAsync(expectedResults);
            },
            async () =>
            {
                await _actor.SearchAsync(string.Empty);
                return await _validator.ValidateSearchResultsAsync(Array.Empty<string>());
            });
    }

    public async Task<ValidationResult> RunPasswordVisibilityWorkflowAsync(string password)
    {
        await Page.GoToAsync();

        async Task<ValidationResult> ToggleAndValidate(bool expectVisible)
        {
            await _actor.TogglePasswordVisibilityAsync();
            return await _validator.ValidatePasswordFieldAsync(password, expectVisible);
        }

        return await RunStepsAsync(
            async () =>
            {
                await _actor.PopulatePasswordAsync(password);
                return await _validator.ValidatePasswordFieldAsync(password, isVisible: false);
            },
            () => ToggleAndValidate(expectVisible: true),
            () => ToggleAndValidate(expectVisible: false));
    }
}
