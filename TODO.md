# TODO


## In progress

- [ ] **fix/backward-calculator-convergence** — Resolve convergence issue in the backward calculator (`OfDailyNet`). See branch `fix/backward-calculator-convergence`.

---No.



## Backlog

### ATECO Code Reference
- [ ] Create ATECO.md file with reference values and info for software developer (ATECO code 62.01)

### Settings Configuration
- [ ] Create a function to load settings from settings.yml or JSON
  - Desired RAL (in EUR)
  - Years of Partita IVA (to calculate if the access is possible)
  - Fatturato of previous year (required for access to Regime Forfettario)
  - Days of work/holidays (default 220 work days, 2.5 holidays/month)
  - Total annual General costs for material (computer, software, services)
  - ATECO code

### Backward Calculator Convergence Analysis
- [ ] Fix binary search termination condition in `OfDailyNet`
  - Current issue: `(lo + hi) / 2m` stalls when `hi - lo < 2` due to decimal truncation
  - Fix: add epsilon exit (`hi - lo < 0.01m`) alongside max-iteration guard
  - Also: replace fixed €1M upper bound with dynamic heuristic based on target net
  - Add round-trip precision tests: `res.AnnualNet / 365 ≈ dailyNet` within ε |  

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values

## Done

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
- [x] Updated CLI (`Program.fs`) to use new API and print full report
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
