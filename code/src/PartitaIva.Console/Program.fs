module PartitaIva.Console.Program

open Spectre.Console
open PartitaIva.Core
open PartitaIva.Core.SettingsManager
open PartitaIva.Core.SettingsValidator
open PartitaIva.Core.ForfettarioCalculator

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
            "Configura Parametri",
            "Esci"
        )
    )

// ============================================================
// Calculator
// ============================================================

let private runCalculator () =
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

    let settings = Load None
    let report   = generateReport targetDailyNet settings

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

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Premere un tasto per tornare al menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Settings editor
// ============================================================

let private editSettings () =
    AnsiConsole.Write(Rule("[bold green]Parametri[/]"))

    let current = Load None

    AnsiConsole.MarkupLineInterpolated $"[dim]Parametri correnti. Modificare i campi qui sotto.[/]"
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
    let figlet = FigletText("Partita IVA")
    figlet.Justification <- Justify.Left
    figlet.Color <- Color.Yellow
    AnsiConsole.Write(figlet)

    let mutable running = true

    while running do
        match mainMenu () with
        | "Calcola RAL" -> runCalculator ()
        | "Configura Parametri" -> editSettings ()
        | "Esci" ->
            running <- false
            AnsiConsole.MarkupLine("[yellow]Buona giornata![/]")
        | _ -> ()

    0