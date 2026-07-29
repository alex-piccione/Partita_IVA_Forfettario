# Changelog

## [Unreleased] — merged to `main`

### Added
- **`AnnualGeneralCosts` in `ForfettarioResult`** — new field exposes the user-configured overhead expense in the result object, making it visible to TUI and PDF consumers without re-derivation.
- **TUI cost rows** — Results table now shows both `Costi annui configurati` and `Costi dedotti (effettivi)` for full transparency.

### Fixed
- **Bug #2 — Label fix** — `Lordo Annuo (RAL)` → `Lordo Annuo (Fatturato)` in TUI results table.
- **Cost inclusion in Forfettario calculator** — `generateReport` now subtracts `AnnualGeneralCosts` from taxable income (`Reddito Imponibile`) before applying INPS and substitute tax rates. Fixes overestimation of taxes.

### Changed
- **Field and function renames** — `generateReport` → `calculateForfettario`, `TargetDailyNet` → `DailyNet`, `RequiredDailyGross` → `DailyGross`, `RequiredAnnualGross` → `AnnualGross` in `ForfettarioCalculator.fs` and all callers.
- **PDF terminology** — "RAL" → "Fatturato", "Netto Giornaliero" moved to first row in results, removed from params table.
- **Italian culture** — `CultureInfo.DefaultThreadCurrentCulture` set to `it-IT` at startup for proper number formatting (comma decimal separator).
- **Confirmation prompts** — `[y/n]` → `[s/n]` for Italian localization.
- **Prompt label** — "desiderato" removed from "Importo NETTO giornaliero".
- **Results table** — "Netto Annuo" now in bold yellow, matching "Lordo Annuo (RAL)".

### Added
- **Project vision update** — README and TODO restructured around 3 use cases: Forfettario Calculator, Employee RAL Calculator, Comparison feature
- **Settings editor extracted** — `editSettings` moved from `Program.fs` to dedicated `SettingsEditor.fs` module; reduced `Program.fs` by ~85 lines
- **Hourly rate display** — `Tariffa Oraria (8h)` shown in config table (NET Giornaliero / 8)

### Changed
- **Rename `Report` → `ForfettarioResult`** — type renamed for clarity in `ForfettarioCalculator.fs`.
- **Menu label** — "Calcola RAL" → "Calcola Fatturato e Netto" for clarity
- **UI labels** — `NET` → `Netto` in console and PDF export (e.g. `Netto Annuo`, `Netto Giornaliero`)
- **Settings editor colors** — description text changed from barely-readable `[dim]` to visible `[grey89]`

### PDF Export — QuestPDF-based generation for RAL reports, ATECO codes reference, and Regime Forfettario info guide; integrated save prompts in TUI screens; default storage dir `~/.partitaiva/reports/`

### Fixed
- **Binary search convergence in `RalCalculator.OfDailyNet`** — replaced fixed EUR 1M upper bound with dynamic heuristic (`max 1000m (targetAnnualNet * 3m + AnnualGeneralCosts)`); added epsilon exit (`hi - lo < 0.01m`) to prevent stall when `(lo+hi)/2m` truncates due to decimal precision. Round-trip tests verify `AnnualNet/365 ≈ dailyNet` within 0.05 EUR for standard, small, high-cost, and zero-cost scenarios.

### Added
- **CLI flags** — `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help`; parser merges overrides with loaded settings; `--daily-net` runs calculator non-interactively and exits; `--help` prints usage.
- **Settings Configuration** — `Settings` record type, `SettingsValidator`, `SettingsManager` (load/save as JSON)
- **Spectre.Console TUI** — Interactive menu, calculator with formatted table, settings editor with validation, Figlet header
- **Simplified annualization model** — replaced monthly accruals (`WorkingDaysPerMonth`, `HolidayAccrualPerMonth`) with single `EffectiveWorkdaysPerYear: int`
- **Round-trip precision tests** — 4 new tests covering binary search accuracy

### Changed
- `ForfettarioCalculator` and `RalCalculator` now use unified `Settings` types
- `Program.fs` rewritten from raw `Console.ReadLine()` to Spectre.Console interactive flow
- ATECO coefficient lookup centralized in `SettingsValidator`
- **Unified calculators to use `Settings`** — `ForfettarioCalculator` and `RalCalculator` no longer have standalone config types; they accept `Settings` and derive rates from `SettingsValidator`
- `Program.fs` calculator now uses user's saved settings instead of `defaultConfig`
- `.fsproj` compilation order fixed (Settings must compile before calculators)

### Removed
- `ForfettarioConfig`, `RalConfig`, `defaultConfig`, `createDefaultConfig` — superseded by unified `Settings` type
- `getINPSRate`, `getSubstituteTaxRate` from `ForfettarioCalculator` (duplicates of `SettingsValidator`)
- `resolveSubstituteTaxRate`, `resolveInpsRate` from `RalCalculator` (duplicates of `SettingsValidator`)
- `feat/03_menu_settings` (Mire TUI — abandoned due to runtime `DllNotFoundException`)

### UI Polish (Italian)
- **Italian localization** — all UI strings translated (menu, calculator, settings editor, warnings)
- **Two-table layout** — results separated from configuration parameters
- **Descriptions** — inline explanations before each settings field
- **Right-aligned values** — numeric columns use `Justify.Right`
- **RAL highlight** — `Lordo Annuo (RAL)` in bold yellow
- Renamed "Impostazioni" → "Parametri" throughout
- `SettingsManager` warning now in Italian (`[Attenzione] ... valori predefiniti`)