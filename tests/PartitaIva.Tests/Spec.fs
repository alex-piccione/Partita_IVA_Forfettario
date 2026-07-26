module Tests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core.Calculator

[<Test>]
let ``NetFromGross_NoDeductions_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateNetFromGross 100.0m cfg
    test <@ result = (100.0m : decimal) @>
    //Assert.That(result, Is.EqualTo((100.0m : decimal)))

[<Test>]
let ``GrossFromNet_InverseWorks_returns_same_value``() =
    let cfg = { defaultConfig with AliquotaINPS = 0.0m; AliquotaSostitutive = 0.0m }
    let result = calculateGrossFromNet 100.0m cfg
    Assert.That(result, Is.EqualTo((100.0m : decimal)))

[<Test>]
let ``Report_ProducesPositiveValues_gross_is_positive_and_below_threshold``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    Assert.That(report.RequiredDailyGross > 0.0m, Is.True) |> ignore
    Assert.That(report.BelowThreshold, Is.True) |> ignore

[<Test>]
let ``DefaultConfig_Below85kAt300PerDay_stays_under_limit``() =
    let cfg = defaultConfig
    let report = generateReport 300.0m cfg
    Assert.That(report.BelowThreshold, Is.True) |> ignore
