using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductLocators : BaseLocators
{
    public ProductLocators(IPage page) : base(page)
    {
    }

    // Form: one form is used for both adding and editing; its heading and submit button tell the modes apart.
    public ILocator Form => Page.Locator("form.product-form");
    public ILocator NameInput => Form.Locator("#product-name");
    public ILocator SkuInput => Form.Locator("#product-sku");
    public ILocator CategoryInput => Form.Locator("#product-category");
    public ILocator PriceInput => Form.Locator("#product-price");
    public ILocator StockInput => Form.Locator("#product-stock");
    public ILocator AddProductButton => Form.GetByRole(AriaRole.Button, new() { Name = "Add product" });
    public ILocator SaveChangesButton => Form.GetByRole(AriaRole.Button, new() { Name = "Save changes" });
    public ILocator CancelButton => Form.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
    public ILocator SaveError => Form.GetByRole(AriaRole.Alert);

    // The submit button is disabled only while a save is in progress.
    public ILocator SavingButton => Form.Locator("button[type=submit]:disabled");

    // Table and toolbar.
    public ILocator ProductTable => Page.Locator("table.product-table");
    public ILocator ProductRows => ProductTable.Locator("tbody tr");
    public ILocator ProductCount => Page.Locator(".count-chip");
    public ILocator SimulateErrorsToggle => Page.ByLabel("Simulate API errors");
    public ILocator LoadErrorBanner => Page.Locator(".banner-error");
    public ILocator LoadErrorMessage => LoadErrorBanner.Locator("span");
    public ILocator TryAgainButton => LoadErrorBanner.GetByRole(AriaRole.Button, new() { Name = "Try again" });

    // Delete confirmation dialog.
    public ILocator DeleteDialog => Page.ByRole(AriaRole.Dialog, "Delete product");
    public ILocator DeleteDialogMessage => DeleteDialog.Locator("#confirm-dialog-message");
    public ILocator DeleteDialogError => DeleteDialog.GetByRole(AriaRole.Alert);
    public ILocator ConfirmDeleteButton => DeleteDialog.GetByRole(AriaRole.Button, new() { Name = "Delete product" });
    public ILocator FocusedDialogButton => DeleteDialog.Locator("button:focus");
    public ILocator CancelDeleteButton => DeleteDialog.GetByRole(AriaRole.Button, new() { Name = "Cancel" });

    public ILocator FormHeading(string title) => Form.GetByRole(AriaRole.Heading, new() { Name = title, Exact = true });

    public ILocator FieldError(ProductField field) => Form.Locator($"#product-{field.ToString().ToLowerInvariant()}-error");

    public ILocator ProductRow(string sku) =>
        ProductRows.Filter(new() { Has = Page.Locator($"td.mono:text-is('{sku}')") });

    public ILocator EditButton(string sku) => ProductRow(sku).GetByRole(AriaRole.Button, new() { Name = "Edit" });

    public ILocator DeleteButton(string sku) => ProductRow(sku).GetByRole(AriaRole.Button, new() { Name = "Delete" });
}
