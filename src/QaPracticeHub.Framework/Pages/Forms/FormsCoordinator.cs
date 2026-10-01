using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

public class FormsCoordinator : BaseCoordinator<FormsPage>
{
    private readonly FormsActor _actor;
    private readonly FormsValidator _validator;

    public FormsCoordinator(FormsPage page) : base(page)
    {
        _actor = new FormsActor(page.Locators);
        _validator = new FormsValidator(page.Locators);
    }

    public async Task<ValidationResult> RunSignInWorkflowAsync(string firstEmail, string firstPassword, string secondEmail, string secondPassword)
    {
        await Page.GoToAsync();

        await _actor.PopulateCredentialsAsync(firstEmail, firstPassword);
        await _actor.SubmitSignInAsync();
        ValidationResult result = await _validator.ValidateSignInSuccessAsync(firstEmail);
        if (!result.Passed)
        {
            return result;
        }

        await Page.GoToAsync();

        await _actor.PopulateCredentialsAsync(secondEmail, secondPassword);
        await _actor.SubmitSignInAsync();
        return await _validator.ValidateSignInSuccessAsync(secondEmail);
    }

    public async Task<ValidationResult> RunInvalidSignInsWorkflowAsync(string email, string shortPassword, string expectedShortPasswordError, string expectedEmptyFieldsError)
    {
        await Page.GoToAsync();

        await _actor.PopulateCredentialsAsync(email, shortPassword);
        await _actor.SubmitSignInAsync();
        ValidationResult result = await _validator.ValidateSignInErrorAsync(expectedShortPasswordError);
        if (!result.Passed)
        {
            return result;
        }

        await Page.GoToAsync();

        await _actor.SubmitSignInAsync();
        return await _validator.ValidateSignInErrorAsync(expectedEmptyFieldsError);
    }
}
