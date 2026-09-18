using Microsoft.Playwright;

var pw = await Playwright.CreateAsync();
await using var browser = await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
var page = await (await browser.NewContextAsync()).NewPageAsync();

async Task Dump(string label)
{
    Console.WriteLine($"===== {label} =====");
    try
    {
        var buttons = page.Locator("button, a[href]");
        int bc = await buttons.CountAsync();
        for (int i = 0; i < bc; i++)
        {
            var b = buttons.Nth(i);
            string tag = await b.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
            string text = (await b.InnerTextAsync()).Trim().Replace("\n", " ");
            Console.WriteLine($"  [{i}] <{tag}> '{text}'");
        }
    }
    catch { /* ignore */ }

    try
    {
        var inputs = page.Locator("input, textarea, select");
        int ic = await inputs.CountAsync();
        if (ic > 0)
        {
            Console.WriteLine($"  --- inputs ({ic}) ---");
            for (int i = 0; i < ic; i++)
            {
                var el = inputs.Nth(i);
                string tag = await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
                string id = await el.EvaluateAsync<string>("el => el.id ?? ''");
                string type = await el.EvaluateAsync<string>("el => el.getAttribute('type') ?? ''");
                string ph = await el.EvaluateAsync<string>("el => el.getAttribute('placeholder') ?? ''");
                Console.WriteLine($"  <{tag}> id='{id}' type='{type}' placeholder='{ph}'");
            }
        }
    }
    catch { /* ignore */ }

    try
    {
        string body = (await page.Locator("body").InnerTextAsync()).Trim();
        Console.WriteLine($"  --- body text ({body.Length} chars) ---\n{body[..Math.Min(body.Length, 2500)]}");
    }
    catch { /* ignore */ }
}

await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
await page.Locator("button", new() { HasText = "Products" }).First.ClickAsync();
await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
await Dump("PRODUCTS SECTION");

// try opening the product manager / a row action if present
try
{
    var openBtn = page.Locator("button", new() { HasText = "Open product manager" });
    if (await openBtn.CountAsync() > 0)
    {
        await openBtn.First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Dump("AFTER 'Open product manager'");
    }
}
catch (Exception ex) { Console.WriteLine($"manager click failed: {ex.Message}"); }

await browser.CloseAsync();
Console.WriteLine("DONE");
