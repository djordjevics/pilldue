# Pilldue v1 use cases

Personal refill tracker. No dose reminders, no pharmacy contact fields.

## Account login

Cognito email and password are the account login. There is no local PIN.

- A local PIN is not required after Cognito sign-in.
- There is no local PIN unlock, PIN storage, backup key from a PIN, or forgotten-PIN flow.
- Forgotten-password behavior is Cognito password reset.
- Opening another account on the same device does not ask for a PIN.
- First-start flow: sign in or create a Cognito account with email and password.

This records the login decision. Login screens are not implemented in this slice.

## Config

| Key | Default | Storage |
|-----|---------|---------|
| UI language | OS culture when unset; `en` or `sr` when chosen | Config file next to the database |
| UI theme | System (Windows app theme). Light and Dark stay fixed until changed | Same config file |

## Medication definition

| Field | Meaning |
|-------|---------|
| Name | Display name |
| Package size | Pills per package (e.g. 12, 28, 30, 60) |
| Prescribed package count | Usual packages obtained each refill |
| Daily dosage | Pills per dose |
| Dose interval (days) | `1` daily, `2` every other day, `7` weekly counted from prescription start (not a weekday) |
| Current stock | Pills on hand |
| Prescription start | Start of current prescription validity; **day-of-month is this med’s refill day** |
| Prescription duration | Default **6 months** (or explicit end date) |

**Effective refill day** = `PrescriptionStartDate.Day` (clamped per month when that day is invalid).

**Edge case:** if day-of-month is invalid for a month (e.g. 31), clamp to last day of that month.

## Flow 1 — Refill-day planning queries

Using each med’s effective refill day and current stock.

**Calendar months matter.** Days until the next refill day are the real calendar span between consecutive refill-day dates (28–31), not a fixed “30 days.”

Example: refill day = 6th, stock = 28 pills, daily dosage = 1. From 6 May → 6 June is **31** days → stock covers 28 days → **3 pills short**. If `packageSize` = 28, packages needed for that gap is `ceil(31 / 28) = 2` (or `ceil(3 / 28) = 1` extra on top of one usual package) → **suggest buying 2 packages**.

Queries:

1. **Covers until next refill?** — Does stock last until the next occurrence of that day-of-month (using actual day count)?
2. **Short before next refill** — List meds whose stock runs out *before* the next refill day; include **pills short** and **packages to buy** (`ceil(pillsShort / packageSize)`, minimum packages to close the gap).
3. **Need extra for second refill** — List meds where `prescribedPackageCount` packages are not enough for stock to last until the *second* upcoming refill day (user should buy more than usual). Same calendar-accurate day counts.

## Flow 2 — Refill by packages

User logs a refill with **N packages** (recorded as **today**) →  
`currentStock += N × packageSize`.

Record a refill history entry (today’s date, med, package count).

**Several medications in one pass** (desktop). This is separate from the one-medication refill. The window lists medications and shows a package count for each, starting at the prescribed package count, or 1 when that count is 0. Set a count to 0 to leave that medication out. Confirming records **today** for each medication whose count is at least 1: stock increases by count × package size, and one refill history row is stored. A count below 0 is rejected and nothing in that pass is written. Confirming when every count is 0 writes nothing. Cancel writes nothing. Each included medication is its own refill. If a later refill fails, refills already saved in that pass stay saved. The window says how many were saved and sets those counts to 0, so confirming again does not refill them a second time. There is no date other than today.

## Flow 3 — Calendar

From **today** through the **latest second refill** among medications:

- A month calendar with **stock-out days marked** (only the **first** day of each stretch without enough stock)
- Simulation **assumes the usual prescribed packages are obtained at the first refill** before that day’s dose
- Notes list medications that run out in the window; table shows first/second refill, stock-out days, prescription end

## Flow 4 — Skipped dose

User flags a skipped/missed dose → increase stock by the dose amount (typically one day of `dailyDosage`) so last covered day moves later. Inventory correction only — not a reminder system.

## Flow 5 — Missed dose flag

User records that a dose was **missed** (medication + date) so it can be listed later. **Stock does not change.** Use Flow 4 (skip dose) when inventory should go back up.

## Derived values (Business)

- Next refill date / second refill date from “today” + day-of-month rule (clamp invalid days to month end)
- **Days in gap** = calendar days from one refill date to the next (month length sensitive)
- **Last covered date (inclusive):** consume dosage only on dose days (`DoseIntervalDays` from prescription start); last covered is the date of the `floor(stock / dosage)`-th dose from as-of. Locked in `RefillCalendarRules`.
- **Prescription end:** `PrescriptionStartDate.AddMonths(PrescriptionDurationMonths)` (default 6); locked in `RefillCalendarRules`
- **Pills short** / **packages to buy** = `ceil(pillsShort / packageSize)` for flow 1 shortfalls (see 31-day / 28-pill example above)

## Out of scope (v1)

- Dose reminders / push notifications
- Pharmacy / doctor / Rx number fields
- Local PIN unlock, PIN storage, a backup key from a PIN, or a forgotten-PIN flow
- Cloud hosting as a replacement for Cognito account login
