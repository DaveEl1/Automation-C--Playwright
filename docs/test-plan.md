# Test Plan — qapracticehub.com

Source of truth for element/behavior facts: [`site-notes.md`](site-notes.md) (2026-09-06). This plan lists every test the framework will implement, mapped to the layering rule in `PLAN.md`. One xUnit `[Fact]` per ID; test method names start with the ID (e.g. `REG_01_Register_NewAccount_Succeeds`).

Priorities: **P1** = core happy/negative coverage (definition of done), **P2** = important edge, **P3** = nice-to-have / blocked on open questions.

## Test data & cleanup

- One unique account per run: `practicehub.test.<timestamp>@gmail.com` (see site-notes §Test data strategy).
- Authenticated tests get their session from a fixture that registers first and deletes the account in teardown via Profile → Delete Account (accepts the JS confirm dialog). Destructive tests (PROF_03, JRN_01) own their whole lifecycle inside one test.
- Recon residue: `david.evans+qa2026@gmail.com` — delete it before Phase 3 starts so no unknown accounts linger.

## Register (`/register`) → `Pages/Register/`, `RegisterCoordinator`

| ID | Test | Type | Expected result | Pri |
|----|------|------|-----------------|-----|
| REG_01 | Submit valid name + email + password | happy | No error shown; user ends logged in (nav shows Profile / Log Out) or lands on login — record the actual redirect, resolves open question 1 | P1 |
| REG_02 | Submit completely empty form | negative | `#register-error` visible with required-field messages for name, email, password | P1 |
| REG_03 | Fill only name + email, leave password blank, submit | negative | Error shown naming the missing field; no exception/crash | P2 |
| REG_04 | Submit malformed email (`not-an-email`) | negative | Client-side validation error shown before any POST (site does JS validation) | P2 |
| REG_05 | Register twice with the same email | boundary | Second attempt either rejected as duplicate or succeeds — record observed behavior, resolves open question 3 | P3 |

## Login (`/login`) → `Pages/Login/`, `LoginCoordinator`

Requires a known account (fixture-registered, or the residue account until it's deleted).

| ID | Test | Type | Expected result | Pri |
|----|------|------|-----------------|-----|
| LOG_01 | Submit valid credentials | happy | Navigates to `/profile`; nav switches to logged-in state (Profile + Log Out links) | P1 |
| LOG_02 | Submit empty form | negative | Required-field errors shown; no navigation | P1 |
| LOG_03 | Unknown email + any password | negative | `#login-error` visible with "Invalid email or password." text — assert visibility and text, not just element existence (site-notes §Gotcha) | P1 |
| LOG_04 | Known email + wrong password | negative | Error shown; record exact wording to resolve open question 4 (expected identical message if the site avoids user enumeration) | P2 |

## Search (`/search?query=…`) → `Pages/Search/`, `SearchCoordinator`

No auth required.

| ID | Test | Type | Expected result | Pri |
|----|------|------|-----------------|-----|
| SRCH_01 | Submit a common term (e.g. `a` — site has 200+ matching records) | happy | Heading `Results for '<query>'` visible; results list non-empty, items are links | P1 |
| SRCH_02 | Submit gibberish (`zzqx9wv8y`) | empty state | `<p>No results found.</p>` visible; no result items rendered | P1 |
| SRCH_03 | Submit empty query | boundary | Record observed behavior (client blocks submit or server returns all/none) — document in site-notes, then assert it | P3 |

## Profile (`/profile`) → `Pages/Profile/`, `ProfileCoordinator`

Auth required; uses the fixture account.

| ID | Test | Type | Expected result | Pri |
|----|------|------|-----------------|-----|
| PROF_01 | Open `/profile` while logged in | happy | Account email visible; Log Out and Delete Account buttons present | P1 |
| PROF_02 | Click Log Out | happy | Nav reverts to logged-out state (Login / Sign Up links) | P1 |
| PROF_03 | Delete Account → accept confirm dialog | destructive | Lands on `/` in logged-out nav; subsequent login with that email fails with "Invalid email or password." — doubles as the teardown flow | P2 |

## Home (`/`) → `Pages/Home/`, `HomeCoordinator`

No forms; cheap smoke of CTAs only. Existing `SmokeTests.cs` already covers reachability/title — don't duplicate it here.

| ID | Test | Type | Expected result | Pri |
|----|------|------|-----------------|-----|
| HOME_01 | Click "Get Started" / "Try Search" CTAs | happy | Navigate to `/register` and `/search` respectively | P2 |

## Journeys (`tests/QaPracticeHub.Tests/Journeys/`) — PLAN items 19–21; cross-page coordinators (item 23) as flows span pages

| ID | Journey | Steps (coordinator calls only) | Pri |
|----|---------|-------------------------------|-----|
| JRN_01 | Full account lifecycle | Register unique account → validate logged-in nav → run a search while authenticated → Profile shows email → Delete Account (accept dialog) → login with that email fails | P1 |
| JRN_02 | Onboarding from home | Home CTA → register form visible → fill + submit valid data → logged in → logout via profile | P2 |

JRN_01 is the flagship: it exercises all four coordinator types plus `Page.AcceptDialog` handling, and its teardown leaves zero residue.

## Open questions (site-notes) → which test resolves them

| # | Question | Resolved by |
|---|----------|-------------|
| 1 | Where does successful register redirect? | REG_01 — record actual URL, update site-notes |
| 2 | Password policy / min length | No formal test until known; add a boundary test if REG_04/REG_05 runs reveal one (P3) |
| 3 | Server-side validation beyond the client JS? | REG_04 + REG_05 — compare client-blocked vs server-rejected behavior |
| 4 | Wrong-password vs unknown-email error wording | LOG_03 + LOG_04 — record both strings |

## Build order (aligns with PLAN.md phases)

1. **Phase 2 first page = Register** — no auth dependency, richest negative coverage; template for all other pages.
2. Then Login (needs fixture data), Search, Profile in that order of independence.
3. Phase 3 (items 19–21): JRN_01 + JRN_02; since they span pages, build the cross-page coordinators first (item 23) in `Coordinators/` at Framework root.
4. P3 items last; each one closes an open question and updates `site-notes.md`.
