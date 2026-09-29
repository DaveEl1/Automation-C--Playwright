using Microsoft.Playwright;
using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Pages.UIElements;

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
    public async Task Practice_Hub_Ui_Elements_TextBox()
    {
        var page = await PageFactory.CreateAsync(_browser);
        var uiElements = new UiElementsPage(page, new UiElementsLocators(page));
        await uiElements.GoToAsync();

        const string enteredText = "Hello from Playwright";
        await uiElements.EnterTextBoxTextAsync(enteredText);

        var actual = await uiElements.GetTextBoxValueAsync();
        Assert.Contains(enteredText, actual);

        await page.CloseAsync();
    }
}

