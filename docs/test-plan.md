# Test Plan — QA Practice Hub Automation

Scope and site model: see [`site-notes.md`](site-notes.md). Only the 12 in-scope sections are tested; **the initial phases cover `#inputs` and `#forms` only** to get the framework structure in place. Later sections are listed as draft scenario lists, finalized when their phase starts.

## Conventions

- IDs: `INP-*` (inputs), `FRM-*` (forms); later sections get their own prefixes (`OTP-*`, `SEL-*`, ...).
- Priority: **P0** = core behavior of the section; **P1** = important edge cases; **P2** = nice-to-have.
- Prerequisite for every test: cookie consent banner dismissed (handled at fixture level, once per browser context).
- "Inline in section" = message rendered within that hash section on the same page (no navigation, no backend).

## Test data

| Data | Value | Source |
|------|-------|--------|
| Login username / password | `tester` / `password123` | shown on the `#forms` UI |
| Valid Indian phone | 10 digits after the fixed +91 prefix | site hint text |
| Registration country | any of ~40 options, e.g. Australia | dropdown in `#forms` |

---

## #inputs — Text Inputs (initial phase)

| ID | Scenario | Steps | Expected | Priority |
|----|----------|-------|----------|----------|
| INP-01 | Type into Text Input | type "Hello World" | input value reads back as typed | P0 |
| INP-02 | Email Input accepts valid email | type `user@example.com` | value read back; no error shown | P0 |
| INP-03 | Password hidden by default, toggle reveals | type password → click Show Password | characters visible after toggle, match typed text | P1 |
| INP-04 | Number Input round-trip | set `42` | value reads back as 42 | P1 |
| INP-05 | Date Input round-trip | set a known date (e.g. `2026-09-08`) | value reads back unchanged | P1 |
| INP-06 | Time Input round-trip | set a known time (e.g. `14:30`) | value reads back unchanged | P2 |
| INP-07 | Search Input type + clear | type query, then clear | value present while typing, empty after clear | P1 |
| INP-08 | Phone Input valid entry | enter 10 digits (prefix is fixed +91) | accepted as a valid Indian number; hint text "Enter an Indian phone number" visible | P0 |
| INP-09 | Phone Input invalid length | enter 5 digits / 12 digits | not treated as valid | P1 |
| INP-10 | Textarea multi-line content | type two lines of text | both lines retained in value | P1 |
| INP-11 | Read-only input is protected | attempt to type into it | original value unchanged; element reports readonly | P0 |
| INP-12 | Disabled input is inert | check state, attempt interaction | element reports disabled; cannot be typed into | P0 |
| INP-13 | Type & See Output live echo | type characters one at a time | echoed output area matches typed text after each keystroke | P0 |

## #forms — Login & Registration Forms (initial phase)

### Login form

| ID | Scenario | Steps | Expected | Priority |
|----|----------|-------|----------|----------|
| FRM-01 | Login happy path | enter `tester` / `password123`, click Login | success message inline in section; no error messages | P0 |
| FRM-02 | Login wrong password | enter `tester` / `wrongpass`, click Login | error message shown; no success message | P0 |
| FRM-03 | Login empty required fields | submit with username and/or password empty | validation error(s) shown for the missing field(s) | P0 |
| FRM-04 | Login password show/hide toggle | type password, click toggle | visibility flips; revealed text matches typed value | P1 |
| FRM-05 | Forgot password modal (stretch) | click "Forgot password?" → enter `tester` → confirm | modal opens; reveals stored password for the username; can be closed | P2 |

### Registration form

| ID | Scenario | Steps | Expected | Priority |
|----|----------|-------|----------|----------|
| FRM-06 | Register happy path | fill first name, last name, valid email, pick a country → click Register | success message inline in section; no errors | P0 |
| FRM-07 | Register empty required fields | click Register with nothing filled | validation error(s) shown for required field(s) | P0 |
| FRM-08 | Clear button resets form | fill all fields → click Clear | every field back to empty / default country selection | P1 |
| FRM-09 | Country dropdown selection | select a specific country (e.g. Australia) | selection retained and readable after Register attempt or re-read | P1 |

---

## Later sections (draft — finalize when the phase reaches them)

### #otp-login (`OTP-*`)

- OTP happy path: username + 6-digit code → success message inline.
- Wrong/short OTP rejected with error shown.
- Fetch New OTP opens a new tab; Resend OTP refreshes the flow (~30s validity).
- Multi-tab handling verified (fetch tab opened, closed, main tab still usable).

### #selection (`SEL-*`)

- Radio group: selecting one option deselects the others.
- Checkboxes: multiple selections independent; clear works if present.
- Single-select dropdown: select + read back.
- Native multi-select listbox and custom multi-select dropdown: add/remove options, chips reflect state.
- Range slider / color picker / toggle switch: set value, read it back.
- Autocomplete: typing filters suggestions; selecting one populates the field.

### #buttons (`BTN-*`)

- Click Counter increments per click; output area reflects count.
- Double-click and right-click targets fire their handlers (output area updates).
- Hover target reacts to hover only.
- Disabled button is not clickable.
- Links: next page navigates; download sample file triggers a file download; open popup opens `#practice-popup` in a new tab.
- Tooltips appear on click and on hover respectively.

### #tables (`TBL-*`)

- Sort by name / age via column headers (ascending then descending).
- Add New User modal: add multiple dynamic rows, set roles, Save Users → row count grows; Cancel discards.
- Row selection updates "N rows selected" counter.
- Pagination Prev/Next moves between Page 1 of 2 and back.

### #dynamic (`DYN-*`)

- Add list item → appears; remove an item → gone (stale-element handling: re-query, don't cache).
- Load Data shows loader for ~2s then renders rows; custom-delay variant honors its delay.
- Tabs switch content panes; only active pane's content is asserted.
- Iframe content reachable via frame locator.

### #changing-attrs (`CHG-*`)

- Pause/Resume/Reset control the live clock display; speed options change update rate.
- Status badge cycles and reaches `data-status="ready"` (wait on attribute, not text).
- Id-flip input: locate by stable `data-testid="flip-id-input"`, never by cached id; typing works across an id flip.
- Countdown disables then re-enables the button at zero.
- Mutating link's href changes over time — read current value before asserting navigation target.

### #alerts (`ALR-*`)

- Show Alert → accept dialog → result recorded in section output.
- Show Confirm → accept and discard produce different recorded results.
- Prompt Without Validation: any input accepted; cancel handled.
- Prompt With Validation: invalid/empty rejected, re-prompts until valid or cancelled.
- Show Toast appears and auto-dismisses without a native dialog.

### #advanced (`ADV-*`)

- Single file upload → filename shown; multiple upload → all filenames listed.
- Drag-and-drop zone accepts a dropped file (Playwright drag API).
- Shadow DOM element locatable via piercing locator and interactable.
- Progress bar −10% / +10% controls change value within bounds.

### #shopping (`SHOP-*`)

- Search filters products; "Showing N products" count matches visible cards.
- Category filter narrows list; Clear Filters restores full list.
- Cart: adding items updates count badge and total price; Clear Cart empties it.
- Buy Now / checkout flow proceeds from a non-empty cart (behavior to confirm live).

### #practice-lab (`LAB-*`)

- Wizard happy path: fill Personal → Next → Address → Next → Review → Submit → success.
- Back navigation returns with data preserved; step indicators update.
- Custom date picker: open calendar, pick a day in another month via month nav, field updates.
- Stale-element demo: click counter works across element re-renders (re-query each time).
