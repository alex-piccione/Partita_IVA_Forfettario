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

type ForfettarioConfig = {
    CoefficienteRedditivita : decimal   // C — coefficient of profitability by category
    AliquotaINPS            : decimal   // I — INPS Gestione Separata rate (annual)
    AliquotaSostitutive     : decimal   // T — substitute tax rate (0.05m or 0.15m)
    YearsIntoActivity       : int       // determines which substitute tax applies
    WorkingDaysPerMonth     : float     // e.g. 22.0 (assume ~2 non-working days/month)
}

let defaultConfig : ForfettarioConfig = {
    CoefficienteRedditivita = 0.67m      // standard professional activity coefficient
    AliquotaINPS            = 0.26m      // approximate current INPS GS rate
    AliquotaSostitutive     = 0.05m      // first 5 years new professionals
    YearsIntoActivity       = 1
    WorkingDaysPerMonth     = 22.0
}

/// Deduce the correct INPS aliquota based on the current year's brackets.
/// Simplified mapping — update as brackets change annually.
let getINPSRate (years:int) : decimal =
    match years with
    | _ -> 0.26m  // placeholder; replace with yearly bracket lookup

/// Deduce the correct substitute tax rate based on years into activity.
let getSubstituteTaxRate (years:int) : decimal =
    if years <= 5 then 0.05m else 0.15m

/// Calculate net amount from a given gross invoice amount.
let calculateNetFromGross (gross:decimal) (config:ForfettarioConfig) : decimal =
    let c = config.CoefficienteRedditivita
    let i = config.AliquotaINPS
    let t = config.AliquotaSostitutive
    
    let redditoImponibile = gross * c
    let inpsContributions  = redditoImponibile * i
    let taxableBase        = redditoImponibile - inpsContributions
    let substituteTax      = taxableBase * t
    
    gross - inpsContributions - substituteTax

/// Inverse solver: given desired net, compute required gross invoice amount.
let calculateGrossFromNet (net:decimal) (config:ForfettarioConfig) : decimal =
    let c = config.CoefficienteRedditivita
    let i = config.AliquotaINPS
    let t = config.AliquotaSostitutive
    
    let denominator = 1.0m - (c * i) - (c * (1.0m - i) * t)
    
    if denominator <= 0.0m then
        failwith "Invalid configuration: deductions exceed revenue."
    else
        net / denominator

/// Annualize daily amounts using working-day dilution factor.
let annualizeDaily (dailyAmount:decimal) (workingDaysPerMonth:float) (months:int) : decimal =
    let totalWorkingDays = workingDaysPerMonth * float months
    let calendarDaysInYear = 365.0
    let ratio = totalWorkingDays / calendarDaysInYear
    dailyAmount * decimal ratio * 365.0m

/// Check whether annual ricavi stay below the €85,000 threshold.
let isBelowThreshold (annualRicci:decimal) : bool =
    annualRicci < 85000.0m

/// Full report: given target daily net, produce all relevant figures.
type Report = {
    TargetDailyNet    : decimal
    RequiredDailyGross: decimal
    RequiredAnnualGross: decimal
    EstimatedRedditoImponibile : decimal
    EstimatedINPS          : decimal
    EstimatedSubstituteTax : decimal
    EstimatedAnnualNet     : decimal
    BelowThreshold         : bool
}

let generateReport (targetDailyNet:decimal) (config:ForfettarioConfig) : Report =
    let dailyGross = calculateGrossFromNet targetDailyNet config
    
    let annualMonths = 12
    let annualGross  = annualizeDaily dailyGross config.WorkingDaysPerMonth annualMonths
    let annualNet    = annualizeDaily targetDailyNet config.WorkingDaysPerMonth annualMonths
    
    let redditoImponibile = annualGross * config.CoefficienteRedditivita
    let inpsContributions  = redditoImponibile * config.AliquotaINPS
    let taxableBase        = redditoImponibile - inpsContributions
    let substituteTax      = taxableBase * config.AliquotaSostitutive
    
    {
        TargetDailyNet           = targetDailyNet
        RequiredDailyGross       = dailyGross
        RequiredAnnualGross      = annualGross
        EstimatedRedditoImponibile = redditoImponibile
        EstimatedINPS            = inpsContributions
        EstimatedSubstituteTax   = substituteTax
        EstimatedAnnualNet       = annualNet
        BelowThreshold           = isBelowThreshold annualGross
    }
