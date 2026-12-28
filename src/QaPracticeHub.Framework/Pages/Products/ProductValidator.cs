using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Products;

// Loading, saving and deleting go through a mock API with about 400 ms of latency, so checks that follow them wait
// for the end state before reading anything.
public class ProductValidator : BaseValidator<ProductLocators>
{
    private const string AddFormTitle = "Add a product";

    public ProductValidator(ProductLocators locators) : base(locators)
    {
    }

    public async Task<ValidationResult> ValidateProductCountAsync(int expected)
    {
        ValidationResult loaded = await ValidateVisibilityAsync("product table", Locators.ProductTable, true);
        if (!loaded.Passed)
        {
            return loaded;
        }

        string countText = await ReadTextAction.GetInnerTextAsync(Locators.ProductCount);
        return FirstFailure(
            Compare("number of product rows", await CountAction.CountAsync(Locators.ProductRows), expected),
            Compare("product count label", countText.ToLowerInvariant(), $"{expected} products"));
    }

    public async Task<ValidationResult> ValidateProductRowAsync(ProductDetails expected)
    {
        ILocator row = Locators.ProductRow(expected.Sku);
        ValidationResult shown = await ValidateVisibilityAsync($"row with SKU '{expected.Sku}'", row, true);
        if (!shown.Passed)
        {
            return shown;
        }

        IReadOnlyList<string> cells = await ReadTextAction.GetAllInnerTextsAsync(row.Locator("td"));
        ProductDetails actual = new(cells[0], cells[1], cells[2], cells[3], cells[4]);
        return Compare("product row", actual, expected);
    }

    public Task<ValidationResult> ValidateProductRemovedAsync(string sku) =>
        ValidateVisibilityAsync($"row with SKU '{sku}'", Locators.ProductRow(sku), false);

    // Expects exactly these errors, no others, and that the rejected form was never sent to the API.
    public async Task<ValidationResult> ValidateRejectedAsync(IReadOnlyDictionary<ProductField, string> expectedErrors)
    {
        List<ValidationResult> checks = new();
        foreach (ProductField field in Enum.GetValues<ProductField>())
        {
            string actual = await ReadIfVisibleAsync(Locators.FieldError(field));
            checks.Add(Compare($"{field} error", actual, expectedErrors.GetValueOrDefault(field, string.Empty)));
        }

        checks.Add(Compare("save in progress", await VisibilityAction.IsVisibleAsync(Locators.SavingButton), false));
        return FirstFailure(checks.ToArray());
    }

    public Task<ValidationResult> ValidateAddFormShownAsync() =>
        ValidateVisibilityAsync("add product form", Locators.FormHeading(AddFormTitle), true);

    public async Task<ValidationResult> ValidateEmptyAddFormAsync()
    {
        ValidationResult shown = await ValidateAddFormShownAsync();
        return shown.Passed ? await ValidateFormValuesAsync(ProductDetails.Empty) : shown;
    }

    public async Task<ValidationResult> ValidateEditFormAsync(ProductDetails expected)
    {
        ValidationResult shown = await ValidateVisibilityAsync(
            $"edit form for '{expected.Name}'", Locators.FormHeading($"Edit {expected.Name}"), true);
        return shown.Passed ? await ValidateFormValuesAsync(expected) : shown;
    }

    // A failed save shows its error and keeps what was entered.
    public async Task<ValidationResult> ValidateSaveFailedAsync(string expectedError, ProductDetails entered)
    {
        ValidationResult error = await ValidateMessageAsync("save error", Locators.SaveError, expectedError);
        return error.Passed ? await ValidateFormValuesAsync(entered) : error;
    }

    public async Task<ValidationResult> ValidateSaveSucceededAsync()
    {
        ValidationResult finished = await ValidateVisibilityAsync("save in progress", Locators.SavingButton, false);
        return finished.Passed
            ? Compare("save error", await ReadIfVisibleAsync(Locators.SaveError), string.Empty)
            : finished;
    }

    public Task<ValidationResult> ValidateDeleteDialogAsync(ProductDetails product) =>
        ValidateMessageAsync(
            "delete confirmation",
            Locators.DeleteDialogMessage,
            $"Are you sure you want to delete \"{product.Name}\" ({product.Sku})? This cannot be undone.");

    public Task<ValidationResult> ValidateDeleteDialogClosedAsync() =>
        ValidateVisibilityAsync("delete dialog", Locators.DeleteDialog, false);

    public Task<ValidationResult> ValidateDeleteFailedAsync(string expectedError) =>
        ValidateMessageAsync("delete error", Locators.DeleteDialogError, expectedError);

    public Task<ValidationResult> ValidateLoadFailedAsync(string expectedError) =>
        ValidateMessageAsync("load error", Locators.LoadErrorMessage, expectedError);

    public async Task<ValidationResult> ValidateNoLoadErrorAsync() =>
        Compare("load error visible", await VisibilityAction.IsVisibleAsync(Locators.LoadErrorBanner), false);

    public async Task<ValidationResult> ValidateFocusedDialogButtonAsync(string expectedButton) =>
        Compare("focused dialog button", await ReadIfVisibleAsync(Locators.FocusedDialogButton), expectedButton);

    private async Task<ValidationResult> ValidateFormValuesAsync(ProductDetails expected)
    {
        ProductDetails actual = new(
            await GetValueAction.GetValueAsync(Locators.NameInput),
            await GetValueAction.GetValueAsync(Locators.SkuInput),
            await GetValueAction.GetValueAsync(Locators.CategoryInput),
            await GetValueAction.GetValueAsync(Locators.PriceInput),
            await GetValueAction.GetValueAsync(Locators.StockInput));
        return Compare("form values", actual, expected);
    }

    private static async Task<ValidationResult> ValidateMessageAsync(string subject, ILocator element, string expected)
    {
        ValidationResult shown = await ValidateVisibilityAsync(subject, element, true);
        return shown.Passed ? Compare(subject, await ReadTextAction.GetInnerTextAsync(element), expected) : shown;
    }

    private static async Task<string> ReadIfVisibleAsync(ILocator element) =>
        await VisibilityAction.IsVisibleAsync(element) ? await ReadTextAction.GetInnerTextAsync(element) : string.Empty;
}
