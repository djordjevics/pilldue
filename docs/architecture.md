# Architecture

## Product intent

Pilldue helps you track medications against a **monthly refill day**, package-based stock, and prescription validity — so you know what to buy before the next (or second) refill and when to renew the prescription.

**Audience:** personal tool only. Never multi-tenant. Account login is Cognito email and password. See [use-cases.md](use-cases.md) for v1 flows and [Account login](#account-login).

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

## Stack

| Topic | Choice |
|-------|--------|
| Delivery | Local WPF exe on Windows; .NET MAUI app on Android and iOS |
| UI | WPF (`Pilldue.UI.Desktop`) and .NET MAUI (`Pilldue.UI.MobileHost`) |
| Persistence | **SQLite via EF Core** (migrations for schema) |
| Config | File (UI language and theme) — not EF |
| .NET | .NET 10 (`net10.0`) |
| Solution | [Pilldue.slnx](../Pilldue.slnx) |

### Schema and data access

- Use **EF Core** + SQLite in `Pilldue.Data` for tables and repository implementations.
- Manage schema with **EF migrations**; apply on startup (or explicit migrate in tests with temp DB) via `PilldueDbBootstrap.MigrateAsync`.
- Do **not** use Dapper or hand-rolled ADO for v1.
- Config file stays a simple file store (JSON or similar), separate from EF.

**Default SQLite path (WPF):** `%UserProfile%/Pilldue/pilldue.db`, with `config.json` in the same folder (see `SqliteDatabasePaths`). The WPF host opens that location through `PilldueComposition.CreateDefaultSessionAsync`. On startup, if the profile folder has no database and `%LocalAppData%/Pilldue/pilldue.db` exists, that database and `config.json` are moved. Design-time `pilldue-design.db` stays out of the user folder. Tables: `medications`, `refill_events`, `skip_dose_events`, `missed_dose_events`.

**Mobile SQLite path:** `Pilldue.UI.MobileHost` does not use the Windows profile or LocalAppData folders. It calls `PilldueComposition.CreateSessionAsync` with `pilldue.db` and `config.json` under `FileSystem.Current.AppDataDirectory` on the device.

## Solution layout and dependencies

```
Pilldue.slnx
src/
  Pilldue.Business/    # domain, ports, pure logic, app services, shared UI catalogs
  Pilldue.Data/        # EF Core + SQLite (migrations) + config file + composition helpers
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

- Ports and entities live in **Business** (plus in-memory fakes for tests)
- English and Serbian Latin UI catalogs live in **Business** (`UiLocalizer`). Screen projects do not reference Spectre.Console
- **Data** implements ports with **EF Core + SQLite** (and config file for app settings) and exposes `PilldueComposition` for hosts
- **UI.Wpf** is the WPF screen library. It references Business only. Screens bind to view models, and each window code-behind only calls `InitializeComponent`. View models call `IPilldueApp` for list, add, edit, refill, remove, stock coverage, skip dose, missed dose, the refill calendar, and settings (language and theme). Dialogs and message boxes go through a UI interaction type in this project so view models do not reference `Window`. It does not reference Data, EF Core, SQLite, or SQL
- **UI.Desktop** is the Windows WPF composition root: opens the session with `PilldueComposition`, builds the main view model and the UI interaction type, and applies `UiLocalizer` and `WpfTheme`. It does not own screen logic
- **UI.Mobile** is the MAUI screen library for Android and iOS. It references Business only and receives `IPilldueApp`. It does not reference Data, EF Core, SQLite, or SQL
- **UI.MobileHost** is the Android and iOS composition root: opens the session with `PilldueComposition.CreateSessionAsync` (app data directory) and passes `IPilldueApp` into the MAUI screens. It does not call `CreateDefaultSessionAsync`

Shared planning formulas live in `RefillCalendarRules` (day clamp, packages-to-buy, inclusive last-covered rule, prescription end = start + duration months). Full query implementations are tracked in business issues C1–C9.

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
