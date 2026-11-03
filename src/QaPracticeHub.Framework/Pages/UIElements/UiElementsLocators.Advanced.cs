using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Advanced elements: progress bar, toast notification, modal dialog, tooltip and star rating.
public partial class UiElementsLocators
{
    public ILocator ProgressStartButton => Page.Locator("[data-testid=ui-progress-start-button]");
    public ILocator ProgressBar => Page.Locator("[data-testid=ui-progress-bar]");
    public ILocator ProgressValue => Page.Locator("[data-testid=ui-progress-value]");
    public ILocator ToastButton => Page.Locator("[data-testid=ui-toast-button]");
    public ILocator ToastOutput => Page.Locator("[data-testid=ui-output-toast]");
    // The toast itself has no testid, so scope it to the block that owns the toast button.
    public ILocator Toast => Page.Locator("section.ui-element-block").Filter(new() { Has = ToastButton }).GetByRole(AriaRole.Alert);
    public ILocator ModalOpenButton => Page.Locator("[data-testid=ui-modal-open-button]");
    public ILocator ModalOverlay => Page.Locator("[data-testid=ui-modal-overlay]");
    public ILocator ModalDialog => Page.Locator("[data-testid=ui-modal-dialog]");
    public ILocator ModalCloseButton => Page.Locator("[data-testid=ui-modal-close-button]");
    public ILocator TooltipTrigger => Page.Locator("[data-testid=ui-tooltip-trigger]");
    // The tooltip and its block title have no testids; scope them from the trigger's wrapper and block.
    public ILocator Tooltip => Page.Locator(".tooltip-wrapper").Filter(new() { Has = TooltipTrigger }).Locator(".tooltip");
    public ILocator TooltipBlockTitle => Page.Locator("section.ui-element-block").Filter(new() { Has = TooltipTrigger }).Locator("h3");
    public ILocator StarRatingOutput => Page.Locator("[data-testid=ui-output-star-rating]");
    public ILocator ActiveStars => Page.Locator("[data-testid^='ui-star-'].active");

    public ILocator Star(int rating) =>
        Page.Locator($"[data-testid=ui-star-{rating}]");
}
