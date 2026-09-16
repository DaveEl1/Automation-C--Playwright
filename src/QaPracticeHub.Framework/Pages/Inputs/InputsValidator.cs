using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Inputs;

/// <summary>
/// Post-action checks for the #inputs section. Reads state via locators only and returns results; never mutates.
/// </summary>
public class InputsValidator : BaseValidator<InputsLocators>
{
    public InputsValidator(InputsLocators locators) : base(locators) { }

    /// <summary>Waits until the #inputs section is visible on the page.</summary>
    public Task EnsureSectionVisibleAsync() => WaitAction.WaitForVisibleAsync(Locators.Section);

    /// <summary>The "Type &amp; See Output" echo area mirrors the typed text.</summary>
    public async Task<ValidationResult> CheckEchoMatchesInputAsync(string expected)
    {
        var actual = (await Locators.TypeAndSeeOutputResult.TextContentAsync())!.Trim();
        return actual == expected
            ? new ValidationResult(true, $"Echo output matches input: \"{actual}\".")
            : new ValidationResult(false, $"Echo output mismatch: expected \"{expected}\", got \"{actual}\".");
    }

    /// <summary>The password field's type attribute reflects the requested visibility.</summary>
    public async Task<ValidationResult> CheckPasswordVisibilityAsync(bool visible)
    {
        var actualType = await Locators.PasswordInput.GetAttributeAsync("type");
        var expectedType = visible ? "text" : "password";
        return actualType == expectedType
            ? new ValidationResult(true, $"Password field is {(visible ? "visible" : "hidden")} (type=\"{actualType}\").")
            : new ValidationResult(false, $"Password field type is \"{actualType}\", expected \"{expectedType}\".");
    }

    /// <summary>The read-only field still holds its pre-filled value.</summary>
    public async Task<ValidationResult> CheckReadOnlyValueAsync(string expected)
    {
        var actual = await Locators.ReadOnlyInput.InputValueAsync();
        return actual == expected
            ? new ValidationResult(true, $"Read-only input unchanged: \"{actual}\".")
            : new ValidationResult(false, $"Read-only input changed: expected \"{expected}\", got \"{actual}\".");
    }

    /// <summary>The disabled field reports its disabled state.</summary>
    public async Task<ValidationResult> CheckDisabledInputIsDisabledAsync()
    {
        var isDisabled = await Locators.DisabledInput.IsDisabledAsync();
        return isDisabled
            ? new ValidationResult(true, "Disabled input is disabled.")
            : new ValidationResult(false, "Disabled input is not reported as disabled.");
    }
}
