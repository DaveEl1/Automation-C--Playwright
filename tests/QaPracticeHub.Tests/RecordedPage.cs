using Microsoft.Playwright;
using QaPracticeHub.Framework;

namespace QaPracticeHub.Tests;

// One test's page, in its own browser context, that can save what happened if the test fails: always a screenshot, and
// a Playwright trace when TestSettings.RecordTraces is on. A trace that is not saved is discarded when the page closes.
public sealed class RecordedPage : IAsyncDisposable
{
    private const string SolutionFile = "Automation.slnx";

    private readonly IBrowserContext _context;
    private readonly Microsoft.Playwright.IPage _page;

    private RecordedPage(IBrowserContext context, Microsoft.Playwright.IPage page)
    {
        _context = context;
        _page = page;
        Page = PageFactory.Wrap(page);
    }

    public Framework.IPage Page { get; }

    public static async Task<RecordedPage> OpenAsync(IBrowser browser)
    {
        IBrowserContext context = await browser.NewContextAsync();
        if (TestSettings.RecordTraces)
        {
            await context.Tracing.StartAsync(new TracingStartOptions { Screenshots = true, Snapshots = true });
        }

        return new RecordedPage(context, await context.NewPageAsync());
    }

    // Saves the screenshot and any trace, and returns a sentence saying where. A problem while saving is reported in
    // that sentence instead of thrown, so that it never hides the reason the test failed.
    public async Task<string> SaveAsync(string testName)
    {
        string folder = Path.Combine(FindResultsFolder(), "failures", $"{testName}-{DateTime.Now:yyyyMMdd-HHmmss-fff}");
        try
        {
            await _page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, "screenshot.png"), FullPage = true });
            if (!TestSettings.RecordTraces)
            {
                return $"Screenshot saved in '{folder}'. Rerun with TRACE=true to record a trace as well.";
            }

            await _context.Tracing.StopAsync(new TracingStopOptions { Path = Path.Combine(folder, "trace.zip") });
            return $"Screenshot and trace saved in '{folder}'.";
        }
        catch (Exception exception) when (exception is PlaywrightException or TimeoutException or IOException)
        {
            return $"The screenshot or trace could not be saved in '{folder}': {exception.Message}";
        }
    }

    public async ValueTask DisposeAsync() => await _context.CloseAsync();

    // Tests run from the build output, so look upwards for the repository's TestResults folder (ignored by git).
    private static string FindResultsFolder()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, SolutionFile)))
        {
            directory = directory.Parent;
        }

        return Path.Combine(directory?.FullName ?? AppContext.BaseDirectory, "TestResults");
    }
}
