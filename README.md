# NovaDeck

A Blazor Server app (.NET 8) with a `NovaDeck.Core` library and an
xUnit test project.

- `src/NovaDeck.Core` — models and services (library data backed by
  `App_Data/library.json`, no database)
- `src/NovaDeck.Web` — the Blazor Server app
- `tests/NovaDeck.Core.Tests` — xUnit tests for `NovaDeck.Core`

## Prerequisites

- .NET 8 SDK. Check what's installed:
  ```
  dotnet --list-sdks
  ```
  If it's missing, install it:
  ```
  winget install Microsoft.DotNet.SDK.8
  ```

## Run the app locally

From the repo root:

```
dotnet run --project src/NovaDeck.Web/NovaDeck.Web.csproj --urls "http://localhost:5299"
```

Then open <http://localhost:5299> in a browser.

The app has no database or external secrets — it reads/writes
`src/NovaDeck.Web/App_Data/library.json` directly, so it runs as-is
with no extra configuration.

## Run the tests

```
dotnet test tests/NovaDeck.Core.Tests/NovaDeck.Core.Tests.csproj
```

## Build

```
dotnet build --configuration Release
```

## CI/CD pipeline

See [DEPLOYMENT.md](DEPLOYMENT.md) for the Azure DevOps build pipeline
setup (self-hosted agent, variable group, triggers, branch policies).


By Yours Truly, ChikweX