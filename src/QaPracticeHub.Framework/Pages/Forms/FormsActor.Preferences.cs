using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// Feedback & preferences: quick feedback survey, account settings and search & filter.
public partial class FormsActor
{
    // A null answer leaves that question unanswered; neither has a default.
    public async Task AnswerSurveyAsync(int? rating, bool? recommend)
    {
        if (rating is not null)
        {
            await ToggleAction.CheckAsync(Locators.SurveyRatingRadio(rating.Value));
        }

        if (recommend is not null)
        {
            await ToggleAction.CheckAsync(Locators.SurveyRecommendRadio(recommend.Value));
        }
    }

    public Task PopulateSurveyCommentsAsync(string comments) =>
        TypeTextAction.TypeAsync(Locators.SurveyCommentsInput, comments);

    public Task SubmitSurveyAsync() => ClickAction.ClickAsync(Locators.SubmitSurveyButton);

    public Task PopulateSettingsUsernameAsync(string username) =>
        TypeTextAction.TypeAsync(Locators.SettingsUsernameInput, username);

    public async Task PopulateSettingsAsync(AccountSettings settings)
    {
        await PopulateSettingsUsernameAsync(settings.Username);
        await SelectAction.SelectOptionAsync(Locators.SettingsThemeDropdown, settings.Theme.Label());
        await ToggleAction.SetAsync(Locators.EmailNotificationsCheckbox, settings.EmailNotifications);
        await ToggleAction.SetAsync(Locators.SmsNotificationsCheckbox, settings.SmsNotifications);
        await ToggleAction.SetAsync(Locators.PushNotificationsCheckbox, settings.PushNotifications);
    }

    public Task SaveSettingsAsync() => ClickAction.ClickAsync(Locators.SaveSettingsButton);

    public async Task PopulateFiltersAsync(SearchFilters filters)
    {
        await TypeTextAction.TypeAsync(Locators.SearchQueryInput, filters.Query);
        await SelectAction.SelectOptionAsync(Locators.SearchCategoryDropdown, filters.Category.ToString());
        await TypeTextAction.TypeAsync(Locators.SearchMinPriceInput, filters.MinPrice);
        await TypeTextAction.TypeAsync(Locators.SearchMaxPriceInput, filters.MaxPrice);
        await ToggleAction.SetAsync(Locators.SearchInStockCheckbox, filters.InStockOnly);
    }

    public Task ApplyFiltersAsync() => ClickAction.ClickAsync(Locators.ApplyFiltersButton);
}
