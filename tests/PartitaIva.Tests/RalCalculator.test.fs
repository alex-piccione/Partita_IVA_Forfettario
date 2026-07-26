module Tests.RalCalculatorTests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core.RalCalculator

// ---- RAL Calculator tests ----

[<Test>]
let ``OfTargetRal_CostDeductionCappedAtRedditoImponibile``() =
    let highCosts = 999999m
    let baseConfig = PartitaIva.Core.RalCalculator.createDefaultConfig ()
    let config = { baseConfig with YearsIntoActivity = 1; AnnualGeneralCosts = highCosts }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 100000m) fc
    let cd : decimal = res.CostsDeduction
    let ri : decimal = res.RedditoImponibile
    test <@ cd <= ri @>
    test <@ res.TaxableBase >= 0m @>

[<Test>]
let ``OfTargetRal_ZeroReturnsZeroAllFields``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1 }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 0m) fc
    test <@ res.AnnualGross = 0m @>
    test <@ res.DailyGross = 0m @>
    test <@ res.RedditoImponibile = 0m @>
    test <@ res.InpsContributions = 0m @>
    test <@ res.SubstituteTax = 0m @>
    test <@ res.AnnualNet = 0m @>
    test <@ res.BelowThreshold = true @>

[<Test>]
let ``OfTargetRal_At85kIsBelowThreshold_true``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1 }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 85000m) fc
    test <@ res.BelowThreshold = true @>

[<Test>]
let ``OfTargetRal_Above85kIsBelowThreshold_false``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1 }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 85001m) fc
    test <@ res.BelowThreshold = false @>

[<Test>]
let ``OfTargetRal_PositiveInputProducesValidNumbers``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1 }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 60000m) fc
    test <@ res.AnnualGross = 60000m @>
    test <@ res.DailyGross > 0m @>
    test <@ res.RedditoImponibile > 0m @>
    test <@ res.InpsContributions > 0m @>
    test <@ res.TaxableBase >= 0m @>
    test <@ res.SubstituteTax >= 0m @>
    test <@ res.AnnualNet > 0m @>
    test <@ res.InputDailyNet = None @>

[<Test>]
let ``OfDailyNet_100EuroYieldsReasonableRAL``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1; AnnualGeneralCosts = 0m }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 100m) fc
    test <@ res.AnnualGross > 40000m && res.AnnualGross < 60000m @>
    test <@ res.InputDailyNet = Some 100m @>
    test <@ res.BelowThreshold = true @>

[<Test>]
let ``OfDailyNet_300EuroExceeds85kThreshold``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1; AnnualGeneralCosts = 0m }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 300m) fc
    test <@ res.BelowThreshold = false @>
    test <@ res.AnnualGross > 85000m @>

[<Test>]
let ``OfDailyNet_NegativeOrZero_returns_zero``() =
    let config = { (PartitaIva.Core.RalCalculator.createDefaultConfig ()) with YearsIntoActivity = 1 }
    let fc = buildFullConfig config 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 0m) fc
    test <@ abs res.AnnualGross = 0m @>
    test <@ abs res.AnnualNet = 0m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year1_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 1
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year3_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 3
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year5_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 5
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year6_returns_15percent``() =
    let actual = resolveSubstituteTaxRate 6
    test <@ actual = 0.15m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year10_returns_15percent``() =
    let actual = resolveSubstituteTaxRate 10
    test <@ actual = 0.15m @>

[<Test>]
let ``ResolveInps_Rate_Returns26Percent_anyYear``() =
    let actual = resolveInpsRate 1
    test <@ actual = 0.26m @>
