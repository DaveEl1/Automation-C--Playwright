using System.Globalization;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.UIElements;

public class UiElementsActor : BaseActor<UiElementsLocators>
{
    public UiElementsActor(UiElementsLocators locators) : base(locators)
    {
    }

    public Task PopulateTextFieldAsync(string text) => TypeTextAction.TypeAsync(Locators.TextFieldInput, text);

    public Task PopulateTextAreaAsync(string text) => TypeTextAction.TypeAsync(Locators.TextAreaInput, text);

    public Task ClickCounterButtonAsync() => ClickAction.ClickAsync(Locators.CounterButton);

    public Task CheckSingleCheckboxAsync() => ToggleAction.CheckAsync(Locators.SingleCheckbox);

    public Task UncheckSingleCheckboxAsync() => ToggleAction.UncheckAsync(Locators.SingleCheckbox);

    public Task CheckMultiCheckboxAsync(string option) => ToggleAction.CheckAsync(Locators.MultiCheckbox(option));

    public Task UncheckMultiCheckboxAsync(string option) => ToggleAction.UncheckAsync(Locators.MultiCheckbox(option));

    public Task SelectRadioAsync(string option) => ToggleAction.CheckAsync(Locators.Radio(option));

    public Task SelectSingleDropdownAsync(string value) => SelectAction.SelectOptionAsync(Locators.SingleDropdown, value);

    public Task TurnToggleSwitchOnAsync() => ToggleAction.CheckAsync(Locators.ToggleSwitch);

    public Task TurnToggleSwitchOffAsync() => ToggleAction.UncheckAsync(Locators.ToggleSwitch);

    // Playwright's fill accepts range and date inputs, so these reuse the text action.
    public Task SetSliderAsync(int value) =>
        TypeTextAction.TypeAsync(Locators.Slider, value.ToString(CultureInfo.InvariantCulture));

    public Task SetDateAsync(DateOnly date) =>
        TypeTextAction.TypeAsync(Locators.DateInput, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

    public Task ClearDateAsync() => TypeTextAction.TypeAsync(Locators.DateInput, string.Empty);

    public Task ClickShowToastAsync() => ClickAction.ClickAsync(Locators.ToastButton);

    public Task RateAsync(int stars) => ClickAction.ClickAsync(Locators.Star(stars));
}
