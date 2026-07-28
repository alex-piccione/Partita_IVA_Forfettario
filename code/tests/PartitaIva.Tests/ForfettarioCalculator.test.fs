module Tests.ForfettarioCalculatorTests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core.ForfettarioCalculator

// ---- Regime Forfettario Calculator tests ----

[<Test>]
let ``NetFromGross_NoDeductions_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateNetFromGross 100.0m cfg
    test <@ result = (100.0m : decimal) @>

[<Test>]
let ``GrossFromNet_InverseWorks_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateGrossFromNet 100.0m cfg
    test <@ result = (100.0m : decimal) @>

[<Test>]
let ``Report_ProducesPositiveValues_gross_is_positive_and_below_threshold_true_at300PerDay``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    test <@ report.RequiredDailyGross > 0.0m @>
    test <@ report.BelowThreshold @>

[<Test>]
let ``DefaultConfig_Below85kAt300PerDay_stays_under_limit_true``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    test <@ report.BelowThreshold @>
