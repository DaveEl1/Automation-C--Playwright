using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// One partial file per page group (Basic, Interactive, Complex, Advanced). Locators are expression-bodied
// so each group file declares its own without a shared constructor; Playwright locators are lazy, so
// building one per access costs nothing.
public partial class UiElementsLocators : BaseLocators
{
    public UiElementsLocators(IPage page) : base(page)
    {
    }

    private static string Slug(string option) =>
        string.Join('-', option.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
