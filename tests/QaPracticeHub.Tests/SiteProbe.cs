using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

// TEMPORARY: probe the live site for real selectors. Delete after Phase 2 page files are written.
public class SiteProbe : IAsyncLifetime
{
    private const string OutDir = @"C:\temp\probe-output";

    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Dump_Site_Structure()
    {
        IPage page = await _browser.NewPageAsync();

        // ---- Home ----
        await page.GotoAsync("https://qapracticehub.com");
        await page.WaitForLoadStateAsync(LoadState.Load);
        await Task.Delay(3000);

        File.WriteAllText(Path.Combine(OutDir, "home.html"), await page.ContentAsync());

        var links = new List<string>();
        foreach (var a in await page.Locator("a").AllAsync())
        {
            string href = await a.GetAttributeAsync("href") ?? "";
            string text = ((await a.InnerTextAsync()) ?? "").Trim().Replace("\n", " ");
            links.Add($"{text} => {href}");
        }

        File.WriteAllLines(Path.Combine(OutDir, "home-links.txt"), links);

        var buttons = new List<string>();
        foreach (var b in await page.Locator("button").AllAsync())
        {
            string text = ((await b.InnerTextAsync()) ?? "").Trim().Replace("\n", " ");
            string aria = await b.GetAttributeAsync("aria-label") ?? "";
            buttons.Add($"text='{text}' aria='{aria}'");
        }

        File.WriteAllLines(Path.Combine(OutDir, "home-buttons.txt"), buttons);

        // ---- Login route guesses ----
        var routes = new[] { "/login", "/signin", "/sign-in", "/auth/login" };
        var results = new List<string>();
        foreach (string route in routes)
        {
            try
            {
                IResponse? response = await page.GotoAsync("https://qapracticehub.com" + route, new PageGotoOptions { WaitUntil = WaitUntilState.Load });
                string status = response?.Status.ToString() ?? "null";
                string url = page.Url;
                results.Add($"{route} -> {status} final={url}");
            }
            catch (Exception ex)
            {
                results.Add($"{route} -> ERROR {ex.Message.Split('\n')[0]}");
            }
        }

        File.WriteAllLines(Path.Combine(OutDir, "login-routes.txt"), results);

        // Dump DOM of whatever the /login attempt landed on (likely the sign-in screen)
        await page.GotoAsync("https://qapracticehub.com/login", new PageGotoOptions { WaitUntil = WaitUntilState.Load });
        await Task.Delay(3000);
        File.WriteAllText(Path.Combine(OutDir, "login.html"), await page.ContentAsync());

        var loginInputs = new List<string>();
        foreach (var i in await page.Locator("input").AllAsync())
        {
            string id = await i.GetAttributeAsync("id") ?? "";
            string type = await i.GetAttributeAsync("type") ?? "";
            string name = await i.GetAttributeAsync("name") ?? "";
            string placeholder = await i.GetAttributeAsync("placeholder") ?? "";
            loginInputs.Add($"id={id} type={type} name={name} placeholder={placeholder}");
        }

        File.WriteAllLines(Path.Combine(OutDir, "login-inputs.txt"), loginInputs);

        var loginButtons = new List<string>();
        foreach (var b in await page.Locator("button").AllAsync())
        {
            string text = ((await b.InnerTextAsync()) ?? "").Trim().Replace("\n", " ");
            string aria = await b.GetAttributeAsync("aria-label") ?? "";
            loginButtons.Add($"text='{text}' aria='{aria}'");
        }

        File.WriteAllLines(Path.Combine(OutDir, "login-buttons.txt"), loginButtons);

        await page.CloseAsync();
    }
}
