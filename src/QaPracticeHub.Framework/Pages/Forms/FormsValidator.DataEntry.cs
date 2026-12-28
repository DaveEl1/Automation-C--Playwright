using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Data entry: contact us, public profile and choose a plan.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidateContactSuccessAsync(ContactSubject subject) =>
        ValidateSuccessAsync(Locators.ContactSection, $"Message sent to {subject.ToString().ToLowerInvariant()} team.");

    public Task<ValidationResult> ValidateContactErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ContactSection, expectedMessage);

    public Task<ValidationResult> ValidateProfileSuccessAsync(string firstName, string lastName) =>
        ValidateSuccessAsync(Locators.ProfileSection, $"Profile updated for {firstName} {lastName}.");

    public Task<ValidationResult> ValidateProfileErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ProfileSection, expectedMessage);

    public Task<ValidationResult> ValidateSubscriptionSuccessAsync(SubscriptionPlan plan, BillingCycle cycle, string monthlyPrice) =>
        ValidateSuccessAsync(
            Locators.SubscriptionSection,
            $"Subscribed to {plan} ({cycle.ToString().ToLowerInvariant()}) at ${monthlyPrice}/month.");

    public Task<ValidationResult> ValidateSubscriptionErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SubscriptionSection, expectedMessage);
}
