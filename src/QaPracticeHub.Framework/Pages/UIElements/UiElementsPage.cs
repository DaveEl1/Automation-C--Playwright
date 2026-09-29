using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

public sealed class UiElementsPage : BasePage<UiElementsLocators>
{
    public const string SectionUrl = "http://localhost:5173/ui-elements";
    private const string OutputPrefix = "Output:";

    public UiElementsPage(IPage page)
        : this(page, new UiElementsLocators(page))
    {
    }

    public UiElementsPage(IPage page, UiElementsLocators locators)
        : base(page, locators)
    {
    }

    public override string Url => SectionUrl;

    /// <summary>
    /// Ensures the UI Elements section is active. The SPA switches views with nav buttons (no URL routing),
    /// so if the text field input is not visible this clicks the "UI Elements" nav button and waits for it to appear.
    /// </summary>
    public async Task EnsureUiElementsSectionAsync()
    {
        if (await Locators.TextFieldInput.IsVisibleAsync())
            return;

        var uiElementsNavButton = Page.ByRole(Microsoft.Playwright.AriaRole.Button, "UI Elements");
        await uiElementsNavButton.WaitForAsync();
        await uiElementsNavButton.ClickAsync();

        await Locators.TextFieldInput.WaitForAsync();
    }

    /// <summary>
    /// Enters text into the UI Elements text field, activating the section first if needed.
    /// </summary>
    public async Task EnterTextBoxTextAsync(string text)
    {
        await EnsureUiElementsSectionAsync();
        await Locators.TextFieldInput.FillAsync(text);
    }

    /// <summary>
    /// Reads the output box and returns the entered text (strips the "Output:" prefix).
    /// </summary>
    public async Task<string> GetTextBoxValueAsync()
    {
        string raw = (await Locators.TextFieldOutput.InnerTextAsync()).Trim();
        return raw.StartsWith(OutputPrefix, StringComparison.Ordinal) ? raw[OutputPrefix.Length..].Trim() : raw;
    }
}
