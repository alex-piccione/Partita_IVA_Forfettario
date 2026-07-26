# TODO


## In Progress: Settings Configuration

**Goal:** Create a single `SettingsManager` module that reads and writes `settings.json`. It is the **only** component responsible for configuration I/O. All calculator modules consume the unified `SettingsConfig` record it produces.

### Architecture Decision (FINAL)

**One `SettingsManager` module. One `SettingsConfig` record. No alternatives.**

The existing two config types (`ForfettarioConfig` in `ForfettarioCalculator.fs`, `RalConfig`/`FullConfig` in `RalCalculator.fs`) will be **replaced** by a single unified `SettingsConfig`. The calculator modules will be refactored to accept `SettingsConfig` directly (or a derived `FullConfig` built from it).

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

#### Step 1 — Create `SettingsConfig` record
- [ ] Create new file: `code/src/PartitaIva.Core/SettingsConfig.fs`
- [ ] Define `SettingsConfig` record with the 6 user-provided fields listed above
- [ ] Define `defaultSettings : SettingsConfig` with the default values listed above
- [ ] Define `validate : SettingsConfig -> Result<SettingsConfig, string list>`:
  - `YearsOfPartitaIva >= 0` — error: "Years must be >= 0"
  - `PreviousYearFatturato >= 0m` — error: "Fatturato must be >= 0"
  - `WorkingDaysPerMonth > 0.0` — error: "Working days must be > 0"
  - `HolidayAccrualPerMonth >= 0.0` — error: "Holiday accrual must be >= 0"
  - `AnnualGeneralCosts >= 0m` — error: "Costs must be >= 0"
  - `AtecoCode` must be a known code (check against ATECO lookup) — error: "Unknown ATECO code"
- [ ] Define `toFullConfig : SettingsConfig -> FullConfig` that derives `CoefficienteRedditivita`, `AliquotaINPS`, `AliquotaSostitutive` from the user fields
- [ ] Add `SettingsConfig.fs` to `PartitaIva.Core.fsproj` compilation list (before `RalCalculator.fs` and `ForfettarioCalculator.fs`)

#### Step 2 — Create `SettingsManager` module
- [ ] Create new file: `code/src/PartitaIva.Core/SettingsManager.fs`
- [ ] Implement `Load : ?path:string -> SettingsConfig`:
  - Resolve file path using the 4-step priority order above
  - If file exists: deserialize with `System.Text.Json` (`JsonNamingPolicy.CamelCase`, case-insensitive)
  - If file missing or invalid: return `defaultSettings` (log warning to stderr)
  - Run `validate` on the result; if validation fails, return `defaultSettings` and log errors to stderr
- [ ] Implement `Save : SettingsConfig * ?path:string -> unit`:
  - Resolve file path (same priority, but if no path found, use `AppContext.BaseDirectory/settings.json`)
  - Serialize with `System.Text.Json` (`WriteIndented = true`, `JsonNamingPolicy.CamelCase`)
  - Write to disk
- [ ] Add `SettingsManager.fs` to `PartitaIva.Core.fsproj` compilation list (after `SettingsConfig.fs`)

#### Step 3 — Refactor calculator modules to use `SettingsConfig`
- [ ] In `ForfettarioCalculator.fs`:
  - Remove `ForfettarioConfig` type and `defaultConfig` value
  - Change `generateReport` signature to accept `SettingsConfig` (or `FullConfig`)
  - Use `SettingsConfig.toFullConfig` to get derived rates internally
- [ ] In `RalCalculator.fs`:
  - Remove `RalConfig` type (keep `FullConfig` — it wraps `SettingsConfig` + derived rates)
  - Change `FullConfig` to: `{ User: SettingsConfig; CoefficienteRedditivita: decimal; AliquotaINPS: decimal; AliquotaSostitutive: decimal }`
  - Update `computeRal` and all functions that referenced `RalConfig` fields to use `SettingsConfig` fields
  - Remove `createDefaultConfig` (replaced by `SettingsConfig.defaultSettings`)
  - Keep `resolveSubstituteTaxRate` and `resolveInpsRate` (used by `toFullConfig`)

#### Step 4 — Wire `Program.fs` to use `SettingsManager`
- [ ] Replace `let config = defaultConfig` with `let config = SettingsManager.Load()`
- [ ] Pass `config` (or `config |> SettingsConfig.toFullConfig`) to `generateReport`
- [ ] Ensure `dotnet build` succeeds
- [ ] Ensure `dotnet run` works end-to-end

#### Step 5 — Update existing tests
- [ ] In `RalCalculatorTests.fs`: replace all `RalConfig` / `createDefaultConfig` references with `SettingsConfig.defaultSettings` + `toFullConfig`
- [ ] In `ForfettarioCalculatorTests.fs`: replace `defaultConfig` with `SettingsConfig.defaultSettings`
- [ ] Ensure all existing tests still pass (`dotnet test`)

#### Step 6 — Add `SettingsManager` tests
- [ ] Create `code/tests/PartitaIva.Tests/SettingsManagerTests.fs`
- [ ] Test: `Load()` with no file → returns `defaultSettings`
- [ ] Test: `Load(path)` with valid JSON → returns parsed config
- [ ] Test: `Load(path)` with invalid JSON → returns `defaultSettings`
- [ ] Test: `Load(path)` with constraint violation (e.g. negative years) → returns `defaultSettings`
- [ ] Test: `Save(config, path)` then `Load(path)` → round-trip equality
- [ ] Test: `validate` returns errors for each constraint
- [ ] Test: `toFullConfig` derives correct rates for years ≤ 5 and > 5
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

### ATECO Code Reference
- [x] Create ATECO.md file with reference values and info for software developer (ATECO code 62.01)

### RAL Calculator Implementation
- [x] Create RalCalculator.fs module with RAL computation logic
- [x] Implement forward mode: OfTargetRal (desired RAL → all derived figures)
- [x] Implement backward mode: OfDailyNet (daily net → find equivalent RAL)
- [x] Add cost deduction logic with proper caps
- [x] Create RalConfig, FullConfig, and RalResult types
- [x] Add resolveSubstituteTaxRate and resolveInpsRate helper functions
- [x] Create RalCalculatorTests.fs with 14 comprehensive tests
- [x] Verify RAL calculations work correctly for various scenarios

### Refactor: Naming and Test Organization
- [x] Rename Module.fs to ForfettarioCalculator.fs
- [x] Rename module PartitaIva.Core.Calculator to PartitaIva.Core.ForfettarioCalculator
- [x] Split Spec.fs into ForfettarioCalculator.fs (4 tests) and RalCalculator.fs (14 tests)
- [x] Update test modules to ForfettarioCalculatorTests and RalCalculatorTests
- [x] Fix Program.fs to use new module name
- [x] Add RalCalculator.fs to PartitaIva.Core.fsproj compilation list

### Step 1 – Translate `Forfettario.md` to Italian
- [x] Full Italian guide covering regime features, coefficients, inverse calculation method

### Step 2 – Rewrite Core Engine & CLI
- [x] Correct formulas: reddito imponibile, INPS deduction, substitute tax application
- [x] Inverse solver: `calculateGrossFromNet(net, config)`
- [x] Annualization helper with working-day dilution factor
- [x] €85,000 threshold validation
- [x] Updated CLI (`Program.fs`) to match API and print full report
- [x] `dotnet build` succeeds across all projects
- [x] `dotnet run` executes console app correctly

### Step 3 – Test Infrastructure
- [x] F# + NUnit tests discovered by VS Test Explorer ✅
- [x] Fix failing tests: adjusted expectations (€300/day → ~€99k > €85k cap)
- [x] Migrated all asserts to Unquote `<test <@ ... @>>` syntax
- [x] Resolved MSB3277 FSharp.Core version conflict via explicit package refs

### Phase 1: Foundation
- [x] Initialize Local Git Repository
- [x] Create README.md and TODO.md
- [x] Scaffold .NET Solution structure (`.slnx`, `/src`, `/tests`)
- [x] Implement Central Package Management (`Directory.Build.props`, `Directory.Packages.props`)
- [x] Configure Target Framework to `.NET 10` (FSharp.Core v10.1.302)
