# TODO

---

## In Progress: Interactive TUI with Spectre.Console

**Branch:** `feat/04_spectre_console`

**Goal:** Replace the raw `Console.ReadLine()` flow with an interactive TUI using [Spectre.Console](https://spectreconsole.net/). Implement an interactive menu and guided settings editor.

**Background:** Previous attempt with **Mire** (v0.7.0) failed at runtime — `DllNotFoundException` for `libc` on arrow key input. Spectre.Console is a mature, cross-platform .NET console library with no native dependencies.

### Steps

#### Step 1 — Add Spectre.Console dependency
- [x] Add `<PackageReference Include="Spectre.Console" />` to `PartitaIva.Console.fsproj`
- [x] Add version to `Directory.Packages.props`

#### Step 1.5 — Simplify annualization model (ALREADY DONE on Settings & RAL)
- [x] Replace `WorkingDaysPerMonth: float` and `HolidayAccrualPerMonth: float` with `EffectiveWorkdaysPerYear: int`
- [x] Simplified `annualizeDaily` in ForfettarioCalculator to `dailyAmount * billableDays`
- [x] Settings.fs, RalCalculator.fs already done by other agent

#### Step 2 — Rewrite `Program.fs` with Spectre
- [ ] Create interactive main menu using `Spectre.Console` prompts:
  - `[1] Run Forfettario Calculator`
  - `[2] Configure Settings`
  - `[q] Quit`
- [ ] Use `AnsiConsole.Prompt` with `SelectionPrompt<string>` for menu selection
- [ ] Show calculator results in a Spectre `Table` widget
- [ ] Settings editor using `AnsiConsole.Prompt` with `TextPrompt<T>` for each field
- [ ] Validation feedback using Spectre markup (green/red text)

#### Step 3 — Wire up with Settings modules
- [ ] Reuse `SettingsManager.Load()` and `Save()` (from `feat/02_settings_config`)
- [ ] Reuse `ForfettarioCalculator` and `RalCalculator` (from `feat/02_settings_config`)
- [ ] Pass settings to calculators via the common `Settings` type

#### Step 4 — Test build & run
- [ ] `dotnet build` succeeds
- [ ] `dotnet run` shows interactive menu
- [ ] Calculator produces correct results displayed in table format
- [ ] Settings editor round-trips correctly (load → edit → save → reload)

### Notes

| Topic | Details |
|---|---|
| Library | `Spectre.Console` v0.50.0 — stable, well-documented |
| Pattern | Sequential prompt-based flow (no Elmish). Use `AnsiConsole.Status` for loading, `AnsiConsole.Progress` if needed |
| Key APIs | `SelectionPrompt`, `TextPrompt`, `Table`, `Panel`, `Rule`, `Markup` |
| Existing code | Settings modules already done on `02` branch — we branch from there |

---

## Open / Stale Branches

| Branch | Status | Notes |
|---|---|---|
| `feat/03_menu_settings` | ABANDONED | Mire v0.7.0 — compiled but crashed at runtime (libc DLL not found) |

---

## Backlog

### Simplify Billing Days Logic
- [x] Replace monthly accruals (`WorkingDaysPerMonth`, `HolidayAccrualPerMonth`) with a single annual effective billable days field.
- [x] Align `ForfettarioConfig` and `RalConfig` with the new simplified model.
- [ ] Finalize full migration to unified `Settings` record across all modules.

### Backward Calculator Convergence Analysis
- [x] Add convergence analysis notes to backlog (epsilon exit strategy documented)
- [ ] Fix binary search termination condition in `OfDailyNet`
  - Current issue: `(lo + hi) / 2m` stalls when `hi - lo < 2` due to decimal truncation
  - Fix: add epsilon exit (`hi - lo < 0.01m`) alongside max-iteration guard
  - Also: replace fixed €1M upper bound with dynamic heuristic based on target net
  - Add round-trip precision tests: `res.AnnualNet / 365 ≈ dailyNet` within ε

### CLI Enhancement
- [ ] Add CLI flags to override default configuration values

### Refactor calculators to use unified `Settings`
- [ ] In `ForfettarioCalculator.fs`:
  - Remove `ForfettarioConfig` type and `defaultConfig` value
  - Change `generateReport` signature to accept `Settings`
  - Use `SettingsValidator.resolveCoefficient` etc.
- [ ] In `RalCalculator.fs`:
  - Remove `RalConfig` type (keep `FullConfig` wrapping `Settings` + derived rates)
  - Update `computeRal` to read fields from `Settings.User`
  - Replace `createDefaultConfig` with `SettingsValidator.defaultSettings`
  - Move rate helpers into `SettingsValidator` module
- [ ] Update existing tests to use new types
- [ ] Add `SettingsManager` tests

## Done

1. Creation of project
2. Setup tests infrastructure
3. Rewrote Core engine
4. RAL Calculator implementation
5. Settings Configuration (Core Engine) — types, validator, manager
6. Mire TUI attempt (abandoned — runtime crash)
