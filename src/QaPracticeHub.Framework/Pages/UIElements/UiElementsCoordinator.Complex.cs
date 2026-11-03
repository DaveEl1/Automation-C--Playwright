using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// Complex components: accordion, tabs, data table and pagination.
public partial class UiElementsCoordinator
{
    private const int PaginationTotalPages = 7;

    private static readonly string[] ProductsByName = { "Mechanical keyboard", "Monitor arm", "Office chair", "Standing desk", "USB-C hub" };
    private static readonly string[] ProductsByPrice = { "USB-C hub", "Monitor arm", "Mechanical keyboard", "Office chair", "Standing desk" };

    public async Task<ValidationResult> RunAccordionWorkflowAsync(int itemIndex, string expectedContent)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateAccordionOpenItemAsync(0),
            async () =>
            {
                await _actor.ClickAccordionHeaderAsync(itemIndex);
                return await _validator.ValidateAccordionOpenItemAsync(itemIndex, expectedContent);
            },
            async () =>
            {
                await _actor.ClickAccordionHeaderAsync(itemIndex);
                return await _validator.ValidateAccordionOpenItemAsync(null);
            });
    }

    public async Task<ValidationResult> RunTabWorkflowAsync(string tabId, string expectedContent)
    {
        await Page.GoToAsync();
        await _actor.OpenTabAsync(tabId);
        return await _validator.ValidateActiveTabAsync(tabId, expectedContent);
    }

    public async Task<ValidationResult> RunDataTableSortWorkflowAsync()
    {
        await Page.GoToAsync();

        async Task<ValidationResult> SortAndValidate(DataTableColumn column, bool ascending, string[] ascendingOrder)
        {
            await _actor.SortDataTableAsync(column);
            return await _validator.ValidateDataTableSortAsync(column, ascending, ascending ? ascendingOrder : ascendingOrder.Reverse().ToArray());
        }

        return await RunStepsAsync(
            () => _validator.ValidateDataTableSortAsync(DataTableColumn.Name, ascending: true, ProductsByName),
            () => SortAndValidate(DataTableColumn.Price, ascending: true, ProductsByPrice),
            () => SortAndValidate(DataTableColumn.Price, ascending: false, ProductsByPrice),
            () => SortAndValidate(DataTableColumn.Name, ascending: true, ProductsByName));
    }

    public async Task<ValidationResult> RunPaginationWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidatePaginationAsync(1, PaginationTotalPages),
            async () =>
            {
                await _actor.GoToNextPageAsync();
                return await _validator.ValidatePaginationAsync(2, PaginationTotalPages);
            },
            async () =>
            {
                await _actor.GoToPageAsync(PaginationTotalPages);
                return await _validator.ValidatePaginationAsync(PaginationTotalPages, PaginationTotalPages);
            },
            async () =>
            {
                await _actor.GoToPreviousPageAsync();
                return await _validator.ValidatePaginationAsync(PaginationTotalPages - 1, PaginationTotalPages);
            });
    }
}
