# Pilldue functional specification (v1)

Authoritative summary of what Pilldue v1 delivers. Personal medication refill tracking only — not multi-tenant, not a reminder app.

Detailed flows: [use-cases.md](use-cases.md). Code layout: [architecture.md](architecture.md). Backend: [pilldue-backend](https://github.com/djordjevics/pilldue-backend).

## 1. Product scope

### In scope

- One Cognito account per person; medications partitioned by account in DynamoDB.
- Per-medication **refill day** = day-of-month of prescription start (clamped when invalid for a month).
- Package-based stock, prescribed package count, dose interval, prescription window (~6 months).
- **Planning:** stock vs next refill day; short-before-next-refill list; need-extra-packages for second refill.
- **Actions:** single refill (today), bulk refill (desktop), skip dose (stock up), missed dose (flag only), calendar through latest second refill.
- **UI:** English and Serbian Latin (`UiLocalizer`); Windows theme on desktop.
- **Clients:** Windows standalone desktop app; Android app (.NET MAUI).
- **Delivery:** path-filtered CI; version tags on `main` / `master` publish Windows package and signed Android APK to **GitHub Releases**; backend staging/prod via tagged releases.

### Out of scope

- Dose reminders / push notifications
- Pharmacy, doctor, or Rx number fields
- Local PIN unlock, PIN storage, backup key from PIN, or forgotten-PIN flow (Cognito password reset only)
- Local SQLite as the live store (transitional only until API client ships)
- iOS shipping and Play Store distribution

## 2. Medication model

| Field | Role |
|-------|------|
| Name | Display |
| Package size | Pills per package |
| Prescribed package count | Usual packages per refill |
| Daily dosage | Pills per dose |
| Dose interval (days) | `1` daily, `2` every other day, `7` weekly from prescription start |
| Current stock | Pills on hand |
| Prescription start | Start of validity; **refill day = start.Day** |
| Prescription duration | Default 6 months |

**Derived planning** (computed in backend, stored in DynamoDB, displayed in apps): next/second refill dates, calendar-accurate day gaps, last covered dose day, prescription end, pills short, packages to buy (`ceil(pillsShort / packageSize)`).

## 3. User flows

1. **Refill-day planning queries** — covers until next refill?; short list with pills short and packages; extra packages needed before second refill.
2. **Refill by packages** — user enters package count for today → `stock += N × packageSize` + history row.
3. **Bulk refill (desktop)** — multiple meds in one pass; counts default to prescribed count; `0` skips; only today; partial failure keeps successful rows.
4. **Calendar** — today through latest second refill; mark first stock-out day per stretch; assume usual packages at first restock before dose.
5. **Skip dose** — increase stock by dose amount (inventory correction).
6. **Missed dose** — record med + date for listing; **stock unchanged** (use skip dose to adjust inventory).
7. **Localization** — UI language `en` or `sr`; stored in local config file beside app data.

## 4. Account, auth, and data

- **Login:** Cognito email + password. No local PIN after sign-in; switching accounts on one device does not require a PIN.
- **Live store:** DynamoDB per account. Apps require network for target design.
- **API:** Lambda handlers (no VPC) in `djordjevics/pilldue-backend`; recalculate and persist planning on every medication write.
- **History:** medication change history in DynamoDB; operational logs in CloudWatch (no passwords/tokens/full med lists in logs).
- **Environments:** `sandbox`, `staging`, `prod` in one AWS account, region **`eu-north-1`**, resource names suffixed `-sandbox` / `-staging` / `-prod`.
- **Flags:** integration test user provisioned in sandbox and staging (not prod); log retention and PITR/deletion protection per environment (see backend README).
- **Multi-account on device:** choose account at startup; open another without PIN.

## 5. Two-repository architecture

| Repository | Responsibility |
|------------|----------------|
| `djordjevics/pilldue` | WPF + MAUI UI, API client, local config; no refill/planning rules at steady state |
| `djordjevics/pilldue-backend` | Cognito-backed API, DynamoDB, planning/refill rules, CloudFormation, backend CI |

Until the API client is complete, the app repo may still run against local SQLite for development; that path is not the live-store design.

## 6. Client applications

### Windows desktop (`Pilldue.UI.Desktop`)

- Standalone **self-contained** distribution for GitHub Releases.
- Full v1 flows including bulk refill and calendar.
- **Info/About:** app version and target environment (sandbox/staging/prod).

### Android (`Pilldue.UI.MobileHost`)

- Parity flows: list, CRUD, refill, skip/missed, calendar (no bulk-refill window required on mobile if not in UI scope — desktop owns bulk).
- Cognito sign-in and Lambda API same as desktop.
- **Info/About:** version and environment.
- **Testing:** free Android Studio AVD locally; CI uses KVM hardware-accelerated emulator where available.
- Release **signed APK** attached to GitHub Releases on version tag.

## 7. CI/CD and releases

- **Path-filtered workflows** in `pilldue`: Desktop, Android, and shared jobs run only when relevant paths change.
- **Backend CI** (`pilldue-backend`): validate CloudFormation, unit + integration tests; deploy `sandbox` on pushes to `master`.
- **Tag on `main` (`pilldue`):** build standalone Windows package + signed Android APK → GitHub Releases.
- **Tag on `master` (`pilldue-backend`):** controlled staging/prod stack + Lambda releases via GitHub OIDC.
- Failed build, test, or deploy fails the check.

## 8. Traceability

Implementation work is tracked on GitHub Project [PillDue](https://github.com/users/djordjevics/projects/3). Epics group backend API, AWS infrastructure, desktop, Android, documentation, and tag-triggered CI/releases.