module ForfettarioCalculatorTests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core.ForfettarioCalculator

// ---- Regime Forfettario Calculator tests ----

[<NUnit.Framework.Test>]
let ``NetFromGross_NoDeductions_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateNetFromGross 100.0m cfg
    test <@ result = (100.0m : decimal) @>

[<NUnit.Framework.Test>]
let ``GrossFromNet_InverseWorks_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateGrossFromNet 100.0m cfg
    test <@ result = (100.0m : decimal) @>

[<NUnit.Framework.Test>]
let ``Report_ProducesPositiveValues_gross_is_positive_and_below_threshold_false``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    test <@ report.RequiredDailyGross > 0.0m @>
    test <@ not report.BelowThreshold @>

[<NUnit.Framework.Test>]
let ``DefaultConfig_Below85kAt300PerDay_stays_under_limit_false``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    test <@ not report.BelowThreshold @>
