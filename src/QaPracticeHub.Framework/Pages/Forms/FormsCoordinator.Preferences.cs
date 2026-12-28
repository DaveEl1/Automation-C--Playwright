using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Feedback & preferences: quick feedback survey, account settings and search & filter.
public partial class FormsCoordinator
{
    public async Task<ValidationResult> RunSurveyWorkflowAsync(int rating, bool recommend, string comments)
    {
        await Page.GoToAsync();
        await _actor.AnswerSurveyAsync(rating, recommend);
        await _actor.PopulateSurveyCommentsAsync(comments);
        await _actor.SubmitSurveyAsync();
        return await _validator.ValidateSurveySuccessAsync(rating, recommend, hasComments: comments.Length > 0);
    }

    public async Task<ValidationResult> RunIncompleteSurveyWorkflowAsync(int? rating, bool? recommend, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.AnswerSurveyAsync(rating, recommend);
        await _actor.SubmitSurveyAsync();
        return await _validator.ValidateSurveyErrorAsync(expectedError);
    }

    // Leaves the theme and notifications alone, so the confirmation proves their defaults.
    public async Task<ValidationResult> RunDefaultSettingsWorkflowAsync(string username, SettingsTheme expectedTheme, string expectedChannels)
    {
        await Page.GoToAsync();
        await _actor.PopulateSettingsUsernameAsync(username);
        await _actor.SaveSettingsAsync();
        return await _validator.ValidateSettingsSavedAsync(username, expectedTheme, expectedChannels);
    }

    public async Task<ValidationResult> RunSettingsWorkflowAsync(
        string username, SettingsTheme theme, bool email, bool sms, bool push, string expectedChannels)
    {
        await Page.GoToAsync();
        await _actor.PopulateSettingsUsernameAsync(username);
        await _actor.SelectSettingsThemeAsync(theme);
        await _actor.SetNotificationsAsync(email, sms, push);
        await _actor.SaveSettingsAsync();
        return await _validator.ValidateSettingsSavedAsync(username, theme, expectedChannels);
    }

    public async Task<ValidationResult> RunInvalidSettingsWorkflowAsync(string username, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateSettingsUsernameAsync(username);
        await _actor.SaveSettingsAsync();
        return await _validator.ValidateSettingsErrorAsync(expectedError);
    }

    // Applies the form untouched, so the confirmation proves that no filter is on by default.
    public async Task<ValidationResult> RunDefaultFiltersWorkflowAsync(string expectedMessage)
    {
        await Page.GoToAsync();
        await _actor.ApplyFiltersAsync();
        return await _validator.ValidateFiltersAppliedAsync(expectedMessage);
    }

    public async Task<ValidationResult> RunFiltersWorkflowAsync(
        string query, SearchCategory category, string minPrice, string maxPrice, bool inStockOnly, string expectedMessage)
    {
        await Page.GoToAsync();
        await _actor.PopulateFiltersAsync(query, category, minPrice, maxPrice, inStockOnly);
        await _actor.ApplyFiltersAsync();
        return await _validator.ValidateFiltersAppliedAsync(expectedMessage);
    }

    public async Task<ValidationResult> RunInvalidPriceRangeWorkflowAsync(string minPrice, string maxPrice, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateFiltersAsync(string.Empty, SearchCategory.All, minPrice, maxPrice, inStockOnly: false);
        await _actor.ApplyFiltersAsync();
        return await _validator.ValidateFiltersErrorAsync(expectedError);
    }
}
