using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// One partial file per page group (Authentication, DataEntry, Transactions, Preferences).
public partial class FormsCoordinator : BaseCoordinator<FormsPage>
{
    private readonly FormsActor _actor;
    private readonly FormsValidator _validator;

    public FormsCoordinator(FormsPage page) : base(page)
    {
        _actor = new FormsActor(page.Locators);
        _validator = new FormsValidator(page.Locators);
    }
}
