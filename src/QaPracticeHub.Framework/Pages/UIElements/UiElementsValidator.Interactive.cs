using System.Globalization;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Interactive elements: toggle switch, slider, date input, file upload, search input and password input.
public partial class UiElementsValidator
{
    public Task<ValidationResult> ValidateToggleSwitchOutputAsync(bool isOn) =>
        ValidateOutputEqualsAsync(Locators.ToggleSwitchOutput, isOn ? "On" : "Off");

    public Task<ValidationResult> ValidateSliderOutputAsync(int value) =>
        ValidateOutputEqualsAsync(Locators.SliderOutput, $"Value: {value}");

    public Task<ValidationResult> ValidateDateOutputAsync(DateOnly? date) =>
        ValidateOutputEqualsAsync(
            Locators.DateOutput,
            date is { } selected
                ? $"Selected date: {selected.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}"
                : "No date selected");

    public async Task<ValidationResult> ValidateUploadedFilesAsync(IReadOnlyList<string> filePaths)
    {
        if (filePaths.Count == 0)
        {
            // The list and its Clear button are only rendered while files are selected.
            return FirstFailure(
                Compare("upload list visible", await VisibilityAction.IsVisibleAsync(Locators.FileUploadList), false),
                Compare("Clear files button visible", await VisibilityAction.IsVisibleAsync(Locators.FileUploadClearButton), false));
        }
        return CompareSequence("uploaded files", await ReadTextAction.GetAllInnerTextsAsync(Locators.FileUploadItems), filePaths.Select(UploadListLabel));
    }

    public async Task<ValidationResult> ValidateSearchResultsAsync(IReadOnlyList<string> expectedResults)
    {
        if (expectedResults.Count == 0)
        {
            // The results list is only rendered when something matches.
            return Compare("results list visible", await VisibilityAction.IsVisibleAsync(Locators.SearchResults), false);
        }
        return CompareSequence("search results", await ReadTextAction.GetAllInnerTextsAsync(Locators.SearchResultItems), expectedResults);
    }

    public async Task<ValidationResult> ValidatePasswordFieldAsync(string expectedValue, bool isVisible) =>
        FirstFailure(
            Compare("password input type", await GetAttributeAction.GetAttributeAsync(Locators.PasswordInput, "type"), isVisible ? "text" : "password"),
            Compare("visibility toggle label", await ReadTextAction.GetInnerTextAsync(Locators.PasswordVisibilityToggle), isVisible ? "Hide" : "Show"),
            Compare("password value", await GetValueAction.GetValueAsync(Locators.PasswordInput), expectedValue));

    // Mirrors the app's list label: "<name> (<size in KB, 1 decimal place> KB)".
    private static string UploadListLabel(string filePath) =>
        string.Create(CultureInfo.InvariantCulture, $"{Path.GetFileName(filePath)} ({new FileInfo(filePath).Length / 1024.0:F1} KB)");
}
