using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Authentication: sign in and create account.
public partial class FormsCoordinator
{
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

    public async Task<ValidationResult> RunInvalidSignInWorkflowAsync(string email, string password, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateCredentialsAsync(email, password);
        await _actor.SubmitSignInAsync();
        return await _validator.ValidateSignInErrorAsync(expectedError);
    }

    public async Task<ValidationResult> RunCreateAccountWorkflowAsync(RegistrationDetails registration)
    {
        await Page.GoToAsync();
        await _actor.PopulateRegistrationAsync(registration);
        await _actor.SubmitCreateAccountAsync();
        return await _validator.ValidateCreateAccountSuccessAsync(registration.Name);
    }

    public async Task<ValidationResult> RunInvalidCreateAccountWorkflowAsync(RegistrationDetails registration, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateRegistrationAsync(registration);
        await _actor.SubmitCreateAccountAsync();
        return await _validator.ValidateCreateAccountErrorAsync(expectedError);
    }
}
