# Automation-C#-Playwright

[![Tests](https://github.com/DaveEl1/Automation-C--Playwright/actions/workflows/tests.yml/badge.svg?branch=master)](https://github.com/DaveEl1/Automation-C--Playwright/actions/workflows/tests.yml)

A UI test automation framework written in C# with [Microsoft Playwright for .NET](https://playwright.dev/dotnet/) and xUnit.

It tests **Reach Catalog**, a single-page web app served locally at `http://localhost:5173/`, and covers its four client-side sections: Home, Products, Forms and UI Elements.

The project's main goal is to show a **modular, reusable and maintainable** test design. Code clarity and structure matter as much as passing tests.

## How it's built

Every test is built from four layers. Each layer has its own file per page:

| Layer | Responsibility | Example |
|---|---|---|
| **Action** | A raw Playwright operation: click, type, wait, scroll, select | `ClickAction`, `TypeTextAction` |
| **Actor** | A user-level operation built from actions | `UiElementsActor.PopulateTextFieldAsync` |
| **Validator** | A check run after an actor has acted, returning a `ValidationResult` | `UiElementsValidator.ValidateTextFieldOutputContainsAsync` |
| **Coordinator** | A workflow combining actors and validators | `UiElementsCoordinator.RunTextFieldWorkflowAsync` |

Each page also has a **locators** class (where its elements are found) and a **page** class (its URL and navigation).

Shared behaviour lives in generic base classes that child pages inherit, so code isn't duplicated: `BaseLocators`, `BasePage<T>`, `BaseActor<T>`, `BaseValidator<T>` and `BaseCoordinator<T>`.

Tests only call coordinators. The steps of a user journey never call Playwright directly, which keeps journey code separate from action code.

```csharp
// Coordinator: navigate → act → validate
public async Task<ValidationResult> RunTextFieldWorkflowAsync(string text)
{
    await Page.GoToAsync();
    await _actor.PopulateTextFieldAsync(text);
    return await _validator.ValidateTextFieldOutputContainsAsync(text);
}
```

## Project layout

```
Automation.slnx
src/QaPracticeHub.Framework/       Framework library
  Base/                            Base classes, ValidationResult
  Base/Actions/                    One static helper per Playwright action
  Pages/<Section>/                 Locators, Page, Actor, Validator, Coordinator per section
  PageFactory.cs, IPage.cs         Wraps Playwright pages for the framework
tests/QaPracticeHub.Tests/         xUnit test project
  BrowserFixture.cs                Starts and stops Playwright and one browser per test class
  PlaywrightTestBase.cs            Base class that runs a workflow on a new page of the shared browser
  RecordedPage.cs                  A test's page, which saves a screenshot and trace if the test fails
  TestSettings.cs                  Options set by environment variables: HEADLESS, TRACE
  SmokeTests.cs                    Browser launch + homepage load
  HomeTests.cs                     Navigation bar, brand button and Home page button
  UiElementsTests.cs               All 23 UI element blocks
  FormsTests.cs                    All ten forms: defaults, valid submits and validation messages
  ProductTests.cs                  Add, edit and delete products, validation and simulated API errors
docs/
  site-notes.md                    Locators and observed behaviour of the app under test
  test-plan.md                     Test cases, grouped into phases
.github/workflows/tests.yml        Runs the suite on GitHub Actions
REQUIREMENTS.md                    Original specification
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Windows PowerShell, used once to install the Playwright browser
- **The Reach Catalog app running at `http://localhost:5173/`**. The app isn't part of this repository: clone [React-Automation-Example](https://github.com/DaveEl1/React-Automation-Example), then run `npm install` and `npm run dev` before running the tests. The base URL is set in `src/QaPracticeHub.Framework/Base/BasePage.cs`.

## Setup

1. Clone the repository and build the solution:

   ```bash
   dotnet build Automation.slnx
   ```

2. Install Chromium for Playwright. This is a one-time download of about 170 MB to `%LOCALAPPDATA%\ms-playwright`. .NET has no `dotnet playwright` command, so use the script that the Playwright NuGet package places in the build output:

   ```bash
   powershell -NoProfile -ExecutionPolicy Bypass -File tests/QaPracticeHub.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
   ```

   If tests later fail with "browser executable not found", run this again. You also need to rerun it after upgrading the `Microsoft.Playwright` package.

## Running the tests

Make sure the app is running at `http://localhost:5173/`, then run all tests:

```bash
dotnet test tests/QaPracticeHub.Tests
```

To run a single test class:

```bash
dotnet test tests/QaPracticeHub.Tests --filter "FullyQualifiedName~UiElementsTests"
```

To run a single test:

```bash
dotnet test tests/QaPracticeHub.Tests --filter "FullyQualifiedName~UiElementsTests.TextField_EchoesEnteredText"
```

To see each test's result as it runs, use detailed output:

```bash
dotnet test tests/QaPracticeHub.Tests --logger "console;verbosity=detailed"
```

Tests run in a **visible (headed) Chromium window** by default, so you can watch them. To run them headless, which is faster, set the `HEADLESS` environment variable:

```powershell
$env:HEADLESS = "true"; dotnet test tests/QaPracticeHub.Tests
```

The variable stays set for that terminal; run `Remove-Item Env:HEADLESS` to go back to headed.

Each test class shares one browser, and each test opens its own page in a separate context, so cookies and storage are never shared between tests.

### When a test fails

A screenshot is saved in `TestResults/failures/<test>-<time>/`, and the failure message gives the full path. To record a [Playwright trace](https://playwright.dev/dotnet/docs/trace-viewer) as well, rerun the failing test with `TRACE` set. A trace lets you step through the test and see the page at each action:

```powershell
$env:TRACE = "true"; dotnet test tests/QaPracticeHub.Tests --filter "FullyQualifiedName~HomeTests"; Remove-Item Env:TRACE
```

Open the saved trace with:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tests/QaPracticeHub.Tests/bin/Debug/net10.0/playwright.ps1 show-trace <path to trace.zip>
```

Traces are off by default because recording every test about doubles the time of a full run.

## Continuous integration

GitHub Actions runs the whole suite headless on every push to `master` and every pull request (`.github/workflows/tests.yml`). It can also be started by hand from the Actions tab. Each run uploads the test results, the app's log, and a screenshot and trace of any failed test as the `test-results` artifact.

The workflow checks out the app at a fixed commit, so a change to the app can't break the build unannounced. To test a newer version of the app, update `APP_COMMIT` in the workflow.

## Adding a test

1. Record the elements and behaviour you need in `docs/site-notes.md`, and add the test case to `docs/test-plan.md`.
2. Add locators to the section's `*Locators.cs`.
3. Add the user operation to `*Actor.cs` and the check to `*Validator.cs`.
4. Combine them in a workflow method in `*Coordinator.cs`.
5. Add a test that calls the coordinator and asserts on the `ValidationResult`.

For a new section, create a folder under `Pages/` with one file per layer, each inheriting from its base class.

## Licence

Released under the [MIT License](LICENSE).
