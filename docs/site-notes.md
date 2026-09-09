# QA Practice Hub — Site Notes & Scope

## Scope

The framework looks at and automates **only** these 12 sections of https://qapracticehub.com/ . Nothing else on the site is in scope.

| # | Section | Anchor / URL | Phase |
|---|---------|--------------|-------|
| 1 | Text Inputs | `#inputs` — https://qapracticehub.com/#inputs | **Initial** |
| 2 | Login & Registration Forms | `#forms` — https://qapracticehub.com/#forms | **Initial** |
| 3 | OTP Login | `#otp-login` — https://qapracticehub.com/#otp-login | later |
| 4 | Selection Elements | `#selection` — https://qapracticehub.com/#selection | later |
| 5 | Buttons & Links | `#buttons` — https://qapracticehub.com/#buttons | later |
| 6 | Tables | `#tables` — https://qapracticehub.com/#tables | later |
| 7 | Dynamic Content | `#dynamic` — https://qapracticehub.com/#dynamic | later |
| 8 | Changing Attributes | `#changing-attrs` — https://qapracticehub.com/#changing-attrs | later |
| 9 | Alerts, Modals & Popups | `#alerts` — https://qapracticehub.com/#alerts | later |
| 10 | Advanced Elements | `#advanced` — https://qapracticehub.com/#advanced | later |
| 11 | Online Shopping | `#shopping` — https://qapracticehub.com/#shopping | later |
| 12 | Automation Practice Lab | `#practice-lab` — https://qapracticehub.com/#practice-lab | later |

**Initial build focus: `#inputs` and `#forms` only.** Get the framework structure in place with these two before touching any other section.

## Site model (affects all automation)

- **Single page, hash anchors.** All 12 sections live on one URL (`https://qapracticehub.com/`); each is a hash anchor, not a separate route. (The earlier multi-route assumption — `/login`, `/register`, etc. — was wrong: login and registration are both inside `#forms`.)
- **Cookie consent banner** appears on load ("We value your privacy...") and blocks all interaction until Accept or Declined. Every test must dismiss it first; state is per browser context, so the fixture handles it once per context.
- All sections exist in the DOM at once (static single page). Navigation between them: sidebar menu links or direct hash navigation / scroll into view — no full page load happens between sections.
- Elements expose stable `id` and/or `data-testid` attributes (the site advertises "Stable IDs & data-testid"). Prefer role/label locators, fall back to these.
- Forms are client-side demos: no real backend; success/error states render inline within each section.

## Test data (visible on the page)

- Login credentials shown in the `#forms` UI: username **tester**, password **password123**.
- Phone input expects an Indian number format (+91 prefix, 10 digits).
- Registration country dropdown has ~40 countries (Afghanistan → Zimbabwe).

## Section inventories

### #inputs — Text Inputs (initial focus)

Grid of labeled inputs. Elements:

| Element | Type / behavior | Automation notes |
|---------|-----------------|------------------|
| Text Input | free text | type, clear, read value back |
| Email Input | email field | valid/invalid values; read value back |
| Password Input | password + **Show Password** toggle button | hidden until toggled; verify toggle flips visibility |
| Number Input | numeric control | set a number, read back; check constraints in DOM |
| Date Input | date control | set a known date, read back |
| Time Input | time control | same as date |
| Search Input | search field | type + clear |
| Phone Input | tel with **+91** prefix; 10-digit validation; hint "Enter an Indian phone number" | valid 10 digits accepted; wrong length not treated as valid |
| Textarea | multi-line | multi-line content retained |
| Read-Only Input | `readonly` | has a value; typing does not change it |
| Disabled Input | `disabled` | reports disabled state; cannot type into it |
| Type & See Output | live echo area that updates as you type in its input | each keystroke → echoed output matches typed text |

### #forms — Login & Registration Forms (initial focus)

Two side-by-side forms.

**Login form:** Username, Password (with show/hide toggle), "Forgot password?" link, **Login** button.
- Correct credentials `tester` / `password123` → success message inline in the section.
- Wrong or empty credentials → validation/error messages shown after submit.
- "Forgot password?" opens a modal (username field → reveals "Password: ...") — secondary flow within this section; treat as stretch for the initial phase.

**Registration form:** First Name, Last Name, Email, Country dropdown (~40 options), **Register** and **Clear** buttons.
- Register with valid data → success message inline in the section.
- Empty required fields + Register → validation messages shown.
- Clear resets all fields to empty / default country.

Exact success/error message strings: capture live when building this section (they render inline; no backend).

### Later sections (concise)

#### #otp-login — OTP Login
Username field; 6 single-character OTP boxes; **Submit**, **Fetch New OTP** (opens the OTP in a *new browser tab*, ~30s validity), **Resend OTP**. Automation note: multi-tab handling required for fetch.

#### #selection — Selection Elements
Gender radio group (Male/Female/Other); Skill checkboxes (Selenium, Playwright, Cypress, Appium); single-select country dropdown (~40 options); native multi-select listbox (JavaScript, Python, Java, C#, Ruby); custom multi-select dropdown (Selenium, Playwright, Cypress, Appium, TestNG, JUnit) with add/remove chips; experience range slider; color picker; notification toggle switch; autocomplete input.

#### #buttons — Buttons & Links
Primary/secondary/outline/disabled buttons; **Click Counter** button + counter output; double-click and right-click targets; hover target ("Hover over me"); danger button; links: next page, download sample file (file download), open popup (new tab → `#practice-popup`); info tooltips on click and hover. Results render into an in-section output area.

#### #tables — Tables
User table (ID, Name, Email, Role, Age, Actions): sortable columns (name/age), **Add New User** button opens a modal with dynamic rows (add another user, role dropdown, Save Users / Cancel), row selection with "0 rows selected" counter, pagination (Prev / Page 1 of 2 / Next).

#### #dynamic — Dynamic Content
List items added/removed on the fly (stale-element demo); **Load Data** button with ~2s delay + loader; custom-delay load option; tabs (Home/Profile/Settings) switching content panes; embedded iframe.

#### #changing-attrs — Changing Attributes
Pause/Resume/Reset controls with speed options driving a live clock attribute display; rotating status badge that cycles to `data-status="ready"`; an input whose `id` changes over time (stable `data-testid="flip-id-input"`) — the id-flip trap: re-query by testid, never cache the locator; countdown timer that enables/disables a button; a link whose `href` mutates.

#### #alerts — Alerts, Modals & Popups
Buttons triggering native JS dialogs: **Show Alert**, **Show Confirm** (accept/discard), **Prompt Without Validation**, **Prompt With Validation** (rejects empty/invalid input), **Show Toast**. Dialog results render into an in-section result area. Native dialogs require Playwright `dialog` event handling — they block the page until accepted/dismissed.

#### #advanced — Advanced Elements
File upload (single and multiple files); drag-and-drop zone; element inside a Shadow DOM (needs piercing locators); progress bar with −10% / +10% controls.

#### #shopping — Online Shopping
Product search box, category filter dropdown (All Categories/Electronics/Accessories/Home), Clear Filters button, "Showing N products" count, cart panel: item list, total price, cart count badge, **Clear Cart**, **Buy Now** / checkout flow.

#### #practice-lab — Automation Practice Lab
Multi-step form wizard (Personal → Address → Review; Back/Next navigation; Submit on final step); custom date picker (calendar popup with month nav); stale-element demo area with a click counter.

## Open questions (verify during implementation)

- Exact success/error message strings for login and registration — capture live when building `#forms`.
- Cookie banner persistence: assumed per-context only (no cross-context localStorage carryover) — confirm in the fixture.
- OTP "Fetch New OTP" tab: exact URL/content of the new tab.
