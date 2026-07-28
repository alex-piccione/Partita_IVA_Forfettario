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
            Title = "[bold yellow]Partita IVA Daily Rate Calculator[/]",
            PageSize = 10,
            HighlightStyle = Style(foreground = Color.Yellow, background = Color.Blue)
        ).AddChoices(
            "Run Forfettario Calculator",
            "Configure Settings",
            "Quit"
        )
    )

// ============================================================
// Calculator
// ============================================================

let private runCalculator () =
    AnsiConsole.Write(Rule("[bold green]Forfettario Calculator[/]"))

    let targetDailyNet =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Enter desired daily NET amount (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .ValidationErrorMessage("[red]Please enter a valid number[/]")
                .Validate(fun v ->
                    if v > 0m then ValidationResult.Success()
                    else ValidationResult.Error("[red]Amount must be greater than zero[/]"))
        )

    AnsiConsole.Status()
        .Start("Calculating...", fun ctx ->
            ctx.Spinner <- Spinner.Known.Dots
            ctx.SpinnerStyle <- Style(foreground = Color.Green)
        )

    let settings = Load None
    let report = generateReport targetDailyNet settings

    let table = Table()
    table.Border <- TableBorder.Rounded
    table.AddColumns(
        TableColumn("[yellow]Metric[/]"),
        TableColumn("[yellow]Value[/]")
    ) |> ignore

    table.AddRow("Target Daily NET", $"{report.TargetDailyNet:F2} EUR") |> ignore
    table.AddRow("Required Daily GROSS", $"{report.RequiredDailyGross:F2} EUR") |> ignore
    table.AddRow("Annual GROSS", $"{report.RequiredAnnualGross:F2} EUR") |> ignore
    table.AddRow("Estimated Reddito Imponibile", $"{report.EstimatedRedditoImponibile:F2} EUR") |> ignore
    table.AddRow("Estimated INPS", $"{report.EstimatedINPS:F2} EUR") |> ignore
    table.AddRow("Estimated Substitute Tax", $"{report.EstimatedSubstituteTax:F2} EUR") |> ignore
    table.AddRow("Estimated Annual NET", $"{report.EstimatedAnnualNet:F2} EUR") |> ignore

    let thresholdMarkup =
        if report.BelowThreshold then
            $"[green]Yes ({report.RequiredAnnualGross:F2} < 85,000)[/]"
        else
            $"[red]No ({report.RequiredAnnualGross:F2} >= 85,000)[/]"
    table.AddRow("Below EUR 85k Threshold", thresholdMarkup) |> ignore

    AnsiConsole.Write(table)

    if not report.BelowThreshold then
        AnsiConsole.MarkupLine("[bold red]WARNING: Annual revenue exceeds the EUR 85,000 forfettario threshold![/]")

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Press any key to return to menu...[/]")
    System.Console.ReadKey(true) |> ignore

// ============================================================
// Settings editor
// ============================================================

let private editSettings () =
    AnsiConsole.Write(Rule("[bold green]Settings Editor[/]"))

    let current = Load None

    AnsiConsole.MarkupLineInterpolated $"[dim]Current settings loaded. Edit each field below.[/]"
    AnsiConsole.WriteLine()

    let years =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Years of Partita IVA:[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.YearsOfPartitaIva)
                .ValidationErrorMessage("[red]Must be >= 0[/]")
                .Validate(fun v -> if v >= 0 then ValidationResult.Success() else ValidationResult.Error("[red]Must be >= 0[/]"))
        )

    let fatturato =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Previous Year Revenue (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.PreviousYearFatturato)
                .ValidationErrorMessage("[red]Must be >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Must be >= 0[/]"))
        )

    let workdays =
        AnsiConsole.Prompt(
            TextPrompt<int>("[yellow]Effective Workdays Per Year (e.g. 220):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.EffectiveWorkdaysPerYear)
                .ValidationErrorMessage("[red]Must be > 0[/]")
                .Validate(fun v -> if v > 0 then ValidationResult.Success() else ValidationResult.Error("[red]Must be > 0[/]"))
        )

    let costs =
        AnsiConsole.Prompt(
            TextPrompt<decimal>("[yellow]Annual General Costs (EUR):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.AnnualGeneralCosts)
                .ValidationErrorMessage("[red]Must be >= 0[/]")
                .Validate(fun v -> if v >= 0m then ValidationResult.Success() else ValidationResult.Error("[red]Must be >= 0[/]"))
        )

    let ateco =
        AnsiConsole.Prompt(
            TextPrompt<string>("[yellow]ATECO Code (e.g. 62.01):[/]")
                .PromptStyle(Style(foreground = Color.Cyan))
                .DefaultValue(current.AtecoCode)
                .ValidationErrorMessage("[red]Unknown ATECO code[/]")
                .Validate(fun v ->
                    match SettingsValidator.validate { current with AtecoCode = v } with
                    | Ok _ -> ValidationResult.Success()
                    | Error _ -> ValidationResult.Error("[red]Unknown ATECO code[/]")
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
        AnsiConsole.MarkupLine("[green]Settings saved successfully![/]")
    | Error errs ->
        AnsiConsole.MarkupLine("[red]Validation errors:[/]")
        for err in errs do
            AnsiConsole.MarkupLine($"[red]  - {err}[/]")

    AnsiConsole.WriteLine()
    AnsiConsole.MarkupLine("[dim]Press any key to return to menu...[/]")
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
        | "Run Forfettario Calculator" -> runCalculator ()
        | "Configure Settings" -> editSettings ()
        | "Quit" ->
            running <- false
            AnsiConsole.MarkupLine("[yellow]Goodbye![/]")
        | _ -> ()

    0