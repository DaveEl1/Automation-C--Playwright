using Microsoft.Playwright;
using QaPracticeHub.Framework;
using QaPracticeHub.Framework.Pages.Inputs;
using Page = QaPracticeHub.Framework.IPage;

namespace QaPracticeHub.Tests;

/// <summary>
/// End-to-end tests for the #inputs section: every input type accepts and displays data.
/// </summary>
public class InputsTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private Page _page = null!;
    private InputsLocators _locators = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });
        var playwrightPage = await _browser.NewPageAsync();
        _page = PageFactory.Wrap(playwrightPage);
        await _page.GotoAsync("https://qapracticehub.com/#inputs");
        _locators = new InputsLocators(_page);
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Text_input_accepts_text()
    {
        var value = "Hello, Playwright!";
        await _locators.TextInput.FillAsync(value);
        Assert.Equal(value, await _locators.TextInput.InputValueAsync());
    }

    [Fact]
    public async Task Email_input_is_email_type_and_accepts_value()
    {
        Assert.Equal("email", await _locators.EmailInput.GetAttributeAsync("type"));
        var value = "qa@example.com";
        await _locators.EmailInput.FillAsync(value);
        Assert.Equal(value, await _locators.EmailInput.InputValueAsync());
    }

    [Fact]
    public async Task Password_toggle_switches_visibility()
    {
        var before = await _locators.PasswordInput.GetAttributeAsync("type");
        await _locators.PasswordToggle.ClickAsync();
        var after = await _locators.PasswordInput.GetAttributeAsync("type");

        Assert.NotEqual(before, after);
        Assert.Equal("text", after);
    }

    [Fact]
    public async Task Number_input_accepts_value_within_range()
    {
        Assert.Equal("1", await _locators.NumberInput.GetAttributeAsync("min"));
        Assert.Equal("100", await _locators.NumberInput.GetAttributeAsync("max"));
        await _locators.NumberInput.FillAsync("42");
        Assert.Equal("42", await _locators.NumberInput.InputValueAsync());
    }

    [Fact]
    public async Task Date_input_accepts_date()
    {
        var value = "2026-09-09";
        await _locators.DateInput.FillAsync(value);
        Assert.Equal(value, await _locators.DateInput.InputValueAsync());
    }

    [Fact]
    public async Task Search_input_accepts_query()
    {
        var value = "automation";
        await _locators.SearchInput.FillAsync(value);
        Assert.Equal(value, await _locators.SearchInput.InputValueAsync());
    }

    [Fact]
    public async Task Phone_number_round_trips_and_keeps_default_prefix()
    {
        var value = "9876543210";
        await _locators.PhoneInput.FillAsync(value);
        Assert.Equal(value, await _locators.PhoneInput.InputValueAsync());
        Assert.Equal("+91", (await _locators.PhonePrefix.TextContentAsync())!.Trim());
    }

    [Fact]
    public async Task Country_code_button_is_visible_and_enabled()
    {
        // The picker interaction itself is covered at actor level.
        Assert.True(await _locators.PhoneCountryCodeButton.IsVisibleAsync());
        Assert.True(await _locators.PhoneCountryCodeButton.IsEnabledAsync());
    }

    [Fact]
    public async Task Textarea_accepts_multiline_text()
    {
        var value = "line one\nline two";
        await _locators.Textarea.FillAsync(value);
        Assert.Equal(value, await _locators.Textarea.InputValueAsync());
    }

    [Fact]
    public async Task Read_only_input_cannot_be_edited()
    {
        Assert.NotNull(await _locators.ReadOnlyInput.GetAttributeAsync("readonly"));
        Assert.Equal("Cannot edit this", await _locators.ReadOnlyInput.InputValueAsync());
    }

    [Fact]
    public async Task Disabled_input_is_disabled()
    {
        Assert.True(await _locators.DisabledInput.IsDisabledAsync());
    }

    [Fact]
    public async Task Type_and_see_output_echoes_text()
    {
        var value = "echo me";
        await _locators.TypeAndSeeOutputInput.FillAsync(value);
        Assert.Equal(value, (await _locators.TypeAndSeeOutputResult.TextContentAsync())!.Trim());
    }
}
