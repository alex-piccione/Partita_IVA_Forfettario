# TODO

---

## Backlog

### UI Polish — Italian localization & alignment
- [ ] Settings editor: add inline descriptions before each prompt
- [ ] Calculator table: right-align all numeric values in the Value column
- [ ] Localize all UI strings to Italian
  - [ ] Menu items, button labels, prompts
  - [ ] Table column headers and row labels
  - [ ] Status messages, errors, warnings
  - [ ] Settings field labels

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