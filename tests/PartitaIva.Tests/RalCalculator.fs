module RalCalculatorTests

open NUnit.Framework
open Swensen.Unquote
open PartitaIva.Core.RalCalculator

// ---- RAL Calculator tests ----

[<NUnit.Framework.Test>]
let ``OfTargetRal_CostDeductionCappedAtRedditoImponibile``() =
    let highCosts = 999999m
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig ()
             |> fun x -> { x with YearsIntoActivity = 1; AnnualGeneralCosts = highCosts }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 100000m) fc
    let cd : decimal = res.CostsDeduction
    let ri : decimal = res.RedditoImponibile
    test <@ cd <= ri @>
    test <@ res.TaxableBase >= 0m @>

[<NUnit.Framework.Test>]
let ``OfTargetRal_ZeroReturnsZeroAllFields``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig () |> fun x -> { x with YearsIntoActivity = 1 }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 0m) fc
    test <@ res.AnnualGross = 0m @>
    test <@ res.DailyGross = 0m @>
    test <@ res.RedditoImponibile = 0m @>
    test <@ res.InpsContributions = 0m @>
    test <@ res.SubstituteTax = 0m @>
    test <@ res.AnnualNet = 0m @>
    test <@ res.BelowThreshold = true @>

[<NUnit.Framework.Test>]
let ``OfTargetRal_At85kIsBelowThreshold_true``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig () |> fun x -> { x with YearsIntoActivity = 1 }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 85000m) fc
    test <@ res.BelowThreshold = true @>

[<NUnit.Framework.Test>]
let ``OfTargetRal_Above85kIsBelowThreshold_false``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig () |> fun x -> { x with YearsIntoActivity = 1 }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 85001m) fc
    test <@ res.BelowThreshold = false @>

[<NUnit.Framework.Test>]
let ``OfTargetRal_PositiveInputProducesValidNumbers``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig () |> fun x -> { x with YearsIntoActivity = 1 }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfTargetRal 60000m) fc
    test <@ res.AnnualGross = 60000m @>
    test <@ res.DailyGross > 0m @>
    test <@ res.RedditoImponibile > 0m @>
    test <@ res.InpsContributions > 0m @>
    test <@ res.TaxableBase >= 0m @>
    test <@ res.SubstituteTax >= 0m @>
    test <@ res.AnnualNet > 0m @>
    test <@ res.InputDailyNet = None @>

[<NUnit.Framework.Test>]
let ``OfDailyNet_100EuroYieldsReasonableRAL``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig ()
             |> fun x -> { x with YearsIntoActivity = 1; AnnualGeneralCosts = 0m }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 100m) fc
    test <@ res.AnnualGross > 20000m && res.AnnualGross < 30000m @>
    test <@ res.InputDailyNet = Some 100m @>
    test <@ res.BelowThreshold = true @>

[<NUnit.Framework.Test>]
let ``OfDailyNet_300EuroExceeds85kThreshold``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig ()
             |> fun x -> { x with YearsIntoActivity = 1; AnnualGeneralCosts = 0m }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 300m) fc
    test <@ res.BelowThreshold = false @>
    test <@ res.AnnualGross > 85000m @>

[<NUnit.Framework.Test>]
let ``OfDailyNet_NegativeOrZero_returns_zero``() =
    let rc = PartitaIva.Core.RalCalculator.createDefaultConfig () |> fun x -> { x with YearsIntoActivity = 1 }
    let fc = buildFullConfig rc 0.67m 0.26m 0.05m
    let res : RalResult = computeRal (OfDailyNet 0m) fc
    test <@ res.AnnualGross = 0m @>
    test <@ res.AnnualNet = 0m @>

[<NUnit.Framework.Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year1_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 1
    test <@ actual = 0.05m @>

[<NUnit.Framework.Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year3_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 3
    test <@ actual = 0.05m @>

[<NUnit.Framework.Test>]
let ``ResolveSubstituteTax_Rate_FirstFiveYears_year5_returns_5percent``() =
    let actual = resolveSubstituteTaxRate 5
    test <@ actual = 0.05m @>

[<NUnit.Framework.Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year6_returns_15percent``() =
    let actual = resolveSubstituteTaxRate 6
    test <@ actual = 0.15m @>

[<NUnit.Framework.Test>]
let ``ResolveSubstituteTax_Rate_SixthYearOnwards_year10_returns_15percent``() =
    let actual = resolveSubstituteTaxRate 10
    test <@ actual = 0.15m @>

[<NUnit.Framework.Test>]
let ``ResolveInps_Rate_Returns26Percent_anyYear``() =
    let actual = resolveInpsRate 1
    test <@ actual = 0.26m @>
