# TODO

---

## Backlog

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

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
11. **Binary search convergence fix** — dynamic upper bound + epsilon exit in `OfDailyNet`; 4 round-trip precision tests added
12. **CLI flags** — `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help` with override merge and non-interactive calculator mode