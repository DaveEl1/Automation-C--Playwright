# Site Notes — Reach Catalog (http://localhost:5173/)

Local SPA with four client-side sections, reachable via the top nav bar. Shared chrome and Home re-verified 2026-12-28 against the running app and its source.

**There is no routing.** The URL stays at `/` in every section, the document title never changes, and no history entries are added, so the browser's Back button leaves the app. The paths in the headings below are only labels; opening one directly renders Home. To check which section is open, use the page heading and the current nav button.

## Shared chrome (all pages)

The header holds the brand button and `nav[aria-label=Main]`. The open section's nav button has `aria-current="page"`. The buttons have `data-testid`s (`site-brand`, `nav-home`, `nav-products`, `nav-forms`, `nav-ui-elements`), but the framework locates them by role + name.

| Button | Opens | `main h1` |
|---|---|---|
| `React Automation Example` (brand, leftmost, `button.brand`) | Home | React Automation Example |
| `Home` | Home | React Automation Example |
| `Products` | Products | Products |
| `Forms` | Forms | Forms |
| `UI Elements` | UI Elements | UI Elements |

## Home (`/`)

- `h1.hero-title` — "React Automation Example" (the app calls itself this; "Reach Catalog" is this project's name for it).
- CTA: `button.btn-primary` "Open product manager" → opens Products.
- A sample product card and four descriptive blocks (Create / Read / Update / Delete). No interactive elements beyond nav + CTA.

## Products (`/products`)

Re-verified 2026-12-28 against the running app and its source. The page now has `data-testid`s on most controls (`product-form`, `product-submit`, `simulate-errors-toggle`, `confirm-dialog`, …), but `ProductLocators` keeps using ids, roles and text.

- Toolbar: product count in `.count-chip` ("4 products", upper-cased by CSS), and the "Simulate API errors" checkbox inside `label.error-toggle` (no id), which makes mock API calls fail.
- Add-product form (`form.product-form`, **`novalidate`** — validation is app-side):
  - `#product-name` (text, placeholder "Wireless Mouse")
  - `#product-sku` (text, placeholder "WM-001")
  - `#product-category` (text, placeholder "General")
  - `#product-price` (number, placeholder "24.99")
  - `#product-stock` (number, placeholder "120")
  - Buttons: `Cancel`, `Add product` (`type=submit`)
- Product table (`table.product-table`), seeded with 4 rows — Name / SKU / Category / Price / Stock + per-row actions in `td.row-actions`:

| Name | SKU | Category | Price | Stock |
|---|---|---|---|---|
| Wireless Mouse | WM-001 | Accessories | $24.99 | 120 |
| Mechanical Keyboard | MK-014 | Accessories | $89.50 | 35 |
| USB-C Cable (2 m) | UC-2M | Cables | $12.00 | 300 |
| Laptop Stand | LS-100 | Furniture | $45.00 | Out of stock |

- Each row has `Edit` and `Delete` buttons (no ids — locate by role + name within the row).

### Observed behavior (verified 2026-12-28)

Products live in memory and reset to the four seed rows on page load. Every load, save and delete takes about 400 ms.

- **Validation:** unlike the Forms page, all failing fields show their error at once, in `#product-<field>-error`. Category is optional and is saved as `General` when blank. A rejected form is never sent to the API.

| Field | Errors |
|---|---|
| Name | `Name is required.` / `Name must be 100 characters or fewer.` |
| SKU | `SKU is required.` / `SKU must be 40 characters or fewer.` / `A product with this SKU already exists.` |
| Price | `Price must be a number greater than zero.` |
| Stock | `Stock must be a whole number of zero or more.` |

- **Edit:** the same form switches to the heading `Edit <name>` and the button `Save changes`, pre-filled with raw values (`89.5`, not `$89.50`). Saving or cancelling returns it to `Add a product`. The submit button is disabled only while a save is in progress.
- **Delete:** opens a `role=dialog` named "Delete product" with `Are you sure you want to delete "<name>" (<sku>)? This cannot be undone.` and the buttons `Cancel` and `Delete product`.
- **Simulated errors:** every failure reads `Simulated API failure. Disable "Simulate API errors" and try again.`
  - Turning the toggle on reloads the list, which fails: `.banner-error` with a `Try again` button replaces the table and the count. Turning it off does not reload; `Try again` does.
  - The table is hidden while the banner shows, so to see an edit or delete fail, open the form or dialog before turning the toggle on. The dialog's overlay blocks clicks on the toggle, but the keyboard still reaches it.
  - A failed save shows `p.form-error[role=alert]` in the form and keeps what was entered. A failed delete shows its error inside the dialog, which stays open.

Possible app gaps (no test asserts them): after a successful add, the Add form keeps the old values, and `Cancel` does not clear it. The delete dialog does not keep keyboard focus inside itself; `RunDeleteErrorWorkflowAsync` relies on that, so it will need changing if the app fixes it.

## Forms (`/forms`)

**All forms are `novalidate`** — validation messages come from app code, not native browser bubbles. Every field except the radio buttons has an id. Test ids are uneven: Create account, Public profile, Choose a plan, Quick feedback, Account settings and Search & filter have unique ones, while Sign in, Contact us, Card payment and Shipping details share generic ones (`ui-text-field`, `ui-button`, `ui-alert`), so scope locators to the form's section. Sections are grouped under `h2`: Authentication / Data entry / Transactions / Feedback & preferences. Each form is a `section.ui-element-block` with an `h3` title and a submit button (re-verified 2026-12-28).

| Form (h3) | Fields | Submit |
|---|---|---|
| Sign in | `#login-email`, `#login-password`, `#login-remember` (checkbox). Hint: any email + password ≥ 8 chars works. | "Sign in" |
| Create an account | `#reg-name`, `#reg-email`, `#reg-password`, `#reg-confirm` — all required. | "Create account" |
| Contact us | `#contact-name`, `#contact-email`, `#contact-subject` (select: General/Billing/Support/Feedback), `#contact-message` (textarea). | "Send message" |
| Public profile | `#profile-first-name`, `#profile-last-name`, `#profile-bio` (optional textarea). | "Update profile" |
| Choose a plan | Radio group `subscription-plan` (basic / **pro** checked / enterprise), radio group `subscription-cycle` (**monthly** checked / yearly), `#sub-email`. Radios have no ids: use testids `subscription-plan-<id>` and `subscription-cycle-<id>`. | "Subscribe" |
| Card payment | `#pay-cardholder`, `#pay-card-number`, `#pay-expiry` (MM/YY), `#pay-cvc`. Hint: try 4242 4242 4242 4242. | "Pay $49.00" |
| Shipping details | `#checkout-name`, `#checkout-address`, `#checkout-city`, `#checkout-postal`. | "Place order" |
| Quick feedback | Radio group `survey-rating` (1–5), radio group `survey-recommend` (yes/no), `#survey-comments` (optional). Radios have no ids and no default: use testids `survey-rating-<n>` and `survey-recommend-<yes/no>`. | "Submit survey" |
| Account settings | `#settings-username`, `#settings-theme` (select: **Light**/Dark/System default), checkboxes `#settings-notif-email` (checked), `#settings-notif-sms`, `#settings-notif-push` (checked). | "Save settings" |
| Search & filter | `#search-query`, `#search-category` (select: All/Electronics/Accessories/Apparel/Home), `#search-min-price`, `#search-max-price`, `#search-instock` (checkbox). | "Apply filters" |

Observed Create account behavior (verified 2026-10-01): result box is `[data-testid=registration-result]`, rendered as `.output-box.success` or `.output-box.error` with `role=status`. Valid submit → `"Account created for {name}."`; empty submit → `"Full name is required."` (validation stops at the first failing field); short password → `"Password must be at least 8 characters."`; mismatched confirm → `"Passwords do not match."`.

### Observed validation and confirmation messages (verified in the running app 2026-12-28)

Every form renders one result box, `.output-box.success` or `.output-box.error` with `role=status`, after its form. Validation stops at the first failing field, in the order listed here.

| Form | Errors, in order | Confirmation |
|---|---|---|
| Sign in | `Email is required.` → `Enter a valid email address.` → `Password must be at least 8 characters.` (also for an empty password) | `Signed in as {email}.` |
| Contact us | `Name is required.` → `Enter a valid email address.` (also when empty) → `Message must be at least 10 characters.` (also when empty) | `Message sent to {subject, lower case} team.` |
| Public profile | `First name is required.` → `Last name is required.` | `Profile updated for {first} {last}.` (the bio is not mentioned) |
| Choose a plan | `Enter a valid email address.` (also when empty) | `Subscribed to {Plan} ({cycle}) at ${price}/month.` Monthly prices are 9.00 / 29.00 / 99.00; yearly takes 20% off |
| Card payment | `Cardholder name is required.` → `Card number must be 16 digits.` (spaces and dashes are ignored) → `Expiry must be in MM/YY format.` → `CVC must be 3 or 4 digits.` | `Payment authorized for card ending {last 4}.` |
| Shipping details | `Full name is required.` → `Street address is required.` → `City is required.` → `Enter a valid postal code.` (under 3 characters) | `Order placed — shipping to {address}, {city} ({postal}).` |
| Quick feedback | `Please select a rating.` → `Please answer the recommendation question.` | `Thanks! Your survey was submitted (rated {n}/5, would recommend: {yes/no}).`, with `, with comments` before the bracket when comments are filled |
| Account settings | `Username is required.` | `Settings saved for {username} — theme: {theme}, notifications via {email, SMS, push / none}.` |
| Search & filter | `Minimum price cannot be greater than maximum price.` | `Showing all products.`, or `Showing products ` + the active filters: `matching "{query}"`, `in {category}`, `from ${min}`, `up to ${max}`, `in stock only` |

Possible app gap: Card payment checks only the expiry format, so an expired date such as `01/20` is authorized. No test asserts this either way.

## UI Elements (`/ui-elements`)

Re-verified 2026-11-03 against the running app and its source (`C:\Dev\React Automation Example\src\components\ui-elements\`, one `.tsx` per block). Heading eyebrow: "Pattern library · 23 elements".

**Navigation:** a deep link to `/ui-elements` renders the Home page, so reach this section by clicking the `UI Elements` nav button (`BasePage.GoToAsync` already does this).

Layout: 23 `section.ui-element-block`s in four groups under `h2` — Basic elements, Interactive elements, Complex components, Advanced elements. Each block has an `h3` title. Every control has a `data-testid`; output boxes come in two shapes:

- **Shared `ElementBlock` blocks** render `p.output-box[data-testid=ui-output-<name>]` as `Output: <value>`. An empty value reads `Output:` (inner text trims the trailing space). `UiElementsValidator.NormalizeOutput` strips the prefix.
- **Custom blocks** render their own output box with a block-specific testid and no `Output:` prefix, or have no output box at all (state is read from attributes/visibility instead).

### Basic elements

| Block (h3) | Control(s) | Output / state | Default |
|---|---|---|---|
| Text Field (Input Box) | `ui-text-field` | `ui-output-text-field` — echoes the text: "Hello World 123" → `Output: Hello World 123` | `Output:` |
| Text area | `ui-text-area` (textarea) | `ui-text-area-output` — `<n> characters`: "Hello World 123" → `15 characters` | `0 characters` |
| Click counter button | `ui-click-counter-button` | `ui-click-counter-output` — `Clicked <n> time(s)` (singular at 1) | `Clicked 0 times` |
| Checkbox (Single) | `ui-single-checkbox` | `ui-output-single-checkbox` — `Checked` / `Unchecked` | `Output: Unchecked` |
| Multi checkboxes | `ui-multi-checkbox-email`, `-sms`, `-push-notifications` | `ui-multi-checkboxes-output` — `Selected: <a>, <b>` in option order, or `Nothing selected` | `Nothing selected` |
| Radio group | `ui-radio-monthly`, `-quarterly`, `-annual` | `ui-radio-group-output` — `Selected: <Option>` | `Selected: Monthly` |
| Dropdown (Single Select) | `select#singleDropdown[data-testid=ui-single-dropdown]`: placeholder `""` "Select a country", US / Canada / UK / India / Australia | `ui-output-single-dropdown` — selected value, or `No option selected` | `Output: No option selected` |
| Multi select dropdown | `select[multiple][data-testid=ui-multi-select-dropdown]`: Accounting / Engineering / Marketing / Sales / Support | `ui-multi-select-dropdown-output` — `Selected: <a>, <b>` in option order, or `Nothing selected` | `Nothing selected` |

### Interactive elements

| Block (h3) | Control(s) | Output / state | Default |
|---|---|---|---|
| Toggle Switch | `input#ui-toggle-switch[data-testid=ui-toggle-switch]` type checkbox inside `label.switch`. The input is a transparent 16px box and `span.slider` intercepts clicks on it, so act on `label.switch` | `ui-output-toggle-switch` — `On` / `Off` | `Output: Off` |
| Slider | `ui-slider` range 0–100 | `ui-slider-output` — `Value: <n>` | `Value: 50` |
| Date input | `ui-date-input` type date | `ui-date-output` — `Selected date: yyyy-MM-dd`, or `No date selected` | `No date selected` |
| File upload | `ui-file-upload` type file, `multiple`, no `accept` filter | After upload: `ui-file-upload-list` with `ui-file-upload-item-<i>` = `<name> (<size/1024, 1 dp> KB)` and `ui-file-upload-clear-button` "Clear files"; both are removed when empty | no list |
| Search input | `ui-search-input` type search, placeholder "Search fruits..." | `ui-search-results` (only rendered when there are matches), items `ui-search-result-<lowercase name>`; case-insensitive substring over Apple, Apricot, Avocado, Banana, Blueberry, Cherry, Grape | no list |
| Password input | `ui-password-input`, `ui-password-toggle-visibility` (Show / Hide) | No output box — the input's `type` flips between `password` and `text` | type `password`, button "Show" |

### Complex components

| Block (h3) | Control(s) | Output / state | Default |
|---|---|---|---|
| Accordion | `ui-accordion-header-0..2` (`aria-expanded`) | `ui-accordion-content-<i>` exists only for the open item; clicking the open header closes it | item 0 open |
| Tabs | `ui-tab-overview`, `ui-tab-activity`, `ui-tab-settings` (`role=tab`, `aria-selected`) | `ui-tabs-output` — the active tab's content | Overview: "A high-level summary of the dashboard." |
| Data table | `ui-data-table-sort-name`, `ui-data-table-sort-price` (buttons inside `<th aria-sort>`) | rows `ui-data-table-row-<id>` (id 1–5) re-ordered; clicking the active column flips direction, a new column starts ascending | Name ascending |
| Pagination | `ui-pagination-prev-button`, `ui-pagination-page-1..7`, `ui-pagination-next-button` | `ui-pagination-output` — `Page <n> of 7`; Previous disabled on 1, Next disabled on 7 | `Page 1 of 7` |

### Advanced elements

| Block (h3) | Control(s) | Output / state | Default |
|---|---|---|---|
| Progress bar | `ui-progress-start-button` (Start / Restart, disabled while running) | `ui-progress-bar` (`role=progressbar`, `aria-valuenow`), `ui-progress-value` `<n>%`; +5 every 200 ms from 5 → 100 (~4 s) | `0%` |
| Toast Notification | `ui-toast-button` "Show Toast" | `ui-output-toast` — `Success! Action completed.`; also renders `.toast[role=alert]` (no testid, never dismissed) | `Output: No toast shown` |
| Modal dialog | `ui-modal-open-button`, `ui-modal-close-button` | `ui-modal-overlay` / `ui-modal-dialog` exist only while open; closes via Close button, Escape, or clicking the overlay outside the dialog | closed |
| Tooltip | `ui-tooltip-trigger` "Hover me" | `.tooltip-wrapper .tooltip` "This is a tooltip" (no testid) — rendered while hovered or focused | hidden |
| Star Rating | `ui-star-1..5` (buttons, `.star.active` up to the rating) | `ui-output-star-rating` — `<n> star(s)` (singular at 1), or `No rating` | `Output: No rating` |

## Locator strategy notes

- **UI Elements**: prefer `data-testid` (stable, unique per control and output box).
- **Products / Forms**: testids are missing or shared on several forms — use element ids (`#product-name`, `#login-email`, …), roles + accessible names for buttons/links, and row-scoped locators for table actions.
- Nav bar: role + name only.
- All forms are `novalidate`: expect app-rendered validation messages (exact text captured per test case as implemented; see the observed-behavior notes above each section).
