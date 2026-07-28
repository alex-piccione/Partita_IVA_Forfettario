# TODO

---

## In Progress: Refactor calculators to use unified `Settings`

**Branch:** `feat/05_unified_settings`

**Goal:** Remove standalone `ForfettarioConfig` and `RalConfig` types. Both calculators accept the unified `Settings` record and derive rates internally from `SettingsValidator`. The TUI calculator uses the user's saved settings instead of `defaultConfig`.

### Steps

#### Step 1 — Refactor `ForfettarioCalculator.fs` ✅
- [x] Removed `ForfettarioConfig` type and `defaultConfig` value
- [x] Removed `getINPSRate`, `getSubstituteTaxRate` (duplicates)
- [x] Functions accept `Settings`, derive rates via `SettingsValidator.resolve*`

#### Step 2 — Refactor `RalCalculator.fs` ✅
- [x] Removed `RalConfig` type and `createDefaultConfig`
- [x] Removed duplicate `resolveSubstituteTaxRate`, `resolveInpsRate`
- [x] `FullConfig.User` changed from `RalConfig` to `Settings`
- [x] `buildFullConfig` auto-derives rates from `Settings`

#### Step 3 — Fix `Program.fs` ✅
- [x] Replaced `defaultConfig` with `Load None` (uses saved settings)
- [x] Passes `Settings` to `generateReport`

#### Step 4 — Update tests ✅
- [x] Both test files use `SettingsValidator.defaultSettings`
- [x] Rate tests reference `SettingsValidator`
- [x] 18/18 tests pass

#### Step 5 — Add `SettingsManager` tests
- [ ] Load/save round-trip test
- [ ] Validation test

### Notes

| Topic | Details |
|---|---|
| Pattern | Functions derive rates from settings internally — no separate config passed |
| Files changed | `ForfettarioCalculator.fs`, `RalCalculator.fs`, `Program.fs`, both test files |
| Risk | Low — pure refactor, no logic changes |

---

## Backlog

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
8. Merge feat/02 (Settings Config) + feat/04 (Spectre TUI) into main