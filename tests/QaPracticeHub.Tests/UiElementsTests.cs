using Microsoft.Playwright;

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

    public async Task Practice_Hub_Ui_Elements_ToxtBox()
    {
        //TODO: refactor this to a reusable method in the framework
        IPage page = await _browser.NewPageAsync();
        IResponse? response = await page.GotoAsync("http://localhost:5173/");
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        //TODO:goto the UI Elements page, from UiElementsPage.cs

        //TODO:populate the text box with some text, and assert that the text is present in the text box from a method like GetTextBoxValue() in UiElementsPage.cs

        await page.CloseAsync();
    }
}

