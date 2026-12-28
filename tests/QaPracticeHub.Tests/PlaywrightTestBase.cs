using Microsoft.Playwright;
using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Tests;

// The browser is shared by the class, but tests stay isolated: each page a test opens from it gets its own
// context (cookies, storage), which closes with the page.
public abstract class PlaywrightTestBase : IClassFixture<BrowserFixture>
{
    protected readonly IBrowser _browser;

    protected PlaywrightTestBase(BrowserFixture fixture)
    {
        _browser = fixture.Browser;
    }

    // Runs a workflow on a new page. If it fails, or stops on an error, a screenshot (and a trace, if recording
    // is on) is saved and the failure message says where.
    protected async Task<ValidationResult> RunOnNewPageAsync(Func<Framework.IPage, Task<ValidationResult>> workflow, string testName)
    {
        string fullTestName = $"{GetType().Name}.{testName}";
        await using RecordedPage recordedPage = await RecordedPage.OpenAsync(_browser);

        ValidationResult result;
        try
        {
            result = await workflow(recordedPage.Page);
        }
        catch (Exception exception)
        {
            string saved = await recordedPage.SaveAsync(fullTestName);
            throw new InvalidOperationException($"{fullTestName} stopped on an error: {exception.Message}\n{saved}", exception);
        }

        return result.Passed
            ? result
            : result with { Message = $"{result.Message}\n{await recordedPage.SaveAsync(fullTestName)}" };
    }
}
