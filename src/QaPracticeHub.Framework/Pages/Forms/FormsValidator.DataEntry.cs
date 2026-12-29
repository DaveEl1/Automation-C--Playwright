using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Data entry: contact us, public profile and choose a plan.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidateContactSuccessAsync(ContactSubject subject) =>
        ValidateSuccessAsync(Locators.ContactResult, $"Message sent to {subject.ToString().ToLowerInvariant()} team.");

    public Task<ValidationResult> ValidateContactErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ContactResult, expectedMessage);

    public Task<ValidationResult> ValidateProfileSuccessAsync(string firstName, string lastName) =>
        ValidateSuccessAsync(Locators.ProfileResult, $"Profile updated for {firstName} {lastName}.");

    public Task<ValidationResult> ValidateProfileErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ProfileResult, expectedMessage);

    public Task<ValidationResult> ValidateSubscriptionSuccessAsync(SubscriptionPlan plan, BillingCycle cycle, string monthlyPrice) =>
        ValidateSuccessAsync(
            Locators.SubscriptionResult,
            $"Subscribed to {plan} ({cycle.ToString().ToLowerInvariant()}) at ${monthlyPrice}/month.");

    public Task<ValidationResult> ValidateSubscriptionErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SubscriptionResult, expectedMessage);
}
