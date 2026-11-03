# PLAN.md

## Current state

- Target: local SPA "Reach Catalog" at http://localhost:5173/ — sections Home, Products, Forms, UI Elements (documented in `docs/site-notes.md`).
- Phase 0 done: solution + Playwright wiring + green smoke tests.
- Phase 1 done: base classes in `src/QaPracticeHub.Framework/Base/` (`BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>`, `ValidationResult`, `BaseCoordinator<T>`) and static action helpers in `Base/Actions/`.
- TC-FRM-02 done (Forms > Create account, happy + unhappy paths): locators/page/actor/validator/coordinator under `src/QaPracticeHub.Framework/Pages/Forms/`, tests in `tests/QaPracticeHub.Tests/FormsTests.cs`; observed validation messages recorded in `docs/site-notes.md`.
- **UI Elements done (2026-11-03):** all 23 blocks (TC-UIE-01 → 23) covered in `tests/QaPracticeHub.Tests/UiElementsTests.cs`, built in three batches.
- Test plan with phases lives in `docs/test-plan.md`.

Language: **C# (.NET)** with Playwright for .NET (`Microsoft.Playwright` NuGet package). Dependencies live in `.csproj` files — there is no `requirements.txt`.
Test framework: xUnit.

## Running the tests

```powershell
dotnet build Automation.slnx
dotnet test tests\QaPracticeHub.Tests
```

The app must be running at http://localhost:5173: run `npm run dev` in `C:\Dev\React Automation Example`, or start the `reach-catalog` entry in `.claude/launch.json` from the Claude desktop browser pane. Deep links render Home, so pages open their section through the nav button (`BasePage.GoToAsync`).

## Patterns established by the UI Elements work (reuse for the remaining phases)

- **Workflows:** `BaseCoordinator.RunStepsAsync(...)` runs act-then-validate steps and stops at the first failure. A step repeated with different data is a local function (see `RunRadioGroupWorkflowAsync`).
- **Validators:** `BaseValidator.Compare` / `CompareSequence` / `FirstFailure` check several properties of one state and return a single result with a precise message. Only put instant reads inside `FirstFailure`; its arguments are all evaluated, so a read that waits for a missing element would stall.
- **Synchronous vs asynchronous UI:** React renders clicks, typing and other discrete events synchronously, so validators read state straight after the action. Hover, timers and native `window` listeners (e.g. Escape) render later. For those, validate with `WaitAction.WaitForVisibilityAsync` (bounded wait, returns a bool) or have the actor wait for a known end state (`WaitAction.WaitForTextAsync`).
- **Custom-styled controls:** when a styled element intercepts clicks on the real input (the toggle switch's `span.slider`), act on the visible label instead of using `Force`.
- **Typed choices:** use enums for fixed sets of options (`DataTableColumn`, `ModalCloseMethod`) rather than strings, one file each.
- **Test data:** use `[Theory]` + `InlineData` when the same journey runs over several inputs. Generate fixture files in the test with exact sizes and delete them in `finally` (see `FileUpload_ListsAndClearsFiles`).
- **Elements without testids** (toast, tooltip, table headers/cells, toggle label) are scoped from the nearest testid with `Filter(new() { Has = ... })` and live only in the locators class.

## Next: Phase 4 — Forms

TC-FRM-01 and TC-FRM-03 → 08 in `docs/test-plan.md`, following the TC-FRM-02 pattern under `Pages/Forms/`. All forms are `novalidate`, so capture each form's real validation messages in the running app (and record them in `docs/site-notes.md`) before asserting. Then Phase 5 (Products CRUD) and Phase 6 (Home/nav).

## Code layout for large pages

The four `UiElements*` classes are `partial` and split into one file per page group: `UiElements<Concern>.cs` holds the declaration, constructor and helpers shared across groups, and `UiElements<Concern>.Basic|Interactive|Complex|Advanced.cs` holds that group's members (the largest is ~135 lines). Locators are expression-bodied properties (`public ILocator X => Page.Locator(...)`) so each group file declares its own without a shared constructor. A group's test data (constants, expected orders) lives in that group's coordinator file. Use the same layout for any other page that grows past ~400 lines per class.
