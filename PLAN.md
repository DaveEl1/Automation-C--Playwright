# PLAN.md

## Current state

- Target: local SPA "Reach Catalog" at http://localhost:5173/ — sections Home, Products, Forms, UI Elements (documented in `docs/site-notes.md`).
- Phase 0 done: solution + Playwright wiring + green smoke tests.
- Phase 1 done: base classes in `src/QaPracticeHub.Framework/Base/` (`BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>`, `ValidationResult`, `BaseCoordinator<T>`) and static action helpers in `Base/Actions/`.
- TC-FRM-02 done (Forms > Create account, happy + unhappy paths): locators/page/actor/validator/coordinator under `src/QaPracticeHub.Framework/Pages/Forms/`, tests in `tests/QaPracticeHub.Tests/FormsTests.cs`; observed validation messages recorded in `docs/site-notes.md`.
- **UI Elements done (2026-11-03):** all 23 blocks (TC-UIE-01 → 23) covered in `tests/QaPracticeHub.Tests/UiElementsTests.cs`, built in three batches.
- **Forms done (2026-12-28):** all ten forms (TC-FRM-01 → 10) covered in `tests/QaPracticeHub.Tests/FormsTests.cs`. The `Forms*` classes are split into partials per page group.
- **Products done (2026-12-28):** TC-PRD-01 → 05 covered in `tests/QaPracticeHub.Tests/ProductTests.cs`.
- **Home and navigation done (2026-12-28):** TC-HOME-01 and 02 covered in `tests/QaPracticeHub.Tests/HomeTests.cs`.
- **CI (2026-12-28):** `.github/workflows/tests.yml` runs the suite headless on GitHub Actions against a pinned commit of the app (`APP_COMMIT`).
- **Failure recording (2026-12-28):** a failed test saves a screenshot in `TestResults/failures/`, plus a Playwright trace when `TRACE=true` (always on in CI). `PlaywrightTestBase.RunOnNewPageAsync` does this for every workflow, so new test classes should open pages through it.
- Test plan with phases lives in `docs/test-plan.md`.

Language: **C# (.NET)** with Playwright for .NET (`Microsoft.Playwright` NuGet package). Dependencies live in `.csproj` files — there is no `requirements.txt`.
Test framework: xUnit.

## Running the tests

```powershell
dotnet build Automation.slnx
dotnet test tests\QaPracticeHub.Tests
```

Tests are headed by default; set `$env:HEADLESS = "true"` first for a faster run (2026-12-28, 91 tests: 78 s headed, 52 s headless). `BrowserFixture` starts one browser per test class. New test classes take it in their constructor: `public class XTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)`.

The app must be running at http://localhost:5173: run `npm run dev` in `C:\Dev\React Automation Example`, or start the `reach-catalog` entry in `.claude/launch.json` from the Claude desktop browser pane. `BasePage.GoToAsync` opens a section through its nav button; `HomePage.OpenDirectlyAsync` opens its address.

## Patterns established so far (reuse for the remaining phases)

- **Workflows:** `BaseCoordinator.RunStepsAsync(...)` runs act-then-validate steps and stops at the first failure. A step repeated with different data is a local function (see `RunRadioGroupWorkflowAsync`).
- **Validators:** `BaseValidator.Compare` / `CompareSequence` / `FirstFailure` check several properties of one state and return a single result with a precise message. Only put instant reads inside `FirstFailure`; its arguments are all evaluated, so a read that waits for a missing element would stall.
- **Synchronous vs asynchronous UI:** React renders clicks, typing and other discrete events synchronously, so validators read state straight after the action. Hover, timers and native `window` listeners (e.g. Escape) render later. For those, validate with `BaseValidator.ValidateVisibilityAsync` (bounded wait, returns a result) or have the actor wait for a known end state (`WaitAction.WaitForTextAsync`).
- **Custom-styled controls:** when a styled element intercepts clicks on the real input (the toggle switch's `span.slider`), act on the visible label instead of using `Force`.
- **Typed choices:** use enums for fixed sets of options (`DataTableColumn`, `ModalCloseMethod`) rather than strings, one file each.
- **Test data:** use `[Theory]` + `InlineData` when the same journey runs over several inputs. Generate fixture files in the test with exact sizes and delete them in `finally` (see `FileUpload_ListsAndClearsFiles`).
- **API-backed pages (Products):** wait for a loaded table before counting rows, and wait for the end state of a save (row, heading or closed dialog) before reading values. To prove something was *not* saved, check that no save is in progress; a row count alone would pass before the 400 ms call finishes.
- **Records for multi-field data:** `ProductDetails` carries a product as entered or as shown, so tests vary one field with `with`. Several forms work the same way (`RegistrationDetails`, `CardDetails`, `ShippingDetails`, `AccountSettings`, `SearchFilters`), which keeps methods within the four-parameter limit in `CodingStandards.md`.
- **Dates:** never hard-code a date that will pass. Work out expiry dates from today, or use one far in the future (see the card payment tests).
- **Defaults:** test a form's defaults with a separate `RunDefault<Form>WorkflowAsync` that leaves those controls alone, so the confirmation proves what was preselected.
- **Elements without testids** (toast, tooltip, table headers/cells, toggle label) are scoped from the nearest testid with `Filter(new() { Has = ... })` and live only in the locators class.

## Next

All planned phases are done and every section of the site is covered. New work starts with a new test case in `docs/test-plan.md`.

## Code layout for large pages

The four `UiElements*` and four `Forms*` classes are `partial` and split into one file per page group: `UiElements<Concern>.cs` holds the declaration, constructor and helpers shared across groups, and `UiElements<Concern>.Basic|Interactive|Complex|Advanced.cs` (for Forms, `Forms<Concern>.Authentication|DataEntry|Transactions|Preferences.cs`) holds that group's members (the largest is ~135 lines). Locators are expression-bodied properties (`public ILocator X => Page.Locator(...)`) so each group file declares its own without a shared constructor. A group's test data (constants, expected orders) lives in that group's coordinator file. Use the same layout for any other page that grows past ~400 lines per class.
