# TODO

---

## In Progress: feat/09_pdf_export

**Goal:** Add PDF export capabilities using QuestPDF library -- RAL reports, ATECO reference, Regime Forfettario info pages.

**Library:** QuestPDF 2026.7.1 (free Community License for <$1M revenue)

### Done:
1. Added `QuestPDF` NuGet package to PartitaIva.Core via Directory.Packages.props
2. Created `PdfExport.fs` module with three functions:
   - `saveRalReport` -- RAL report with two tables (results + config parameters), disclaimer
   - `saveAtecoCodes` -- ATECO codes table with descriptions and coefficients
   - `saveRegimeInfo` -- Regime Forfettario quick guide
3. TUI integration in Program.fs:
   - Main menu: "Calcola RAL", "Codici ATECO", "Info Regime Forfettario", "Configura Parametri", "Esci"
   - After calculator results: prompts "Salvar il report como PDF?"
   - ATECO screen shows table + offers PDF save
   - Info screen displays formatted text + offers PDF save
4. Document storage: default dir `~/.partitaiva/reports/`, filename format `*_yyyyMMDD_Hmmss.pdf`, shows saved path
5. All 22 tests pass

---

## Backlog

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

### Refactoring
- [ ] **Extract Settings editor out of `Program.fs`** -- `Program.fs` is doing too much (CLI parsing, menus, calculator, display logic, settings editing); split `editSettings` into its own module/file

### UX Polish
- [ ] **Settings editor: ESC to exit** -- allow cancelling settings edit with ESC key (Spectre.Console `SelectionPrompt` supports it; need to research how for `TextPrompt`)
- [ ] **Settings editor: show current value explicitly** -- add a line like `[dim]Valore courant: {current.X}[/]` before each prompt, so the user sees it even if they blank the field

## Done

1. Creation of project
2. Setup tests infrastructure
3. Rewrote Core engine
4. RAL Calculator implementation
5. Settings Configuration (Core Engine) -- types, validator, manager
6. Mire TUI attempt (abandoned -- runtime crash)
7. Spectre.Console TUI -- interactive menu, calculator, settings editor
8. Merge feat/02 (Settings Config) + feat/04 (Spectre TUI) into main
9. Unify calculators to use Settings (remove ForfettarioConfig, RalConfig, defaultConfig)
10. UI Polish -- Italian localization, two-table layout, RAL highlight, settings descriptions
11. **Binary search convergence fix** -- dynamic upper bound + epsilon exit in `OfDailyNet`; 4 round-trip precision tests added
12. **CLI flags** -- `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help` with override merge and non-interactive calculator mode
13. **PDF Export** -- QuestPDF-based PDF generation for RAL reports, ATECO codes, and regime info
