using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Inputs;

/// <summary>
/// Locators for the #inputs section of qapracticehub.com. One property per element in the live inventory:
/// text, email, password (+ toggle), number, date, time, search, phone (with country code + feedback),
/// textarea, read-only, disabled, and "Type &amp; See Output" echo pair.
/// </summary>
public class InputsLocators : BaseLocators
{
    public InputsLocators(IPage page) : base(page) { }

    /// <summary>The #inputs section container.</summary>
    public ILocator Section => Page.Locator("#inputs");

    /// <summary>Section heading inside #inputs (H2: "Text Inputs").</summary>
    public ILocator SectionHeading => Section.GetByRole(AriaRole.Heading, new LocatorGetByRoleOptions { Level = 2 });

    /// <summary>Plain text field (label: "Text Input").</summary>
    public ILocator TextInput => Page.ByLabel("Text Input");

    /// <summary>Email field (label: "Email Input").</summary>
    public ILocator EmailInput => Page.ByLabel("Email Input");

    /// <summary>Password field (label: "Password Input").</summary>
    public ILocator PasswordInput => Page.ByLabel("Password Input");

    /// <summary>Show/hide password button. Uses data-testid because its aria-label flips between "Show password" and "Hide password".</summary>
    public ILocator PasswordToggle => Page.ByTestId("password-input-toggle");

    /// <summary>Number field (label: "Number Input", min 1, max 100).</summary>
    public ILocator NumberInput => Page.ByLabel("Number Input");

    /// <summary>Date picker (label: "Date Input").</summary>
    public ILocator DateInput => Page.ByLabel("Date Input");

    /// <summary>Time picker (label: "Time Input").</summary>
    public ILocator TimeInput => Page.ByLabel("Time Input");

    /// <summary>Search field (label: "Search Input").</summary>
    public ILocator SearchInput => Page.ByLabel("Search Input");

    /// <summary>Phone number field (label: "Phone Input").</summary>
    public ILocator PhoneInput => Page.ByLabel("Phone Input");

    /// <summary>Country code selector button (aria-label: "Select country code").</summary>
    public ILocator PhoneCountryCodeButton => Page.ByRole(AriaRole.Button, "Select country code");

    /// <summary>Current phone prefix display (default "+91"), updated by the country picker.</summary>
    public ILocator PhonePrefix => Page.ByTestId("phone-prefix");

    /// <summary>Live validation feedback line under the phone field.</summary>
    public ILocator PhoneFeedback => Page.ByTestId("tel-feedback");

    /// <summary>Multiline textarea (label: "Textarea").</summary>
    public ILocator Textarea => Page.ByLabel("Textarea");

    /// <summary>Read-only field, pre-filled with "Cannot edit this" (label: "Read-only Input").</summary>
    public ILocator ReadOnlyInput => Page.ByLabel("Read-only Input");

    /// <summary>Disabled field (label: "Disabled Input").</summary>
    public ILocator DisabledInput => Page.ByLabel("Disabled Input");

    /// <summary>Echo input (label: "Type &amp; See Output").</summary>
    public ILocator TypeAndSeeOutputInput => Page.ByLabel("Type & See Output");

    /// <summary>&lt;output&gt; element mirroring the echo input live.</summary>
    public ILocator TypeAndSeeOutputResult => Page.ByTestId("input-output-result");
}
