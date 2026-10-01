using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

public class FormsPage : BasePage<FormsLocators>
{
    public new FormsLocators Locators => base.Locators;

    protected override string SectionNavButton => "Forms";

    public FormsPage(IPage page) : base(page, new FormsLocators(page))
    {
    }
}
