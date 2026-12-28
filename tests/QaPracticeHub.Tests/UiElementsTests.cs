using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.UIElements;
using Xunit;

namespace QaPracticeHub.Tests;

public class UiElementsTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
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

    [Fact]
    public async Task MultiSelectDropdown_UpdatesSelectedOptions()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunMultiSelectWorkflowAsync());

        Assert.True(result.Passed, $"Expected output to list the selected options in option order. {result.Message}");
    }

    [Fact]
    public async Task PasswordInput_TogglesVisibility()
    {
        const string password = "S3cret-Pass!";
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunPasswordVisibilityWorkflowAsync(password));

        Assert.True(result.Passed, $"Expected Show/Hide to switch the input between masked and plain text. {result.Message}");
    }

    [Theory]
    [InlineData("ap", new[] { "Apple", "Apricot", "Grape" })]
    [InlineData("BERRY", new[] { "Blueberry" })]
    [InlineData("zzz", new string[0])]
    public async Task SearchInput_FiltersResults(string query, string[] expectedResults)
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunSearchWorkflowAsync(query, expectedResults));

        Assert.True(result.Passed, $"Expected '{query}' to match [{string.Join(", ", expectedResults)}]. {result.Message}");
    }

    [Theory]
    [InlineData(1, "Items can be returned within 30 days for a full refund to the original payment method.")]
    [InlineData(2, "All products include a 12-month warranty covering manufacturing defects.")]
    public async Task Accordion_OpensOneItemAtATime(int itemIndex, string expectedContent)
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunAccordionWorkflowAsync(itemIndex, expectedContent));

        Assert.True(result.Passed, $"Expected item {itemIndex} to open alone and then close. {result.Message}");
    }

    [Theory]
    [InlineData("overview", "A high-level summary of the dashboard.")]
    [InlineData("activity", "Recent activity: login, file upload, settings change.")]
    [InlineData("settings", "Configure your preferences here.")]
    public async Task Tabs_ShowSelectedTabContent(string tabId, string expectedContent)
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunTabWorkflowAsync(tabId, expectedContent));

        Assert.True(result.Passed, $"Expected the '{tabId}' tab to be selected and its content shown. {result.Message}");
    }

    [Fact]
    public async Task DataTable_SortsByColumn()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunDataTableSortWorkflowAsync());

        Assert.True(result.Passed, $"Expected rows and aria-sort to follow each sort click. {result.Message}");
    }

    [Fact]
    public async Task Pagination_NavigatesPages()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunPaginationWorkflowAsync());

        Assert.True(result.Passed, $"Expected the page indicator and Previous/Next state to track navigation. {result.Message}");
    }

    [Fact]
    public async Task FileUpload_ListsAndClearsFiles()
    {
        // Exact sizes keep the app's "(x.x KB)" label deterministic: 1024 B → 1.0 KB, 2048 B → 2.0 KB.
        string folder = Directory.CreateTempSubdirectory("ui-file-upload-").FullName;
        try
        {
            string[] files =
            {
                CreateFile(folder, "notes.txt", 1024),
                CreateFile(folder, "data.csv", 2048),
            };
            ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunFileUploadWorkflowAsync(files));

            Assert.True(result.Passed, $"Expected the uploaded files to be listed with their sizes and then cleared. {result.Message}");
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ProgressBar_RunsToCompletion()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunProgressBarWorkflowAsync());

        Assert.True(result.Passed, $"Expected the bar to run from 0% to 100% with the button disabled meanwhile. {result.Message}");
    }

    [Theory]
    [InlineData(ModalCloseMethod.CloseButton)]
    [InlineData(ModalCloseMethod.EscapeKey)]
    [InlineData(ModalCloseMethod.OverlayClick)]
    public async Task ModalDialog_OpensAndCloses(ModalCloseMethod closeMethod)
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunModalWorkflowAsync(closeMethod));

        Assert.True(result.Passed, $"Expected the modal to open and then close via {closeMethod}. {result.Message}");
    }

    [Fact]
    public async Task Tooltip_ShowsWhileHovered()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunTooltipHoverWorkflowAsync());

        Assert.True(result.Passed, $"Expected the tooltip only while the trigger is hovered. {result.Message}");
    }

    [Fact]
    public async Task Tooltip_ShowsWhileFocused()
    {
        ValidationResult result = await WithUiElementsCoordinatorAsync(coordinator => coordinator.RunTooltipFocusWorkflowAsync());

        Assert.True(result.Passed, $"Expected the tooltip only while the trigger has focus. {result.Message}");
    }

    private static string CreateFile(string folder, string name, int sizeInBytes)
    {
        string path = Path.Combine(folder, name);
        File.WriteAllBytes(path, new byte[sizeInBytes]);
        return path;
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
