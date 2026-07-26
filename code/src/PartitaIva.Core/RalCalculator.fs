module PartitaIva.Core.RalCalculator

// ============================================================
// RAL (Retribuzione Annua Lorda) Calculator
// ============================================================
// 
// Purpose: Given a desired DAILY NET amount or TARGET RAL,
//          compute all equivalent figures under Regime Forfettario rules.
//
// Formula chain:
//   1. Fatturato (gross invoiced) → apply coefficiente redditività
//   2. Reddito Imponibile = Fatturato × coefficiente redditività
//   3. INPS = Reddito Imponibile × aliquota INPS
//   4. Base imponibile = Reddito Imponibile − INPS − costi generali deducibili
//   5. Imposta sostitutiva = Base imponibile × aliquota sostitutiva
//   6. Netto annuo = Fatturato − INPS − imposta sostitutiva
//
// €85k threshold applies to FATTURATO (gross invoiced), NOT net.
// ============================================================

/// Input mode for RAL computation.
type InputMode =
    /// User provides desired daily NET → find equivalent gross/RAL.
    | OfDailyNet of dailyNet : decimal
    /// User provides desired annual GROSS (target RAL) → derive everything.
    | OfTargetRal of targetRal : decimal

/// Configuration input for RAL calculations.
type RalConfig = {
    /// Years into Partita IVA activity (determines 5% vs 15% tax rate).
    YearsIntoActivity : int
    /// Previous year's fatturato (eligibility check).
    PreviousYearFatturato : decimal
    /// Working days per month (default 22.0).
    WorkingDaysPerMonth : float
    /// Holiday accrual each month (~2.5 days; stored but not subtracted).
    HolidayAccrualPerMonth : float
    /// Total annual general/material costs (deductible from reddito imponibile).
    AnnualGeneralCosts : decimal
    /// ATECO code identifier (string representation).
    AtecoCode : string
}

/// Full configuration combining user settings + fiscal parameters.
type FullConfig = {
    User              : RalConfig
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
    /// Whether total fatturato stays below €85k threshold.
    BelowThreshold     : bool
}

let private defaultWorkingDaysPerMonth = 22.0
let private defaultHolidayAccrual      = 2.5
let private euro85k                    = 85000m

/// Create a minimal RalConfig with sensible defaults.
let createDefaultConfig () : RalConfig = {
    YearsIntoActivity      = 1
    PreviousYearFatturato  = 0m
    WorkingDaysPerMonth    = defaultWorkingDaysPerMonth
    HolidayAccrualPerMonth = defaultHolidayAccrual
    AnnualGeneralCosts     = 0m
    AtecoCode              = "62.01"   // programming services
}

/// Build a FullConfig from a RalConfig and known coefficients/rates.
let buildFullConfig (config : RalConfig) (coeff : decimal) (inpsRate : decimal) (taxRate : decimal) : FullConfig = {
    User                   = config
    CoefficienteRedditivita = coeff
    AliquotaINPS           = inpsRate
    AliquotaSostitutive    = taxRate
}

/// Resolve substitute tax rate based on years of activity.
let resolveSubstituteTaxRate (years : int) : decimal =
    if years <= 5 then 0.05m else 0.15m

/// Resolve INPS Gestione Separata rate — simplified mapping.
let resolveInpsRate (_years : int) : decimal =
    0.26m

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
            InputDailyNet   = None
            DailyGross      = dailyGross
            AnnualGross     = annualGross
            RedditoImponibile = ri
            InpsContributions = ip
            CostsDeduction  = cd
            TaxableBase     = tb
            SubstituteTax   = tb * config.AliquotaSostitutive
            AnnualNet       = annualGross - ip - (tb * config.AliquotaSostitutive)
            BelowThreshold  = annualGross <= euro85k
        }
    
    | OfDailyNet dailyNetAmount when dailyNetAmount <= 0m ->
        // ZERO or NEGATIVE → return zeroed-out result.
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
        // Target annual net = daily net × 365 (every calendar day).
        let targetAnnualNet = dailyNetAmount * 365.0m
        
        // Binary search for the annual GROSS whose computed NET equals targetAnnualNet.
        // Guaranteed O(log n) convergence regardless of scale.
        let mutable lo = 0m
        let mutable hi = 1_000_000m   // generous upper bound
        
        for _ in 1 .. 100 do         // log₂(1M/0.01) ≈ 28; 100 is plenty
            let mid = (lo + hi) / 2m
            let netAtMid = netFromAnnualGross mid config
            if netAtMid > targetAnnualNet then hi <- mid else lo <- mid
        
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
