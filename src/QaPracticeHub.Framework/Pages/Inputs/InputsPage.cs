using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Inputs;

/// <summary>
/// #inputs section of qapracticehub.com: the entry point that wires locators, actor and validator together.
/// </summary>
public class InputsPage : BasePage<InputsLocators>
{
    public InputsActor Actor { get; }
    public InputsValidator Validator { get; }

    public override string Url => "https://qapracticehub.com/#inputs";

    public InputsPage(IPage page) : base(page, new InputsLocators(page))
    {
        Actor = new InputsActor(Locators);
        Validator = new InputsValidator(Locators);
    }
}
