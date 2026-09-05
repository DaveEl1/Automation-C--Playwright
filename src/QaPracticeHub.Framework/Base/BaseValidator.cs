namespace QaPracticeHub.Framework.Base;

public abstract class BaseValidator<TLocators> where TLocators : BaseLocators
{
    protected TLocators Locators { get; }

    protected BaseValidator(TLocators locators)
    {
        Locators = locators;
    }
}
