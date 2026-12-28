using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductActor : BaseActor<ProductLocators>
{
    public ProductActor(ProductLocators locators) : base(locators)
    {
    }

    public async Task PopulateProductAsync(ProductDetails product)
    {
        await TypeTextAction.TypeAsync(Locators.NameInput, product.Name);
        await TypeTextAction.TypeAsync(Locators.SkuInput, product.Sku);
        await TypeTextAction.TypeAsync(Locators.CategoryInput, product.Category);
        await TypeTextAction.TypeAsync(Locators.PriceInput, product.Price);
        await TypeTextAction.TypeAsync(Locators.StockInput, product.Stock);
    }

    public Task SubmitAddProductAsync() => ClickAction.ClickAsync(Locators.AddProductButton);

    public Task OpenEditFormAsync(string sku) => ClickAction.ClickAsync(Locators.EditButton(sku));

    public Task SaveChangesAsync() => ClickAction.ClickAsync(Locators.SaveChangesButton);

    public Task CancelFormAsync() => ClickAction.ClickAsync(Locators.CancelButton);

    public Task OpenDeleteDialogAsync(string sku) => ClickAction.ClickAsync(Locators.DeleteButton(sku));

    public Task ConfirmDeleteAsync() => ClickAction.ClickAsync(Locators.ConfirmDeleteButton);

    public Task CancelDeleteAsync() => ClickAction.ClickAsync(Locators.CancelDeleteButton);

    public Task SetErrorSimulationAsync(bool enabled) => ToggleAction.SetAsync(Locators.SimulateErrorsToggle, enabled);

    // For use while the delete dialog is open: its overlay blocks clicks on the toggle, but the keyboard still reaches it.
    public Task SwitchErrorSimulationByKeyboardAsync() => PressKeyAction.PressAsync(Locators.SimulateErrorsToggle, "Space");

    public Task RetryLoadingAsync() => ClickAction.ClickAsync(Locators.TryAgainButton);
}
