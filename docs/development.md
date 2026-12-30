# Development

## Working with Cursor

This repository is set up for AI-assisted development in Cursor.

- **SDLC** — [AGENTS.md](../AGENTS.md) is the agent entry point: issue first, board moves, worktree or cloud branch, `@create-pr`, `@review-pr`.
- **Rules** — `.cursor/rules/` holds persistent project guidance. `project-context.mdc` always applies. The index is `implementation-rules-index.mdc`.
- **Skills** — `.cursor/skills/` holds task skills: `github-ticket-flow` and `review-pr` (`@review-pr`).

See [.cursor/skills/README.md](../.cursor/skills/README.md) for how to add skills.

## Documentation

When structure or decisions change, update the relevant files under `docs/` and keep links in the root [README](../README.md) accurate.

## Git workflow

- Branch from `main` using the issue id as prefix: `3-sqlite-bootstrap`, `11-shortfall-query`. No `feature/` prefix.
- Open a PR into `main` (do not push commits directly to `main`).
- Prefer one issue per PR when practical. One issue uses one sibling worktree (local), one branch, and one pull request.
- Track that work on GitHub Issues and one Project (PillDue). Status is Backlog, Ready, In Progress, In Review, Done. **In Review** is already on the board. See `.cursor/rules/issue-tracking.mdc` and [AGENTS.md](../AGENTS.md).
- Starting implementation moves the card to In Progress. `@create-pr` opens the pull request and moves the card to In Review. Closing the issue or merging the finishing pull request moves the card to Done.
- Cloud agents work on their own VM and branch. They still need an issue id, still move the board, and still open a PR. They do not use the local `PillDue-<id>` worktree path.

## Parallel agents

- Prefer **cheaper/faster** models for pure helpers, thin UI, config, and well-scoped CRUD.
- Prefer **stronger** models for EF migrations, facade/cross-layer work, and hard rebases.
- If a cheap agent fails twice on the same issue, retry with a stronger model.
- Details: `.cursor/rules/project-context.mdc` (Parallel agents). One issue per worktree: `.cursor/rules/ticket-worktree.mdc`.

## Layering

DIP: **UI.Wpf → Business**, **UI.Mobile → Business**, **Data → Business**. `Pilldue.UI.Desktop` references Data to compose the app, builds the main view model, and passes `IPilldueApp` into `Pilldue.UI.Wpf`. `Pilldue.UI.MobileHost` references Data to compose the app and passes `IPilldueApp` into `Pilldue.UI.Mobile`. Persistence stays inside Data. Screen projects do not reference Data. Window code-behind only calls `InitializeComponent`.

**SQLite access:** EF Core only (migrations for schema). No Dapper/ADO in v1. Config file I/O is separate from EF.

WPF DB path: `%UserProfile%/Pilldue/pilldue.db`, with `config.json` beside it (`SqliteDatabasePaths`). The WPF host reaches it through `PilldueComposition.CreateDefaultSessionAsync`. Apply schema with `PilldueDbBootstrap.MigrateAsync` on startup. A database left at `%LocalAppData%/Pilldue/pilldue.db` is moved on that WPF startup when the profile folder has none.

The MAUI host does not use those Windows folders. It calls `CreateSessionAsync` with `pilldue.db` and `config.json` under the device app data directory.

In-memory port implementations live in Business for tests and early UI composition.

## Tests

| Project | Role |
|---------|------|
| `tests/Pilldue.Data.Tests` | Unit tests for SQLite / persistence |
| `tests/Pilldue.Business.Tests` | Unit tests for domain / application services, including the WPF project boundary |
| `tests/Pilldue.UI.Wpf.Tests` | View-model behavior for the WPF screens. Does not open a window |
| `tests/Pilldue.IntegrationTests` | Multi-step scenarios (actions → assert results), no UI |

```bash
dotnet test Pilldue.slnx
```

`dotnet test Pilldue.slnx` builds the MAUI projects too, so it needs the .NET MAUI workload. Business tests do not open SQLite and do not need that workload:

```bash
dotnet test tests/Pilldue.Business.Tests
```

Integration tests drive Business (+ Data) like a scripted session: add med, skip dose, log refill, then assert stock / refill-by / history. They do not open the WPF window.

Pending feature tests use `[Fact(Skip = "...")]` until implemented so CI stays green.

## UI strings (i18n)

User-facing copy for the WPF and MAUI screens lives in `src/Pilldue.Business/Localization/UiLocalizer.cs` (English + Serbian Latin catalogs).

1. Add the same key to **both** `English` and `Serbian` dictionaries.
2. Call `UiLocalizer.Get("Your.Key")` / `Format(...)` from UI screens (never hardcode English in menus/prompts).
3. Language is stored as `AppConfig.UiLanguage` (`en` / `sr`, empty = detect OS) and theme as `AppConfig.UiTheme` (`light` / `dark` / `system`, default `system`) in `config.json`. The WPF host keeps that file in `%UserProfile%/Pilldue/`. The MAUI host keeps it in the device app data directory. The WPF settings view model saves both through `SaveConfigAsync` and applies `UiLocalizer` and `WpfTheme` immediately. Cancel leaves them unchanged. Captions on the already open main window are observable properties so a saved language change updates them.

`tests/Pilldue.Business.Tests` asserts every English key exists in Serbian.

## Build and run

```bash
dotnet build Pilldue.slnx
dotnet run --project src/Pilldue.UI.Desktop
```

The solution includes `Pilldue.UI.Mobile` and `Pilldue.UI.MobileHost` (`net10.0-android` and `net10.0-ios`). Building those projects needs the .NET MAUI workload. The WPF host still builds on its own:

```bash
dotnet build src/Pilldue.UI.Desktop
dotnet build src/Pilldue.UI.MobileHost -f net10.0-android
dotnet build src/Pilldue.UI.MobileHost -f net10.0-ios
```

Publish a small exe when ready to distribute:

```bash
dotnet publish src/Pilldue.UI.Desktop -c Release -o ./publish
```

## Info/About and target environment

Desktop (**About** on the main window) and Android (**O aplikaciji** / **About** on the startup page) show the product name, build version (from the host assembly / MAUI version metadata), platform, and active target environment (`sandbox`, `staging`, or `prod`).

Set the environment at process start with `PILLDUE_TARGET_ENVIRONMENT`. When unset, the app uses `sandbox`. Unknown values also fall back to `sandbox`.

API client mode and sandbox HTTP settings: [api-client.md](api-client.md).

## Android emulator (Android Studio AVD)

To run the MAUI Android host on an emulator locally:

1. Install [Android Studio](https://developer.android.com/studio) with the SDK and **Android Virtual Device** manager.
2. Create a device (**Pixel 6**, **API 34**, **x86_64** image is a good default).
3. Start the AVD from Device Manager, then build and deploy:

```bash
dotnet build src/Pilldue.UI.MobileHost -f net10.0-android -t:Run
```

If `adb devices` lists the emulator, MAUI deploys to it. CI uses the same API level in `.github/workflows/ci-android.yml` when building on Windows runners.

## Continuous integration and releases

GitHub Actions workflows are path-filtered so unrelated changes do not rebuild every target:

| Workflow | Triggers when |
|----------|---------------|
| `ci-desktop.yml` | Desktop, WPF, Business, Data, tests, or desktop workflow paths change |
| `ci-android.yml` | Mobile, MobileHost, Business, Data, core unit tests, or Android workflow paths change |
| `release.yml` | A `v*` tag is pushed and the tagged commit is on `main` |

Pushing a `v*` tag on `main` creates a GitHub Release with a self-contained Windows `win-x64` zip and an Android APK. Version metadata comes from the tag (for example `v1.2.3` → `1.2.3`).

### Android release signing (optional secrets)

For production APK signing in `release.yml`, configure these repository secrets (do not commit keystore files):

| Secret | Purpose |
|--------|---------|
| `ANDROID_KEYSTORE_BASE64` | Base64-encoded release `.jks` or `.keystore` |
| `ANDROID_KEYSTORE_PASSWORD` | Keystore password |
| `ANDROID_KEY_ALIAS` | Key alias |
| `ANDROID_KEY_PASSWORD` | Key password |

When all four are set, the release workflow decodes the keystore to the runner temp directory and passes signing properties to `dotnet publish`. When they are missing, the APK is still built and attached to the release but signed with the default debug keystore (smoke testing only). The workflow does not generate an ephemeral keystore in either case.
