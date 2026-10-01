using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductValidator : BaseValidator<ProductLocators>
{
    public ProductValidator(ProductLocators locators) : base(locators)
    {
    }

    public async Task<ValidationResult> ValidateProductAddedAsync(string name, string sku, string category, string price, string stock)
    {
        ILocator row = Locators.ProductTable.GetByRole(AriaRole.Row).Filter(new() { HasText = sku });
        try
        {
            await WaitAction.WaitForVisibleAsync(row);
        }
        catch (TimeoutException)
        {
            return new ValidationResult(false, $"Expected a product row with SKU '{sku}' in the table, but none appeared.");
        }

        ILocator cells = row.Locator("td");
        string actualName = await ReadTextAction.GetInnerTextAsync(cells.Nth(0));
        string actualSku = await ReadTextAction.GetInnerTextAsync(cells.Nth(1));
        string actualCategory = await ReadTextAction.GetInnerTextAsync(cells.Nth(2));
        string actualPrice = await ReadTextAction.GetInnerTextAsync(cells.Nth(3));
        string actualStock = await ReadTextAction.GetInnerTextAsync(cells.Nth(4));

        bool passed = actualName == name
            && actualSku == sku
            && actualCategory == category
            && actualPrice.Contains(price)
            && actualStock.Contains(stock);

        return new ValidationResult(passed, $"Expected row '{name} | {sku} | {category} | {price} | {stock}', but found '{actualName} | {actualSku} | {actualCategory} | {actualPrice} | {actualStock}'.");
    }
}
