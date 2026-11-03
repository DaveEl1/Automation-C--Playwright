using System.Globalization;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Interactive elements: toggle switch, slider, date input, file upload, search input and password input.
public partial class UiElementsActor
{
    public Task TurnToggleSwitchOnAsync() => ToggleAction.CheckAsync(Locators.ToggleSwitch);

    public Task TurnToggleSwitchOffAsync() => ToggleAction.UncheckAsync(Locators.ToggleSwitch);

    // Playwright's fill accepts range and date inputs, so these reuse the text action.
    public Task SetSliderAsync(int value) =>
        TypeTextAction.TypeAsync(Locators.Slider, value.ToString(CultureInfo.InvariantCulture));

    public Task SetDateAsync(DateOnly date) =>
        TypeTextAction.TypeAsync(Locators.DateInput, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

    public Task ClearDateAsync() => TypeTextAction.TypeAsync(Locators.DateInput, string.Empty);

    public Task UploadFilesAsync(IEnumerable<string> filePaths) => UploadFilesAction.UploadAsync(Locators.FileUploadInput, filePaths);

    public Task ClearUploadedFilesAsync() => ClickAction.ClickAsync(Locators.FileUploadClearButton);

    public Task SearchAsync(string query) => TypeTextAction.TypeAsync(Locators.SearchInput, query);

    public Task PopulatePasswordAsync(string password) => TypeTextAction.TypeAsync(Locators.PasswordInput, password);

    public Task TogglePasswordVisibilityAsync() => ClickAction.ClickAsync(Locators.PasswordVisibilityToggle);
}
