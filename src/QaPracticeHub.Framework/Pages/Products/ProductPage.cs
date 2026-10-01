using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Products;

public class ProductPage : BasePage<ProductLocators>
{
    public new ProductLocators Locators => base.Locators;

    protected override string SectionNavButton => "Products";

    public ProductPage(IPage page) : base(page, new ProductLocators(page))
    {
    }
}
