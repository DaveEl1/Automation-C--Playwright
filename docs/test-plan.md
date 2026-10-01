# Test Plan — Reach Catalog (http://localhost:5173/)

Scope: the four client-side sections only — Home, Products, Forms, UI Elements. See `docs/site-notes.md` for locators and observed behavior.

## Conventions

- One test class per page/section under `tests/QaPracticeHub.Tests/`.
- Tests drive **coordinators** (workflows); they never call raw Playwright actions directly — journey code stays independent of action code.
- Locators: prefer `data-testid` where present (UI Elements), ids otherwise; role + name for buttons/nav.
- Test case IDs: `TC-<SECTION>-NN`. Statuses: pending / in progress / done.

## Phases

### Phase 0 — Framework & smoke (done)

Solution, Playwright wiring, Chromium install, browser-launch + homepage-load smoke tests (`SmokeTests.cs`).

### Phase 1 — Base classes (done)

`BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>`, `ValidationResult`, `BaseCoordinator<T>`, static action helpers in `Base/Actions/`.

### Phase 2 — UI Elements: Basic Elements (in progress)

| ID | Block | Steps | Expected | Status |
|---|---|---|---|---|
| TC-UIE-01 | Text Field (Input Box) | Open `/ui-elements`; type a known string into `ui-text-field` | Output box (`ui-output-text-field`) contains the entered text, rendered as `Output: <text>` | **next** |
| TC-UIE-02 | Number Input | Set `ui-number-input` to a value in 0–100 | Output shows that number; out-of-range values are clamped/rejected (capture actual behavior first) | pending |
| TC-UIE-03 | Password Field | Type into `ui-password-field` | Output reflects the input per app behavior (masked/length — capture on implementation) | pending |
| TC-UIE-04 | Checkbox | Toggle `ui-checkbox-toggle` off, then on | Output tracks checked state both ways | pending |
| TC-UIE-05 | Radio Buttons | Select each of Option A/B/C in turn | Output shows the selected option label/value | pending |

### Phase 3 — UI Elements: Selection Controls & Composite Widgets

Dropdown select, slider, toggle switch, date picker (Selection Controls); color picker, file upload, textarea, range input, time picker (Composite Widgets). One test case per block, same pattern as Phase 2: set the control → assert its output box. File upload needs a fixture file (`.txt`).

### Phase 4 — Forms

Validation-focused; all forms are `novalidate`, so expected messages come from app code and must be captured empirically first.

| ID | Form | Focus | Status |
|---|---|---|---|
| TC-FRM-01 | Sign in | Valid credentials (any email + password ≥ 8) succeed; short/empty password shows validation message | pending |
| TC-FRM-02 | Create account | Submit empty → required-field messages; short password and mismatched confirm rejected; valid submit succeeds | **done** |
| TC-FRM-03 | Contact us | Required fields enforced; subject select defaults to General | pending |
| TC-FRM-04 | Choose a plan | Defaults (pro/monthly) reflected in output/confirmation after subscribe | pending |
| TC-FRM-05 | Card payment | Invalid card number rejected; 4242 4242 4242 4242 accepted per hint | pending |
| TC-FRM-06 | Quick survey | Rating + recommendation required; optional comments skipped | pending |
| TC-FRM-07 | Account settings | Save persists checkbox/select state in output/confirmation | pending |
| TC-FRM-08 | Search & filter | Filters apply without error (no results table on this page — assert app feedback) | pending |

### Phase 5 — Products CRUD

| ID | Scenario | Focus | Status |
|---|---|---|---|
| TC-PRD-01 | Add product (valid) | Fill all five fields, submit → new row appears in `table.product-table` with entered values | pending |
| TC-PRD-02 | Add product (invalid/empty) | Submit empty form → app-side validation messages; no row added | pending |
| TC-PRD-03 | Edit product | Row-scoped `Edit` → fields pre-filled, change one value, save → row updated | pending |
| TC-PRD-04 | Delete product | Row-scoped `Delete` (confirm dialog if present) → row removed; count decreases by 1 | pending |
| TC-PRD-05 | Simulate API errors | Toggle "Simulate API errors", perform add/edit/delete → error state with retry appears, then recovers on retry | pending |

### Phase 6 — Home & navigation

| ID | Scenario | Focus | Status |
|---|---|---|---|
| TC-HOME-01 | Nav bar | Each nav button lands on the correct route and heading | pending |
| TC-HOME-02 | CTA | "Open product manager" navigates to `/products` | pending |

## Definition of done (per test case)

1. Locators, actor(s), validator(s), coordinator wired per architecture rules (one file each; no mixing journey code with action code).
2. Test passes via `dotnet test tests\QaPracticeHub.Tests --filter "FullyQualifiedName~<TestClass>"`.
3. Observed app behavior that differed from assumption is recorded back in `docs/site-notes.md`.
