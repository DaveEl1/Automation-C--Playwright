using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class ReadPathAction
{
    // Asks the element's page itself, so the answer is current even straight after an in-page navigation.
    public static Task<string> GetPathAsync(ILocator element) => element.EvaluateAsync<string>("() => window.location.pathname");
}
