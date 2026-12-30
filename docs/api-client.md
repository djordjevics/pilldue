# API client (sandbox / fake)

The `Pilldue.ApiClient` project calls the Lambda HTTP API. Until live AWS sandboxes are configured, use **fake** transport for local UI work.

## Environment variables

| Variable | Purpose |
|----------|---------|
| `PILLDUE_TARGET_ENVIRONMENT` | `sandbox`, `staging`, or `prod` (default `sandbox`). Shown on Info/About. |
| `PILLDUE_API_MODE` | `local` (default), `fake`, or `http`. `local` keeps the SQLite desktop path. `fake` / `http` enable the account picker and API-backed medication list. |
| `PILLDUE_API_BASE_URL` | Required when mode is `http` (sandbox/staging/prod API Gateway URL). |
| `PILLDUE_COGNITO_APP_CLIENT_ID` | Public Cognito app client id for the target environment (optional until sign-in is wired). |

Do not commit AWS access keys, refresh tokens, or user passwords.

## Fake transport

`FakePilldueMedicationApiClient` keeps medications in memory, partitioned by access token (account key). Use it from tests and from the account-picker flow while Cognito and live Lambda are unavailable.

## HTTP transport

`HttpPilldueMedicationApiClient` calls `GET /medications` with `Authorization: Bearer <access_token>`. Network and HTTP failures surface `PilldueApiException` with `UiLocalizer` keys under `Api.Error.*` so the UI can show a localized message instead of crashing.

Backend contract and routes live in `djordjevics/pilldue-backend` (not in this repository).