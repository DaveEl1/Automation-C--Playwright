using Microsoft.Playwright;
using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.UIElements;
using Xunit;

namespace QaPracticeHub.Tests;

public class UiElementsTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task TextField_EchoesEnteredText()
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        UiElementsCoordinator coordinator = new(new UiElementsPage(page));

        ValidationResult result = await coordinator.RunTextFieldWorkflowAsync("Hello, UI Elements!");

        Assert.True(result.Passed, $"Expected output to contain the entered text. {result.Message}");
        await page.CloseAsync();
    }

    [Fact]
    public async Task TextArea_UpdatesWithEnteredText()
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        UiElementsCoordinator coordinator = new(new UiElementsPage(page));

        string text = "Hello, Text Area!";
        ValidationResult result = await coordinator.RunTextAreaWorkflowAsync(text);

        Assert.True(result.Passed, $"Expected output to show '{text.Length} characters'. {result.Message}");
        await page.CloseAsync();
    }

    [Fact]
    public async Task Click_Counter_Button_UpdatesCounter()
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        UiElementsCoordinator coordinator = new(new UiElementsPage(page));

        const int clicks = 3;
        ValidationResult result = await coordinator.RunCounterWorkflowAsync(clicks);

        Assert.True(result.Passed, $"Expected output to show 'Clicked {clicks} times'. {result.Message}");
        await page.CloseAsync();
    }

    [Fact]
    public async Task Checkbox_Button_UpdatesCheckedStatus()
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        UiElementsCoordinator coordinator = new(new UiElementsPage(page));

        ValidationResult result = await coordinator.RunSingleCheckboxWorkflowAsync();

        Assert.True(result.Passed, $"Expected output to track checked state both ways. {result.Message}");
        await page.CloseAsync();
    }

    [Fact]
    public async Task MultiCheckbox__UpdatesCheckedStatus()
    {
        QaPracticeHub.Framework.IPage page = await PageFactory.CreateAsync(_browser);
        UiElementsCoordinator coordinator = new(new UiElementsPage(page));

        ValidationResult result = await coordinator.RunMultiCheckboxWorkflowAsync();

        Assert.True(result.Passed, $"Expected output to track the selected checkboxes. {result.Message}");
        await page.CloseAsync();
    }
}
