namespace QaPracticeHub.Framework.Base;

public abstract class BaseCoordinator<TPage>
{
    protected TPage Page { get; }

    protected BaseCoordinator(TPage page)
    {
        Page = page;
    }

    // Runs workflow steps in order and stops at the first failing validation.
    protected static async Task<ValidationResult> RunStepsAsync(params Func<Task<ValidationResult>>[] steps)
    {
        ValidationResult result = new(true, "No steps were run.");
        foreach (Func<Task<ValidationResult>> step in steps)
        {
            result = await step();
            if (!result.Passed)
            {
                return result;
            }
        }
        return result;
    }
}
