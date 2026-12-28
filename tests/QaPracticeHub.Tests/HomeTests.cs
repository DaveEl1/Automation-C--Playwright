using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Home;
using Xunit;

namespace QaPracticeHub.Tests;

public class HomeTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
{
    [Theory]
    [InlineData(AppSection.Products)]
    [InlineData(AppSection.Forms)]
    [InlineData(AppSection.UiElements)]
    public async Task NavBar_OpensSectionAndReturnsHome(AppSection section)
    {
        ValidationResult result = await WithHomeCoordinatorAsync(coordinator => coordinator.RunNavBarWorkflowAsync(section));

        Assert.True(result.Passed, $"Expected the nav bar to open {section} and return Home. {result.Message}");
    }

    [Fact]
    public async Task Brand_ReturnsHome()
    {
        ValidationResult result = await WithHomeCoordinatorAsync(coordinator => coordinator.RunBrandWorkflowAsync(AppSection.Forms));

        Assert.True(result.Passed, $"Expected the brand button to return Home. {result.Message}");
    }

    [Fact]
    public async Task OpenProductManager_OpensProducts()
    {
        ValidationResult result = await WithHomeCoordinatorAsync(coordinator => coordinator.RunOpenProductManagerWorkflowAsync());

        Assert.True(result.Passed, $"Expected the button to open Products. {result.Message}");
    }

    private async Task<ValidationResult> WithHomeCoordinatorAsync(Func<HomeCoordinator, Task<ValidationResult>> workflow)
    {
        IPage page = await PageFactory.CreateAsync(_browser);
        try
        {
            HomeCoordinator coordinator = new(new HomePage(page));
            return await workflow(coordinator);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
