using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.Forms;

// Feedback & preferences: quick feedback survey, account settings and search & filter.
public partial class FormsLocators
{
    public ILocator SurveySection => FormSection("Quick feedback");
    public ILocator SurveyCommentsInput => SurveySection.Locator("#survey-comments");
    public ILocator SubmitSurveyButton => SurveySection.GetByRole(AriaRole.Button, new() { Name = "Submit survey" });
    public ILocator SurveyResult => SurveySection.GetByTestId("survey-result");

    public ILocator SettingsSection => FormSection("Account settings");
    public ILocator SettingsUsernameInput => SettingsSection.Locator("#settings-username");
    public ILocator SettingsThemeDropdown => SettingsSection.Locator("#settings-theme");
    public ILocator EmailNotificationsCheckbox => SettingsSection.Locator("#settings-notif-email");
    public ILocator SmsNotificationsCheckbox => SettingsSection.Locator("#settings-notif-sms");
    public ILocator PushNotificationsCheckbox => SettingsSection.Locator("#settings-notif-push");
    public ILocator SaveSettingsButton => SettingsSection.GetByRole(AriaRole.Button, new() { Name = "Save settings" });
    public ILocator SettingsResult => SettingsSection.GetByTestId("settings-result");

    public ILocator SearchSection => FormSection("Search & filter");
    public ILocator SearchQueryInput => SearchSection.Locator("#search-query");
    public ILocator SearchCategoryDropdown => SearchSection.Locator("#search-category");
    public ILocator SearchMinPriceInput => SearchSection.Locator("#search-min-price");
    public ILocator SearchMaxPriceInput => SearchSection.Locator("#search-max-price");
    public ILocator SearchInStockCheckbox => SearchSection.Locator("#search-instock");
    public ILocator ApplyFiltersButton => SearchSection.GetByRole(AriaRole.Button, new() { Name = "Apply filters" });
    public ILocator SearchResult => SearchSection.GetByTestId("search-result");

    // The radios have no ids, so they are found by testid.
    public ILocator SurveyRatingRadio(int rating) => SurveySection.GetByTestId($"survey-rating-{rating}");

    public ILocator SurveyRecommendRadio(bool recommend) =>
        SurveySection.GetByTestId($"survey-recommend-{(recommend ? "yes" : "no")}");
}
