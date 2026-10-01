using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductCoordinator : BaseCoordinator<ProductPage>
{
    private readonly ProductActor _actor;
    private readonly ProductValidator _validator;

    public ProductCoordinator(ProductPage page) : base(page)
    {
        _actor = new ProductActor(page.Locators);
        _validator = new ProductValidator(page.Locators);
    }

    public async Task<ValidationResult> RunAddProductWorkflowAsync(string name, string sku, string category, string price, string stock)
    {
        await Page.GoToAsync();
        await _actor.PopulateProductAsync(name, sku, category, price, stock);
        await _actor.SubmitAddProductAsync();
        return await _validator.ValidateProductAddedAsync(name, sku, category, price, stock);
    }
}
