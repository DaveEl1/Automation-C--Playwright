using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomeValidator : BaseValidator<HomeLocators>
{
    private const string HomeHeading = "React Automation Example";

    public HomeValidator(HomeLocators locators) : base(locators)
    {
    }

    // The app keeps the same URL for every section, so the heading and the highlighted nav button show where we are.
    public async Task<ValidationResult> ValidateSectionShownAsync(AppSection section)
    {
        string expectedHeading = section == AppSection.Home ? HomeHeading : section.Label();
        return FirstFailure(
            CompareSequence("page heading", await ReadTextAction.GetAllInnerTextsAsync(Locators.SectionHeading), new[] { expectedHeading }),
            CompareSequence("current nav button", await ReadTextAction.GetAllInnerTextsAsync(Locators.CurrentNavButtons), new[] { section.Label() }));
    }
}
