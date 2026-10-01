using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductActor : BaseActor<ProductLocators>
{
    public ProductActor(ProductLocators locators) : base(locators)
    {
    }

    public async Task PopulateProductAsync(string name, string sku, string category, string price, string stock)
    {
        await TypeTextAction.TypeAsync(Locators.NameInput, name);
        await TypeTextAction.TypeAsync(Locators.SkuInput, sku);
        await TypeTextAction.TypeAsync(Locators.CategoryInput, category);
        await TypeTextAction.TypeAsync(Locators.PriceInput, price);
        await TypeTextAction.TypeAsync(Locators.StockInput, stock);
    }

    public Task SubmitAddProductAsync() => ClickAction.ClickAsync(Locators.AddProductButton);
}
