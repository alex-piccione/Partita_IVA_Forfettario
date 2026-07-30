# TODO

## In Progress: Fix Bug #3 - Incorrect Calculator in PDF Export
**Goal:** Ensure PDF reports use `calculateForfettario` instead of `RalCalculator` when generating Forfettario reports.
**Context:** Discrepancy found between Console output and PDF output because the PDF generator calls the wrong calculation engine.
**Steps:**
- [ ] Locate PDF generation code (likely in `Program.fs` or a dedicated module).
- [ ] Identify why `RalCalculator` is being invoked during Forfettario flow.
- [ ] Update logic to use `calculateForfettario`.
- [ ] Test and verify values match the console.

## Backlog
...

### Verify expenses deduction ! IMPORTANT !

Verify if is possible to deduct expenses... maybe for REgime Forfettario it is not possible.

### Cost of commercialista

In the Settings add the cost to pay a professional ("Costo comemrcialista") with default 600 EUR.

This cost has to be used to calculate the "Remain in the Pocket" (what can be the italian name? Netto in tasca?) final.


### Marca da bollo

Aggiungere costo marca da bollo 2 EUR per 12 fatture anno
Mettere in Settings ("Costo 12 Marca da Bollo per anno").


### Buttons

Use this example to replace the PDF export console input:
<TextButton Content="Click me"
OnClick="IncrementCount"
BackgroundColor="@Spectre.Console.Color.Grey"
FocusedColor="@Spectre.Console.Color.Blue" />

So, we can adda button "Genera PDF" there.
And a "Chiudi" button to return to the main menu.

---

### Use Case 1: Informazione
**Status: ✅ Done — nothing to do**

---

### Use Case 2: Calcolo Forfettario
**Status: ⚠️ In progress — several fixes needed**

The user enters a **daily net** (or annual) and gets: Fatturato (gross), INPS, Imposta Sostitutiva, Netto annuo.

#### Bugs
- [x] Bug #1 — Nome file PDF: `ral_report_` → `fatturato_report_`
- [x] Bug #2 — UI console: "Lordo Annuo (RAL)" → "Lordo Annuo (Fatturato)"
- [ ] Bug #3 — PDF usa `RalCalculator` invece of `calculateForfettario` (Task 2.4 originale — numeri potrebbero differire)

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

- [x] **TUI: Add costs row** — In `Program.fs` → `displayResults`, add a row `Costi annui deducibili` showing `report.CostsDeduction` in the Results table, and `report.AnnualGeneralCosts` in the Parameters table (after Task 2.2 is done, these values will be in `ForfettarioResult`).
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
18. Rename `generateReport` → `calculateForfettario`, `TargetDailyNet` → `DailyNet`, `RequiredDailyGross` → `DailyGross`, `RequiredAnnualGross` → `AnnualGross`
