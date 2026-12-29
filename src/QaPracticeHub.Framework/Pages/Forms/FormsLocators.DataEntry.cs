using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.Forms;

// Data entry: contact us, public profile and choose a plan.
public partial class FormsLocators
{
    public ILocator ContactSection => FormSection("Contact us");
    public ILocator ContactNameInput => ContactSection.Locator("#contact-name");
    public ILocator ContactEmailInput => ContactSection.Locator("#contact-email");
    public ILocator ContactSubjectDropdown => ContactSection.Locator("#contact-subject");
    public ILocator ContactMessageInput => ContactSection.Locator("#contact-message");
    public ILocator SendMessageButton => ContactSection.GetByRole(AriaRole.Button, new() { Name = "Send message" });
    public ILocator ContactResult => ContactSection.GetByTestId("contact-result");

    public ILocator ProfileSection => FormSection("Public profile");
    public ILocator ProfileFirstNameInput => ProfileSection.Locator("#profile-first-name");
    public ILocator ProfileLastNameInput => ProfileSection.Locator("#profile-last-name");
    public ILocator ProfileBioInput => ProfileSection.Locator("#profile-bio");
    public ILocator UpdateProfileButton => ProfileSection.GetByRole(AriaRole.Button, new() { Name = "Update profile" });
    public ILocator ProfileResult => ProfileSection.GetByTestId("profile-result");

    public ILocator SubscriptionSection => FormSection("Choose a plan");
    public ILocator SubscriptionEmailInput => SubscriptionSection.Locator("#sub-email");
    public ILocator SubscribeButton => SubscriptionSection.GetByRole(AriaRole.Button, new() { Name = "Subscribe" });
    public ILocator SubscriptionResult => SubscriptionSection.GetByTestId("subscription-result");

    // The radios have no ids, so they are found by testid.
    public ILocator SubscriptionPlanRadio(SubscriptionPlan plan) =>
        SubscriptionSection.GetByTestId($"subscription-plan-{plan.ToString().ToLowerInvariant()}");

    public ILocator BillingCycleRadio(BillingCycle cycle) =>
        SubscriptionSection.GetByTestId($"subscription-cycle-{cycle.ToString().ToLowerInvariant()}");
}
