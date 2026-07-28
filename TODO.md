# TODO

---

## In Progress: Implement Settings Manager Unit Tests

**Goal:** Create comprehensive unit tests for the Settings Manager component to ensure data integrity and correct behavior of the settings persistence system.

**Context / Mental Picture:** We're adding NUnit-based unit tests that cover:
- Loading/saving settings round-trip operations
- Validation logic for different setting values
- Error handling when files are corrupted or missing
- Edge cases such as empty settings, invalid paths, etc.

**Steps:**
1. Set up test project structure in solution
2. Create basic test classes for SettingsManager
3. Write round-trip loading/saving tests
4. Add validation tests
5. Test error conditions
6. Run tests and verify coverage

### Current Work Completed:
- Created initial test file with basic Load/Save functionality
- Added validation test skeleton

## Backlog

### Core Refactoring — Fix `ForfettarioCalculator`
- [ ] **Fix formula: include costs** — `ForfettarioCalculator.generateReport` currently ignores `AnnualGeneralCosts`. Add cost deduction to the taxable base, matching `RalCalculator`'s formula.
- [ ] **Rename `Report` type** → `ForfettarioResult` (the user finds "Report" misleading).
- [ ] **Remove dead code** — the current `RalCalculator` module actually calculates **Forfettario** values (misnamed). After fixing `ForfettarioCalculator`, decide whether to keep or merge.

### New — `RalCalculator` (Employee RAL)
- [ ] **Implement proper employee RAL calculation** — from employee gross salary (RAL), compute:
  - INPS worker contribution (~9.19%)
  - INPS employer contribution (~23.81%)
  - IRPEF (progressive brackets)
  - Addizionali regionali / comunali
  - Net annual take-home
- [ ] **Return type**: `RalResult` with fields: Gross, Net, INPS Worker, INPS Employer, IRPEF, Addizionali, TFR
- [ ] **Input mode**: `OfRal(gross)` (forward) and possibly `OfNet(targetNet)` (backward)

### New — Comparison Feature
- [ ] **Side-by-side comparison** — given a Forfettario scenario and an employee RAL scenario, show both results together
- [ ] **Pie charts** — two charts showing Gross → deductions → Net for each regime
- [ ] **Pension comparison** — highlight total pension contributions (Forfettario INPS vs Employee INPS worker+employer)
- [ ] **Voluntary pension parameter** — add optional `VoluntaryPensionContribution` to `Settings`, shown as extra deduction in Forfettario view and factored into comparison

### UX Polish
- [ ] **Settings editor: ESC to exit** — allow cancelling settings edit with ESC key (Spectre.Console `SelectionPrompt` supports it; need to research how for `TextPrompt`)
- [ ] **Settings editor: show current value per field** — add a line like `[grey89]Valore courant: {current.X}[/]` before each prompt
- [ ] **Settings editor: summary preview upfront** — show a compact table of all current settings before prompting
- [ ] **Add costs row to TUI results** — show `Costi annui deducibili` in both Results and Parameters tables

### PDF Output
- [ ] **Auto-open PDF after save** — after successfully generating a PDF (RAL report, ATECO list, or regime guide), open it with the OS default viewer (`xdg-open` on Linux, `open` on macOS, `explorer.exe /select,<file>` on Windows).
- [ ] **Make PDF output path configurable in Settings** — currently hardcoded as `~/.partitaiva/reports/` in three places in `Program.fs`. Add an optional `PdfOutputDir: string option` field to `Settings`. If None, fall back to the current default (`Path.Combine(UserProfile, ".partitaiva", "reports")`). Update `SettingsEditor` to let user set/change this path.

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
14. **Settings Editor extraction** — moved `editSettings` from `Program.fs` into dedicated `SettingsEditor.fs` module
15. **UX Polish batch** — description color `[dim]` → `[grey89]`, menu "Calcola RAL" → "Calcola Fatturato e Netto", hourly rate display, Italianized labels (NET → Netto)