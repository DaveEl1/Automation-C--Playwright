using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomeValidator : BaseValidator<HomeLocators>
{
    private const string HomeHeading = "React Automation Example";

    public HomeValidator(HomeLocators locators) : base(locators)
    {
    }

    // Back and Forward render later than a click, so wait for the heading first. The wait's result is not needed: if the
    // heading never appears, the comparison reports what was there instead.
    public async Task<ValidationResult> ValidateSectionShownAsync(AppSection section)
    {
        string expectedHeading = section == AppSection.Home ? HomeHeading : section.Label();
        await ValidateVisibilityAsync("page heading", Locators.NamedSectionHeading(expectedHeading), true);

        return FirstFailure(
            CompareSequence("page heading", await ReadTextAction.GetAllInnerTextsAsync(Locators.SectionHeading), new[] { expectedHeading }),
            CompareSequence("current nav button", await ReadTextAction.GetAllInnerTextsAsync(Locators.CurrentNavButtons), new[] { section.Label() }),
            Compare("URL path", await ReadPathAction.GetPathAsync(Locators.NavBar), section.Path()));
    }
}
