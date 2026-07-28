# TODO

---

## In Progress: Interactive TUI with Spectre.Console

**Branch:** `feat/04_spectre_console`

**Goal:** Replace the raw `Console.ReadLine()` flow with an interactive TUI using [Spectre.Console](https://spectreconsole.net/). Implement an interactive menu and guided settings editor.

**Background:** Previous attempt with **Mire** (v0.7.0) failed at runtime — `DllNotFoundException` for `libc` on arrow key input. Spectre.Console is a mature, cross-platform .NET console library with no native dependencies.

### Steps

#### Step 1 — Add Spectre.Console dependency ✅
- [x] Add `<PackageReference Include="Spectre.Console" />` to `PartitaIva.Console.fsproj`
- [x] Add version to `Directory.Packages.props`

#### Step 2 — Simplify annualization model ✅
- [x] Replace `WorkingDaysPerMonth: float` and `HolidayAccrualPerMonth: float` with `EffectiveWorkdaysPerYear: int`
- [x] Simplified `annualizeDaily` in ForfettarioCalculator to `dailyAmount * billableDays`

#### Step 3 — Rewrite `Program.fs` with Spectre ✅
- [x] Interactive main menu via `SelectionPrompt<string>` (arrow keys to navigate)
- [x] Calculator prompts daily NET, shows results in a formatted `Table`
- [x] Settings editor with `TextPrompt<T>` for all 5 fields (with validation)
- [x] Figlet ASCII art header on launch
- [x] Reuses `SettingsManager.Load()`/`Save()`, `ForfettarioCalculator`

#### Step 4 — Test build & run ✅
- [x] `dotnet build` succeeds (0 warnings, 0 errors)
- [x] `dotnet test` passes (18/18)
- [x] `dotnet run` shows interactive menu (verified on TTY; `/dev/null` fails as expected)

### Notes

| Topic | Details |
|---|---|
| Library | `Spectre.Console` v0.50.0 — stable, well-documented |
| Pattern | Sequential prompt-based flow (no Elmish) |
| Key APIs used | `SelectionPrompt`, `TextPrompt`, `Table`, `Rule`, `FigletText`, `Status` |

---

## Backlog

### Refactor calculators to use unified `Settings`
- [ ] In `ForfettarioCalculator.fs`: remove `ForfettarioConfig`, change `generateReport` to accept `Settings`
- [ ] In `RalCalculator.fs`: remove `RalConfig`, update `computeRal` to accept `Settings`
- [ ] Update tests to use new types
- [ ] Add `SettingsManager` tests (load/save round-trip, validation)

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