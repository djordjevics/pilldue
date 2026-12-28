# Architecture

## Product intent

Pilldue helps you track medications against a **monthly refill day**, package-based stock, and prescription validity — so you know what to buy before the next (or second) refill and when to renew the prescription.

**Audience:** personal tool only. Never multi-tenant. Account login is Cognito email and password. The live store is DynamoDB. See [use-cases.md](use-cases.md) for flows, [Account login](#account-login), and [Live store and planning](#live-store-and-planning).

## v1 scope

### In

- Per-med refill day = prescription start day-of-month (no global default refill day)
- Med definition: package size, prescribed package count, pills per dose, dose interval (days), stock, prescription window (~6 months)
- Queries: stock vs next refill day; short list; need-extra-packages for second refill day
- Refill by package count (logged as today); skip-dose stock bump; calendar (today → latest second refill; red stock-outs; assume first restock)

### Out

- Pharmacy / Rx numbers / doctor contacts
- Dose reminders / push
- Multi-user sharing of one medication list
- Local PIN unlock, PIN storage, a backup key derived from a PIN, or a forgotten-PIN flow

## Account login

Cognito email and password are the account login. There is no local PIN.

- A local PIN is not required after Cognito sign-in.
- There is no local PIN unlock, PIN storage, backup key from a PIN, or forgotten-PIN flow.
- Forgotten-password behavior is Cognito password reset.
- Opening another account on the same device does not ask for a PIN.
- First-start flow: sign in or create a Cognito account with email and password.

This records the login decision. Login screens are not implemented in this slice.

## Live store and planning

The apps require the network. DynamoDB is the live store, partitioned by account. Local SQLite is not the live store.

- `djordjevics/pilldue` is display and API-client code.
- The backend is a separate repository: `djordjevics/pilldue-backend`.
- Refill, stock, skip-dose, missed-dose, and planning rules live in `djordjevics/pilldue-backend`.
- Lambda recalculates and saves the planning dates on write.
- The apps display those dates and `end_date - current_date`.
- CloudWatch holds operational logs. DynamoDB holds change history.
- Lambda is not in a VPC.
- Sandbox, staging, and prod share one AWS account. Resource names use the `sandbox`, `staging`, and `prod` postfixes.
- Sandbox keeps 7 days of all logs. Staging keeps 14 days of detailed request traces and errors. Prod keeps 14 days of basic request outcomes and errors.

This records the live-store and planning decision. The API and the app client are not implemented in this slice. Until that client lands, the code still in this repository can run against local SQLite.

## Stack

| Topic | Choice |
|-------|--------|
| Delivery | WPF app on Windows; .NET MAUI app on Android |
| UI | WPF (`Pilldue.UI.Desktop`) and .NET MAUI (`Pilldue.UI.MobileHost`) |
| Live store | **DynamoDB**, partitioned by account |
| API | Lambda handlers in `djordjevics/pilldue-backend`, not in a VPC |
| App config | Local file for UI language (and Windows theme) |
| .NET | .NET 10 (`net10.0`) |
| Solution | [Pilldue.slnx](../Pilldue.slnx) |

### Current local code path

Until the API client lands, this repository still contains EF Core + SQLite in `Pilldue.Data` for the current local app. That path is not the live store in the chosen design. Config stays a simple file store (JSON or similar).

**Default SQLite path (WPF, current local code):** `%UserProfile%/Pilldue/pilldue.db`, with `config.json` in the same folder (see `SqliteDatabasePaths`). The WPF host opens that location through `PilldueComposition.CreateDefaultSessionAsync`. On startup, if the profile folder has no database and `%LocalAppData%/Pilldue/pilldue.db` exists, that database and `config.json` are moved. Design-time `pilldue-design.db` stays out of the user folder.

**Mobile SQLite path (current local code):** `Pilldue.UI.MobileHost` does not use the Windows profile or LocalAppData folders. It calls `PilldueComposition.CreateSessionAsync` with `pilldue.db` and `config.json` under `FileSystem.Current.AppDataDirectory` on the device.

## Solution layout and dependencies

```
Pilldue.slnx
src/
  Pilldue.Business/    # UI catalogs and current local app services; planning rules move to the backend
  Pilldue.Data/        # current local SQLite path + config file + composition helpers
  Pilldue.UI.Wpf/         # WPF screens (Business only)
  Pilldue.UI.Desktop/     # WPF host / composition root (Windows-only)
  Pilldue.UI.Mobile/      # MAUI screens (Business only; Android and iOS)
  Pilldue.UI.MobileHost/  # MAUI host / composition root (Android and iOS)
```

Target dependency direction:

```mermaid
flowchart TB
  Desktop[Pilldue.UI.Desktop] --> Data[Pilldue.Data]
  Desktop --> Wpf[Pilldue.UI.Wpf]
  Desktop --> Business[Pilldue.Business]
  MobileHost[Pilldue.UI.MobileHost] --> Data
  MobileHost --> Mobile[Pilldue.UI.Mobile]
  MobileHost --> Business
  Wpf --> Business
  Mobile --> Business
  Data --> Business
```

- English and Serbian Latin UI catalogs live in **Business** (`UiLocalizer`). Screen projects do not reference Spectre.Console
- Display and API-client code stays in this repository. Refill and planning rules live in `djordjevics/pilldue-backend`
- **Data** currently implements the local SQLite path and config file for the code still in this repository
- **UI.Wpf** is the WPF screen library. It references Business only. Screens bind to view models, and each window code-behind only calls `InitializeComponent`. View models call `IPilldueApp` for list, add, edit, refill, remove, stock coverage, skip dose, missed dose, the refill calendar, and settings (language and theme). Dialogs and message boxes go through a UI interaction type in this project so view models do not reference `Window`. It does not reference Data, EF Core, SQLite, or SQL
- **UI.Desktop** is the Windows WPF composition root: opens the session with `PilldueComposition`, builds the main view model and the UI interaction type, and applies `UiLocalizer` and `WpfTheme`. It does not own screen logic
- **UI.Mobile** is the MAUI screen library for Android and iOS. It references Business only and receives `IPilldueApp`. It does not reference Data, EF Core, SQLite, or SQL
- **UI.MobileHost** is the Android and iOS composition root: opens the session with `PilldueComposition.CreateSessionAsync` (app data directory) and passes `IPilldueApp` into the MAUI screens. It does not call `CreateDefaultSessionAsync`

Planning formulas belong in the backend repository. The apps display saved planning dates and compute `end_date - current_date`.

## Tests

```
tests/
  Pilldue.Data.Tests/
  Pilldue.Business.Tests/
  Pilldue.UI.Wpf.Tests/       # view-model behavior; does not open a window
  Pilldue.IntegrationTests/   # multi-step actions → assert; no UI
```

## Docs

- [Use cases](use-cases.md)
- [Getting started](getting-started.md)
- [Development](development.md)
- [Improvements](improvements.md)
