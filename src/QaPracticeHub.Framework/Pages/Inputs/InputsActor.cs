using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Inputs;

/// <summary>
/// User-level operations on the #inputs section, built from raw actions in Base/Actions.
/// </summary>
public class InputsActor : BaseActor<InputsLocators>
{
    public InputsActor(InputsLocators locators) : base(locators) { }

    /// <summary>Types text into the plain text field.</summary>
    public Task EnterTextAsync(string value) => TypeTextAction.TypeAsync(Locators.TextInput, value);

    /// <summary>Toggles password visibility (eye icon).</summary>
    public Task TogglePasswordVisibilityAsync() => ClickAction.ClickAsync(Locators.PasswordToggle);

    /// <summary>Types an email address.</summary>
    public Task EnterEmailAsync(string value) => TypeTextAction.TypeAsync(Locators.EmailInput, value);

    /// <summary>Types a number into the spinner field.</summary>
    public Task EnterNumberAsync(string value) => TypeTextAction.TypeAsync(Locators.NumberInput, value);

    /// <summary>Picks an ISO date (yyyy-MM-dd).</summary>
    public Task EnterDateAsync(string isoDate) => TypeTextAction.TypeAsync(Locators.DateInput, isoDate);

    /// <summary>Picks a time (HH:MM).</summary>
    public Task EnterTimeAsync(string time) => TypeTextAction.TypeAsync(Locators.TimeInput, time);

    /// <summary>Types a search query.</summary>
    public Task EnterSearchQueryAsync(string query) => TypeTextAction.TypeAsync(Locators.SearchInput, query);

    /// <summary>Opens the country-code picker (full custom-dropdown interaction is out of scope for now).</summary>
    public Task OpenCountryCodePickerAsync() => ClickAction.ClickAsync(Locators.PhoneCountryCodeButton);

    /// <summary>Types a phone number into the number field.</summary>
    public Task EnterPhoneNumberAsync(string value) => TypeTextAction.TypeAsync(Locators.PhoneInput, value);

    /// <summary>Types multi-line text into the textarea.</summary>
    public Task EnterTextareaAsync(string value) => TypeTextAction.TypeAsync(Locators.Textarea, value);

    /// <summary>Types into "Type &amp; See Output"; the page echoes the input below it.</summary>
    public Task EnterTypeAndSeeOutputAsync(string value) => TypeTextAction.TypeAsync(Locators.TypeAndSeeOutputInput, value);
}
