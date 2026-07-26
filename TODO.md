# TODO


## In progress

---



## Backlog

### Calculate equivalent RAL (Retribuzione Annua Lorda) for a job that is paid N EUR net 


- Create a function in Core to set some base Settings in settings.yml or JSON if simpler:
  - Desired RAL (in EUR)
  - Years of Partita IVA (to calculate if the acces is possible)
  - Fatturato of previous year.. or wathever value is required for access the Regime Forfettario
  - Days of work/holidays. I think the default is 220 days of work for year and 2.5 days of holidays/permission accumulated every month.
  - Total annual General costs for material (computer, software, subscription to services)
  - ATECO code

- Create an ATECO code file (ATECO.md) for reference. 
  Put there some values and info for software developer.

- Create a function to "Calculate the equivalent RAL for N EUR per day as salary"
  The function will use the settings to calculate the income and the Regime Forfetatrio ruleas and law (taxes, imps, costs)

---

## Done 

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
