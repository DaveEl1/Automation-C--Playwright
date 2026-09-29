using Microsoft.Playwright;

var pw = await Playwright.CreateAsync();
await using var browser = await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
var page = await (await browser.NewContextAsync()).NewPageAsync();

await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
await page.Locator("button, a", new() { HasText = "UI Elements" }).First.ClickAsync();
await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

var testids = page.Locator("[data-testid]");
int tc = await testids.CountAsync();
Console.WriteLine($"elements with data-testid: {tc}");
for (int i = 0; i < tc; i++)
{
    var el = testids.Nth(i);
    string tag = await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
    string tid = await el.EvaluateAsync<string>("el => el.getAttribute('data-testid')");
    Console.WriteLine($"  <{tag}> data-testid='{tid}'");
}

var field = page.Locator("[data-testid=ui-text-field]");
await field.FillAsync("Hello World 123");
string outputText = await page.Locator("[data-testid=ui-output-text-field]").InnerTextAsync();
Console.WriteLine($"output box text: '{outputText}'");

await browser.CloseAsync();
Console.WriteLine("DONE");
