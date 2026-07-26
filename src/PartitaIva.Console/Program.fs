open PartitaIva.Core.ForfettarioCalculator

[<EntryPoint>]
let main args =
    printfn "--- Partita IVA Daily Rate Calculator ---"
    printfn ""
    printfn "Enter desired daily NET amount (EUR):"
    
    let inputNet = System.Console.ReadLine()
    match System.Decimal.TryParse(inputNet) with
    | true, targetDailyNet ->
        
        // Default configuration — override via CLI flags if desired
        let config = defaultConfig
        
        let report = generateReport targetDailyNet config
        
        printfn ""
        printfn "=== Report ==="
        printfn "Target daily NET:      %M EUR" report.TargetDailyNet
        printfn "Required daily GROSS:  %M EUR" report.RequiredDailyGross
        printfn ""
        printfn "Annualized estimates:"
        printfn "  Annual GROSS:         %M EUR" report.RequiredAnnualGross
        printfn "  Estimated INPS:       %M EUR" report.EstimatedINPS
        printfn "  Substitute Tax:       %M EUR" report.EstimatedSubstituteTax
        printfn "  Below €85k threshold: %b" report.BelowThreshold
        printfn ""
        if not report.BelowThreshold then
            printfn "WARNING: Annual ricavi exceed the €85,000 forfettario threshold!"
    | false, _ ->
        printfn "Please enter a valid number."
    
    0
