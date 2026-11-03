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

    [Fact]
    public async Task SingleDropdown_UpdatesSelectedOption()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunSingleDropdownWorkflowAsync("Canada"));

        Assert.True(result.Passed, $"Expected output to track the selected country and reset. {result.Message}");
    }

    [Fact]
    public async Task ToggleSwitch_UpdatesOnOffStatus()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunToggleSwitchWorkflowAsync());

        Assert.True(result.Passed, $"Expected output to track the switch state both ways. {result.Message}");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(75)]
    [InlineData(100)]
    public async Task Slider_UpdatesValue(int value)
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunSliderWorkflowAsync(value));

        Assert.True(result.Passed, $"Expected output to show 'Value: {value}'. {result.Message}");
    }

    [Fact]
    public async Task DateInput_UpdatesSelectedDate()
    {
        DateOnly date = new(2026, 11, 3);
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunDateInputWorkflowAsync(date));

        Assert.True(result.Passed, $"Expected output to track the selected date and reset when cleared. {result.Message}");
    }

    [Fact]
    public async Task ToastNotification_ShowsMessage()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunToastWorkflowAsync());

        Assert.True(result.Passed, $"Expected the toast and output to show '{UiElementsCoordinator.ToastMessage}'. {result.Message}");
    }

    [Fact]
    public async Task StarRating_UpdatesRating()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunStarRatingWorkflowAsync());

        Assert.True(result.Passed, $"Expected output and highlighted stars to track the rating. {result.Message}");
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
