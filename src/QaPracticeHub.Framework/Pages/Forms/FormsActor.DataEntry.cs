using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// Data entry: contact us, public profile and choose a plan.
public partial class FormsActor
{
    public async Task PopulateContactAsync(string name, string email, string message)
    {
        await TypeTextAction.TypeAsync(Locators.ContactNameInput, name);
        await TypeTextAction.TypeAsync(Locators.ContactEmailInput, email);
        await TypeTextAction.TypeAsync(Locators.ContactMessageInput, message);
    }

    public Task SelectContactSubjectAsync(ContactSubject subject) =>
        SelectAction.SelectOptionAsync(Locators.ContactSubjectDropdown, subject.ToString());

    public Task SubmitContactAsync() => ClickAction.ClickAsync(Locators.SendMessageButton);

    public async Task PopulateProfileAsync(string firstName, string lastName, string bio)
    {
        await TypeTextAction.TypeAsync(Locators.ProfileFirstNameInput, firstName);
        await TypeTextAction.TypeAsync(Locators.ProfileLastNameInput, lastName);
        await TypeTextAction.TypeAsync(Locators.ProfileBioInput, bio);
    }

    public Task SubmitProfileAsync() => ClickAction.ClickAsync(Locators.UpdateProfileButton);

    public async Task SelectSubscriptionAsync(SubscriptionPlan plan, BillingCycle cycle)
    {
        await ToggleAction.CheckAsync(Locators.SubscriptionPlanRadio(plan));
        await ToggleAction.CheckAsync(Locators.BillingCycleRadio(cycle));
    }

    public Task PopulateSubscriptionEmailAsync(string email) =>
        TypeTextAction.TypeAsync(Locators.SubscriptionEmailInput, email);

    public Task SubmitSubscriptionAsync() => ClickAction.ClickAsync(Locators.SubscribeButton);
}
