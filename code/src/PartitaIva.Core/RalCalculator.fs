module PartitaIva.Core.RalCalculator

// ============================================================
// RAL (Retribuzione Annua Lorda) Calculator
// ============================================================
// 
// Purpose: Given a desired DAILY NET amount or TARGET RAL,
//          compute all equivalent figures under Regime Forfettario rules.
//
// Formula chain:
//   1. Fatturato (gross invoiced) -> apply coefficiente redditivita
//   2. Reddito Imponibile = Fatturato x coefficiente redditivita
//   3. INPS = Reddito Imponibile x aliquota INPS
//   4. Base imponibile = Reddito Imponibile - INPS - costi generali deducibili
//   5. Imposta sostitutiva = Base imponibile x aliquota sostitutiva
//   6. Netto annuo = Fatturato - INPS - imposta sostitutiva
//
// EUR 85k threshold applies to FATTURATO (gross invoiced), NOT net.
// ============================================================

/// Input mode for RAL computation.
type InputMode =
    /// User provides desired daily NET -> find equivalent gross/RAL.
    | OfDailyNet of dailyNet : decimal
    /// User provides desired annual GROSS (target RAL) -> derive everything.
    | OfTargetRal of targetRal : decimal

/// Full configuration combining user settings + derived fiscal parameters.
type FullConfig = {
    User                    : Settings
    CoefficienteRedditivita : decimal
    AliquotaINPS            : decimal
    AliquotaSostitutive     : decimal
}

/// Complete result of an RAL computation.
type RalResult = {
    /// Original input daily NET (if provided via OfDailyNet).
    InputDailyNet      : decimal option
    /// Computed daily GROSS invoice amount.
    DailyGross         : decimal
    /// Gross annual revenue (fatturato) = equivalent RAL.
    AnnualGross        : decimal
    /// Taxable income after applying profitability coefficient.
    RedditoImponibile  : decimal
    /// INPS contributions due on reddito imponibile.
    InpsContributions  : decimal
    /// Deduction for general costs (capped at reddito imponibile).
    CostsDeduction     : decimal
    /// Final tax base after all deductions.
    TaxableBase        : decimal
    /// Substitute tax owed on taxable base.
    SubstituteTax      : decimal
    /// Final net annual amount remaining.
    AnnualNet          : decimal
    /// Whether total fatturato stays below EUR 85k threshold.
    BelowThreshold     : bool
}

let private euro85k = 85000m

/// Build a FullConfig from Settings, deriving all rates automatically
/// via SettingsValidator.
let buildFullConfig (settings : Settings) : FullConfig = {
    User = settings
    CoefficienteRedditivita = SettingsValidator.resolveCoefficient settings.AtecoCode
    AliquotaINPS            = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    AliquotaSostitutive     = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva
}

/// Internal helper: given ANNUAL GROSS, compute the resulting NET.
let private netFromAnnualGross (annualGross : decimal) (fc : FullConfig) : decimal =
    let ri = annualGross * fc.CoefficienteRedditivita
    let ip = ri * fc.AliquotaINPS
    let cd = min fc.User.AnnualGeneralCosts ri
    let tb = max 0m (ri - ip - cd)
    annualGross - ip - (tb * fc.AliquotaSostitutive)

/// Compute the full RAL result given an INPUT MODE and FULL CONFIGURATION.
let computeRal (input : InputMode) (config : FullConfig) : RalResult =
    match input with

    | OfTargetRal targetRal ->
        // FORWARD: user specified desired gross annual salary.
        let annualGross = targetRal
        let dailyGross  = targetRal / 365.0m

        let ri = annualGross * config.CoefficienteRedditivita
        let ip = ri * config.AliquotaINPS
        let cd = min config.User.AnnualGeneralCosts ri
        let tb = max 0m (ri - ip - cd)

        {
            InputDailyNet      = None
            DailyGross         = dailyGross
            AnnualGross        = annualGross
            RedditoImponibile  = ri
            InpsContributions  = ip
            CostsDeduction     = cd
            TaxableBase        = tb
            SubstituteTax      = tb * config.AliquotaSostitutive
            AnnualNet          = annualGross - ip - (tb * config.AliquotaSostitutive)
            BelowThreshold     = annualGross <= euro85k
        }

    | OfDailyNet dailyNetAmount when dailyNetAmount <= 0m ->
        // ZERO or NEGATIVE -> return zeroed-out result.
        {
            InputDailyNet      = Some dailyNetAmount
            DailyGross         = 0m
            AnnualGross        = 0m
            RedditoImponibile  = 0m
            InpsContributions  = 0m
            CostsDeduction     = 0m
            TaxableBase        = 0m
            SubstituteTax      = 0m
            AnnualNet          = 0m
            BelowThreshold     = true
        }

    | OfDailyNet dailyNetAmount ->
        // BACKWARD: find annual GROSS that yields this DAILY NET.
        // Target annual net = daily net x 365 (every calendar day).
        let targetAnnualNet = dailyNetAmount * 365.0m

        // Binary search for the annual GROSS whose computed NET equals targetAnnualNet.
        // Dynamic upper bound: 3x target net plus costs covers even the lowest coefficients.
        let mutable lo = 0m
        let mutable hi = max 1000m (targetAnnualNet * 3m + config.User.AnnualGeneralCosts)

        let mutable iter = 0
        while iter < 100 && hi - lo >= 0.01m do
            let mid = (lo + hi) / 2m
            let netAtMid = netFromAnnualGross mid config
            if netAtMid > targetAnnualNet then hi <- mid else lo <- mid
            iter <- iter + 1

        let finalAnnualGross = (lo + hi) / 2m

        let ri = finalAnnualGross * config.CoefficienteRedditivita
        let ip = ri * config.AliquotaINPS
        let cd = min config.User.AnnualGeneralCosts ri
        let tb = max 0m (ri - ip - cd)
        let st = tb * config.AliquotaSostitutive

        {
            InputDailyNet      = Some dailyNetAmount
            DailyGross         = finalAnnualGross / 365.0m
            AnnualGross        = finalAnnualGross
            RedditoImponibile  = ri
            InpsContributions  = ip
            CostsDeduction     = cd
            TaxableBase        = tb
            SubstituteTax      = st
            AnnualNet          = finalAnnualGross - ip - st
            BelowThreshold     = finalAnnualGross <= euro85k
        }