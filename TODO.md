# TODO

---

## In Progress: fix/07_binary_search_convergence

**Goal:** Fix the `OfDailyNet` binary search termination so it converges reliably, and validate with round-trip precision tests.

**Context:**
- Current code uses `(lo + hi) / 2m` which stalls when `hi - lo < 2` due to decimal truncation.
- Fixed EUR 1M upper bound is inefficient for small amounts; replace with dynamic heuristic.
- The fix pairs naturally with round-trip precision tests.

**Steps:**
- [x] Fix termination: epsilon exit (`hi - lo < 0.01m`) in while-loop guard.
- [x] Dynamic upper bound: `targetAnnualNet * 3m + AnnualGeneralCosts` (floor 1000m).
- [x] Add round-trip precision tests (4 new tests).
- [x] Run `dotnet test` — all 22 green.
- [ ] PR → merge → update CHANGELOG → cleanup TODO.

---

## Backlog (post-merge)

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values

### Documentation & Reporting Features
- [ ] **Result Export**
  - [ ] After RAL calculation, offer "Save as PDF" option.
  - [ ] Include key metrics and configuration used in the report.
- [ ] **Information Menus**
  - [ ] Add "ATECO Codes" to main menu; display formatted table/list.
  - [ ] Add "Regime Forfettario Info" to main menu; display detailed explanation.
  - [ ] Both informational views must support "Save as PDF".
- [ ] **PDF Management**
  - [ ] Store generated documents locally for reuse/retrieval.
  - [ ] Provide a way to view or open stored files.

## Done

1. Creation of project
2. Setup tests infrastructure
3. Rewrote Core engine
4. RAL Calculator implementation
5. Settings Configuration (Core Engine) — types, validator, manager
6. Mire TUI attempt (abandoned — runtime crash)
7. Spectre.Console TUI — interactive menu, calculator, settings editor
8. Merge feat/02 (Settings Config) + feat/04 (Spectre TUI) into main
9. Unify calculators to use Settings (remove ForfettarioConfig, RalConfig, defaultConfig)
10. UI Polish — Italian localization, two-table layout, RAL highlight, settings descriptions