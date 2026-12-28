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

    public Task SelectSettingsThemeAsync(SettingsTheme theme) =>
        SelectAction.SelectOptionAsync(Locators.SettingsThemeDropdown, theme.Label());

    public async Task SetNotificationsAsync(bool email, bool sms, bool push)
    {
        await ToggleAction.SetAsync(Locators.EmailNotificationsCheckbox, email);
        await ToggleAction.SetAsync(Locators.SmsNotificationsCheckbox, sms);
        await ToggleAction.SetAsync(Locators.PushNotificationsCheckbox, push);
    }

    public Task SaveSettingsAsync() => ClickAction.ClickAsync(Locators.SaveSettingsButton);

    public async Task PopulateFiltersAsync(string query, SearchCategory category, string minPrice, string maxPrice, bool inStockOnly)
    {
        await TypeTextAction.TypeAsync(Locators.SearchQueryInput, query);
        await SelectAction.SelectOptionAsync(Locators.SearchCategoryDropdown, category.ToString());
        await TypeTextAction.TypeAsync(Locators.SearchMinPriceInput, minPrice);
        await TypeTextAction.TypeAsync(Locators.SearchMaxPriceInput, maxPrice);
        await ToggleAction.SetAsync(Locators.SearchInStockCheckbox, inStockOnly);
    }

    public Task ApplyFiltersAsync() => ClickAction.ClickAsync(Locators.ApplyFiltersButton);
}
