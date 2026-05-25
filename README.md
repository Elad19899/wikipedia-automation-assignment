# Wikipedia Automation Assignment

UI + API automation suite targeting the
[Playwright (software)](https://en.wikipedia.org/wiki/Playwright_(software))
Wikipedia article. Built with **C# 12 / .NET 8**, **Microsoft.Playwright**,
**NUnit**, and **Allure.NUnit**, organised as a Clean-Architecture solution
that follows the Page Object Model.

## Solution layout

```text
WikipediaAutomation.sln
├── src/
│   ├── WikipediaAutomation.Core             // Domain models, abstractions, text processing
│   ├── WikipediaAutomation.Infrastructure   // MediaWiki API client, browser factory, configuration
│   └── WikipediaAutomation.UI               // Page Objects + Component objects (POM)
└── tests/
    └── WikipediaAutomation.Tests            // NUnit + Allure tests for the three tasks
```

Dependencies flow **inwards only**: `Infrastructure` and `UI` reference `Core`;
`Tests` references all three. Nothing in `Core` references Playwright or
HttpClient, so the domain rules (text normalisation, unique-word counting,
link-validation model) stay framework-free and unit-testable.

## Test coverage

- **`Task1_UiVsApiWordCountTests`** — extracts the *Debugging features* section
  text from the UI (POM) and from the MediaWiki `parse` API, normalises both
  strings, tokenises them, and asserts that the **unique word counts match
  exactly**. The symmetric difference between the two sets is attached to the
  Allure report as `diff.symmetric-difference.txt` whenever it is non-empty.
- **`Task2_LinkValidationTests`** — locates the *Microsoft development tools*
  navbox and asserts every leaf technology entry is wrapped in an `<a>` tag.
  Failures are aggregated so every offender is reported, not just the first.
- **`Task3_DarkModeTests`** — opens the article, drives the *Color (beta)*
  appearance panel to **Dark**, then asserts the `<html>` element gains the
  `skin-theme-clientpref-night` class **and** the computed `body` background
  colour darkens.

### A note on Task 2's location on the live page

The assignment brief places "Microsoft development tools" as a sub-section
underneath *Debugging features*. On the current live article that list is not
nested inside *Debugging features* — it lives in a footer navbox keyed by
`<div id="Microsoft_development_tools…">`. The Page Object
(`MicrosoftDevelopmentToolsNavbox`) locates that navbox by its aria label, so
the test still validates the intended content regardless of where it appears
on the page. Re-parenting the navbox would not require any test changes.

Also: the entry for **Playwright** itself is rendered as Wikipedia's
self-link (`<a class="mw-selflink">` with no `href`). The brief asks that
each technology be "properly wrapped in an HTML `<a>` anchor tag" — the
self-link satisfies that wrapping, so the test treats it as a hyperlink.

## Files per task

This section maps each task to the production code that powers it. Every
task pulls in the shared infrastructure listed at the bottom.

### Task 1 — UI vs API word count

| File | Role |
| --- | --- |
| `tests/WikipediaAutomation.Tests/Tests/Task1_UiVsApiWordCountTests.cs` | Test fixture. Drives the POM + API client, attaches raw text and unique-word sets to Allure, asserts the counts match. |
| `src/WikipediaAutomation.UI/Pages/PlaywrightWikipediaPage.cs` | Page object for the article. Exposes the `DebuggingFeatures` component. |
| `src/WikipediaAutomation.UI/Components/DebuggingFeaturesSection.cs` | Walks the DOM from the *Debugging features* heading to the next boundary, strips references/edit links, returns `innerText`. |
| `src/WikipediaAutomation.Infrastructure/Api/MediaWikiApiClient.cs` | MediaWiki `parse` API client. Resolves section index by heading, fetches HTML, strips references with HtmlAgilityPack. |
| `src/WikipediaAutomation.Infrastructure/Api/MediaWikiResponses.cs` | DTOs for the MediaWiki API JSON. |
| `src/WikipediaAutomation.Core/Abstractions/IWikipediaApiClient.cs` | API client abstraction (keeps `Core` framework-free). |
| `src/WikipediaAutomation.Core/TextProcessing/TextNormalizer.cs` | Strips citation/edit markers, NFKD-normalises, lowercases, collapses whitespace. |
| `src/WikipediaAutomation.Core/TextProcessing/UniqueWordCounter.cs` | Tokenises on letter-or-digit boundaries and returns a `WordCountResult`. |
| `src/WikipediaAutomation.Core/Models/SectionContent.cs` | Domain DTO: section heading + raw text. |
| `src/WikipediaAutomation.Core/Models/WordCountResult.cs` | Domain DTO: unique-word set + count, tagged with `ui` / `api` source. |

### Task 2 — Microsoft development tools link integrity

| File | Role |
| --- | --- |
| `tests/WikipediaAutomation.Tests/Tests/Task2_LinkValidationTests.cs` | Test fixture. Two ordered tests: navbox discovered, every entry is an anchor. Aggregates offenders into one failure message. |
| `src/WikipediaAutomation.UI/Pages/PlaywrightWikipediaPage.cs` | Page object exposing the `MicrosoftDevelopmentTools` component. |
| `src/WikipediaAutomation.UI/Components/MicrosoftDevelopmentToolsNavbox.cs` | Locates the navbox by aria label, projects each leaf entry into a `LinkValidationItem`. |
| `src/WikipediaAutomation.Core/Models/LinkValidationItem.cs` | Domain DTO: `Text`, `Href`, `IsHyperlink`. |

### Task 3 — Dark mode

| File | Role |
| --- | --- |
| `tests/WikipediaAutomation.Tests/Tests/Task3_DarkModeTests.cs` | Test fixture. Captures `<html>` class list before/after, asserts the dark class is added, light class is removed, and the computed body background darkens. |
| `src/WikipediaAutomation.UI/Pages/PlaywrightWikipediaPage.cs` | Page object exposing the `Appearance` component and the `GetHtmlClassListAsync` helper. |
| `src/WikipediaAutomation.UI/Components/AppearancePanel.cs` | Drives the *Color (beta)* panel: expands it if collapsed, clicks **Dark**. Exposes `DarkClassName` so the test and component share one source of truth. |

### Shared infrastructure (used by every task)

| File | Role |
| --- | --- |
| `tests/WikipediaAutomation.Tests/Base/PlaywrightTestBase.cs` | NUnit fixture base. Owns browser/context/page lifecycle, screenshots-on-failure, the `AttachText` helper, and exposes `WikipediaPage` + `Settings` to every test. |
| `tests/WikipediaAutomation.Tests/appsettings.json` | Runtime configuration (URL, page title, target section, headless flag, timeouts). |
| `tests/WikipediaAutomation.Tests/allureConfig.json` | Allure output path + reporter settings. |
| `src/WikipediaAutomation.UI/Pages/BasePage.cs` | Common base for page objects. |
| `src/WikipediaAutomation.Infrastructure/Configuration/TestSettings.cs` | Strongly-typed settings record. |
| `src/WikipediaAutomation.Infrastructure/Configuration/SettingsLoader.cs` | Binds `appsettings.json` onto `TestSettings`. |
| `src/WikipediaAutomation.Infrastructure/Configuration/BrowserFactory.cs` | Resolves `chromium` / `firefox` / `webkit` and applies headless + timeout defaults. |

## Prerequisites

- .NET 8 SDK
- macOS / Linux / Windows
- Allure CLI (optional, for HTML reports) — `brew install allure`

## Setup

```bash
dotnet restore
dotnet build
```

Install the Playwright browser binaries (one-time, ~200 MB):

```bash
# preferred (PowerShell available):
pwsh tests/WikipediaAutomation.Tests/bin/Debug/net8.0/playwright.ps1 install chromium

# alternative (no pwsh required):
PLAYWRIGHT_DRIVER_SEARCH_PATH="$(pwd)/tests/WikipediaAutomation.Tests/bin/Debug/net8.0" \
  dotnet exec \
    --runtimeconfig tests/WikipediaAutomation.Tests/bin/Debug/net8.0/WikipediaAutomation.Tests.runtimeconfig.json \
    --depsfile     tests/WikipediaAutomation.Tests/bin/Debug/net8.0/WikipediaAutomation.Tests.deps.json \
    tests/WikipediaAutomation.Tests/bin/Debug/net8.0/Microsoft.Playwright.dll \
    install chromium
```

## Run the tests

Run the full suite (all three tasks):

```bash
dotnet test
```

### Run a single task

Each task is its own NUnit fixture, so `--filter` by fully-qualified name
targets one suite at a time:

```bash
# Task 1 — UI vs API unique-word-count parity
dotnet test --filter "FullyQualifiedName~Task1_UiVsApiWordCountTests"

# Task 2 — Microsoft development tools navbox link integrity
dotnet test --filter "FullyQualifiedName~Task2_LinkValidationTests"

# Task 3 — Dark-mode appearance toggle
dotnet test --filter "FullyQualifiedName~Task3_DarkModeTests"
```

### Run a single test method

```bash
dotnet test --filter "Name=Dark_Mode_Toggle_Applies_To_Dom"
dotnet test --filter "Name=All_Entries_Are_Hyperlinks"
```

### Useful flags

```bash
# Stream per-test progress to the console
dotnet test --logger "console;verbosity=detailed"

# Skip rebuilding when iterating
dotnet build
dotnet test --no-build

# Watch the browser drive the page (override appsettings.json on the fly)
TestSettings__Headless=false dotnet test --filter "FullyQualifiedName~Task3"
```

## Generate the Allure report

After `dotnet test`, raw Allure results are written to
`tests/WikipediaAutomation.Tests/bin/Debug/net8.0/allure-results`.

```bash
allure generate --clean -o allure-report \
  tests/WikipediaAutomation.Tests/bin/Debug/net8.0/allure-results
allure open allure-report   # or: open allure-report/index.html
```

Failure screenshots, extracted raw UI/API text, unique-word sets, and the
final HTML class list are all attached to the report automatically.

## Configuration

Defaults live in `tests/WikipediaAutomation.Tests/appsettings.json`:

```json
{
  "TestSettings": {
    "WikipediaBaseUrl": "https://en.wikipedia.org",
    "PageTitle": "Playwright_(software)",
    "TargetSectionHeading": "Debugging features",
    "NavboxTitle": "Microsoft development tools",
    "Headless": true,
    "BrowserChannel": "chromium",
    "DefaultTimeoutMs": 30000
  }
}
```

Switch `Headless` to `false` to watch the runs, or change `BrowserChannel`
to `firefox` / `webkit` to retarget — `BrowserFactory` resolves the
appropriate engine.

## How the layers fit together

- **`TextNormalizer`** strips citation markers (`[1]`), edit links
  (`[edit]`), normalises Unicode (NFKD) + casing, collapses whitespace, then
  tokenises on letter-or-digit boundaries.
- **`MediaWikiApiClient`** uses the MediaWiki `parse` API
  (`prop=sections` to resolve the section index by heading, then
  `prop=text&section=N`) and uses **HtmlAgilityPack** to strip the
  references wrap, edit-section spans, and `sup.reference` markers — so the
  text it returns is the same scope a reader sees on screen.
- **`DebuggingFeaturesSection`** uses a single `page.evaluate` that walks
  DOM siblings from the heading wrapper until the next heading boundary,
  cloning each node and removing references / edit-section nodes before
  reading `innerText`. That mirrors what `MediaWikiApiClient` returns,
  guaranteeing the two normalisation pipelines see equivalent input.
- **`AppearancePanel`** drives the right-side *Color (beta)* panel — opens
  it if collapsed, clicks the "Dark" label, then the test base waits for
  the `skin-theme-clientpref-night` class to appear on `<html>`.

## CI tips

The Playwright NuGet ships `playwright.ps1` next to the test assembly; on
hosted runners you typically want:

```bash
- dotnet restore
- dotnet build -c Release
- pwsh tests/WikipediaAutomation.Tests/bin/Release/net8.0/playwright.ps1 install --with-deps chromium
- dotnet test -c Release --no-build
- allure generate --clean -o allure-report tests/WikipediaAutomation.Tests/bin/Release/net8.0/allure-results
```

Upload `allure-report/` (HTML) and `allure-results/` (raw, for trend
history) as workflow artifacts.
