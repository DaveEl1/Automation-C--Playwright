namespace QaPracticeHub.Framework.Base;

public abstract class BaseActor<TLocators> where TLocators : BaseLocators
{
    protected TLocators Locators { get; }

    protected BaseActor(TLocators locators)
    {
        Locators = locators;
    }
}
