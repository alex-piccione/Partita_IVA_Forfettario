# TODO


## In Progress: Settings Configuration

**Goal:** Externalize all calculator parameters into a configurable settings file so users can tweak RAL target, work days, costs, ATECO code, etc. without recompiling.

### Context / Mental Picture

The current app hard-codes defaults inside `Program.fs` and/or module-level constants. We want:

```json
{
  "desiredRalEur": 60000,
  "yearsOfPartitaIva": 4,
  "previousYearFatturato": 75000,
  "workDaysPerYear": 220,
  "holidaysPerMonth": 2.5,
  "annualGeneralCostsEur": 3000,
  "atecoCode": "62.01",
  "settingsFile": "/path/to/settings.json"
}
```

On startup the app loads this file if present; missing keys fall back to sensible defaults. This feeds directly into every calculator call (`OfTargetRal`, `OfDailyNet`).

**Tech stack considerations:**
- F# ships with `System.Text.Json` — sufficient for flat POCOs/DUs. No external NuGet needed at first pass.
- Alternative: `YamlDotNet` if we prefer `.yml`. Start with JSON; swap layer later if needed.
- Config path resolution: try `<exe-dir>/settings.json` → `%APPDATA%/PartitaIVA/settings.json` (Windows) or `$XDG_CONFIG_HOME/PartitaIVA/settings.json` (Linux/macOS).

### Steps

- [ ] Design & implement `SettingsConfig` record type in `PartitaIva.Core`
  - All fields nullable or with default via `Option<_>` pattern
  - Validate constraints (fatturato ≤ €85k, years ≥ 0, etc.)
- [ ] Create `SettingsLoader.loadFromFile : string -> Result<SettingsConfig, string list>`
  - Uses `System.Text.Json.JsonSerializer.DeserializeAsync`
  - Returns validation errors alongside parsed data
- [ ] Build fallback chain: explicit path arg → env var → user config dir → embedded defaults
- [ ] Integrate into `Program.fs`: replace hardcoded values with loaded+merged config
- [ ] Add `dotnet run --help` output showing which flags are supported (preview for #CLI Enhancement)
- [ ] Unit tests covering: valid file, missing file, invalid JSON, constraint violations, merge order
- [ ] Document usage in README.md (where to put the file, example content)

### Notes

| Topic | Details |
|---|---|
| JSON serializer | `System.Text.Json` — ship with .NET 10, zero dependencies |
| Nullable handling | Use `JsonNumberHandling.WriteAsString` only if needed; most fields are numeric |
| Env var name | `PARTITAIVA_SETTINGS_FILE` — high precedence over filesystem search |
| Migration path | After JSON is stable, add `YamlDotNet` support behind a feature flag if requested |
| Related backlog items | CLI Enhancement (#3) will consume this config object for flag overrides |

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
