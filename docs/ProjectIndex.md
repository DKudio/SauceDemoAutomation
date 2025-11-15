# Project file index

Use this index to locate every part of the SauceDemo automation framework directly in the repository tree. Every entry below is a normal text file that can be reviewed or edited without extracting archives.

## Solution root
- `SauceDemoAutomation.sln` – Visual Studio solution that references all three layers.
- `.gitignore` – keeps build output (bin/obj), test logs, and IDE artifacts out of version control.
- `criteria.md` – Markdown transcription of the EPAM scoring rubric.
- `README.md` – project overview, build instructions, and requirement mapping.

## CoreLayer (`src/CoreLayer`)
- `CoreLayer.csproj` – targets .NET 8.0 and brings Selenium, WebDriverManager, and NLog packages.
- `appsettings.json` – toggles default browser and base URL; can be overridden via `BROWSER` env var.
- `Configuration/AppSettings*.cs` – strongly typed access to the configuration file plus the `BrowserType` enum.
- `Data/CredentialSet.cs` & `Data/TestDataProvider.cs` – hold accepted usernames/password and enumerate them for MSTest.
- `Drivers/*.cs` – Chrome/Edge factories, Abstract Factory provider, and a decorator pipeline that injects logging.
- `Drivers/Decorators/*.cs` – base decorator plus the NLog-powered logging implementation.
- `Logging/*.cs` – logger abstraction and NLog adapter used across all layers.
- `Utilities/WaitExtensions.cs` – XPath-focused explicit-wait helpers.

## BusinessLayer (`src/BusinessLayer`)
- `BusinessLayer.csproj` – references the CoreLayer project.
- `Pages/BasePage.cs` – shared navigation + wait helpers for page objects.
- `Pages/LoginPage.cs` – XPath-only locators and fluent actions for the login form.
- `Pages/DashboardPage.cs` – reads the Swag Labs title to confirm successful login.
- `Services/LoginService.cs` – encapsulates the UC-1…UC-3 flows so tests stay declarative.

## TestLayer (`tests/TestLayer`)
- `TestLayer.csproj` – MSTest + LightBDD + FluentAssertions packages and references BusinessLayer/CoreLayer.
- `AssemblyInfo.cs` – enables `[Parallelize]` to satisfy the parallel-execution requirement.
- `Features/LoginFeature*.cs` – LightBDD feature definitions for UC-1, UC-2, and UC-3.
- `Steps/LoginSteps.cs` – creates drivers, consumes the data provider, and asserts with FluentAssertions.
- `Hooks/LightBddIntegration.cs` – boots LightBDD and disposes drivers after scenarios.
- `NLog.config` – console + rolling file logger configuration used by the decorator and steps.

## Support folder
- `docs/ProjectIndex.md` (this file) – quick reference so reviewers can jump straight to any file from GitHub.
