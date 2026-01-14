How to run the Automation E2E tests locally (Windows)
--------------------------------------------------

Prerequisites
- .NET 5 SDK installed (matching project target net5.0).
- Git (optional) and internet access to download Playwright browsers.

Setup (one-time)
- From the repository root open a command prompt and restore packages:

```powershell
cd AutomationE2E/Automation.EbayTests
dotnet restore
```

- Install the Playwright CLI (if not installed) and fetch browser binaries:

```powershell
dotnet tool install --global Microsoft.Playwright.CLI
playwright install
```

Notes: If you prefer Node tooling you can run `npx playwright install` instead.

Configuration
- Test data like `baseUrl`, `username`, `password`, `query` and `topK` are currently set in `Tests.cs`. Update them there or refactor to read from a config or environment variables.
- The `settings.runsettings` file contains Playwright-specific options (browser, timeouts, headless). Adjust it as needed.

Run tests
- From the solution or test project folder run:

```powershell
dotnet test Automation.EbayTests.csproj --logger:trx
```

- To run from the solution root:

```powershell
cd ..\..\
dotnet test AutomationE2E.sln
```

Troubleshooting & tips
- If browsers fail to launch, re-run `playwright install`.
- To run tests with a visible browser (headed), set the `Headless` option to `False` in `settings.runsettings` or configure launch options in code.
- For CI, ensure `playwright install --with-deps` or appropriate installation step is added to the pipeline.

Contact / Next steps
- Consider moving credentials and other test inputs out of `Tests.cs` into a secure config (environment variables, secrets manager, or `runsettings`).
