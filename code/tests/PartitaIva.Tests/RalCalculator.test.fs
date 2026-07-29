module Tests.RalCalculatorTests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core
open PartitaIva.Core.RalCalculator

// ---- RAL Calculator tests ----

let private defaultSettings : Settings = SettingsValidator.defaultSettings

/// Helper: build FullConfig from a modified Settings.
let private buildFC (s : Settings) : FullConfig =
    buildFullConfig s

[<Test>]
let ``OfTargetRal_CostDeductionCappedAtRedditoImponibile``() =
    let highCosts = 999999m
    let settings = { defaultSettings with AnnualGeneralCosts = highCosts }
    let fc = buildFC settings
    let res : RalResult = computeRal (OfTargetRal 100000m) fc
    let cd : decimal = res.CostsDeduction
    let ri : decimal = res.RedditoImponibile
    test <@ cd <= ri @>
    test <@ res.TaxableBase >= 0m @>

[<Test>]
let ``OfTargetRal_ZeroReturnsZeroAllFields``() =
    let fc = buildFC defaultSettings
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
    let fc = buildFC defaultSettings
    let res : RalResult = computeRal (OfTargetRal 85000m) fc
    test <@ res.BelowThreshold = true @>

[<Test>]
let ``OfTargetRal_Above85kIsBelowThreshold_false``() =
    let fc = buildFC defaultSettings
    let res : RalResult = computeRal (OfTargetRal 85001m) fc
    test <@ res.BelowThreshold = false @>

[<Test>]
let ``OfTargetRal_PositiveInputProducesValidNumbers``() =
    let fc = buildFC defaultSettings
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
    let settings = { defaultSettings with AnnualGeneralCosts = 0m }
    let fc = buildFC settings
    let res : RalResult = computeRal (OfDailyNet 100m) fc
    test <@ res.AnnualGross > 40000m && res.AnnualGross < 60000m @>
    test <@ res.InputDailyNet = Some 100m @>
    test <@ res.BelowThreshold = true @>

[<Test>]
let ``OfDailyNet_300EuroExceeds85kThreshold``() =
    let settings = { defaultSettings with AnnualGeneralCosts = 0m }
    let fc = buildFC settings
    let res : RalResult = computeRal (OfDailyNet 300m) fc
    test <@ res.BelowThreshold = false @>
    test <@ res.AnnualGross > 85000m @>

[<Test>]
let ``OfDailyNet_NegativeOrZero_returns_zero``() =
    let fc = buildFC defaultSettings
    let res : RalResult = computeRal (OfDailyNet 0m) fc
    test <@ abs res.AnnualGross = 0m @>
    test <@ abs res.AnnualNet = 0m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year1_returns_5percent``() =
    let actual = SettingsValidator.resolveSubstituteTaxRate 1
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year3_returns_5percent``() =
    let actual = SettingsValidator.resolveSubstituteTaxRate 3
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year5_returns_5percent``() =
    let actual = SettingsValidator.resolveSubstituteTaxRate 5
    test <@ actual = 0.05m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year6_returns_15percent``() =
    let actual = SettingsValidator.resolveSubstituteTaxRate 6
    test <@ actual = 0.15m @>

[<Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year10_returns_15percent``() =
    let actual = SettingsValidator.resolveSubstituteTaxRate 10
    test <@ actual = 0.15m @>

[<Test>]
let ``ResolveInps_Rate_Returns26Percent_anyYear``() =
    let actual = SettingsValidator.resolveInpsRate 1
    test <@ actual = 0.26m @>

// ---- Round-trip precision tests for OfDailyNet binary search ----

[<Test>]
let ``OfDailyNet_RoundTrip_AnnualNetOver365_matches_dailyNet_within_epsilon``() =
    let testCases = [ 10m; 50m; 100m; 150m; 200m; 233m; 500m; 1000m ]
    for dailyNet in testCases do
        let fc = buildFC defaultSettings
        let res : RalResult = computeRal (OfDailyNet dailyNet) fc
        let netPerDay = res.AnnualNet / 365.0m
        test <@ abs (netPerDay - dailyNet) < 0.05m @>

[<Test>]
let ``OfDailyNet_RoundTrip_SmallAmounts_converge_without_stalling``() =
    let testCases = [ 0.01m; 0.10m; 1m; 5m ]
    for dailyNet in testCases do
        let fc = buildFC defaultSettings
        let res : RalResult = computeRal (OfDailyNet dailyNet) fc
        test <@ res.AnnualGross >= 0m @>
        test <@ res.AnnualNet >= 0m @>
        let netPerDay = if res.AnnualNet = 0m then 0m else res.AnnualNet / 365.0m
        test <@ abs (netPerDay - dailyNet) < 0.05m @>

[<Test>]
let ``OfDailyNet_RoundTrip_HighCostsDontBreakConvergence``() =
    let highCostSettings = { defaultSettings with AnnualGeneralCosts = 50000m }
    let fc = buildFC highCostSettings
    let res : RalResult = computeRal (OfDailyNet 200m) fc
    let netPerDay = res.AnnualNet / 365.0m
    test <@ abs (netPerDay - 200m) < 0.05m @>
    test <@ res.CostsDeduction <= res.RedditoImponibile @>

[<Test>]
let ``OfDailyNet_RoundTrip_ZeroCosts_roundtrips_accurately``() =
    let zeroCostSettings = { defaultSettings with AnnualGeneralCosts = 0m }
    let fc = buildFC zeroCostSettings
    let res : RalResult = computeRal (OfDailyNet 150m) fc
    let netPerDay = res.AnnualNet / 365.0m
    test <@ abs (netPerDay - 150m) < 0.05m @>