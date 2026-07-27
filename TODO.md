# TODO


## In Progress: Settings Configuration

**Goal:** Create a single `SettingsManager` module that reads and writes `settings.json`. It is the **only** component responsible for configuration I/O. All calculator modules consume the unified `Settings` record it produces.

### Architecture Decision (FINAL)

**One `SettingsManager` module. One `SettingsValidator` module producing `Settings`. No alternatives.**

The existing two config types (`ForfettarioConfig` in `ForfettarioCalculator.fs`, `RalConfig`/`FullConfig` in `RalCalculator.fs`) will be **replaced** by a single unified `Settings`. Calculator modules will consume `Settings` directly (or a derived `FullConfig`).

### What Goes in settings.json vs. What Is Derived

**User-provided fields (persisted in `settings.json`):**

| JSON key (camelCase) | F# field (PascalCase) | Type | Default | Constraint |
|---|---|---|---|---|
| `yearsOfPartitaIva` | `YearsOfPartitaIva` | `int` | `1` | `≥ 0` |
| `previousYearFatturato` | `PreviousYearFatturato` | `decimal` | `0m` | `≥ 0m` |
| `workingDaysPerMonth` | `WorkingDaysPerMonth` | `float` | `22.0` | `> 0.0` |
| `holidayAccrualPerMonth` | `HolidayAccrualPerMonth` | `float` | `2.5` | `≥ 0.0` |
| `annualGeneralCostsEur` | `AnnualGeneralCosts` | `decimal` | `0m` | `≥ 0m` |
| `atecoCode` | `AtecoCode` | `string` | `"62.01"` | must exist in ATECO lookup |

**Derived fields (NOT in settings.json — computed at runtime):**

| Field | Source | Current logic |
|---|---|---|
| `CoefficienteRedditivita` | ATECO code lookup | `62.01` → `0.67m` (see `ATECO.md` for full table) |
| `AliquotaINPS` | Fixed for now | `0.26m` (INPS Gestione Separata) |
| `AliquotaSostitutive` | `YearsOfPartitaIva` | `≤ 5` → `0.05m`, `> 5` → `0.15m` |

### settings.json Example

```json
{
  "yearsOfPartitaIva": 4,
  "previousYearFatturato": 75000,
  "workingDaysPerMonth": 22.0,
  "holidayAccrualPerMonth": 2.5,
  "annualGeneralCostsEur": 3000,
  "atecoCode": "62.01"
}
```

### File Location Resolution (in SettingsManager, NOT in schema)

Priority order (first match wins):
1. Explicit path argument passed to `Load(?)`
2. `PARTITAIVA_SETTINGS_FILE` environment variable
3. `settings.json` next to the executable (`AppContext.BaseDirectory`)
4. If none found → return `defaultSettings` (no file created)

### Steps

#### Step 1 — Create `Settings` type & validator ✅ DONE
- [x] Created `code/src/PartitaIva.Core/Settings.fs`
- [x] Defined `Settings` record with 6 user-provided fields
- [x] Defined `defaultSettings`, `validate`, and rate helpers (`resolveCoefficient`, etc.)
- [x] Moved rate resolution helpers out of RalCalculator into `SettingsValidator` module
- [x] Removed duplicate `FullConfig`; kept only in RalCalculator.fs
- [x] Clean up PartitaIva.Core.fsproj (remove explicit `<Compile Include="...">` duplicates)

#### Step 2 — Create `SettingsManager` module ✅ DONE
- [x] Create new file: `code/src/PartitaIva.Core/SettingsManager.fs`
- [x] Implement `Load : path:string option -> Settings`:
  - Resolve file path using the 4-step priority order above
  - If file exists: deserialize with `System.Text.Json` (`JsonNamingPolicy.CamelCase`, case-insensitive)
  - If file missing or invalid: return `defaultSettings` (log warning to stderr)
  - Run `validate` on the result; if validation fails, return `defaultSettings` and log errors to stderr
- [x] Implement `Save : config:Settings * path:string option -> unit`
- [x] Added to wildcard compile list

#### Step 3 — Refactor calculator modules to use `Settings`
- [ ] In `ForfettarioCalculator.fs`:
  - Remove `ForfettarioConfig` type and `defaultConfig` value
  - Change `generateReport` signature to accept `Settings`
  - Use `SettingsValidator.resolveCoefficient` etc.
- [ ] In `RalCalculator.fs`:
  - Remove `RalConfig` type (keep `FullConfig` wrapping `Settings` + derived rates)

  - Update `computeRal` to read fields from `Settings.User`
  - Replace `createDefaultConfig` with `SettingsValidator.defaultSettings`
  - Move rate helpers into `SettingsValidator` module

#### Step 4 — Wire `Program.fs` to use `SettingsManager`
- [ ] Replace `let config = defaultConfig` with `let config = SettingsManager.Load()`
- [ ] Pass `settings` directly to `generateReport`
- [ ] Ensure `dotnet build` succeeds
- [ ] Ensure `dotnet run` works end-to-end

#### Step 5 — Update existing tests
- [ ] In `RalCalculatorTests.fs`: replace old config types with `SettingsValidator.defaultSettings`
- [ ] In `ForfettarioCalculatorTests.fs`: replace `defaultConfig` with `SettingsValidator.defaultSettings`
- [ ] Ensure all existing tests still pass (`dotnet test`)

#### Step 6 — Add `SettingsManager` tests
- [ ] Create `code/tests/PartitaIva.Tests/SettingsManagerTests.fs`
- [ ] Test: `Load()` with no file → returns `defaultSettings`
- [ ] Test: `Load(path)` with valid JSON → returns parsed config
- [ ] Test: `Load(path)` with invalid JSON → returns `defaultSettings`
- [ ] Test: `Load(path)` with constraint violation (e.g. negative years) → returns `defaultSettings`
- [ ] Test: `Save(config, path)` then `Load(path)` → round-trip equality
- [ ] Test: `validate` returns errors for each constraint
- [ ] Test: `SettingsValidator.resolve*` derive correct rates for years ≤ 5 and > 5
- [ ] Add `SettingsManagerTests.fs` to `PartitaIva.Tests.fsproj`

#### Step 7 — Documentation
- [ ] Add a "Configuration" section to `README.md` explaining `settings.json` location, fields, and example
- [ ] Add a sample `settings.json` file to `code/src/PartitaIva.Console/` (copied to output on build)

### Notes

| Topic | Details |
|---|---|
| JSON serializer | `System.Text.Json` — ships with .NET 10, zero external dependencies |
| JSON options | `JsonSerializerOptions(PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, PropertyNameCaseInsensitive = true)` |
| Env var | `PARTITAIVA_SETTINGS_FILE` — absolute or relative path to settings.json |
| ATECO lookup | Map from ATECO code string → coefficient decimal. Seed with `62.01 → 0.67m`. See `ATECO.md` for full table. |
| `desiredRalEur` | NOT a setting — it's a runtime input mode (`OfTargetRal`/`OfDailyNet`) |
| `settingsFile` | NOT in schema — path resolution is a `SettingsManager` concern |
| Existing tests | 14 tests in `RalCalculatorTests.fs`, 4 in `ForfettarioCalculatorTests.fs` — all must pass after refactor |
| Build commands | `cd code && dotnet build` / `dotnet test` / `dotnet run --project src/PartitaIva.Console` |
| Related backlog | CLI Enhancement will call `SettingsManager.Load()` then override individual fields from CLI flags |

---


## Backlog

### Backward Calculator Convergence Analysis
- [x] Add convergence analysis notes to backlog (epsilon exit strategy documented)
- [ ] Fix binary search termination condition in `OfDailyNet`
  - Current issue: `(lo + hi) / 2m` stalls when `hi - lo < 2` due to decimal truncation
  - Fix: add epsilon exit (`hi - lo < 0.01m`) alongside max-iteration guard
  - Also: replace fixed €1M upper bound with dynamic heuristic based on target net
  - Add round-trip precision tests: `res.AnnualNet / 365 ≈ dailyNet` within ε |  

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values


## Done

1. Creation of project
2. Setup tests infrastructure
3. Rewrote Core engine
4. RAL Calculator implementation
