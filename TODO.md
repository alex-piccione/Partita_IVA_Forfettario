# TODO

---

## In Progress: UI Polish — Italian localization, alignment, descriptions

**Branch:** `feat/06_ui_polish_italian`

**Goal:** Translate all UI strings to Italian, right-align numeric values in calculator table, and add inline descriptions to settings prompts.

### Steps

#### Step 1 — Right-align numeric values in calculator table ✅
- [x] Value column uses `Justify.Right` alignment
- [x] Threshold description row stays left-aligned (text, not pure number)

#### Step 2 — Italian localization ✅
- [x] Menu, calculator, settings editor, all messages in Italian

#### Step 3 — Add descriptions to settings prompts ✅
- [x] Description before each field explaining its effect

#### Step 4 — Two-table layout in calculator ✅
- [x] Table 1: results (Lordo, RAL, INPS, Imposta, NET, soglia)
- [x] Table 2: configuration parameters (NET input, giorni, ATECO, coefficiente, aliquote)

### Notes

| Topic | Details |
|---|---|
| File changed | Only `Program.fs` (no logic changes) |
| Alignment | Use `TableColumn(..., Alignment.Right)` for Value column |
| Risk | Low — pure UI/text changes |

---

## Backlog

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

### Backward Calculator Convergence Analysis
- [ ] Fix binary search termination condition in `OfDailyNet`
  - Current issue: `(lo + hi) / 2m` stalls when `hi - lo < 2` due to decimal truncation
  - Fix: add epsilon exit (`hi - lo < 0.01m`) alongside max-iteration guard
  - Also: replace fixed €1M upper bound with dynamic heuristic based on target net
  - Add round-trip precision tests: `res.AnnualNet / 365 ≈ dailyNet` within ε

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values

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
- [ ] Load/save round-trip test
- [ ] Validation test

### Backward Calculator Convergence Analysis
- [ ] Fix binary search termination condition in `OfDailyNet`
  - Current issue: `(lo + hi) / 2m` stalls when `hi - lo < 2` due to decimal truncation
  - Fix: add epsilon exit (`hi - lo < 0.01m`) alongside max-iteration guard
  - Also: replace fixed €1M upper bound with dynamic heuristic based on target net
  - Add round-trip precision tests: `res.AnnualNet / 365 ≈ dailyNet` within ε

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values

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