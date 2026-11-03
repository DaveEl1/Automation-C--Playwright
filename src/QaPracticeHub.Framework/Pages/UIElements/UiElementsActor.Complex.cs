using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Complex components: accordion, tabs, data table and pagination.
public partial class UiElementsActor
{
    public Task ClickAccordionHeaderAsync(int index) => ClickAction.ClickAsync(Locators.AccordionHeader(index));

    public Task OpenTabAsync(string tabId) => ClickAction.ClickAsync(Locators.Tab(tabId));

    public Task SortDataTableAsync(DataTableColumn column) => ClickAction.ClickAsync(Locators.DataTableSortButton(column));

    public Task GoToNextPageAsync() => ClickAction.ClickAsync(Locators.PaginationNextButton);

    public Task GoToPreviousPageAsync() => ClickAction.ClickAsync(Locators.PaginationPreviousButton);

    public Task GoToPageAsync(int page) => ClickAction.ClickAsync(Locators.PaginationPage(page));
}
