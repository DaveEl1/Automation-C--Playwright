using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Forms;
using Xunit;

namespace QaPracticeHub.Tests;

public class FormsTests : PlaywrightTestBase
{
    [Fact]
    public async Task SignInForm_UpdatesWithEnteredCredentials()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunSignInWorkflowAsync(
            "alice@example.com", "password123",
            "bob@example.com", "hunter2secret"));

        Assert.True(result.Passed, $"Expected the sign-in form to update with entered credentials. {result.Message}");
    }

    [Fact]
    public async Task SignInForm_ErrorsWithIncorrectCredentials()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunInvalidSignInsWorkflowAsync(
            "carol@example.com", "short",
            "Password must be at least 8 characters.",
            "Email is required."));

        Assert.True(result.Passed, $"Expected the sign-in form to show errors for invalid credentials. {result.Message}");
    }

    private async Task<ValidationResult> WithFormsCoordinatorAsync(Func<FormsCoordinator, Task<ValidationResult>> workflow)
    {
        IPage page = await PageFactory.CreateAsync(_browser);
        try
        {
            FormsCoordinator coordinator = new(new FormsPage(page));
            return await workflow(coordinator);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
