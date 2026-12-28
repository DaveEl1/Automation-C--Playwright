using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Products;
using Xunit;

namespace QaPracticeHub.Tests;

public class ProductTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    public async Task AddProduct_NewRowAppearsWithEnteredValues()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunAddProductWorkflowAsync(
            "Automation Widget", "ATW-001", "Widgets", "19.99", "42"));

        Assert.True(result.Passed, $"Expected a new product row with the entered values. {result.Message}");
    }

    private async Task<ValidationResult> WithProductCoordinatorAsync(Func<ProductCoordinator, Task<ValidationResult>> workflow)
    {
        IPage page = await PageFactory.CreateAsync(_browser);
        try
        {
            ProductCoordinator coordinator = new(new ProductPage(page));
            return await workflow(coordinator);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
