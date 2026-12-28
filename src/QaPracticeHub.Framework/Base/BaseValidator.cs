using Microsoft.Playwright;
using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Base;

public abstract class BaseValidator<TLocators> where TLocators : BaseLocators
{
    private const float StateChangeTimeoutMs = 5000;

    protected TLocators Locators { get; }

    protected BaseValidator(TLocators locators)
    {
        Locators = locators;
    }

    protected static ValidationResult Compare<T>(string subject, T actual, T expected) =>
        new(EqualityComparer<T>.Default.Equals(actual, expected), $"Expected {subject} to be '{expected}' but found '{actual}'.");

    protected static ValidationResult CompareSequence(string subject, IEnumerable<string> actual, IEnumerable<string> expected) =>
        Compare(subject, string.Join(", ", actual), string.Join(", ", expected));

    // Combines several checks of one state into a single result: the first failure, or the last check.
    protected static ValidationResult FirstFailure(params ValidationResult[] checks) =>
        checks.FirstOrDefault(check => !check.Passed) ?? checks[^1];

    // Hover, timers, API calls and native (non-React) listeners render asynchronously, so wait for the state rather than reading it once.
    protected static async Task<ValidationResult> ValidateVisibilityAsync(string subject, ILocator element, bool visible)
    {
        bool reached = await WaitAction.WaitForVisibilityAsync(element, visible, StateChangeTimeoutMs);
        return new ValidationResult(reached, $"Expected {subject} to be {(visible ? "visible" : "hidden")} within {StateChangeTimeoutMs} ms.");
    }
}
