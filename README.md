```
SauceDemoAutomation.sln
├── src
│   ├── CoreLayer          # Drivers, configuration, logging, decorators, data providers
│   └── BusinessLayer      # Page objects plus higher-level services
├── tests
    └── TestLayer          # LightBDD scenarios, steps, hooks, MSTest assets, NLog config
```

## Running the solution

1. Clone or download the repository.
2. Open `SauceDemoAutomation.sln` with Visual Studio 2022 (or run CLI commands from the repo root).
3. Restore packages: `dotnet restore`.
4. Run the full suite (Chrome + Edge scenarios):
   ```
   dotnet test SauceDemoAutomation.sln
   ```
   The LightBDD report will be generated under `tests/TestLayer/bin/<Configuration>/<TargetFramework>/Reports`.


## Project highlights

- **CoreLayer**
  - `Configuration/AppSettings*.cs` – strongly typed access to `appsettings.json`.
  - `Drivers/*Factory.cs` – Abstract Factory producing Chrome/Edge instances and wrapping them with the logging decorator.
  - `Drivers/Decorators` – reusable WebDriver decorator base class plus the NLog-powered logging decorator.
  - `Logging` – `ILoggerFactory` + `NLogAdapter` implementing the Adapter pattern.
  - `Utilities/WaitExtensions.cs` – explicit wait helpers built around XPath usage only.

- **BusinessLayer**
  - `Pages/LoginPage.cs` & `Pages/DashboardPage.cs` – Fluent-style page objects that expose semantic actions/assertions.
  - `Services/LoginService.cs` – Encapsulates the UC flows so the BDD steps remain high-level.

- **TestLayer**
  - `Features/LoginFeature.cs` – LightBDD feature definitions covering UC-1..UC-3.
  - `Steps/LoginSteps.cs` – FluentAssertions-based Given/When/Then logic plus MSTest data provisioning.
  - `Hooks/LightBddIntegration.cs` – LightBDD → MSTest bootstrap and driver lifecycle hooks.
  - `NLog.config` – console + rolling file targets for local debugging.

## Test data and parameterization

- **Accepted users** are stored in `src/CoreLayer/appsettings.json` under `AcceptedUsers`.
- **Default password** is `secret_sauce`.
- Browsers are represented by enum `BrowserType` (`Chrome`, `Edge`).

Parameterization:

- UC-1 and UC-2:
  - run for both browsers (Chrome and Edge).
- UC-3:
  - run for each “positive” user × each browser.

## Task description

We test the login form for main use cases.

### UC-1: Login form with empty credentials

1. Type any text into **Username** and **Password** fields.  
2. Clear both fields.  
3. Click **Login** button.  
4. Check error message:  
   `Epic sadface: Username is required`.

### UC-2: Login form with username only

1. Type any accepted username into **Username** field.  
2. Type password into **Password** field.  
3. Clear **Password** field.  
4. Click **Login** button.  
5. Check error message:  
   `Epic sadface: Password is required`.

### UC-3: Login form with valid username & password

1. Take accepted usernames from the page:
   - `standard_user`  
   - `problem_user`  
   - `performance_glitch_user`  
   - `error_user`  
   - `visual_user`
2. Use password: `secret_sauce` for all users.  
3. Click **Login** button.  
4. Check that user is redirected to the dashboard and page title is:  
   `Swag Labs`.

### Extra Test case: Locked out user

1. Username: `locked_out_user`  
2. Password: `secret_sauce`  
3. Click **Login** button.  
4. Check error message:  
   `Epic sadface: Sorry, this user has been locked out.`

All tests are executed for two browsers: **Chrome** and **Edge**.

---