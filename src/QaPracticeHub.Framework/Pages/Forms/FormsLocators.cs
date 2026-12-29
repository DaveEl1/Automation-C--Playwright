using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// One partial file per page group (Authentication, DataEntry, Transactions, Preferences). Every locator is
// scoped to its form's section, because the forms share button styles and alert markup.
public partial class FormsLocators : BaseLocators
{
    public FormsLocators(IPage page) : base(page)
    {
    }

    // Each form has its own result box; its class says whether it is a confirmation or an error.
    public ILocator SuccessAlert(ILocator formResult) => formResult.And(Page.Locator(".output-box.success"));

    public ILocator ErrorAlert(ILocator formResult) => formResult.And(Page.Locator(".output-box.error"));

    private ILocator FormSection(string title) =>
        Page.Locator($"section.ui-element-block:has(h3:text-is('{title}'))");
}
