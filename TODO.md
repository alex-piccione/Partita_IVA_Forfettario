# TODO

---

## Backlog

### SettingsManager Tests
- [ ] Load/save round-trip test
- [ ] Validation test

### UX Polish
- [ ] **Settings editor: ESC to exit** — allow cancelling settings edit with ESC key (Spectre.Console `SelectionPrompt` supports it; need to research how for `TextPrompt`)
- [ ] **Settings editor: show current value per field** — add a line like `[grey89]Valore courant: {current.X}[/]` before each prompt
- [ ] **Settings editor: summary preview upfront** — show a compact table of all current settings before prompting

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
14. **Settings Editor extraction** — moved `editSettings` from `Program.fs` into dedicated `SettingsEditor.fs` module
15. **UX Polish batch** — description color `[dim]` → `[grey89]`, menu "Calcola RAL" → "Calcola Fatturato e Netto", hourly rate display, Italianized labels (NET → Netto)