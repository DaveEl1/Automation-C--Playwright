using Microsoft.Playwright;

namespace QaPracticeHub.Tests;

public class SiteDumpTests : PlaywrightTestBase
{
    private const string OutDir = @"C:\temp\probe-output";

    protected override bool Headless => true;

    [Fact]
    public async Task Probe_Site_Structure()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

        // all nav-ish clickable elements on the home page
        var links = page.Locator("a, button");
        int count = await links.CountAsync();
        sb.AppendLine($"=== HOME PAGE ({count} a/button elements) ===");
        for (int i = 0; i < count; i++)
        {
            var el = links.Nth(i);
            string text = ((await el.InnerTextAsync()) ?? "").Trim().Replace("\n", " | ");
            if (text.Length > 80) text = text[..80];
            string tag = await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
            sb.AppendLine($"[{i}] <{tag}> '{text}'");
        }

        string homeText = (await page.Locator("body").InnerTextAsync())!;
        sb.AppendLine();
        sb.AppendLine("=== HOME BODY TEXT ===");
        sb.AppendLine(homeText);

        File.WriteAllText(Path.Combine(OutDir, "probe_structure.txt"), sb.ToString());
    }

    [Fact]
    public async Task Probe_UiElements_Page()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "UI Elements" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        string bodyText = (await page.Locator("body").InnerTextAsync())!;
        sb.AppendLine("=== UI ELEMENTS BODY TEXT ===");
        sb.AppendLine(bodyText);

        // headings to understand section structure
        var heads = page.Locator("h1, h2, h3, h4");
        int hc = await heads.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== HEADINGS ({hc}) ===");
        for (int i = 0; i < hc; i++)
            sb.AppendLine($"[{i}] {heads.Nth(i).EvaluateAsync<string>("el => el.tagName")}: {(await heads.Nth(i).InnerTextAsync())!.Trim()}");

        // all form controls with identifying attributes
        var inputs = page.Locator("input, textarea, select, button");
        int ic = await inputs.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== CONTROLS ({ic}) ===");
        for (int i = 0; i < ic; i++)
        {
            var el = inputs.Nth(i);
            string info = await el.EvaluateAsync<string>(@"el => {
                const a = {};
                ['id','name','type','placeholder','value','data-testid','aria-label'].forEach(k => { if (el.getAttribute(k)) a[k] = el.getAttribute(k); });
                return JSON.stringify(a);
            }");
            string text = ((await el.InnerTextAsync()) ?? "").Trim();
            sb.AppendLine($"[{i}] <{await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()")}> {info} '{text}'");
        }

        File.WriteAllText(Path.Combine(OutDir, "probe_ui_elements.txt"), sb.ToString());
    }

    private async Task DumpPageStructureAsync(IPage page, string title, string outFile)
    {
        var sb = new System.Text.StringBuilder();
        string bodyText = (await page.Locator("body").InnerTextAsync())!;
        sb.AppendLine($"=== {title} BODY TEXT ===");
        sb.AppendLine(bodyText);

        var heads = page.Locator("h1, h2, h3, h4");
        int hc = await heads.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== HEADINGS ({hc}) ===");
        for (int i = 0; i < hc; i++)
            sb.AppendLine($"[{i}] {heads.Nth(i).EvaluateAsync<string>("el => el.tagName")}: {(await heads.Nth(i).InnerTextAsync())!.Trim()}");

        var inputs = page.Locator("input, textarea, select, button");
        int ic = await inputs.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== CONTROLS ({ic}) ===");
        for (int i = 0; i < ic; i++)
        {
            var el = inputs.Nth(i);
            string info = await el.EvaluateAsync<string>(@"el => {
                const a = {};
                ['id','name','type','placeholder','value','data-testid','aria-label'].forEach(k => { if (el.getAttribute(k)) a[k] = el.getAttribute(k); });
                if (el.required) a['required'] = true;
                return JSON.stringify(a);
            }");
            string text = ((await el.InnerTextAsync()) ?? "").Trim();
            sb.AppendLine($"[{i}] <{await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()")}> {info} '{text}'");
        }

        File.WriteAllText(Path.Combine(OutDir, outFile), sb.ToString());
    }

    [Fact]
    public async Task Probe_Products_Structure()
    {
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "Products" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await DumpPageStructureAsync(page, "PRODUCTS PAGE", "probe_products_structure.txt");
    }

    [Fact]
    public async Task Probe_Forms_Structure_And_Behavior()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "Forms" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        string bodyText = (await page.Locator("body").InnerTextAsync())!;
        sb.AppendLine("=== FORMS PAGE BODY TEXT ===");
        sb.AppendLine(bodyText);

        var heads = page.Locator("h1, h2, h3, h4");
        int hc = await heads.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== HEADINGS ({hc}) ===");
        for (int i = 0; i < hc; i++)
            sb.AppendLine($"[{i}] {heads.Nth(i).EvaluateAsync<string>("el => el.tagName")}: {(await heads.Nth(i).InnerTextAsync())!.Trim()}");

        var forms = page.Locator("form");
        int fc = await forms.CountAsync();
        sb.AppendLine();
        sb.AppendLine($"=== FORMS ({fc}) ===");
        for (int f = 0; f < fc; f++)
        {
            var form = forms.Nth(f);
            string fid = await form.EvaluateAsync<string>("el => el.id ?? ''");
            sb.AppendLine($"--- form[{f}] id='{fid}' ---");
            var fields = form.Locator("input, textarea, select");
            int nfc = await fields.CountAsync();
            for (int i = 0; i < nfc; i++)
            {
                var el = fields.Nth(i);
                string info = await el.EvaluateAsync<string>(@"el => {
                    const a = {};
                    ['id','name','type','placeholder','data-testid','aria-label'].forEach(k => { if (el.getAttribute(k)) a[k] = el.getAttribute(k); });
                    if (el.required) a['required'] = true;
                    return JSON.stringify(a);
                }");
                sb.AppendLine($"  field[{i}] <{await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()")}> {info}");
            }
            var btns = form.Locator("button, input[type=submit]");
            int nbc = await btns.CountAsync();
            for (int i = 0; i < nbc; i++)
                sb.AppendLine($"  button[{i}] '{(await btns.Nth(i).InnerTextAsync())!.Trim()}'");
        }

        // submit first form empty: capture any validation messages
        var firstForm = forms.First;
        var submitBtn = firstForm.Locator("button, input[type=submit]").Last;
        await submitBtn.ClickAsync();
        await Task.Delay(500);
        string afterEmptySubmit = (await page.Locator("body").InnerTextAsync())!;
        var beforeLines = new HashSet<string>(bodyText.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0));
        sb.AppendLine();
        sb.AppendLine("=== AFTER EMPTY SUBMIT: NEW lines in body ===");
        foreach (var line in afterEmptySubmit.Split('\n'))
            if (line.Trim().Length > 0 && !beforeLines.Contains(line.Trim()))
                sb.AppendLine(line);

        File.WriteAllText(Path.Combine(OutDir, "probe_forms.txt"), sb.ToString());
    }

    [Fact]
    public async Task Probe_TextField_Behavior()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "UI Elements" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // find the element containing 'Output:' and dump its container HTML before/after typing
        var outputEl = page.Locator("text=Output:").First;
        string containerSel = await outputEl.EvaluateAsync<string>("el => { let p = el.parentElement; while (p && p.tagName !== 'SECTION' && p.tagName !== 'DIV') p = p.parentElement; return p ? p.outerHTML.slice(0, 2000) : 'none'; }");
        sb.AppendLine("=== OUTPUT CONTAINER BEFORE TYPING ===");
        sb.AppendLine(containerSel);

        await page.FillAsync("#textField", "hello probe 123");
        await Task.Delay(500);

        string afterHtml = await outputEl.EvaluateAsync<string>("el => { let p = el.parentElement; while (p && p.tagName !== 'SECTION' && p.tagName !== 'DIV') p = p.parentElement; return p ? p.outerHTML.slice(0, 2000) : 'none'; }");
        sb.AppendLine();
        sb.AppendLine("=== OUTPUT CONTAINER AFTER TYPING ===");
        sb.AppendLine(afterHtml);

        string bodyText = (await page.Locator("body").InnerTextAsync())!;
        sb.AppendLine();
        sb.AppendLine($"body contains typed text: {bodyText.Contains("hello probe 123")}");

        // clear and check output resets
        await page.FillAsync("#textField", "");
        await Task.Delay(500);
        string clearedHtml = await outputEl.EvaluateAsync<string>("el => { let p = el.parentElement; while (p && p.tagName !== 'SECTION' && p.tagName !== 'DIV') p = p.parentElement; return p ? p.outerHTML.slice(0, 2000) : 'none'; }");
        sb.AppendLine();
        sb.AppendLine("=== OUTPUT CONTAINER AFTER CLEAR ===");
        sb.AppendLine(clearedHtml);

        File.WriteAllText(Path.Combine(OutDir, "probe_textfield.txt"), sb.ToString());
    }

    [Fact]
    public async Task Probe_Products_Add_Timing()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "Products" }).ClickAsync();

        int rowsBefore = await page.Locator("table tbody tr").CountAsync();
        sb.AppendLine($"rows before: {rowsBefore}");

        await page.FillAsync("#product-name", "Probe Widget 2");
        await page.FillAsync("#product-sku", "PW-002");
        await page.FillAsync("#product-category", "Widgets");
        await page.FillAsync("#product-price", "9.99");
        await page.FillAsync("#product-stock", "5");

        await page.GetByRole(AriaRole.Button, new() { Name = "Add product" }).ClickAsync();

        // watch for the new row to appear (up to 5s) and time it
        var sw = System.Diagnostics.Stopwatch.StartNew();
        bool appeared = false;
        try
        {
            await page.Locator("table tbody tr", new() { HasText = "Probe Widget 2" })
                     .WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 5000 });
            appeared = true;
        }
        catch (PlaywrightException) { }
        sb.AppendLine($"new row appeared: {appeared} after {sw.ElapsedMilliseconds} ms");

        int rowsAfter = await page.Locator("table tbody tr").CountAsync();
        sb.AppendLine($"rows after: {rowsAfter}");

        // capture any alert/toast text near the form
        string bodyText = (await page.Locator("body").InnerTextAsync())!;
        foreach (var kw in new[] { "added", "success", "Saved", "created" })
            if (bodyText.Contains(kw, System.StringComparison.OrdinalIgnoreCase))
                sb.AppendLine($"contains '{kw}': true");

        // form state after add: are fields cleared?
        string nameVal = await page.InputValueAsync("#product-name");
        sb.AppendLine($"name field value after add: '{nameVal}'");

        File.WriteAllText(Path.Combine(OutDir, "probe_products.txt"), sb.ToString());
    }

    [Fact]
    public async Task Probe_UiElements_TestIds()
    {
        var sb = new System.Text.StringBuilder();
        IPage page = await _browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5173/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { Name = "UI Elements" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var elements = await page.QuerySelectorAllAsync("[data-testid]");
        for (int i = 0; i < elements.Count; i++)
        {
            var el = elements[i];
            string tag = await el.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
            string testId = await el.GetAttributeAsync("data-testid") ?? "";
            string text = (await el.InnerTextAsync())?.Trim().Replace("\n", " | ") ?? "";
            if (text.Length > 60) text = text.Substring(0, 60) + "...";
            sb.AppendLine($"[{i}] <{tag}> {testId} :: '{text}'");
        }

        File.WriteAllText(Path.Combine(OutDir, "probe_ui_testids.txt"), sb.ToString());
    }
}

