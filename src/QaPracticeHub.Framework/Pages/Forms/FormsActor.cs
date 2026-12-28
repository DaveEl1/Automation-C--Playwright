using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// One partial file per page group (Authentication, DataEntry, Transactions, Preferences).
public partial class FormsActor : BaseActor<FormsLocators>
{
    public FormsActor(FormsLocators locators) : base(locators)
    {
    }
}
