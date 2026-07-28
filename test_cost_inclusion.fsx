// Test script to validate cost inclusion functionality
#r "nuget: FsUnit"
#r "../code/src/PartitaIva.Core/bin/Debug/net10.0/PartitaIva.Core.dll"

open PartitaIva.Core
open PartitaIva.Core.ForfettarioCalculator
open System

// Create test settings with known values
let testSettings = {
    YearsOfPartitaIva = 1
    PreviousYearFatturato = 0m
    EffectiveWorkdaysPerYear = 220
    AnnualGeneralCosts = 5000m // This should be deducted from taxable income
    AtecoCode = "62.01"
}

// Calculate net amount using original function 
let dailyNetAmount = 300.0m
let result = generateReport dailyNetAmount testSettings

printfn "=== COST INCLUSION TEST ==="
printfn "Input Daily Net: %O EUR" dailyNetAmount
printfn "Annual General Costs: %O EUR" testSettings.AnnualGeneralCosts
printfn "Required Daily Gross: %O EUR" result.RequiredDailyGross
printfn "Estimated Reddito Imponibile: %O EUR" result.EstimatedRedditoImponibile  
printfn "Estimated INPS: %O EUR" result.EstimatedINPS
printfn "Costs Deduction: %O EUR" result.CostsDeduction
printfn "Taxable Base: %O EUR" (result.EstimatedRedditoImponibile - result.EstimatedINPS - result.CostsDeduction)
printfn "Estimated Substitute Tax: %O EUR" result.EstimatedSubstituteTax
printfn "Estimated Annual Net: %O EUR" result.EstimatedAnnualNet
printfn "Below Threshold: %b" result.BelowThreshold

// Verify costs were properly applied
if result.CostsDeduction > 0m then
    printfn "[SUCCESS] Cost deduction was applied!"
else
    printfn "[WARNING] No cost deduction occurred - this might indicate an issue."

printfn "\nPress any key..."
Console.ReadKey() |> ignore