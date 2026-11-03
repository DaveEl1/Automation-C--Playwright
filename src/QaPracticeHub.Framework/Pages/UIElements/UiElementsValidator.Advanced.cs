using System.Globalization;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Advanced elements: progress bar, toast notification, modal dialog, tooltip and star rating.
public partial class UiElementsValidator
{
    public Task<ValidationResult> ValidateProgressNotStartedAsync() => ValidateProgressAtRestAsync(0, "Start");

    public Task<ValidationResult> ValidateProgressCompleteAsync() => ValidateProgressAtRestAsync(100, "Restart");

    public async Task<ValidationResult> ValidateProgressRunningAsync()
    {
        string? valueNow = await GetAttributeAction.GetAttributeAsync(Locators.ProgressBar, "aria-valuenow");
        bool inProgress = int.TryParse(valueNow, NumberStyles.Integer, CultureInfo.InvariantCulture, out int percent) && percent is > 0 and < 100;
        return FirstFailure(
            new ValidationResult(inProgress, $"Expected progress between 0 and 100 but found '{valueNow}'."),
            Compare("progress button enabled", await EnabledAction.IsEnabledAsync(Locators.ProgressStartButton), false));
    }

    public async Task<ValidationResult> ValidateToastShownAsync(string message)
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, message);
        if (!output.Passed)
        {
            return output;
        }
        string toastText = await ReadTextAction.GetInnerTextAsync(Locators.Toast);
        return new ValidationResult(toastText == message, $"Expected toast '{message}' but found '{toastText}'.");
    }

    public async Task<ValidationResult> ValidateNoToastAsync()
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, "No toast shown");
        if (!output.Passed)
        {
            return output;
        }
        int toasts = await CountAction.CountAsync(Locators.Toast);
        return new ValidationResult(toasts == 0, $"Expected no toast but found {toasts}.");
    }

    public async Task<ValidationResult> ValidateModalOpenAsync(bool isOpen) =>
        FirstFailure(
            await ValidateVisibilityAsync("modal dialog", Locators.ModalDialog, isOpen),
            await ValidateVisibilityAsync("modal overlay", Locators.ModalOverlay, isOpen));

    public async Task<ValidationResult> ValidateTooltipShownAsync(string expectedText)
    {
        ValidationResult shown = await ValidateVisibilityAsync("tooltip", Locators.Tooltip, true);
        if (!shown.Passed)
        {
            return shown;
        }
        return Compare("tooltip text", await ReadTextAction.GetInnerTextAsync(Locators.Tooltip), expectedText);
    }

    public Task<ValidationResult> ValidateTooltipHiddenAsync() => ValidateVisibilityAsync("tooltip", Locators.Tooltip, false);

    public async Task<ValidationResult> ValidateStarRatingAsync(int rating)
    {
        string expected = rating switch
        {
            0 => "No rating",
            1 => "1 star",
            _ => $"{rating} stars",
        };
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.StarRatingOutput, expected);
        if (!output.Passed)
        {
            return output;
        }
        int highlighted = await CountAction.CountAsync(Locators.ActiveStars);
        return new ValidationResult(highlighted == rating, $"Expected {rating} highlighted stars but found {highlighted}.");
    }

    private async Task<ValidationResult> ValidateProgressAtRestAsync(int percent, string buttonLabel) =>
        FirstFailure(
            Compare("progress value", await ReadTextAction.GetInnerTextAsync(Locators.ProgressValue), $"{percent}%"),
            Compare("progress bar aria-valuenow", await GetAttributeAction.GetAttributeAsync(Locators.ProgressBar, "aria-valuenow"), percent.ToString(CultureInfo.InvariantCulture)),
            Compare("progress button label", await ReadTextAction.GetInnerTextAsync(Locators.ProgressStartButton), buttonLabel),
            Compare("progress button enabled", await EnabledAction.IsEnabledAsync(Locators.ProgressStartButton), true));
}
