using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base;

public abstract class BaseLocators
{
    protected IPage Page { get; }

    protected BaseLocators(IPage page)
    {
        Page = page;
    }
}
