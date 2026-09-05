# AGENTS.md

## Project

C# (.NET) Playwright test automation framework targeting https://qapracticehub.com (`Microsoft.Playwright` NuGet package, xUnit). The goal is to demonstrate a modular, reusable, maintainable design — code clarity and structure matter as much as passing tests.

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

## Status

No code exists yet — only `REQUIREMENTS.md`. Scaffolding should follow the architecture rules above; step-by-step build plan in `PLAN.md`.
