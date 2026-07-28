# Changelog

## [Unreleased] — merged to `main`

### Added
- **Settings Configuration** — `Settings` record type, `SettingsValidator`, `SettingsManager` (load/save as JSON)
- **Spectre.Console TUI** — Interactive menu, calculator with formatted table, settings editor with validation, Figlet header
- **Simplified annualization model** — replaced monthly accruals (`WorkingDaysPerMonth`, `HolidayAccrualPerMonth`) with single `EffectiveWorkdaysPerYear: int`

### Changed
- `ForfettarioCalculator` and `RalCalculator` now use unified `Settings` types
- `Program.fs` rewritten from raw `Console.ReadLine()` to Spectre.Console interactive flow
- ATECO coefficient lookup centralized in `SettingsValidator`

### Fixed
- (none)

### Removed
- `ForfettarioConfig`, `RalConfig` standalone config types (superseded by `Settings`)
- `feat/03_menu_settings` (Mire TUI — abandoned due to runtime `DllNotFoundException`)