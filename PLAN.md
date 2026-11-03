# PLAN.md

## Current state

- Target: local SPA "Reach Catalog" at http://localhost:5173/ — sections Home, Products, Forms, UI Elements (documented in `docs/site-notes.md`).
- Phase 0 done: solution + Playwright wiring + green smoke tests.
- Phase 1 done: base classes in `src/QaPracticeHub.Framework/Base/` (`BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>`, `ValidationResult`, `BaseCoordinator<T>`) and static action helpers in `Base/Actions/`.
- TC-FRM-02 done (Forms > Create account, happy + unhappy paths): locators/page/actor/validator/coordinator under `src/QaPracticeHub.Framework/Pages/Forms/CreateAccount/`, tests in `tests/QaPracticeHub.Tests/FormsTests.cs`; observed validation messages recorded in `docs/site-notes.md`.
- Test plan with phases lives in `docs/test-plan.md`.

Language: **C# (.NET)** with Playwright for .NET (`Microsoft.Playwright` NuGet package). Dependencies live in `.csproj` files — there is no `requirements.txt`.
Test framework: xUnit.

## Next: finish UI Elements coverage — batch 3 of 3

19 of 23 blocks are covered. The 4 remaining cases, with steps and expected values, are the `pending` rows in `docs/test-plan.md` (Phases 2, 3a, 3b and 3c). The app source is in `C:\Dev\React Automation Example\src\components\ui-elements\`, one `.tsx` file per block.

### Step 0 — housekeeping (done 2026-11-03)

1. The UI Elements section of `docs/site-notes.md` has been rewritten from the app source and the running app.
2. `BaseCoordinator.RunStepsAsync(params Func<Task<ValidationResult>>[] steps)` runs steps in order and returns the first failure, or the last result. All multi-step UI Elements workflows use it. A step that repeats with different data is a local function, as in `RunRadioGroupWorkflowAsync`.

### New action helpers (one file each in `Base/Actions/`, added in the batch that first needs them)

| Action | Wraps | First needed by |
|---|---|---|
| `SelectAction.SelectOptionsAsync(ILocator, IEnumerable<string>)` (overload, **added**) | `SelectOptionAsync(string[])` | TC-UIE-08 |
| `GetAttributeAction` (**added**) | `GetAttributeAsync(name)` | TC-UIE-14, 15, 16, 17, 19 |
| `VisibilityAction` (**added**) | `IsVisibleAsync()` | TC-UIE-13, 15, 21, 22 |
| `EnabledAction` (**added**) | `IsEnabledAsync()` | TC-UIE-18, 19 |
| `ReadTextAction.GetAllInnerTextsAsync` (**added**) | `AllInnerTextsAsync()` | TC-UIE-13, 17 |
| `CountAction` (**added**) | `CountAsync()` | TC-UIE-20, 23 |
| `UploadFilesAction` | `SetInputFilesAsync(paths)` | TC-UIE-12 |
| `HoverAction` | `HoverAsync()` | TC-UIE-22 |
| `FocusAction` (focus + blur) | `FocusAsync()` / `BlurAsync()` | TC-UIE-22 |
| `PressKeyAction` | `PressAsync(key)` | TC-UIE-21 |
| `ClickAction.ClickAtAsync(ILocator, float x, float y)` (overload) | `ClickAsync(new() { Position = … })` | TC-UIE-21 (overlay click outside the dialog) |
| `WaitAction.WaitForTextAsync(ILocator, string, float timeoutMs)` (addition) | `Filter(HasText).WaitForAsync()` | TC-UIE-19 |

Slider and date input reuse `TypeTextAction` because Playwright's `FillAsync` accepts `range` and `date` inputs. There is no need for a separate "set value" action.

### Batches (each one goes through locators → actor → validator → coordinator → test, then a green run)

1. **Done — output-box controls:** TC-UIE-07 single dropdown, TC-UIE-09 toggle switch, TC-UIE-10 slider (`[Theory]` over 0/75/100), TC-UIE-11 date input, TC-UIE-20 toast, TC-UIE-23 star rating. Lesson learned: the toggle switch's input sits under a styled `span.slider` that intercepts clicks. Act on the visible `label.switch` rather than using `Force`, and expect the same with other custom-styled controls.
2. **Done — state read from attributes, visibility and lists:** TC-UIE-08 multi-select, TC-UIE-13 search (`[Theory]`), TC-UIE-14 password, TC-UIE-15 accordion (`[Theory]`), TC-UIE-16 tabs (`[Theory]`), TC-UIE-17 data table, TC-UIE-18 pagination. `BaseValidator` gained `Compare` / `CompareSequence` / `FirstFailure`, so a validator that checks several properties of one state (attribute, label, value) returns one result with a precise message. Use these for batch 3.
3. **New interaction types:** TC-UIE-12 file upload, TC-UIE-22 tooltip, TC-UIE-21 modal (a `[Theory]` over Button/Escape/Overlay), TC-UIE-19 progress bar (time-based; a 10 s wait timeout).

Conventions to keep:
- Locators for repeated items take a key, as `MultiCheckbox(option)` / `Radio(option)` already do: `Star(int)`, `Tab(string id)`, `AccordionHeader(int)`, `AccordionContent(int)`, `PaginationPage(int)`, `SearchResult(string)`, `FileUploadItem(int)`.
- Elements without a testid (toast `.toast[role=alert]`, tooltip `.tooltip-wrapper .tooltip`, data-table first-column cells and `<th>` sort headers) are scoped from the nearest testid or the block's `h3` and are defined only in `UiElementsLocators`.
- File-upload fixtures are generated in the test with exact byte sizes (1024 / 2048) under `Path.GetTempPath()` and deleted in `finally`. This keeps binary files out of the repo and makes the `(x.x KB)` text deterministic.
- When the four `UiElements*` files grow past roughly 400 lines, split them with `partial class` per group (e.g. `UiElementsActor.Interactive.cs`). This keeps one class per concern while making the files easier to navigate. Decide this before batch 2.

### Verify

```powershell
dotnet build Automation.slnx
dotnet test tests\QaPracticeHub.Tests --filter "FullyQualifiedName~UiElementsTests"
```

The app must be running at http://localhost:5173: run `npm run dev` in `C:\Dev\React Automation Example`, or start the `reach-catalog` entry in `.claude/launch.json` from the Claude desktop browser pane. A deep link to `/ui-elements` renders Home, so open the section through the nav button. After each batch, flip the status of its TC-UIE rows in `docs/test-plan.md`.

### After UI Elements

Phase 4 (Forms — TC-FRM-02 Create account is done; the remaining forms follow the same per-form pattern under `Pages/Forms/`), Phase 5 (Products CRUD), Phase 6 (Home/nav).
