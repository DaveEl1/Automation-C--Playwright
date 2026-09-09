# Build Plan

Target site: https://qapracticehub.com
Language: **C# (.NET)** with Playwright for .NET (`Microsoft.Playwright` NuGet package). Dependencies live in `.csproj` files — there is no `requirements.txt`.
Test framework: xUnit.

## Layering rule (invariant, from REQUIREMENTS.md)

Journey code must never perform actions. Call graph, strictly one direction:

```
journey test  →  coordinator  →  actor / validator
                                      ↓           ↓
                                    action    locator
                                      ↓           ↓
                                 Playwright   selectors only
```

- **tests** (journeys) call coordinators only — no locators, actions, or Playwright calls.
- **coordinators** combine actors + validators (+ other coordinators).
- **actors** perform user-level operations via actions on the page's locators; never validate.
- **validators** read state via locators and return results; never mutate, never use test-framework asserts (they return `ValidationResult` so they stay reusable outside xUnit).
- **actions** are thin wrappers around single raw Playwright operations (click, type, scroll, wait); no logic.
- **locators** define selectors only.

## Phase 0 — Toolchain & site exploration

- [x] 1. Verify .NET SDK ≥ 8: `dotnet --version` (installed 10.0.301; note it's a user-local install under `%LOCALAPPDATA%\Microsoft\dotnet`, on PATH via user env).
- [x] 2. Explore qapracticehub.com with DevTools; for each page of interest record URL, key elements (role/label/selectors), forms + required fields → write to `docs/site-notes.md`. (Done via `web_scraper/` HTML dumps + live Playwright runs; notes in `docs/site-notes.md`.)
- [x] 3. Scaffold solution (created `Automation.slnx`):

      ```powershell
      dotnet new sln -n Automation
      dotnet new classlib -n QaPracticeHub.Framework -o src/QaPracticeHub.Framework
      dotnet new xunit   -n QaPracticeHub.Tests     -o tests/QaPracticeHub.Tests
      dotnet sln add src/QaPracticeHub.Framework tests/QaPracticeHub.Tests
      dotnet add tests/QaPracticeHub.Tests reference src/QaPracticeHub.Framework
      ```

- [x] 4. Add `Microsoft.Playwright` (1.62.0) to both projects; `<Nullable>` + `<TreatWarningsAsErrors>true` set in each `.csproj`.
- [x] 5. Install browser — .NET has no `dotnet playwright` CLI; the NuGet package copies a `playwright.ps1` shim into build output, which is the install entrypoint (browsers land in `%LOCALAPPDATA%\ms-playwright`, outside the repo):

      ```powershell
      dotnet build tests\QaPracticeHub.Tests
      powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\QaPracticeHub.Tests\bin\Debug\net10.0\playwright.ps1 install chromium
      ```

      (This machine has Windows PowerShell 5.1 only — use `powershell`, not `pwsh`.)

- [x] 6. Smoke test: `tests/QaPracticeHub.Tests/SmokeTests.cs` (generated `UnitTest1.cs` deleted) — headless Chromium launch + homepage loads with HTTP 200. Both pass under `dotnet test`.

## Phase 1 — Base classes (`src/QaPracticeHub.Framework/Base/`)

One file per base class:

- [x] 7. `BaseLocators.cs` — holds `Page`; exposes it to derived locator files; locating only, no operations. (Implemented against the Playwright *interfaces* `IPage`/`ILocator`, not the concrete classes.)
- [x] 8. `Actions/ClickAction.cs`, `TypeTextAction.cs`, `ScrollAction.cs`, `WaitAction.cs` — one static class per action type; each method wraps exactly one raw Playwright call (takes a `Locator`, no business logic). (`ILocator`; `WaitAction` covers visible + hidden.)
- [x] 9. `BasePage.cs` — owns the page's locator instance; navigation helpers (`GoToAsync`). (Generic: `BasePage<TLocators>`; abstract `Url`; `GoToAsync()` navigates to it.)
- [x] 10. `BaseActor.cs` — abstract; receives its page's locators in the ctor so actors never touch Playwright directly. (Generic: `BaseActor<TLocators>`.)
- [x] 11. `ValidationResult.cs` + `BaseValidator.cs` — record `{ bool Passed, string Message }`; validators return it (no xUnit asserts). (`BaseValidator<TLocators>`.)
- [x] 12. `BaseCoordinator.cs` — holds the page's actor/validator (+ other coordinators) for workflow composition. (Generic over the concrete page type; unconstrained because C# generics are invariant, so `where TPage : BasePage<BaseLocators>` would not match `BasePage<HomeLocators>`.)

Test catalog with IDs, expected results and priorities: [`docs/test-plan.md`](docs/test-plan.md). Element/behavior facts behind it: [`docs/site-notes.md`](docs/site-notes.md).

## Phase 2 — First sections end-to-end (`#inputs`, then `#forms`; template repeated per section)

Scope: the 12 hash-anchored sections listed in `docs/site-notes.md`. Initial focus is `#inputs` (simplest, no cross-section dependencies), then `#forms`.

Start with `#inputs`. Under `Pages/Inputs/`, one file per layer:

- [ ] 13. `<P>Locators.cs : BaseLocators` — one property per element; prefer role/label selectors (`GetByLabel`, `GetByRole`) over CSS/XPath.
- [ ] 14. `<P>Actor.cs : BaseActor` — small methods, each = one user operation combining actions (e.g., fill email, click submit); no validation here.
- [ ] 15. `<P>Validator.cs : BaseValidator` — post-action checks returning `ValidationResult` (e.g., "required field error shown").
- [ ] 16. `<P>Page.cs : BasePage` — wires locators; exposes Actor/Validator instances.
- [ ] 17. `<P>Coordinator.cs : BaseCoordinator` — workflows, e.g. `SubmitEmptyFormAsync()`: open page → actor submits with no data → validator expects error message.
- [ ] 18. `Pages/PageFactory.cs` (Framework) — given a Playwright `Page`, returns concrete pages; tests get everything through this.

## Phase 3 — Journeys (`tests/QaPracticeHub.Tests/`)

- [ ] 19. `PlaywrightFixture.cs` — implements `IAsyncLifetime`; launches headless chromium, creates context/page per test class.
- [ ] 20. One journey file per user journey from site notes (e.g., `Journeys/<Journey>.cs`). Each test method = ordered steps calling only coordinators/validators; zero Playwright calls in tests — that is the independence rule enforced by structure.
- [ ] 21. First journeys (from REQUIREMENTS.md examples): happy-path form submit → no errors; negative: required field left empty → error message shown after submit.

## Phase 4 — Remaining sections & hardening

- [ ] 22. Repeat Phase 2 for each remaining in-scope section (see Scope above).
- [ ] 23. Cross-page coordinators in `Coordinators/` (Framework root) when a workflow spans multiple pages (e.g., login → open form → submit).
- [ ] 24. Full run green: `dotnet build`, then `dotnet test`.
- [ ] 25. `README.md`: how to run, layer table with one-line description + example file per layer; update AGENTS.md Status section as phases complete.

## Definition of done (per section)

- Five files (`<P>Locators/Actor/Validator/Page/Coordinator`), all inheriting the bases
- ≥ 1 happy-path and ≥ 1 negative journey test exercising it, green under `dotnet test`
