# AGENTS.md

## Project

C# (.NET) Playwright test automation framework targeting the local SPA "Reach Catalog" at http://localhost:5173/ (`Microsoft.Playwright` NuGet package, xUnit). The goal is to demonstrate a modular, reusable, maintainable design — code clarity and structure matter as much as passing tests.

Scope: only the four client-side sections of the site — Home, Products, Forms, UI Elements — as documented in `docs/site-notes.md`. Nothing else on the site is automated. Test cases and phasing live in `docs/test-plan.md`.

Dependencies are NuGet packages declared in `.csproj` files; there is intentionally no `requirements.txt`. `REQUIREMENTS.md` is the prose spec, not a package list.

## Architecture rules (from REQUIREMENTS.md)

- One file per page or action; do not merge pages into shared files.
- Per-page split: locators, actors, validators, and coordinators each get their own file; actions live in separate action files.
- Shared functionality goes in base classes (base page/actor/validator/locator/coordinator); child pages inherit rather than duplicate.
- Code for each step of a user journey must be independent of the code that performs actions — never mix them.

## Vocabulary (repo-specific terms, not Playwright concepts)

- **action** — raw Playwright operation: click, wait, scroll, enter text.
- **actor** — user-level operation built from actions (e.g., populate a field and click submit).
- **validator** — post-action verification (e.g., error message appears when submitting with a required field empty).
- **coordinator** — workflow combining actors/validators (e.g., open form → fill data → submit → validate no errors).

## Commands

- Build: `dotnet build Automation.slnx` (SDK 10, user-local install already on PATH)
- All tests: `dotnet test tests\QaPracticeHub.Tests`
- Headless (faster; headed is the default): set `$env:HEADLESS = "true"` before `dotnet test`
- Single test class: `dotnet test tests\QaPracticeHub.Tests --filter "FullyQualifiedName~SmokeTests"`
- Debugging a failure: the message gives the path of a saved screenshot in `TestResults/failures/`; set `$env:TRACE = "true"` to save a Playwright trace too (about doubles a full run, so off by default)
- CI: `.github/workflows/tests.yml` runs the suite headless against a pinned app commit; when tests need newer app behavior, update `APP_COMMIT` in the same change

## Setup gotchas

- .NET has no `dotnet playwright` CLI. Browsers install via the `playwright.ps1` shim the NuGet package copies into build output (one-time, ~170 MB):
  ```powershell
  dotnet build tests\QaPracticeHub.Tests
  powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\QaPracticeHub.Tests\bin\Debug\net10.0\playwright.ps1 install chromium
  ```
  Use `powershell`, not `pwsh` (this machine has Windows PowerShell 5.1 only). If tests fail with "browser executable not found", re-run this.
- Browsers live in `%LOCALAPPDATA%\ms-playwright` — outside the repo, so nothing to gitignore for them.

## Status

Target is the local SPA "Reach Catalog" at http://localhost:5173/; `docs/site-notes.md` documents all four sections (locators, fields, observed behavior) and `docs/test-plan.md` holds the phased test cases.

Phase 0 done: solution `Automation.slnx`, projects under `src/` + `tests/`, Playwright 1.62.0 wired, Chromium installed, smoke tests green (`tests/QaPracticeHub.Tests/SmokeTests.cs`). Phase 1 done: base classes in `src/QaPracticeHub.Framework/Base/` — `BaseLocators`, generic `BasePage<TLocators>` / `BaseActor<TLocators>` / `BaseValidator<TLocators>`, `ValidationResult`, `BaseCoordinator<TPage>`, and static action helpers in `Base/Actions/`. UI Elements done: all 23 blocks covered in `tests/QaPracticeHub.Tests/UiElementsTests.cs`. Forms done: all ten forms (TC-FRM-01 → 10) covered in `tests/QaPracticeHub.Tests/FormsTests.cs`. Products done: TC-PRD-01 → 05 covered in `tests/QaPracticeHub.Tests/ProductTests.cs`. Home and navigation done: TC-HOME-01, 02 covered in `tests/QaPracticeHub.Tests/HomeTests.cs`. All planned phases are complete.
