using Microsoft.Playwright;
using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Pages.Inputs;

namespace QaPracticeHub.Tests;

// TEMPORARY: verifies every InputsLocators property resolves on the live site. Delete after verification.
public class TempInputsLocatorsProbe : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task All_inputs_locators_resolve_on_live_site()
    {
        var page = PageFactory.Wrap(await _browser.NewPageAsync());
        await page.GotoAsync("https://qapracticehub.com/#inputs");

        var locators = new InputsLocators(page);

        // Every locator must resolve to exactly one element.
        Assert.Equal(1, await locators.TextInput.CountAsync());
        Assert.Equal(1, await locators.EmailInput.CountAsync());
        Assert.Equal(1, await locators.PasswordInput.CountAsync());
        Assert.Equal(1, await locators.PasswordToggle.CountAsync());
        Assert.Equal(1, await locators.NumberInput.CountAsync());
        Assert.Equal(1, await locators.DateInput.CountAsync());
        Assert.Equal(1, await locators.TimeInput.CountAsync());
        Assert.Equal(1, await locators.SearchInput.CountAsync());
        Assert.Equal(1, await locators.PhoneInput.CountAsync());
        Assert.Equal(1, await locators.PhoneCountryCodeButton.CountAsync());
        Assert.Equal(1, await locators.PhonePrefix.CountAsync());
        Assert.Equal(1, await locators.PhoneFeedback.CountAsync());
        Assert.Equal(1, await locators.Textarea.CountAsync());
        Assert.Equal(1, await locators.ReadOnlyInput.CountAsync());
        Assert.Equal(1, await locators.DisabledInput.CountAsync());
        Assert.Equal(1, await locators.TypeAndSeeOutputInput.CountAsync());
        Assert.Equal(1, await locators.TypeAndSeeOutputResult.CountAsync());

        // Spot-checks that the right elements (not merely *some* element) were found.
        Assert.Equal("Cannot edit this", await locators.ReadOnlyInput.InputValueAsync());
        Assert.True(await locators.DisabledInput.IsDisabledAsync(), "DisabledInput should be disabled");
        Assert.Equal("+91", (await locators.PhonePrefix.TextContentAsync())!.Trim());
        Assert.Equal("1", await locators.NumberInput.GetAttributeAsync("min"));
        Assert.Equal("100", await locators.NumberInput.GetAttributeAsync("max"));

        await page.CloseAsync();
    }
}
