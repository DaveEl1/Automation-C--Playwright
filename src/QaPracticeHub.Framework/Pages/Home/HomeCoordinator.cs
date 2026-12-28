using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Home;

public class HomeCoordinator : BaseCoordinator<HomePage>
{
    private readonly HomeActor _actor;
    private readonly HomeValidator _validator;

    public HomeCoordinator(HomePage page) : base(page)
    {
        _actor = new HomeActor(page.Locators);
        _validator = new HomeValidator(page.Locators);
    }

    // Goes to the section and back, so the Home button is tested from every other section too.
    public async Task<ValidationResult> RunNavBarWorkflowAsync(AppSection section)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateSectionShownAsync(AppSection.Home),
            () => OpenSectionAndValidateAsync(section),
            () => OpenSectionAndValidateAsync(AppSection.Home));
    }

    public async Task<ValidationResult> RunBrandWorkflowAsync(AppSection startingSection)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => OpenSectionAndValidateAsync(startingSection),
            async () =>
            {
                await _actor.ClickBrandAsync();
                return await _validator.ValidateSectionShownAsync(AppSection.Home);
            });
    }

    public async Task<ValidationResult> RunOpenProductManagerWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateSectionShownAsync(AppSection.Home),
            async () =>
            {
                await _actor.OpenProductManagerAsync();
                return await _validator.ValidateSectionShownAsync(AppSection.Products);
            });
    }

    public async Task<ValidationResult> RunDirectLinkWorkflowAsync(AppSection section)
    {
        await Page.OpenDirectlyAsync(section);
        return await _validator.ValidateSectionShownAsync(section);
    }

    public async Task<ValidationResult> RunBackAndForwardWorkflowAsync(AppSection first, AppSection second)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => OpenSectionAndValidateAsync(first),
            () => OpenSectionAndValidateAsync(second),
            async () =>
            {
                await Page.GoBackAsync();
                return await _validator.ValidateSectionShownAsync(first);
            },
            async () =>
            {
                await Page.GoBackAsync();
                return await _validator.ValidateSectionShownAsync(AppSection.Home);
            },
            async () =>
            {
                await Page.GoForwardAsync();
                return await _validator.ValidateSectionShownAsync(first);
            });
    }

    private async Task<ValidationResult> OpenSectionAndValidateAsync(AppSection section)
    {
        await _actor.OpenSectionAsync(section);
        return await _validator.ValidateSectionShownAsync(section);
    }
}
