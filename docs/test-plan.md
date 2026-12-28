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

### UI Elements — inventory (re-verified 2026-11-03 against the app source)

The page now has **23 blocks in four groups** (Basic / Interactive / Complex / Advanced). The older Number Input, Color Picker, Time Picker, Range Input and Option A/B/C radio blocks no longer exist. Test IDs follow page order. Expected values come from the component source and should be confirmed in the running app before asserting. Blocks built on the shared `ElementBlock` render `Output: <value>` in `[data-testid=ui-output-<name>]`; the validator's `NormalizeOutput` already strips the prefix.

All 23 are covered (`UiElementsTests.cs`).

### Phase 2 — UI Elements: Basic elements

| ID | Block | Steps | Expected | Status |
|---|---|---|---|---|
| TC-UIE-01 | Text field | Type into `ui-text-field` | `ui-output-text-field` echoes the text | **done** |
| TC-UIE-02 | Text area | Type into `ui-text-area` | `ui-text-area-output` = `<n> characters` | **done** |
| TC-UIE-03 | Click counter | Click `ui-click-counter-button` N times | `ui-click-counter-output` = `Clicked N time(s)` | **done** |
| TC-UIE-04 | Checkbox (single) | Check, then uncheck `ui-single-checkbox` | `ui-output-single-checkbox` = Checked / Unchecked | **done** |
| TC-UIE-05 | Multi checkboxes | Check/uncheck Email, SMS, Push notifications | `ui-multi-checkboxes-output` lists the selection | **done** |
| TC-UIE-06 | Radio group | Select Quarterly → Annual → Monthly | `ui-radio-group-output` = `Selected: <option>` | **done** |
| TC-UIE-07 | Dropdown (single select) | Assert default; select `Canada` in `ui-single-dropdown`, then reselect the placeholder (`""`) | `ui-output-single-dropdown`: `No option selected` → `Canada` → `No option selected` | **done** |
| TC-UIE-08 | Multi select dropdown | Select `Engineering` + `Sales` in `ui-multi-select-dropdown`, then `Support` + `Accounting`, then deselect all | `ui-multi-select-dropdown-output`: `Nothing selected` → `Selected: Engineering, Sales` → `Selected: Accounting, Support` (option order, not pick order) → `Nothing selected` | **done** |

### Phase 3a — UI Elements: Interactive elements

| ID | Block | Steps | Expected | Status |
|---|---|---|---|---|
| TC-UIE-09 | Toggle switch | Turn the switch on, then off | `ui-output-toggle-switch`: `Off` (default) → `On` → `Off`. The `ui-toggle-switch` input is a transparent 16px box under `span.slider`, which intercepts clicks on it, so the test checks and unchecks the visible `label.switch` instead | **done** |
| TC-UIE-10 | Slider | Set `ui-slider` to 0, 75 and 100 | `ui-slider-output`: `Value: 50` by default, then each value set | **done** |
| TC-UIE-11 | Date input | Fill `ui-date-input` with `2026-11-03`, then clear it | `ui-date-output`: `No date selected` → `Selected date: 2026-11-03` → `No date selected` | **done** |
| TC-UIE-12 | File upload | Upload two generated files (1024 B and 2048 B), then click `ui-file-upload-clear-button` | `ui-file-upload-item-0/1` = `<name> (1.0 KB)` / `<name> (2.0 KB)`; after clearing, `ui-file-upload-list` is gone | **done** |
| TC-UIE-13 | Search input | `[Theory]`: type `ap`, `BERRY` (case-insensitive) or `zzz`, then clear `ui-search-input` | `ap` → `Apple, Apricot, Grape`; `BERRY` → `Blueberry`; `zzz` and empty → `ui-search-results` not rendered | **done** |
| TC-UIE-14 | Password input | Type a value into `ui-password-input`; click `ui-password-toggle-visibility` twice | `type` attribute goes password → text → password; button reads Show → Hide → Show; the value is kept throughout (there is no output box) | **done** |

### Phase 3b — UI Elements: Complex components

| ID | Block | Steps | Expected | Status |
|---|---|---|---|---|
| TC-UIE-15 | Accordion | `[Theory]` over items 1 and 2: assert default; click the header; click it again | Default: `ui-accordion-content-0` visible, header 0 `aria-expanded=true`. After the first click only that item's content is visible, with its text. After the second click no content is visible | **done** |
| TC-UIE-16 | Tabs | `[Theory]` over overview, activity and settings: click `ui-tab-<id>` | `ui-tabs-output` shows the matching tab content; the clicked tab is the only one with `aria-selected=true` | **done** |
| TC-UIE-17 | Data table | Click sort Price, Price again, then Name | Price ↑: USB-C hub, Monitor arm, Mechanical keyboard, Office chair, Standing desk. Price ↓: the reverse. Name ↑: Mechanical keyboard, Monitor arm, Office chair, Standing desk, USB-C hub. `<th aria-sort>` matches each step | **done** |
| TC-UIE-18 | Pagination | Assert default; Next; page 7; Previous | `ui-pagination-output` goes `Page 1 of 7` (Previous disabled) → `Page 2 of 7` → `Page 7 of 7` (Next disabled) → `Page 6 of 7` | **done** |

### Phase 3c — UI Elements: Advanced elements

| ID | Block | Steps | Expected | Status |
|---|---|---|---|---|
| TC-UIE-19 | Progress bar | Click `ui-progress-start-button` and wait for it to finish (about 4 s) | Button disabled while running. Ends with `ui-progress-value` = `100%`, `aria-valuenow=100` and the button reading `Restart` (enabled) | **done** |
| TC-UIE-20 | Toast notification | Click `ui-toast-button` | `ui-output-toast`: `No toast shown` → `Success! Action completed.`, and `.toast[role=alert]` is visible (it has no testid and is never dismissed) | **done** |
| TC-UIE-21 | Modal dialog | Open with `ui-modal-open-button`, then close it three ways: the Close button, the Escape key, and a click on the overlay outside the dialog | After each open `ui-modal-dialog` is visible; after each close it is hidden. Run as an xUnit `[Theory]` over the close method | **done** |
| TC-UIE-22 | Tooltip | Two tests: hover `ui-tooltip-trigger`, then move to the block title; focus it, then blur it | `.tooltip-wrapper .tooltip` ("This is a tooltip") is visible only while hovered or focused | **done** |
| TC-UIE-23 | Star rating | Click `ui-star-4`, then `ui-star-1` | `ui-output-star-rating`: `No rating` → `4 stars` → `1 star`; the number of `.star.active` matches the rating | **done** |

### Phase 4 — Forms (done)

Validation-focused; all forms are `novalidate`, so expected messages come from app code. They are recorded in `docs/site-notes.md`. All ten forms on the page are covered (`FormsTests.cs`).

| ID | Form | Focus | Status |
|---|---|---|---|
| TC-FRM-01 | Sign in | Valid credentials (any email + password ≥ 8) succeed. `[Theory]`: empty form, malformed email, empty password and short password each show their message | **done** |
| TC-FRM-02 | Create account | Submit empty → required-field messages; short password and mismatched confirm rejected; valid submit succeeds | **done** |
| TC-FRM-03 | Contact us | Subject defaults to General; `[Theory]` over the other three subjects. `[Theory]`: missing name, missing or malformed email, missing or short message each show their message | **done** |
| TC-FRM-04 | Choose a plan | Defaults (Pro, monthly, $29.00) shown in the confirmation. `[Theory]`: Basic monthly, Pro yearly, Enterprise yearly with the 20% discount. Empty and malformed email rejected | **done** |
| TC-FRM-05 | Card payment | 4242 4242 4242 4242 accepted with spaces, dashes or neither, with a 3 or 4 digit CVC, and until its expiry month ends. `[Theory]`: missing cardholder, 15 digits, a letter in the number, month 13, an expired card and a 2 digit CVC rejected; so is a card that expired last month | **done** |
| TC-FRM-06 | Quick feedback | Submits with and without the optional comments. Rating and recommendation each required | **done** |
| TC-FRM-07 | Account settings | Defaults (Light, email + push) shown in the confirmation. `[Theory]` over themes and notification channels, including none. Username required | **done** |
| TC-FRM-08 | Search & filter | Untouched form → `Showing all products.` `[Theory]`: all filters, category only, equal min and max price. Min above max rejected. There is no results table on this page, so the tests check the feedback message | **done** |
| TC-FRM-09 | Public profile | Updates with and without the optional bio. First and last name each required | **done** |
| TC-FRM-10 | Shipping details | Valid address places the order. `[Theory]`: missing name, address or city, and a missing or 2 character postal code each show their message | **done** |

### Phase 5 — Products CRUD (done)

All in `ProductTests.cs`. Every workflow checks the product count before and after.

| ID | Scenario | Focus | Status |
|---|---|---|---|
| TC-PRD-01 | Add product (valid) | All five fields → new row with the entered values, count 4 → 5, and an empty form. Blank category and zero stock → `General` and `Out of stock`. Cancel clears the form | **done** |
| TC-PRD-02 | Add product (invalid/empty) | Empty form shows all four errors at once. `[Theory]`: too long name or SKU, duplicate SKU, zero or negative price, negative or fractional stock each show only their own error. No row added | **done** |
| TC-PRD-03 | Edit product | Form is pre-filled; changing the price updates the row. Another product's SKU is rejected. Cancel leaves the row unchanged | **done** |
| TC-PRD-04 | Delete product | Dialog names the product. Confirm removes the row, count 4 → 3. Cancel keeps it. Tab and Shift+Tab stay within the dialog | **done** |
| TC-PRD-05 | Simulate API errors | One test each for load, add, edit and delete: the error shows, the loaded products and entered values are kept, and the retry succeeds once the toggle is off | **done** |

### Phase 6 — Home & navigation (done)

All in `HomeTests.cs`. Every check covers the page heading, the current nav button and the URL path.

| ID | Scenario | Focus | Status |
|---|---|---|---|
| TC-HOME-01 | Nav bar | `[Theory]`: Home → Products, Forms or UI Elements → Home. The brand button also returns Home | **done** |
| TC-HOME-02 | CTA | "Open product manager" opens Products | **done** |
| TC-HOME-03 | Direct links | `[Theory]`: opening each section's address shows that section | **done** |
| TC-HOME-04 | Browser history | Home → Products → Forms, then Back, Back and Forward each show the right section | **done** |

## Definition of done (per test case)

1. Locators, actor(s), validator(s), coordinator wired per architecture rules (one file each; no mixing journey code with action code).
2. Test passes via `dotnet test tests\QaPracticeHub.Tests --filter "FullyQualifiedName~<TestClass>"`.
3. Observed app behavior that differed from assumption is recorded back in `docs/site-notes.md`.
