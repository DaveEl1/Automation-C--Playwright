using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.UIElements;

// One partial file per page group (Basic, Interactive, Complex, Advanced); each group's test data lives with its workflows.
public partial class UiElementsCoordinator : BaseCoordinator<UiElementsPage>
{
    private readonly UiElementsActor _actor;
    private readonly UiElementsValidator _validator;

    public UiElementsCoordinator(UiElementsPage page) : base(page)
    {
        _actor = new UiElementsActor(page.Locators);
        _validator = new UiElementsValidator(page.Locators);
    }
}
