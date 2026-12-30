# pilldue

This repository is the Pilldue apps: the Windows desktop app and the Android app. It is not the backend.

The apps display API data. They do not own refill or planning rules. Those rules and the API live in [djordjevics/pilldue-backend](https://github.com/djordjevics/pilldue-backend).

## Status

The code in this repository is still the local SQLite app until the API client work lands.

**.NET 10** + **WPF and .NET MAUI (Android and iOS)** + **EF Core / SQLite**. Layers: **Data / Business / WPF / MAUI**. WPF database: `%UserProfile%/Pilldue/pilldue.db`. The MAUI host stores `pilldue.db` in the device app data directory.

**v1:** monthly refill day from prescription start, package-based stock, prescription end ~6 months, skip-dose stock bump, calendar. See [use cases](docs/use-cases.md).

The current UI is the WPF desktop app and the .NET MAUI app. Account login is Cognito email and password. See [architecture](docs/architecture.md).

## Build and run

These steps match the code that is still in this repository:

```bash
dotnet test Pilldue.slnx
dotnet run --project src/Pilldue.UI.Desktop
```

Docs: [Functional spec](docs/functional-spec.md) · [Use cases](docs/use-cases.md) · [Architecture](docs/architecture.md) · [Getting started](docs/getting-started.md) · [Development](docs/development.md) · [Agents](AGENTS.md) · [Improvements](docs/improvements.md) · [todo.md](todo.md)

Backend: [https://github.com/djordjevics/pilldue-backend](https://github.com/djordjevics/pilldue-backend)
