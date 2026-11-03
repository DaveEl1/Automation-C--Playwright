using System.Globalization;
using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsValidator : BaseValidator<UiElementsLocators>
{
    public UiElementsValidator(UiElementsLocators locators) : base(locators)
    {
    }

    public Task<ValidationResult> ValidateTextFieldOutputContainsAsync(string expected) =>
        ValidateOutputContainsAsync(Locators.TextFieldOutput, expected);

    public Task<ValidationResult> ValidateTextAreaCharacterCountAsync(string enteredText) =>
        ValidateOutputEqualsAsync(Locators.TextAreaOutput, $"{enteredText.Length} characters");

    public Task<ValidationResult> ValidateCounterOutputAsync(int clicks)
    {
        string expected = clicks == 1 ? "Clicked 1 time" : $"Clicked {clicks} times";
        return ValidateOutputEqualsAsync(Locators.CounterOutput, expected);
    }

    public Task<ValidationResult> ValidateCheckboxStatusAsync(bool isChecked) =>
        ValidateOutputEqualsAsync(Locators.SingleCheckboxOutput, isChecked ? "Checked" : "Unchecked");

    public Task<ValidationResult> ValidateMultiCheckboxesOutputAsync(IEnumerable<string> selectedOptions) =>
        ValidateOutputEqualsAsync(Locators.MultiCheckboxesOutput, SelectionSummary(selectedOptions));

    public Task<ValidationResult> ValidateMultiSelectOutputAsync(IEnumerable<string> selectedOptions) =>
        ValidateOutputEqualsAsync(Locators.MultiSelectDropdownOutput, SelectionSummary(selectedOptions));

    public async Task<ValidationResult> ValidatePasswordFieldAsync(string expectedValue, bool isVisible) =>
        FirstFailure(
            Compare("password input type", await GetAttributeAction.GetAttributeAsync(Locators.PasswordInput, "type"), isVisible ? "text" : "password"),
            Compare("visibility toggle label", await ReadTextAction.GetInnerTextAsync(Locators.PasswordVisibilityToggle), isVisible ? "Hide" : "Show"),
            Compare("password value", await GetValueAction.GetValueAsync(Locators.PasswordInput), expectedValue));

    public async Task<ValidationResult> ValidateSearchResultsAsync(IReadOnlyList<string> expectedResults)
    {
        if (expectedResults.Count == 0)
        {
            // The results list is only rendered when something matches.
            return Compare("results list visible", await VisibilityAction.IsVisibleAsync(Locators.SearchResults), false);
        }
        return CompareSequence("search results", await ReadTextAction.GetAllInnerTextsAsync(Locators.SearchResultItems), expectedResults);
    }

    public async Task<ValidationResult> ValidateAccordionOpenItemAsync(int? openIndex, string? expectedContent = null)
    {
        int headers = await CountAction.CountAsync(Locators.AccordionHeaders);
        var checks = new List<ValidationResult>();
        for (int i = 0; i < headers; i++)
        {
            string? expanded = await GetAttributeAction.GetAttributeAsync(Locators.AccordionHeader(i), "aria-expanded");
            checks.Add(Compare($"accordion header {i} aria-expanded", expanded, i == openIndex ? "true" : "false"));
        }
        checks.Add(Compare("open accordion panels", await CountAction.CountAsync(Locators.AccordionContents), openIndex is null ? 0 : 1));
        if (openIndex is { } index && expectedContent is not null)
        {
            checks.Add(Compare($"accordion panel {index} content", await ReadTextAction.GetInnerTextAsync(Locators.AccordionContent(index)), expectedContent));
        }
        return FirstFailure(checks.ToArray());
    }

    public async Task<ValidationResult> ValidateActiveTabAsync(string tabId, string expectedContent) =>
        FirstFailure(
            Compare("selected tab count", await CountAction.CountAsync(Locators.SelectedTabs), 1),
            Compare($"tab '{tabId}' aria-selected", await GetAttributeAction.GetAttributeAsync(Locators.Tab(tabId), "aria-selected"), "true"),
            Compare("tab content", await ReadTextAction.GetInnerTextAsync(Locators.TabsOutput), expectedContent));

    public async Task<ValidationResult> ValidateDataTableSortAsync(DataTableColumn sortedBy, bool ascending, IReadOnlyList<string> expectedNames)
    {
        var checks = new List<ValidationResult>
        {
            CompareSequence("row order", await ReadTextAction.GetAllInnerTextsAsync(Locators.DataTableNameCells), expectedNames),
        };
        foreach (DataTableColumn column in Enum.GetValues<DataTableColumn>())
        {
            string expectedSort = column != sortedBy ? "none" : ascending ? "ascending" : "descending";
            checks.Add(Compare($"{column} header aria-sort", await GetAttributeAction.GetAttributeAsync(Locators.DataTableHeader(column), "aria-sort"), expectedSort));
        }
        return FirstFailure(checks.ToArray());
    }

    public async Task<ValidationResult> ValidatePaginationAsync(int page, int totalPages) =>
        FirstFailure(
            await ValidateOutputEqualsAsync(Locators.PaginationOutput, $"Page {page} of {totalPages}"),
            Compare("Previous enabled", await EnabledAction.IsEnabledAsync(Locators.PaginationPreviousButton), page > 1),
            Compare("Next enabled", await EnabledAction.IsEnabledAsync(Locators.PaginationNextButton), page < totalPages));

    private static string SelectionSummary(IEnumerable<string> selectedOptions) =>
        selectedOptions.Any() ? $"Selected: {string.Join(", ", selectedOptions)}" : "Nothing selected";

    public Task<ValidationResult> ValidateRadioGroupOutputAsync(string selectedOption) =>
        ValidateOutputEqualsAsync(Locators.RadioGroupOutput, $"Selected: {selectedOption}");

    public Task<ValidationResult> ValidateSingleDropdownOutputAsync(string? selectedValue) =>
        ValidateOutputEqualsAsync(Locators.SingleDropdownOutput, selectedValue ?? "No option selected");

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

    public async Task<ValidationResult> ValidateToastShownAsync(string message)
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, message);
        if (!output.Passed)
        {
            return output;
        }
        string toastText = await ReadTextAction.GetInnerTextAsync(Locators.Toast);
        return new ValidationResult(toastText == message, $"Expected toast '{message}' but found '{toastText}'.");
    }

    public async Task<ValidationResult> ValidateNoToastAsync()
    {
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.ToastOutput, "No toast shown");
        if (!output.Passed)
        {
            return output;
        }
        int toasts = await CountAction.CountAsync(Locators.Toast);
        return new ValidationResult(toasts == 0, $"Expected no toast but found {toasts}.");
    }

    public async Task<ValidationResult> ValidateStarRatingAsync(int rating)
    {
        string expected = rating switch
        {
            0 => "No rating",
            1 => "1 star",
            _ => $"{rating} stars",
        };
        ValidationResult output = await ValidateOutputEqualsAsync(Locators.StarRatingOutput, expected);
        if (!output.Passed)
        {
            return output;
        }
        int highlighted = await CountAction.CountAsync(Locators.ActiveStars);
        return new ValidationResult(highlighted == rating, $"Expected {rating} highlighted stars but found {highlighted}.");
    }

    private async Task<ValidationResult> ValidateOutputEqualsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(NormalizeOutput(actual) == expected, $"Expected '{expected}' but found '{actual}'.");
    }

    private static string NormalizeOutput(string text)
    {
        const string prefix = "Output:";
        if (text.StartsWith(prefix, StringComparison.Ordinal))
        {
            text = text.Substring(prefix.Length).TrimStart();
        }
        return text;
    }

    private async Task<ValidationResult> ValidateOutputContainsAsync(ILocator output, string expected)
    {
        string actual = await ReadTextAction.GetInnerTextAsync(output);
        return new ValidationResult(actual.Contains(expected), actual);
    }
}
