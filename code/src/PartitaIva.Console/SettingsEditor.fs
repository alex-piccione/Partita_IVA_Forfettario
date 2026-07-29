module PartitaIva.Console.SettingsEditor

open Spectre.Console
open PartitaIva.Core
open PartitaIva.Core.SettingsManager

/// Interactive settings editor using Spectre.Console prompts.
/// Reads current settings, lets user modify each field, validates, and saves.
let editSettings (initial: Settings) =
    AnsiConsole.Write(Rule("[bold green]Parametri[/]"))

    let current = initial

    AnsiConsole.MarkupLine("[grey89]Parametri correnti. Modificare i campi qui sotto.[/]")
    AnsiConsole.WriteLine()

    AnsiConsole.MarkupLine("[grey89]Anni di attivita della Partita IVA corrente. Determina l'aliquota: 5% per i primi 5 anni, 15% dal sesto anno in poi.[/]")
    let years =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Anni di attivita della Partita IVA:[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.YearsOfPartitaIva)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0 then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[grey89]Utilizzato per verificare il superamento della soglia degli 85.000 EUR.[/]")
    let fatturato =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Fatturato anno precedente (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.PreviousYearFatturato)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[grey89]Numero di giorni effettivamente lavorati all'anno (es. 220). Usato per annualizzare il NET giornaliero.[/]")
    let workdays =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Giorni lavorati all'anno (es. 220):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.EffectiveWorkdaysPerYear)
                .ValidationErrorMessage("[red]Deve essere > 0[/]")
                .Validate(fun v -> if v > 0 then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere > 0[/]"))
        )

    AnsiConsole.MarkupLine("[grey89]Spese generali annuali deducibili (affitto, utenze, materiali, ecc.).[/]")
    let costs =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Costi generali annuali (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.AnnualGeneralCosts)
                .ValidationErrorMessage("[red]Deve essere >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Deve essere >= 0[/]"))
        )

    AnsiConsole.MarkupLine("[grey89]Codice ATECO dell'attivita. Determina il coefficiente di redditivita.[/]")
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