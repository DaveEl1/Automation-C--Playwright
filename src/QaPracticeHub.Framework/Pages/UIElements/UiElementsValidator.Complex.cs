using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Complex components: accordion, tabs, data table and pagination.
public partial class UiElementsValidator
{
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
}
