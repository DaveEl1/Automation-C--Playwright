namespace QaPracticeHub.Framework.Base;

public abstract class BaseCoordinator<TPage>
{
    protected TPage Page { get; }

    protected BaseCoordinator(TPage page)
    {
        Page = page;
    }
}
