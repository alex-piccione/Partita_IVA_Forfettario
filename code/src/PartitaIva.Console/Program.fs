module PartitaIva.Console.Program

open Spectre.Console
open PartitaIva.Core
open PartitaIva.Core.SettingsManager
open PartitaIva.Core.SettingsValidator
open PartitaIva.Core.ForfettarioCalculator
open PartitaIva.Core.PdfExport

open System.IO
open System

// Set QuestPDF license (free Community tier for <$1M revenue)

// ============================================================
// CLI argument parsing
// ============================================================

type private CliOverrides = {
    YearsOfPartitaIva       : int option
    PreviousYearFatturato   : decimal option
    EffectiveWorkdaysPerYear : int option
    AnnualGeneralCosts      : decimal option
    AtecoCode               : string option
}

let private defaultOverrides : CliOverrides = {
    YearsOfPartitaIva = None
    PreviousYearFatturato = None
    EffectiveWorkdaysPerYear = None
    AnnualGeneralCosts = None
    AtecoCode = None
}

let private printUsage () =
    AnsiConsole.MarkupLine """
[bold yellow]Calcolatore Partita IVA — Opzioni da riga di comando[/]

[cyan]--daily-net <val>[/]       Importo NETTO giornaliero per calcolo immediato
[cyan]--ateco <code>[/]          Codice ATECO (es. 62.01)
[cyan]--years <n>[/]             Anni di attivita della partita IVA
[cyan]--workdays <n>[/]          Giorni lavorati all'anno (es. 220)
[cyan]--costs <val>[/]           Costi generali annuali (EUR)
[cyan]--prev-fatturato <val>[/]  Fatturato anno precedente (EUR)
[cyan]--help[/]                  Mostra questo aiuto

[dim]Esempio:[/] dotnet run -- --daily-net 200 --years 3 --ateco 62.01
"""

let private parseArgs (argv: string[]) : CliOverrides * decimal option * bool =
    let rec loop (i: int) (overrides: CliOverrides) (dailyNetOpt: decimal option) : CliOverrides * decimal option * bool =
        if i >= argv.Length then
            overrides, dailyNetOpt, false
        else
            match argv[i] with
            | "--help" ->
                printUsage ()
                overrides, dailyNetOpt, true
            | "--daily-net" when i + 1 < argv.Length ->
                match System.Decimal.TryParse argv[i + 1] with
                | true, v -> loop (i + 2) overrides (Some v)
                | _ ->
                    eprintfn "[error] Valore non valido per --daily-net: %s" argv[i + 1]
                    overrides, dailyNetOpt, true
            | "--ateco" when i + 1 < argv.Length ->
                loop (i + 2) { overrides with AtecoCode = Some argv[i + 1] } dailyNetOpt
            | "--years" when i + 1 < argv.Length ->
                match System.Int32.TryParse argv[i + 1] with
                | true, v -> loop (i + 2) { overrides with YearsOfPartitaIva = Some v } dailyNetOpt
                | _ ->
                    eprintfn "[error] Valore non valido per --years: %s" argv[i + 1]
                    overrides, dailyNetOpt, true
            | "--workdays" when i + 1 < argv.Length ->
                match System.Int32.TryParse argv[i + 1] with
                | true, v -> loop (i + 2) { overrides with EffectiveWorkdaysPerYear = Some v } dailyNetOpt
                | _ ->
                    eprintfn "[error] Valore non valido per --workdays: %s" argv[i + 1]
                    overrides, dailyNetOpt, true
            | "--costs" when i + 1 < argv.Length ->
                match System.Decimal.TryParse argv[i + 1] with
                | true, v -> loop (i + 2) { overrides with AnnualGeneralCosts = Some v } dailyNetOpt
                | _ ->
                    eprintfn "[error] Valore non valido per --costs: %s" argv[i + 1]
                    overrides, dailyNetOpt, true
            | "--prev-fatturato" when i + 1 < argv.Length ->
                match System.Decimal.TryParse argv[i + 1] with
                | true, v -> loop (i + 2) { overrides with PreviousYearFatturato = Some v } dailyNetOpt
                | _ ->
                    eprintfn "[error] Valore non valido per --prev-fatturato: %s" argv[i + 1]
                    overrides, dailyNetOpt, true
            | flag ->
                eprintfn "[error] Opzione sconosciuta: %s" flag
                printUsage ()
                overrides, dailyNetOpt, true

    loop 0 defaultOverrides None

let private mergeOverrides (baseSettings: Settings) (overrides: CliOverrides) : Settings = {
    YearsOfPartitaIva       = overrides.YearsOfPartitaIva       |> Option.defaultValue baseSettings.YearsOfPartitaIva
    PreviousYearFatturato   = overrides.PreviousYearFatturato   |> Option.defaultValue baseSettings.PreviousYearFatturato
    EffectiveWorkdaysPerYear = overrides.EffectiveWorkdaysPerYear |> Option.defaultValue baseSettings.EffectiveWorkdaysPerYear
    AnnualGeneralCosts      = overrides.AnnualGeneralCosts      |> Option.defaultValue baseSettings.AnnualGeneralCosts
    AtecoCode               = overrides.AtecoCode               |> Option.defaultValue baseSettings.AtecoCode
}

// ============================================================
// Main menu
// ============================================================

let private mainMenu () : string =
    AnsiConsole.Prompt(
        SelectionPrompt<string>(
            Title = "[bold yellow]Calcolatore Partita IVA[/]",
            PageSize = 10,
            HighlightStyle = Style(foreground = Color.Yellow, background = Color.Blue)
        ).AddChoices(
            "Calcola RAL",
            "Codici ATECO",
            "Info Regime Forfettario",
            "Configura Parametri",
            "Esci"
        )
    )

// ============================================================
// Shared result display
// ============================================================

let private displayResults (targetDailyNet: decimal) (settings: Settings) =
    let report = generateReport targetDailyNet settings

    // ---- Table 1: Results ----
    let resultTable = Table()
    resultTable.Border <- TableBorder.Rounded

    let resMetricCol = TableColumn("[yellow]Voce[/]")
    let resValueCol  = TableColumn("[yellow]Valore[/]")
    resValueCol.Alignment <- Justify.Right
    resultTable.AddColumns(resMetricCol, resValueCol) |> ignore

    resultTable.AddRow("Lordo Giornaliero", $"{report.RequiredDailyGross:F2} EUR") |> ignore
    resultTable.AddRow("[bold yellow]Lordo Annuo (RAL)[/]", $"{report.RequiredAnnualGross:F2} EUR") |> ignore
    resultTable.AddRow("Reddito Imponibile", $"{report.EstimatedRedditoImponibile:F2} EUR") |> ignore
    resultTable.AddRow("Contributi INPS", $"{report.EstimatedINPS:F2} EUR") |> ignore
    resultTable.AddRow("Imposta Sostitutiva", $"{report.EstimatedSubstituteTax:F2} EUR") |> ignore
    resultTable.AddRow("NET Annuo", $"{report.EstimatedAnnualNet:F2} EUR") |> ignore

    let thresholdMarkup =
        if report.BelowThreshold then
            $"[green]Sì ({report.RequiredAnnualGross:F2} < 85.000)[/]"
        else
            $"[red]No ({report.RequiredAnnualGross:F2} >= 85.000)[/]"
    resultTable.AddRow("Sotto soglia 85k EUR", thresholdMarkup) |> ignore

    AnsiConsole.Write(resultTable)

    if not report.BelowThreshold then
        AnsiConsole.MarkupLine("[bold red]ATTENZIONE: Il fatturato annuo supera la soglia degli 85.000 EUR per il regime forfettario![/]")

    // ---- Table 2: Configuration parameters ----
    AnsiConsole.WriteLine()
    let cfgTable = Table()
    cfgTable.Border <- TableBorder.Simple

    let cfgMetricCol = TableColumn("[yellow]Parametro di calcolo[/]")
    let cfgValueCol  = TableColumn("[yellow]Valore[/]")
    cfgValueCol.Alignment <- Justify.Right
    cfgTable.AddColumns(cfgMetricCol, cfgValueCol) |> ignore

    let coeff   = SettingsValidator.resolveCoefficient settings.AtecoCode
    let inps    = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    let taxRate = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva

    cfgTable.AddRow("NET Giornaliero", $"{targetDailyNet:F2} EUR") |> ignore
    cfgTable.AddRow("Giorni lavorativi/anno", $"{settings.EffectiveWorkdaysPerYear}") |> ignore
    cfgTable.AddRow("Codice ATECO", settings.AtecoCode) |> ignore
    cfgTable.AddRow("Coefficiente redditivita", $"{coeff:P0}") |> ignore
    cfgTable.AddRow("Aliquota INPS (Gestione Separata)", $"{inps:P0}") |> ignore
    cfgTable.AddRow("Aliquota Sostitutiva", $"{taxRate:P0}") |> ignore

    AnsiConsole.Write(cfgTable)

    // ---- Save as PDF prompt ----
    AnsiConsole.WriteLine()
    if AnsiConsole.Confirm("Salvare il report come PDF?") then
        let dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".partitaiva", "reports")
        Directory.CreateDirectory(dir) |> ignore
        let filename = $"ral_report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
        let path = Path.Combine(dir, filename)
        try
            let fc = RalCalculator.buildFullConfig settings
            let ralResult = RalCalculator.computeRal (RalCalculator.OfDailyNet targetDailyNet) fc
            saveRalReport ralResult settings path
            AnsiConsole.MarkupLineInterpolated $"[green]Report salvato: {path}[/]"
        with ex ->
            AnsiConsole.MarkupLineInterpolated $"[red]Errore durante il salvataggio: {ex.Message}[/]"

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Premere un tasto per tornare al menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Calculator — interactive (user prompted for daily net)
// ============================================================

let private runCalculatorInteractive (settings: Settings) =
    AnsiConsole.Write(Rule("[bold green]Calcolo RAL[/]"))

    let targetDailyNet =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Importo NETTO giornaliero desiderato (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .ValidationErrorMessage("[red]Inserire un numero valido[/]")
                .Validate(fun v ->
                    if v > 0m then ValidationResult.Success()
                    else ValidationResult.Error("[red]L'importo deve essere maggiore di zero[/]"))
        )

    AnsiConsole.Status()
        .Start("Calcolo in corso...", fun ctx ->
            ctx.Spinner <- Spinner.Known.Dots
            ctx.SpinnerStyle <- Style(foreground = Color.Green)
        )

    displayResults targetDailyNet settings

// ============================================================
// Calculator — non-interactive (daily net from CLI)
// ============================================================

let private runCalculatorWithSettings (dailyNet: decimal) (settings: Settings) =
    AnsiConsole.Write(Rule("[bold green]Calcolo RAL (CLI)[/]"))
    AnsiConsole.MarkupLineInterpolated $"[dim]NET giornaliero: {dailyNet:F2} EUR[/]"
    AnsiConsole.WriteLine()
    displayResults dailyNet settings

// ============================================================
// ATECO info display
// ============================================================

let private showAtecoCodes () =
    AnsiConsole.Write(Rule("[bold green]Codici ATECO[/]"))

    let table = Table()
    table.Border <- TableBorder.Rounded
    table.AddColumns(
        TableColumn("[yellow]Codice[/]"),
        TableColumn("[yellow]Descrizione[/]"),
        TableColumn("[yellow]Coeff.[/]").Alignment(Justify.Right)
    ) |> ignore

    for entry in PdfExport.atecoEntriesForDisplay () do
        table.AddRow(entry.Code, entry.Description, $"{entry.Coefficient:P0}") |> ignore

    AnsiConsole.Write(table)

    AnsiConsole.WriteLine()
    if AnsiConsole.Confirm("Salvare l'elenco come PDF?") then
        let dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".partitaiva", "reports")
        Directory.CreateDirectory(dir) |> ignore
        let path = Path.Combine(dir, $"ateco_codes_{DateTime.Now:yyyyMMdd_HHmmss}.pdf")
        try
            saveAtecoCodes path
            AnsiConsole.MarkupLineInterpolated $"[green]Salvato: {path}[/]"
        with ex ->
            AnsiConsole.MarkupLineInterpolated $"[red]Errore: {ex.Message}[/]"

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Premere un tasto per tornare al menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Regime Forfettario info display
// ============================================================

let private showRegimeInfo () =
    AnsiConsole.Write(Rule("[bold green]Info Regime Forfettario[/]"))

    AnsiConsole.MarkupLine """
[bold]Cos'è il Regime Forfettario?[/]

Il Regime Forfettario è un regime fiscale agevolato per persone fisiche che
[green]esercitano attività di impresa, arte o professione in modo abituale[/].
È caratterizzato da una tassazione sostitutiva ridotta e da esenzione IVA.

[bold]Requisiti di accesso[/]
  - Ricavi/compensi non superiori [red]a 85.000 EUR annui[/]
  - Spese per lavoro dipendente non superiori a 20.000 EUR annui
  - Non aver sostenuto spese per beni strumentali > 20.000 EUR
  - Non partecipare a società di persone, SRL trasparenti o associazioni

[bold]Come funziona il calcolo[/]
  1. Fatturato annuo (lordo incassato)
  2. [yellow]Reddito imponibile[/] = Fatturato × Coefficiente redditività
  3. [yellow]Contributi INPS[/] = Reddito imponibile × 26% (Gestione Separata)
  4. [yellow]Base imponibile[/] = Reddito imponibile − INPS − Costi deducibili
  5. [yellow]Imposta sostitutiva[/] = Base imponibile × Aliquota
  6. [yellow]Netto annuo[/] = Fatturato − INPS − Imposta sostitutiva

[bold]Aliquote sostitutive[/]
  - [green]Primi 5 anni[/] di attività: 5%
  - [yellow]Dal 6° anno[/] in poi: 15%

[bold]Soglia degli 85.000 EUR[/]
  Il fatturato annuo non deve superare 85.000 EUR. Se superato, [red]si esce[/]
  dal Regime Forfettario e si applica il regime ordinario IVA.
"""

    AnsiConsole.WriteLine()
    if AnsiConsole.Confirm("Salvare questa guida come PDF?") then
        let dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".partitaiva", "reports")
        Directory.CreateDirectory(dir) |> ignore
        let path = Path.Combine(dir, $"regime_forfettario_info_{DateTime.Now:yyyyMMdd_HHmmss}.pdf")
        try
            saveRegimeInfo path
            AnsiConsole.MarkupLineInterpolated $"[green]Salvato: {path}[/]"
        with ex ->
            AnsiConsole.MarkupLineInterpolated $"[red]Errore: {ex.Message}[/]"

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Premere un tasto per tornare al menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Settings editor
// ============================================================

let private editSettings (initial: Settings) =
    AnsiConsole.Write(Rule("[bold green]Parametri[/]"))

    let current = initial

    AnsiConsole.MarkupLine("[dim]Parametri correnti. Modificare i campi qui sotto.[/]")
    AnsiConsole.WriteLine()

    AnsiConsole.MarkupLine("[dim]Anni di attivita della Partita IVA corrente. Determina l'aliquota: 5% per i primi 5 anni, 15% dal sesto anno in poi.[/]")
    let years =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Anni di attivita della Partita IVA:[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.YearsOfPartitaIva)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0 then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[dim]Utilizzato per verificare il superamento della soglia degli 85.000 EUR.[/]")
    let fatturato =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Fatturato anno precedente (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.PreviousYearFatturato)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[dim]Numero di giorni effettivamente lavorati all'anno (es. 220). Usato per annualizzare il NET giornaliero.[/]")
    let workdays =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Giorni lavorati all'anno (es. 220):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.EffectiveWorkdaysPerYear)
                .ValidationErrorMessage("[red]Deve essere > 0[/]")
                .Validate(fun v -> if v > 0 then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere > 0[/]"))
        )

    AnsiConsole.MarkupLine("[dim]Spese generali annuali deducibili (affitto, utenze, materiali, ecc.).[/]")
    let costs =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Costi generali annuali (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.AnnualGeneralCosts)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[dim]Codice ATECO dell'attivita. Determina il coefficiente di redditivita.[/]")
    let ateco =
        AnsiConsole.Prompt(
            TextPrompt<string>("[yellow]Codice ATECO (es. 62.01):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.AtecoCode)
                .ValidationErrorMessage("[red]Codice ATECO sconosciuto[/]")
                .Validate(fun v ->
                    match SettingsValidator.validate { current with AtecoCode = v } with
                    | Ok _ -> ValidationResult.Success()
                    | Error _ -> ValidationResult.Error("[red]Codice ATECO sconosciuto[/]")
                )
        )

    let updated: Settings = {
        YearsOfPartitaIva = years
        PreviousYearFatturato = fatturato
        EffectiveWorkdaysPerYear = workdays
        AnnualGeneralCosts = costs
        AtecoCode = ateco
    }

    match SettingsValidator.validate updated with
    | Ok validated ->
        Save validated None
        AnsiConsole.MarkupLine("[green]Parametri salvati con successo![/]")
    | Error errs ->
        AnsiConsole.MarkupLine("[red]Errori di validazione:[/]")
        for err in errs do
            AnsiConsole.MarkupLine($"[red]  - {err}[/]")

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Premere un tasto per tornare al menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Entry point
// ============================================================

[<EntryPoint>]
let main args =
    let overrides, dailyNetOpt, shouldExit = parseArgs args

    if shouldExit then
        0
    else
        // Set QuestPDF license (free Community tier)
        QuestPDF.Settings.License <- QuestPDF.Infrastructure.LicenseType.Community

        let figlet = FigletText("Partita IVA")
        figlet.Justification <- Justify.Left
        figlet.Color <- Color.Yellow
        AnsiConsole.Write(figlet)

        // Load settings and merge CLI overrides
        let baseSettings = SettingsManager.Load None
        let effectiveSettings = mergeOverrides baseSettings overrides

        match dailyNetOpt with
        | Some dailyNet ->
            // Non-interactive: run calculator immediately and exit
            runCalculatorWithSettings dailyNet effectiveSettings
            0
        | None ->
            // Interactive mode with overrides applied
            let mutable running = true

            while running do
                match mainMenu () with
                | "Calcola RAL" -> runCalculatorInteractive effectiveSettings
                | "Codici ATECO" -> showAtecoCodes ()
                | "Info Regime Forfettario" -> showRegimeInfo ()
                | "Configura Parametri" -> editSettings effectiveSettings
                | "Esci" ->
                    running <- false
                    AnsiConsole.MarkupLine("[yellow]Buona giornata![/]")
                | _ -> ()

            0