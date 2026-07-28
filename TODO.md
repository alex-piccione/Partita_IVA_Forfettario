# TODO

---

## In Progress: Extract Settings editor out of `Program.fs`

- **Branch:** `feat/14_extract_settings_editor`
- **Goal:** Move `editSettings` from `Program.fs` into its own `SettingsEditor.fs` module/file to reduce `Program.fs` complexity.
- **Steps:**
  - [x] Create branch `feat/14_extract_settings_editor`
  - [x] Create `SettingsEditor.fs` in `PartitaIva.Console` project
  - [x] Move `editSettings` function (make `public` instead of `private`)
  - [x] Add `SettingsEditor.fs` to `.fsproj` (before `Program.fs`)
  - [x] Remove `editSettings` from `Program.fs`, add internal call
  - [x] Build & verify the TUI works (menu -> Configura Parametri)
  - [x] Run tests (22 passed)
  - [x] No remote — skip PR (local-only repo)

## Backlog

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

### UX Polish
- [x] **Settings editor: lighter description text** — Changed `[dim]` to `[grey89]` for better contrast.
- [ ] **Settings editor: ESC to exit** — allow cancelling settings edit with ESC key (Spectre.Console `SelectionPrompt` supports it; need to research how for `TextPrompt`)
- [ ] **Settings editor: show current value per field** — add a line like `[grey89]Valore courant: {current.X}[/]` before each prompt
- [ ] **Settings editor: summary preview upfront** — show a compact table of all current settings before prompting
- [x] **Menu: rename "Calcola RAL" to "Calcola Fatturato e Netto"** — clearer description
- [x] **Show hourly rate in report** — add "Tariffa Oraria (8h)" row from NET Giornaliero / 8

### PDF Output
- [ ] **Auto-open PDF after save** — after successfully generating a PDF (RAL report, ATECO list, or regime guide), open it with the OS default viewer (`xdg-open` on Linux, `open` on macOS, `explorer.exe /select,<file>` on Windows).
- [ ] **Make PDF output path configurable in Settings** — currently hardcoded as `~/.partitaiva/reports/` in three places in `Program.fs` (RAL report, ATECO list, regime info guide). Add an optional `PdfOutputDir: string option` field to `Settings`. If None, fall back to the current default (`Path.Combine(UserProfile, ".partitaiva", "reports")`). Update `SettingsEditor` to let user set/change this path.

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
