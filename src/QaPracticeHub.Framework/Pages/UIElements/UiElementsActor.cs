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
}
