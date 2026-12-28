using System.Runtime.CompilerServices;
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

    [Theory]
    [InlineData(AppSection.Home)]
    [InlineData(AppSection.Products)]
    [InlineData(AppSection.Forms)]
    [InlineData(AppSection.UiElements)]
    public async Task DirectLink_OpensSection(AppSection section)
    {
        ValidationResult result = await WithHomeCoordinatorAsync(coordinator => coordinator.RunDirectLinkWorkflowAsync(section));

        Assert.True(result.Passed, $"Expected the address of {section} to open it directly. {result.Message}");
    }

    [Fact]
    public async Task BackAndForward_MoveBetweenSections()
    {
        ValidationResult result = await WithHomeCoordinatorAsync(coordinator =>
            coordinator.RunBackAndForwardWorkflowAsync(AppSection.Products, AppSection.Forms));

        Assert.True(result.Passed, $"Expected Back and Forward to follow the sections visited. {result.Message}");
    }

    private Task<ValidationResult> WithHomeCoordinatorAsync(
        Func<HomeCoordinator, Task<ValidationResult>> workflow, [CallerMemberName] string testName = "") =>
        RunOnNewPageAsync(page => workflow(new HomeCoordinator(new HomePage(page))), testName);
}
