using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Advanced elements: progress bar, toast notification, modal dialog, tooltip and star rating.
public partial class UiElementsCoordinator
{
    public const string ToastMessage = "Success! Action completed.";
    public const string TooltipText = "This is a tooltip";

    // The bar advances 5% every 200 ms (~4 s in total); allow generous headroom for slow machines.
    private const float ProgressTimeoutMs = 10_000;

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
}
