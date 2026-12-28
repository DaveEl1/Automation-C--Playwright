using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Home;

// The Home page, plus the site header and page heading that every section shares.
public class HomeLocators : BaseLocators
{
    public HomeLocators(IPage page) : base(page)
    {
    }

    public ILocator BrandButton => Page.Locator("header .brand");
    public ILocator NavBar => Page.ByRole(AriaRole.Navigation, "Main");
    public ILocator CurrentNavButtons => NavBar.Locator("button[aria-current=page]");
    public ILocator SectionHeading => Page.Locator("main h1");
    public ILocator OpenProductManagerButton => Page.ByRole(AriaRole.Button, "Open product manager");

    public ILocator NavButton(AppSection section) =>
        NavBar.GetByRole(AriaRole.Button, new() { Name = section.Label(), Exact = true });

    public ILocator NamedSectionHeading(string heading) => SectionHeading.Filter(new() { HasTextString = heading });
}
