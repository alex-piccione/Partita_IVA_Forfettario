open Spectre.Console

/// Main application loop -- shows an interactive menu until the user quits.
let private mainLoop () =
    let mutable running = true
    
    while running do
        AnsiConsole.Clear()
        
        // Title line
        AnsiConsole.MarkupLine("========================================")
        AnsiConsole.MarkupLine("  [bold]Partita IVA -- Forfettario Tool[/]")
        AnsiConsole.MarkupLine("========================================")
        AnsiConsole.WriteLine()
        
        // Menu options
        AnsiConsole.WriteLine("Choose an option:")
        AnsiConsole.WriteLine()
        AnsiConsole.WriteLine("  1) Run Forfettario Calculator")
        AnsiConsole.WriteLine("  2) Configure Settings")
        AnsiConsole.WriteLine("  q) Quit")
        AnsiConsole.WriteLine()
        
        // Prompt for answer
        let rawAnswer = AnsiConsole.Prompt(TextPrompt<string>("> "))
        let answer    = rawAnswer.Trim().ToLower()
        
        match answer with
        | "1"
        | "run" ->
            AnsiConsole.MarkupLine("[green]Run Forfettario Calculator[/] (not implemented yet)")
            System.Console.ReadKey(true) |> ignore
            
        | "2"
        | "config"
        | "settings" ->
            AnsiConsole.MarkupLine("[yellow]Configure Settings[/] (not implemented yet)")
            System.Console.ReadKey(true) |> ignore
            
        | "q"
        | "quit" ->
            running <- false
            AnsiConsole.MarkupLine("\n[green]Bye![/]")
            
        | _ ->
            AnsiConsole.MarkupLine("[red]Invalid selection. Enter 1, 2, or q.[/]")
            System.Threading.Thread.Sleep(800)


[<EntryPoint>]
let main args =
    try
        mainLoop()
        0
    with ex ->
        AnsiConsole.Markup($"[red]Error:[/] {ex.Message}")
        1
