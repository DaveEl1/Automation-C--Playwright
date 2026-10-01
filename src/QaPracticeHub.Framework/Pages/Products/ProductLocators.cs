using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductLocators : BaseLocators
{
    public ILocator Form { get; }
    public ILocator NameInput { get; }
    public ILocator SkuInput { get; }
    public ILocator CategoryInput { get; }
    public ILocator PriceInput { get; }
    public ILocator StockInput { get; }
    public ILocator AddProductButton { get; }
    public ILocator ProductTable { get; }

    public ProductLocators(IPage page) : base(page)
    {
        Form = Page.Locator("form.product-form");
        NameInput = Form.Locator("#product-name");
        SkuInput = Form.Locator("#product-sku");
        CategoryInput = Form.Locator("#product-category");
        PriceInput = Form.Locator("#product-price");
        StockInput = Form.Locator("#product-stock");
        AddProductButton = Form.GetByRole(AriaRole.Button, new() { Name = "Add product" });
        ProductTable = Page.Locator("table.product-table");
    }
}
