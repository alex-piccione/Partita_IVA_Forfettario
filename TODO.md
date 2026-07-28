# TODO

## Backlog

---

### Use Case 1: Informazione
**Status: ✅ Done — nothing to do**

---

### Use Case 2: Calcolo Forfettario
**Status: ⚠️ In progress — several fixes needed**

The user enters a **daily net** (or annual) and gets: Fatturato (gross), INPS, Imposta Sostitutiva, Netto annuo.

#### Task 2.1 — Rename `generateReport` → `calculateForfettario`
**Branch:** `feat/06_rename_generatereport`
**Goal:** Rename the function `generateReport` to `calculateForfettario` and update all callers.
**File:** `code/src/PartitaIva.Core/ForfettarioCalculator.fs`
- Rename the function `generateReport` to `calculateForfettario`.
- Update ALL callers. Search with: `grep -rn "generateReport" code/` to find every reference.
- Expected callers to update:
  - `code/src/PartitaIva.Console/Program.fs` (the `displayResults` function calls `generateReport`)
  - `code/tests/PartitaIva.Tests/ForfettarioCalculator.test.fs` (tests call `generateReport`)
- After renaming, run `dotnet build` and `dotnet test` to verify.

#### Task 2.2 — Expand `ForfettarioResult` to include all calculation parameters
**File:** `code/src/PartitaIva.Core/ForfettarioCalculator.fs`

Currently `ForfettarioResult` only contains computed values. It must ALSO include the input parameters used for the calculation, so that callers (TUI, PDF) don't need to re-derive them.

Add these fields to `ForfettarioResult`:
```
// --- Input parameters (what was used for this calculation) ---
AtecoCode              : string        // e.g. "62.01"
CoefficienteRedditivita: decimal       // e.g. 0.67m
AliquotaINPS           : decimal       // e.g. 0.26m
AliquotaSostitutiva    : decimal       // e.g. 0.05m
EffectiveWorkdaysPerYear: int          // e.g. 220
AnnualGeneralCosts     : decimal       // e.g. 2000m (input costs from Settings)
```

The existing fields stay:
```
TargetDailyNet, RequiredDailyGross, RequiredAnnualGross,
EstimatedRedditoImponibile, EstimatedINPS, CostsDeduction,
EstimatedSubstituteTax, EstimatedAnnualNet, BelowThreshold
```

In the `calculateForfettario` function body, populate the new fields from `settings` and the already-computed `c`, `i`, `t` variables (they are already available in the function).

#### Task 2.3 — Add voluntary pension contribution to `ForfettarioResult`
**File:** `code/src/PartitaIva.Core/ForfettarioCalculator.fs`
**File:** `code/src/PartitaIva.Core/Settings.fs`

**Step A:** Add `VoluntaryPensionContribution : decimal` to the `Settings` type in `Settings.fs`.
- Default value in `defaultSettings`: `0m`
- Add validation in `validate`: `if cfg.VoluntaryPensionContribution < 0m then errs.Add "Voluntary pension must be >= 0"`

**Step B:** Add these fields to `ForfettarioResult`:
```
VoluntaryPensionContribution : decimal  // input from Settings
TotalPensionContribution     : decimal  // EstimatedINPS + VoluntaryPensionContribution
```

**Step C:** In `calculateForfettario`, populate:
- `VoluntaryPensionContribution = settings.VoluntaryPensionContribution`
- `TotalPensionContribution = inpsContributions + settings.VoluntaryPensionContribution`

**Note:** Voluntary pension does NOT reduce the taxable base. It is just tracked for display and for Use Case 3 (pension comparison).

#### Task 2.4 — Unify PDF export to use `calculateForfettario` (not `RalCalculator`)
**File:** `code/src/PartitaIva.Console/Program.fs` — function `displayResults` (around line 170-180)
**File:** `code/src/PartitaIva.Core/PdfExport.fs` — function `saveRalReport`

**Problem:** The TUI display uses `ForfettarioCalculator.calculateForfettario` but the PDF export uses `RalCalculator.computeRal`. This means the PDF could show different numbers than the screen.

**Step A:** In `Program.fs`, replace the PDF section inside `displayResults`:
```fsharp
// REMOVE these lines:
let fc = RalCalculator.buildFullConfig settings
let ralResult = RalCalculator.computeRal (RalCalculator.OfDailyNet targetDailyNet) fc
saveRalReport ralResult settings path

// REPLACE WITH:
saveForfettarioReport report settings path
```
Where `report` is the `ForfettarioResult` already computed at the top of `displayResults`.

**Step B:** In `PdfExport.fs`, rename `saveRalReport` → `saveForfettarioReport` and change the signature to accept `ForfettarioResult` instead of `RalResult`:
```fsharp
let saveForfettarioReport (result: ForfettarioCalculator.ForfettarioResult) (settings: Settings) (outputPath: string) : unit =
```
Update the function body to read from `ForfettarioResult` fields instead of `RalResult` fields. The field names are similar but use the `ForfettarioResult` ones (e.g. `result.RequiredAnnualGross` instead of `res.AnnualGross`).

**Step C:** Remove `open PartitaIva.Core.RalCalculator` from `PdfExport.fs` if no longer needed.

**Step D:** Verify with: `grep -rn "RalCalculator" code/src/PartitaIva.Console/` — should return ZERO results.

#### Task 2.5 — Rewrite `RalCalculator` for the EMPLOYEE regime (not Forfettario)
**File:** `code/src/PartitaIva.Core/RalCalculator.fs`

**Problem:** `RalCalculator` currently duplicates Forfettario logic. It should instead calculate the **employee** (dipendente) regime.

**Delete everything** in `RalCalculator.fs` and rewrite it to compute, given a RAL (Retribuzione Annua Lorda = gross employee salary):

| Field | Description | Formula |
|-------|-------------|---------|
| `GrossRal` | Input gross annual salary | input |
| `InpsWorker` | INPS paid by worker | `GrossRal * 0.0919m` (~9.19%) |
| `InpsEmployer` | INPS paid by employer | `GrossRal * 0.2381m` (~23.81%) |
| `Irpef` | Income tax (progressive brackets) | see below |
| `RegionalTax` | Addizionale regionale | `GrossRal * 0.02m` (simplified ~2%) |
| `MunicipalTax` | Addizionale comunale | `GrossRal * 0.008m` (simplified ~0.8%) |
| `AnnualNet` | Net annual after all deductions | `GrossRal - InpsWorker - Irpef - RegionalTax - MunicipalTax` |
| `Tfr` | Trattamento di Fine Rapporto | `GrossRal / 13.5m` (simplified) |

**IRPEF 2024 brackets (simplified):**
```
up to   28.000 €  →  23%
28.001 - 50.000 € →  35%
over    50.000 €  →  43%
```

**New `RalResult` type:**
```fsharp
type RalResult = {
    GrossRal       : decimal
    InpsWorker     : decimal
    InpsEmployer   : decimal
    Irpef          : decimal
    RegionalTax    : decimal
    MunicipalTax   : decimal
    AnnualNet      : decimal
    Tfr            : decimal
    TotalPension   : decimal  // InpsWorker + InpsEmployer
}
```

**New function:**
```fsharp
let calculateEmployee (ral: decimal) : RalResult
```

**Delete:** `InputMode`, `FullConfig`, `buildFullConfig`, `computeRal`, `netFromAnnualGross` — these are Forfettario duplicates and no longer needed here.

**Update tests:** `code/tests/PartitaIva.Tests/RalCalculator.test.fs` — rewrite tests for the new employee calculation.

---

#### UX tasks (Use Case 2)

- [ ] **TUI: Add costs row** — In `Program.fs` → `displayResults`, add a row `Costi annui deducibili` showing `report.CostsDeduction` in the Results table, and `report.AnnualGeneralCosts` in the Parameters table (after Task 2.2 is done, these values will be in `ForfettarioResult`).
- [ ] **Settings editor: ESC to cancel** — In `SettingsEditor.fs`, allow ESC key to abort the current prompt without saving.
- [ ] **Settings editor: show current value** — In `SettingsEditor.fs`, before each prompt, show `[grey89]Valore corrente: {X}[/]` with the current setting value.
- [ ] **Settings editor: initial preview** — In `SettingsEditor.fs`, show a summary table of all current settings before starting edits.

---

### Use Case 3: Confronto Forfettario vs Dipendente
**Status: ❌ Not started**

The user enters a Forfettario scenario (e.g. fatturato €65k) and an employee scenario (e.g. RAL €55k) and compares side-by-side: net, pension contributions, taxes.

**Dependency:** Requires Task 2.5 (RalCalculator for employee regime) to be done first.

- [ ] **Comparative view** — Show two columns side-by-side: Forfettario (from `calculateForfettario`) vs Dipendente (from `calculateEmployee`). Display: Gross, Net, Total Pension, Total Taxes.
- [ ] **Pie charts** — Two pie charts showing: Gross → deductions → Net for each regime.
- [ ] **Pension comparison** — Highlight total contributions: Forfettario INPS vs Dipendente (INPS worker + INPS employer).
- [ ] **Voluntary pension gap** — Show how much the voluntary pension contribution (from Settings) closes the pension gap between the two regimes.

---

### PDF Output
- [ ] **Auto-open PDF** — After saving a PDF, open it with the system viewer: `xdg-open` (Linux), `open` (macOS), `explorer.exe` (Windows). Add in `Program.fs` after each `save*` call.
- [ ] **Configurable PDF folder** — Add `PdfOutputDir : string option` to `Settings` in `Settings.fs`. Currently the output path is hardcoded in 3 places in `Program.fs` (search for `Path.Combine(Environment.GetFolderPath`). Replace all with the setting value (or fallback to the current default).

---

## Done

1. Creazione progetto
2. Setup infrastruttura test
3. Rewrite motore Core
4. Implementazione Calcolatore RAL
5. Configurazione Settings — tipi, validatore, manager
6. Tentativo TUI con Mire (abbandonato — crash runtime)
7. TUI con Spectre.Console — menu, calcolatore, editor settings
8. Merge feat/02 (Settings Config) + feat/04 (Spectre TUI) su main
9. Unificazione calcolatori per usare Settings
10. UI Polish — localizzazione italiana, due tabelle, evidenziazione RAL
11. Fix convergenza binary search — upper bound dinamico + epsilon; 4 test di precisione
12. Flag CLI — `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help`
13. PDF Export — QuestPDF per report RAL, codici ATECO e guida regime
14. Estrazione Settings Editor — da `Program.fs` a modulo dedicato
15. UX Polish batch — colori, label italianizzate (NET → Netto), tariffa oraria
16. Fix cost inclusion — `AnnualGeneralCosts` sottratto dal Reddito Imponibile nel calcolo forfettario
17. Rename type `Report` → `ForfettarioResult` in `ForfettarioCalculator.fs`
