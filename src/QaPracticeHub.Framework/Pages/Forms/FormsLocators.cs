using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// One partial file per page group (Authentication, DataEntry, Transactions, Preferences). Every locator is
// scoped to its form's section, because the forms share button styles, alert markup and some test ids.
public partial class FormsLocators : BaseLocators
{
    public FormsLocators(IPage page) : base(page)
    {
    }

    public ILocator SuccessAlert(ILocator formSection) => formSection.Locator(".output-box.success");

    public ILocator ErrorAlert(ILocator formSection) => formSection.Locator(".output-box.error");

    private ILocator FormSection(string title) =>
        Page.Locator($"section.ui-element-block:has(h3:text-is('{title}'))");
}
