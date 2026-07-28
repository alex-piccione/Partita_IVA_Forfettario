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

### Changed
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