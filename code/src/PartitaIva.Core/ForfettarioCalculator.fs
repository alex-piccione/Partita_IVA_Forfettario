module PartitaIva.Core.ForfettarioCalculator

// ============================================================
// Regime Forfettario Calculation Engine
// ============================================================
// 
// Formulas based on official regulations:
//   RedditoImponibile = Ricavi * CoefficienteRedditivita
//   INPS              = RedditoImponibile * AliquotaINPS
//   TaxableBase       = RedditoImponibile - INPS  (deducible if paid same year)
//   SubstituteTax     = TaxableBase * AliquotaSostitutive
//   Net               = Ricavi - INPS - SubstituteTax
//
// Derived inverse:
//   Net = Gross * [1 - C*I - C*(1-I)*T]
//   Gross = Net / [1 - C*I - C*(1-I)*T]
// ============================================================

/// Calculate net amount from a given gross invoice amount.
let calculateNetFromGross (gross:decimal) (settings:Settings) : decimal =
    let c = SettingsValidator.resolveCoefficient settings.AtecoCode
    let i = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    let t = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva
    
    let redditoImponibile = gross * c
    let inpsContributions  = redditoImponibile * i
    let taxableBase        = redditoImponibile - inpsContributions
    let substituteTax      = taxableBase * t
    
    gross - inpsContributions - substituteTax

/// Inverse solver: given desired net, compute required gross invoice amount.
let calculateGrossFromNet (net:decimal) (settings:Settings) : decimal =
    let c = SettingsValidator.resolveCoefficient settings.AtecoCode
    let i = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    let t = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva
    
    let denominator = 1.0m - (c * i) - (c * (1.0m - i) * t)
    
    if denominator <= 0.0m then
        failwith "Invalid configuration: deductions exceed revenue."
    else
        net / denominator

/// Annualize daily amounts by multiplying by total billable days in a year.
let annualizeDaily (dailyAmount:decimal) (billableDaysPerYear:int) : decimal =
    dailyAmount * decimal billableDaysPerYear

/// Check whether annual ricavi stay below the €85,000 threshold.
let isBelowThreshold (annualRicci:decimal) : bool =
    annualRicci < 85000.0m

/// Full report: given target daily net, produce all relevant figures.
type ForfettarioResult = {
    // --- Input parameters (what was used for this calculation) ---
    AnnualGeneralCosts   : decimal      // User-configured annual overheads
    
    // --- Computed results ---
    DailyNet             : decimal
    DailyGross           : decimal
    AnnualGross          : decimal
    EstimatedRedditoImponibile : decimal
    EstimatedINPS        : decimal
    CostsDeduction       : decimal      // Actual deduction (capped at reddito imponibile)
    EstimatedSubstituteTax : decimal
    EstimatedAnnualNet   : decimal
    BelowThreshold       : bool
}

let calculateForfettario (dailyNet:decimal) (settings:Settings) : ForfettarioResult =
    let dailyGross = calculateGrossFromNet dailyNet settings
    
    let annualGross  = annualizeDaily dailyGross settings.EffectiveWorkdaysPerYear
    let annualNet    = annualizeDaily dailyNet settings.EffectiveWorkdaysPerYear
    
    let c = SettingsValidator.resolveCoefficient settings.AtecoCode
    let i = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    let t = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva
    
    let redditoImponibile = annualGross * c
    let inpsContributions  = redditoImponibile * i
    let costsDeduction = min settings.AnnualGeneralCosts redditoImponibile
    let taxableBase        = redditoImponibile - inpsContributions - costsDeduction
    let substituteTax      = taxableBase * t
    
    {
        AnnualGeneralCosts       = settings.AnnualGeneralCosts
        DailyNet                 = dailyNet
        DailyGross               = dailyGross
        AnnualGross              = annualGross
        EstimatedRedditoImponibile = redditoImponibile
        EstimatedINPS            = inpsContributions
        CostsDeduction           = costsDeduction
        EstimatedSubstituteTax   = substituteTax
        EstimatedAnnualNet       = annualNet
        BelowThreshold           = isBelowThreshold annualGross
    }
