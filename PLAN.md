# PLAN.md

## Current state

- Target: local SPA "Reach Catalog" at http://localhost:5173/ — sections Home, Products, Forms, UI Elements (documented in `docs/site-notes.md`).
- Phase 0 done: solution + Playwright wiring + green smoke tests.
- Phase 1 done: base classes in `src/QaPracticeHub.Framework/Base/` (`BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>`, `ValidationResult`, `BaseCoordinator<T>`) and static action helpers in `Base/Actions/`.
- TC-FRM-02 done (Forms > Create account, happy + unhappy paths): locators/page/actor/validator/coordinator under `src/QaPracticeHub.Framework/Pages/Forms/CreateAccount/`, tests in `tests/QaPracticeHub.Tests/FormsTests.cs`; observed validation messages recorded in `docs/site-notes.md`.
- Test plan with phases lives in `docs/test-plan.md`.

Language: **C# (.NET)** with Playwright for .NET (`Microsoft.Playwright` NuGet package). Dependencies live in `.csproj` files — there is no `requirements.txt`.
Test framework: xUnit.

## Next: Phase 2 — TC-UIE-01, UI Elements > Basic Elements > Text Field

Goal: populate the text field (`ui-text-field`) and validate its output box (`ui-output-text-field`) contains the entered text (rendered as `Output: <text>`).

### Files to create (one file per concern; no merging)

All under `src/QaPracticeHub.Framework/Pages/UIElements/`:

1. **`UiElementsLocators.cs`** — extends `BaseLocators`.
   - `TextFieldInput` → `[data-testid=ui-text-field]`
   - `TextFieldOutput` → `[data-testid=ui-output-text-field]`
2. **`UiElementsPage.cs`** — extends `BasePage<UiElementsLocators>`, `Url = "http://localhost:5173/ui-elements"`.
3. **`UiElementsActor.cs`** — extends `BaseActor<UiElementsLocators>`.
   - `PopulateTextFieldAsync(string text)` — calls the existing `TypeTextAction.TypeAsync(Locators.TextFieldInput, text)`. No raw Playwright in this file beyond what actions expose.
4. **`UiElementsValidator.cs`** — extends `BaseValidator<UiElementsLocators>`.
   - `ValidateOutputContainsAsync(string expected)` → reads `TextFieldOutput` inner text, returns `ValidationResult(Passed: contains(expected), Message: actual text)`.
5. **`UiElementsCoordinator.cs`** — extends `BaseCoordinator<UiElementsPage>` (or holds actor + validator). Workflow only: open page → populate field → validate output. No locators or raw actions here.

### Test to create

- `tests/QaPracticeHub.Tests/UiElementsTests.cs` — xUnit class, one test for TC-UIE-01:
  - launch browser (same fixture pattern as `SmokeTests.cs`), build page → actor → validator → coordinator, run the workflow with a known string (e.g. `"Hello World 123"`), assert `ValidationResult.Passed`.

### Verify

```powershell
dotnet build Automation.slnx
dotnet test tests\QaPracticeHub.Tests --filter "FullyQualifiedName~UiElementsTests"
```

If the output format differs from `Output: <text>`, capture actual behavior and update `docs/site-notes.md` before asserting.

### After TC-UIE-01 (same phase, per docs/test-plan.md)

TC-UIE-02 Number Input → TC-UIE-03 Password Field → TC-UIE-04 Checkbox → TC-UIE-05 Radio Buttons — same file layout pattern; add locators/actor methods to the existing UI Elements files as blocks are covered. Then Phase 3 (Selection Controls + Composite Widgets), Phase 4 (Forms — TC-FRM-02 Create account already done, remaining forms follow the same per-form folder pattern under `Pages/Forms/`), Phase 5 (Products CRUD), Phase 6 (Home/nav).
