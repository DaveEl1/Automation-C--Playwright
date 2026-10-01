using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.UIElements;
using Xunit;

namespace QaPracticeHub.Tests;

public class UiElementsTests : PlaywrightTestBase
{
    [Fact]
    public async Task TextField_EchoesEnteredText()
    {
        const string text = "Hello, UI Elements!";
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunTextFieldWorkflowAsync(text));

        Assert.True(result.Passed, $"Expected output to contain the entered text. {result.Message}");
    }

    [Fact]
    public async Task TextArea_UpdatesWithEnteredText()
    {
        const string text = "Hello, Text Area!";
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunTextAreaWorkflowAsync(text));

        Assert.True(result.Passed, $"Expected output to show '{text.Length} characters'. {result.Message}");
    }

    [Fact]
    public async Task Click_Counter_Button_UpdatesCounter()
    {
        const int clicks = 3;
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunCounterWorkflowAsync(clicks));

        Assert.True(result.Passed, $"Expected output to show 'Clicked {clicks} times'. {result.Message}");
    }

    [Fact]
    public async Task Checkbox_Button_UpdatesCheckedStatus()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunSingleCheckboxWorkflowAsync());

        Assert.True(result.Passed, $"Expected output to track checked state both ways. {result.Message}");
    }

    [Fact]
    public async Task MultiCheckbox_UpdatesCheckedStatus()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunMultiCheckboxWorkflowAsync());

        Assert.True(result.Passed, $"Expected output to track the selected checkboxes. {result.Message}");
    }

    [Fact]
    public async Task RadioGroup_UpdatesCheckedStatus()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunRadioGroupWorkflowAsync());

        Assert.True(result.Passed, $"Expected output to track the selected radio option. {result.Message}");
    }

    private async Task<ValidationResult> WithUiElementsCoordinatorAsync(Func<UiElementsCoordinator, Task<ValidationResult>> workflow)
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        try
        {
            UiElementsCoordinator coordinator = new(new UiElementsPage(page));
            return await workflow(coordinator);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
