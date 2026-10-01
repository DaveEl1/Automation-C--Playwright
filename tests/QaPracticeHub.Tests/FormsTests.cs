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

    [Fact]
    public async Task CreateAccountForm_SucceedsWithValidDetails()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunCreateAccountWorkflowAsync(
            "Alice Doe", "alice@example.com", "password123"));

        Assert.True(result.Passed, $"Expected the create-account form to confirm a new account. {result.Message}");
    }

    [Fact]
    public async Task CreateAccountForm_ErrorsWithInvalidDetails()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunInvalidCreateAccountsWorkflowAsync(
            "Full name is required.",
            "Bob Ray", "bob@example.com", "x",
            "Password must be at least 8 characters.",
            "password123", "different456",
            "Passwords do not match."));

        Assert.True(result.Passed, $"Expected the create-account form to show errors for invalid details. {result.Message}");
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
