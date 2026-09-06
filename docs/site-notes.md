# qapracticehub.com — Site Notes (Phase 0, Step 2)

Verified by scraping `web_scraper/` HTML dumps + live Playwright runs on **2026-09-06**.
Base URL: `https://qapracticehub.com`

## Platform & tech signals

- Server-rendered HTML (Laravel-style Blade markup; no SPA framework detected — pages return full documents, forms are classic `<form method="POST">`).
- Forms contain **no visible CSRF token** in the dumped HTML. If automated submissions ever fail server-side, inspect a real submission's network traffic for an injected token before assuming locators are wrong.
- Client-side JS validation exists (register form validates before POST; see `web_scraper/register.html` inline script). Server-side validation behavior is assumed but not yet proven — first register/login actor tests will confirm.

## Page inventory & URLs

| Page | URL | Auth required | Notes |
|---|---|---|---|
| Home | `/` | no | Hero + feature cards; nav shows Login/Sign Up when logged out |
| Login | `/login` | no | Returns 200 for both auth states (no redirect) |
| Register | `/register` | no | |
| Search | `/search?query=<term>` | no | Query param drives results; empty state supported |
| Profile | `/profile` | **yes** | Shows account email + Log Out / Delete Account |
| About | `/about` | no | Static content |
| Contact | `/contact` | — | **404** — not a real page, do not build against it |

## Navigation (consistent across pages)

Logged-out nav: `Home (/)`, `Search (/search)`, `About (/about)`, `Login (#login-form)`, `Sign Up (#register-form)`.
Logged-in nav: adds `Profile (/profile)` and `Log Out` in place of Login/Sign Up.

Auth-state detection strategy (use as validator): presence of a "Log Out" link vs a "Login" link in the header nav.

## Element inventory (suggested locator strategies)

### Home (`/`)
- Hero heading: `h1` ("Practice Playwright Testing") — assert text contains "Playwright".
- CTA buttons: `<a class="btn btn-primary">Get Started</a>` → `/register`, `<a class="btn btn-secondary">Try Search</a>` → `/search`.

### Login (`/login`)
- Email field: `input[name=email]` (type email, required)
- Password field: `input[type=password][name=password]` (required)
- Submit: `button[type=submit]` with text "Log in" (class `btn btn-primary`)
- Error container: `div#login-error` — **hidden by default** (`d-none`), shown on failed login. Assert visibility + text, not existence alone.
- Success behavior: navigates to `/profile` (no success banner observed).

### Register (`/register`)
- Fields: `input[name=name]`, `input[name=email]`, `input[type=password][name=password]` — all required.
- Submit: button with text "Create Account".
- Error container: `div#register-error` (hidden by default); client-side validation fills it before any POST.
- Success behavior: not yet observed end-to-end (assumed redirect to `/login` or auto-login → `/profile`; confirm in Phase 3 and record here).

### Search (`/search`)
- Input: `input[name=query]` (type search, placeholder "Search for a practice problem...")
- Submit: button with text "Search" (class `btn btn-primary`).
- Results heading: `h2` — "Results for '<query>'" when matched.
- Result items: list of links, each pointing back to `/search?query=<term>` (self-links; the site has no per-result detail pages).
- Empty state: `<p>No results found.</p>` inside the search-results section.

### Profile (`/profile`) — auth required
- Shows account email address in page body.
- Actions: "Log Out" button, "Delete Account" button (class `btn btn-danger`). Note: the delete anchor's href is `/profile` — it triggers a JS confirmation dialog ("Are you sure you want to permanently delete your account?" with Yes/No), not a direct GET.
- Delete success: returns to `/`, logged-out nav restored, and the account is gone (login with its email fails).

## Test data & cleanup strategy (Phase 3 prerequisite)

- No admin panel or user-management UI found; **the only way to delete an account is the Profile → Delete Account flow** (accept the confirmation dialog).
- Plan: each test run creates a unique user (`practicehub.test.<timestamp>@gmail.com`) via Register, and tears it down via Profile → Delete Account. The one account created during this recon (`practicehub.test.user@gmail.com`) should be deleted the same way before Phase 3 starts, or left as documented residue — decide in Phase 3.
- Search and read-only pages create no data; nothing to clean up there.

## Mapping to framework vocabulary (Phase 2/3 design input)

- **Locators** per page: nav links, form fields, submit buttons, `#login-error` / `#register-error` containers, search results list + empty-state paragraph, profile email text, Log Out / Delete Account buttons.
- **Actors**: `Login(email, password)` (fill both fields → click "Log in"), `Register(name, email, password)`, `Search(query)`, `Logout()`, `DeleteAccount(confirm: true)` (click → accept JS dialog).
- **Validators**: login error message visible for bad credentials; register error visible on invalid/duplicate input; search shows results heading vs empty state; profile page displays the registered email; nav reflects auth state.
- **Coordinators** (candidate journeys): Register → verify logged-in nav → Search query → Logout → verify logged-out nav; and the full create-account → use-site → delete-account lifecycle for data cleanup tests.

## Open questions to resolve in later phases

1. Register success redirect target (auto-login vs redirect to login).
2. Password policy (min length/complexity) — 12-char alphanumeric worked; exact rules unknown.
3. Whether server-side form validation exists beyond the client-side JS (first real submission will reveal it).
4. Login error message wording for wrong-password vs unknown-email (useful for negative-test assertions).
