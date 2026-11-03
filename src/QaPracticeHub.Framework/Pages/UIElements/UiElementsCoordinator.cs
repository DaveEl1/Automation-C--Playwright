using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsCoordinator : BaseCoordinator<UiElementsPage>
{
    public const string ToastMessage = "Success! Action completed.";
    public const string TooltipText = "This is a tooltip";

    // The bar advances 5% every 200 ms (~4 s in total); allow generous headroom for slow machines.
    private const float ProgressTimeoutMs = 10_000;

    private const int DefaultSliderValue = 50;
    private const int PaginationTotalPages = 7;

    private static readonly string[] ProductsByName = { "Mechanical keyboard", "Monitor arm", "Office chair", "Standing desk", "USB-C hub" };
    private static readonly string[] ProductsByPrice = { "USB-C hub", "Monitor arm", "Mechanical keyboard", "Office chair", "Standing desk" };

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

    public async Task<ValidationResult> RunToastWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateNoToastAsync(),
            async () =>
            {
                await _actor.ClickShowToastAsync();
                return await _validator.ValidateToastShownAsync(ToastMessage);
            });
    }

    public async Task<ValidationResult> RunStarRatingWorkflowAsync()
    {
        await Page.GoToAsync();

        async Task<ValidationResult> RateAndValidate(int stars)
        {
            await _actor.RateAsync(stars);
            return await _validator.ValidateStarRatingAsync(stars);
        }

        return await RunStepsAsync(
            () => _validator.ValidateStarRatingAsync(0),
            () => RateAndValidate(4),
            () => RateAndValidate(1));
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

    public async Task<ValidationResult> RunAccordionWorkflowAsync(int itemIndex, string expectedContent)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateAccordionOpenItemAsync(0),
            async () =>
            {
                await _actor.ClickAccordionHeaderAsync(itemIndex);
                return await _validator.ValidateAccordionOpenItemAsync(itemIndex, expectedContent);
            },
            async () =>
            {
                await _actor.ClickAccordionHeaderAsync(itemIndex);
                return await _validator.ValidateAccordionOpenItemAsync(null);
            });
    }

    public async Task<ValidationResult> RunTabWorkflowAsync(string tabId, string expectedContent)
    {
        await Page.GoToAsync();
        await _actor.OpenTabAsync(tabId);
        return await _validator.ValidateActiveTabAsync(tabId, expectedContent);
    }

    public async Task<ValidationResult> RunDataTableSortWorkflowAsync()
    {
        await Page.GoToAsync();

        async Task<ValidationResult> SortAndValidate(DataTableColumn column, bool ascending, string[] ascendingOrder)
        {
            await _actor.SortDataTableAsync(column);
            return await _validator.ValidateDataTableSortAsync(column, ascending, ascending ? ascendingOrder : ascendingOrder.Reverse().ToArray());
        }

        return await RunStepsAsync(
            () => _validator.ValidateDataTableSortAsync(DataTableColumn.Name, ascending: true, ProductsByName),
            () => SortAndValidate(DataTableColumn.Price, ascending: true, ProductsByPrice),
            () => SortAndValidate(DataTableColumn.Price, ascending: false, ProductsByPrice),
            () => SortAndValidate(DataTableColumn.Name, ascending: true, ProductsByName));
    }

    public async Task<ValidationResult> RunPaginationWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidatePaginationAsync(1, PaginationTotalPages),
            async () =>
            {
                await _actor.GoToNextPageAsync();
                return await _validator.ValidatePaginationAsync(2, PaginationTotalPages);
            },
            async () =>
            {
                await _actor.GoToPageAsync(PaginationTotalPages);
                return await _validator.ValidatePaginationAsync(PaginationTotalPages, PaginationTotalPages);
            },
            async () =>
            {
                await _actor.GoToPreviousPageAsync();
                return await _validator.ValidatePaginationAsync(PaginationTotalPages - 1, PaginationTotalPages);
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

    public async Task<ValidationResult> RunProgressBarWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProgressNotStartedAsync(),
            async () =>
            {
                await _actor.StartProgressAsync();
                return await _validator.ValidateProgressRunningAsync();
            },
            async () =>
            {
                await _actor.WaitForProgressToFinishAsync(ProgressTimeoutMs);
                return await _validator.ValidateProgressCompleteAsync();
            });
    }

    public async Task<ValidationResult> RunModalWorkflowAsync(ModalCloseMethod closeMethod)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateModalOpenAsync(false),
            async () =>
            {
                await _actor.OpenModalAsync();
                return await _validator.ValidateModalOpenAsync(true);
            },
            async () =>
            {
                await _actor.CloseModalAsync(closeMethod);
                return await _validator.ValidateModalOpenAsync(false);
            });
    }

    public async Task<ValidationResult> RunTooltipHoverWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateTooltipHiddenAsync(),
            async () =>
            {
                await _actor.HoverTooltipTriggerAsync();
                return await _validator.ValidateTooltipShownAsync(TooltipText);
            },
            async () =>
            {
                await _actor.MoveAwayFromTooltipTriggerAsync();
                return await _validator.ValidateTooltipHiddenAsync();
            });
    }

    public async Task<ValidationResult> RunTooltipFocusWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateTooltipHiddenAsync(),
            async () =>
            {
                await _actor.FocusTooltipTriggerAsync();
                return await _validator.ValidateTooltipShownAsync(TooltipText);
            },
            async () =>
            {
                await _actor.BlurTooltipTriggerAsync();
                return await _validator.ValidateTooltipHiddenAsync();
            });
    }
}
