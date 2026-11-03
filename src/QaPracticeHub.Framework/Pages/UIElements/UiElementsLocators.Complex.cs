using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Complex components: accordion, tabs, data table and pagination.
public partial class UiElementsLocators
{
    public ILocator AccordionHeaders => Page.Locator("[data-testid^='ui-accordion-header-']");
    public ILocator AccordionContents => Page.Locator("[data-testid^='ui-accordion-content-']");
    public ILocator SelectedTabs => Page.Locator("[data-testid^='ui-tab-'][aria-selected=true]");
    public ILocator TabsOutput => Page.Locator("[data-testid=ui-tabs-output]");
    public ILocator DataTableNameCells => Page.Locator("[data-testid^='ui-data-table-row-'] td:first-child");
    public ILocator PaginationPreviousButton => Page.Locator("[data-testid=ui-pagination-prev-button]");
    public ILocator PaginationNextButton => Page.Locator("[data-testid=ui-pagination-next-button]");
    public ILocator PaginationOutput => Page.Locator("[data-testid=ui-pagination-output]");

    public ILocator AccordionHeader(int index) =>
        Page.Locator($"[data-testid=ui-accordion-header-{index}]");

    public ILocator AccordionContent(int index) =>
        Page.Locator($"[data-testid=ui-accordion-content-{index}]");

    public ILocator Tab(string tabId) =>
        Page.Locator($"[data-testid=ui-tab-{tabId}]");

    public ILocator DataTableSortButton(DataTableColumn column) =>
        Page.Locator($"[data-testid=ui-data-table-sort-{column.ToString().ToLowerInvariant()}]");

    // aria-sort lives on the <th>, which has no testid; scope it from the sort button inside it.
    public ILocator DataTableHeader(DataTableColumn column) =>
        Page.Locator("th").Filter(new() { Has = DataTableSortButton(column) });

    public ILocator PaginationPage(int page) =>
        Page.Locator($"[data-testid=ui-pagination-page-{page}]");
}
