using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Feedback & preferences: quick feedback survey, account settings and search & filter.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidateSurveySuccessAsync(int rating, bool recommend, bool hasComments) =>
        ValidateSuccessAsync(
            Locators.SurveySection,
            $"Thanks! Your survey was submitted (rated {rating}/5, would recommend: {(recommend ? "yes" : "no")}{(hasComments ? ", with comments" : string.Empty)}).");

    public Task<ValidationResult> ValidateSurveyErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SurveySection, expectedMessage);

    // Channels are listed as the app shows them, e.g. "email, push" or "none".
    public Task<ValidationResult> ValidateSettingsSavedAsync(string username, SettingsTheme theme, string channels) =>
        ValidateSuccessAsync(
            Locators.SettingsSection,
            $"Settings saved for {username} — theme: {theme.Label()}, notifications via {channels}.");

    public Task<ValidationResult> ValidateSettingsErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SettingsSection, expectedMessage);

    public Task<ValidationResult> ValidateFiltersAppliedAsync(string expectedMessage) =>
        ValidateSuccessAsync(Locators.SearchSection, expectedMessage);

    public Task<ValidationResult> ValidateFiltersErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.SearchSection, expectedMessage);
}
