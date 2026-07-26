# TODO

## Pending

### Tests
- [ ] Fix failing tests: €300/day net produces annual gross (~€99k) exceeding €85k cap
  - Adjust assertion expectations or reduce target amount
- [ ] Migrate remaining NUnit `Assert.That` calls to Unquote syntax consistently
- [ ] Resolve MSB3277 FSharp.Core version conflict between SDK-provided (10.1) and NuGet (6.0)

---

## All Done (in order of completion)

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

### Phase 1: Foundation
- [x] Initialize Local Git Repository
- [x] Create README.md and TODO.md
- [x] Scaffold .NET Solution structure (`.slnx`, `/src`, `/tests`)
- [x] Implement Central Package Management (`Directory.Build.props`, `Directory.Packages.props`)
- [x] Configure Target Framework to `.NET 10` (FSharp.Core v10.1.302)
