using Microsoft.Playwright;

var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
var page = await (await browser.NewContextAsync()).NewPageAsync();

async Task Dump(string label)
{
    Console.WriteLine($"===== {label} =====");
    var alerts = await page.Locator("[role='alert'], [role='status']").AllInnerTextsAsync();
    foreach (var a in alerts)
        if (!string.IsNullOrWhiteSpace(a))
            Console.WriteLine("  feedback: " + string.Join(" | ", a.Split('\n').Where(s => !string.IsNullOrWhiteSpace(s))));

    var h2s = await page.Locator("h2").AllInnerTextsAsync();
    Console.WriteLine("  h2s: " + string.Join(", ", h2s.Where(h => !string.IsNullOrWhiteSpace(h)).Take(6)));

    var signInSection = page.Locator("section.form-section", new() { HasText = "Sign in" });
    if (await signInSection.CountAsync() > 0)
        Console.WriteLine("  sign-in section: " + string.Join(" / ", (await signInSection.First.InnerTextAsync()).Split('\n').Where(s => !string.IsNullOrWhiteSpace(s))));
}

async Task SignIn(string email, string password)
{
    await page.FillAsync("#login-email", email);
    await page.FillAsync("#login-password", password);
    await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
    await page.WaitForTimeoutAsync(500);
}

await page.GotoAsync("http://localhost:5173/");
await page.GetByRole(AriaRole.Button, new() { Name = "Forms" }).ClickAsync();
await page.WaitForSelectorAsync("#login-email", new() { Timeout = 10_000 });

await SignIn("qa@example.com", "password123");
await Dump("A: valid credentials");

// reset by reloading the Forms section fresh
await page.GotoAsync("http://localhost:5173/");
await page.GetByRole(AriaRole.Button, new() { Name = "Forms" }).ClickAsync();
await page.WaitForSelectorAsync("#login-email", new() { Timeout = 10_000 });

await SignIn("qa@example.com", "x");
await Dump("B: short password");

await page.GotoAsync("http://localhost:5173/");
await page.GetByRole(AriaRole.Button, new() { Name = "Forms" }).ClickAsync();
await page.WaitForSelectorAsync("#login-email", new() { Timeout = 10_000 });

await SignIn("", "");
await Dump("C: empty fields");

Console.WriteLine("DONE");
