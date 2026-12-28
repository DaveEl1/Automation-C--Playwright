using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Data entry: contact us, public profile and choose a plan.
public partial class FormsCoordinator
{
    // Leaves the subject alone, so the confirmation proves which one is preselected.
    public async Task<ValidationResult> RunDefaultSubjectContactWorkflowAsync(
        string name, string email, string message, ContactSubject expectedSubject)
    {
        await Page.GoToAsync();
        await _actor.PopulateContactAsync(name, email, message);
        await _actor.SubmitContactAsync();
        return await _validator.ValidateContactSuccessAsync(expectedSubject);
    }

    public async Task<ValidationResult> RunContactWorkflowAsync(string name, string email, string message, ContactSubject subject)
    {
        await Page.GoToAsync();
        await _actor.PopulateContactAsync(name, email, message);
        await _actor.SelectContactSubjectAsync(subject);
        await _actor.SubmitContactAsync();
        return await _validator.ValidateContactSuccessAsync(subject);
    }

    public async Task<ValidationResult> RunInvalidContactWorkflowAsync(string name, string email, string message, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateContactAsync(name, email, message);
        await _actor.SubmitContactAsync();
        return await _validator.ValidateContactErrorAsync(expectedError);
    }

    public async Task<ValidationResult> RunProfileWorkflowAsync(string firstName, string lastName, string bio)
    {
        await Page.GoToAsync();
        await _actor.PopulateProfileAsync(firstName, lastName, bio);
        await _actor.SubmitProfileAsync();
        return await _validator.ValidateProfileSuccessAsync(firstName, lastName);
    }

    public async Task<ValidationResult> RunInvalidProfileWorkflowAsync(string firstName, string lastName, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateProfileAsync(firstName, lastName, bio: string.Empty);
        await _actor.SubmitProfileAsync();
        return await _validator.ValidateProfileErrorAsync(expectedError);
    }

    // Leaves the plan and cycle alone, so the confirmation proves which ones are preselected.
    public async Task<ValidationResult> RunDefaultSubscriptionWorkflowAsync(
        string email, SubscriptionPlan expectedPlan, BillingCycle expectedCycle, string expectedMonthlyPrice)
    {
        await Page.GoToAsync();
        await _actor.PopulateSubscriptionEmailAsync(email);
        await _actor.SubmitSubscriptionAsync();
        return await _validator.ValidateSubscriptionSuccessAsync(expectedPlan, expectedCycle, expectedMonthlyPrice);
    }

    public async Task<ValidationResult> RunSubscriptionWorkflowAsync(
        string email, SubscriptionPlan plan, BillingCycle cycle, string expectedMonthlyPrice)
    {
        await Page.GoToAsync();
        await _actor.SelectSubscriptionAsync(plan, cycle);
        await _actor.PopulateSubscriptionEmailAsync(email);
        await _actor.SubmitSubscriptionAsync();
        return await _validator.ValidateSubscriptionSuccessAsync(plan, cycle, expectedMonthlyPrice);
    }

    public async Task<ValidationResult> RunInvalidSubscriptionWorkflowAsync(string email, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateSubscriptionEmailAsync(email);
        await _actor.SubmitSubscriptionAsync();
        return await _validator.ValidateSubscriptionErrorAsync(expectedError);
    }
}
