using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// One partial file per page group (Basic, Interactive, Complex, Advanced).
public partial class UiElementsActor : BaseActor<UiElementsLocators>
{
    public UiElementsActor(UiElementsLocators locators) : base(locators)
    {
    }
}
