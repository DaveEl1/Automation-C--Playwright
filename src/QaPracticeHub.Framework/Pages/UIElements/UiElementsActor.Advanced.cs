using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Advanced elements: progress bar, toast notification, modal dialog, tooltip and star rating.
public partial class UiElementsActor
{
    public Task StartProgressAsync() => ClickAction.ClickAsync(Locators.ProgressStartButton);

    public Task WaitForProgressToFinishAsync(float timeoutMs) => WaitAction.WaitForTextAsync(Locators.ProgressValue, "100%", timeoutMs);

    public Task ClickShowToastAsync() => ClickAction.ClickAsync(Locators.ToastButton);

    public Task OpenModalAsync() => ClickAction.ClickAsync(Locators.ModalOpenButton);

    public Task CloseModalAsync(ModalCloseMethod method) => method switch
    {
        ModalCloseMethod.CloseButton => ClickAction.ClickAsync(Locators.ModalCloseButton),
        // The app listens for Escape on window, so the key can be pressed from inside the dialog.
        ModalCloseMethod.EscapeKey => PressKeyAction.PressAsync(Locators.ModalDialog, "Escape"),
        // The overlay covers the viewport; its top-left corner is outside the centred dialog.
        ModalCloseMethod.OverlayClick => ClickAction.ClickAtAsync(Locators.ModalOverlay, 5, 5),
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null),
    };

    public Task HoverTooltipTriggerAsync() => HoverAction.HoverAsync(Locators.TooltipTrigger);

    public Task MoveAwayFromTooltipTriggerAsync() => HoverAction.HoverAsync(Locators.TooltipBlockTitle);

    public Task FocusTooltipTriggerAsync() => FocusAction.FocusAsync(Locators.TooltipTrigger);

    public Task BlurTooltipTriggerAsync() => FocusAction.BlurAsync(Locators.TooltipTrigger);

    public Task RateAsync(int stars) => ClickAction.ClickAsync(Locators.Star(stars));
}
