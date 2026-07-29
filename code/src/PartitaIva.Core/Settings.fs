namespace PartitaIva.Core

/// User-provided settings persisted in settings.json.
type Settings = {
    /// How many years the business has been active (affects tax rates).
    YearsOfPartitaIva      : int
    /// Revenue from the previous year (in EUR), crucial for determining eligibility thresholds.
    PreviousYearFatturato  : decimal
    /// Total effective billable days per year (e.g., 220). Used to convert daily net/gross into annual figures.
    EffectiveWorkdaysPerYear : int
    /// Estimated annual overheads/expenses.
    AnnualGeneralCosts     : decimal
    /// The NACE-like classification code defining the type of professional service provided.
    AtecoCode              : string
}

module SettingsValidator =

    /// Default values for every field.
    let defaultSettings : Settings = {
        YearsOfPartitaIva       = 1
        PreviousYearFatturato   = 0m
        EffectiveWorkdaysPerYear = 220
        AnnualGeneralCosts      = 0m
        AtecoCode               = "62.01"
    }

    // ------------------------------------------------------------------
    // Validation rules
    // ------------------------------------------------------------------

    let private knownCodes =
        [ "62.01"; "62.02"; "62.03"; "62.09"; "62.10"; "62.11"; "62.12"
          "62.13"; "62.14"; "62.15"; "62.19"; "62.20"; "62.29"; "62.30"
          "62.39"; "63.11"; "63.12"; "63.19"; "63.21"; "63.29"; "63.99" ]
        |> Set.ofList

    /// Validate all fields; returns errors or validated settings.
    let validate (cfg:Settings) : Result<Settings,string list> =
        let errs = ResizeArray<string>()
        
        if cfg.YearsOfPartitaIva < 0 then errs.Add "Years must be >= 0"
        if cfg.PreviousYearFatturato < 0m then errs.Add "Fatturato must be >= 0"
        if cfg.EffectiveWorkdaysPerYear <= 0 then errs.Add "Effective workdays must be > 0"
        if cfg.AnnualGeneralCosts < 0m then errs.Add "Annual costs must be >= 0"
        if Set.contains cfg.AtecoCode knownCodes |> not then errs.Add "Unknown ATECO code"
        
        match errs.Count with
        | 0 -> Ok cfg
        | _ -> Error (errs |> List.ofSeq)


    // ------------------------------------------------------------------
    // Derived rates helpers (used by both toFullConfig and RalCalculator)
    // ------------------------------------------------------------------

    /// Resolve substitute tax rate based on years into activity.
    let resolveSubstituteTaxRate (years:int) : decimal =
        if years <= 5 then 0.05m else 0.15m

    /// Resolve INPS Gestione Separata rate — simplified mapping.
    let resolveInpsRate (_years:int) : decimal =
        0.26m

    /// Map ATECO code to profitability coefficient.
    let resolveCoefficient (code:string) : decimal =
        match code with
        | "62.09" | "63.99" -> 0.78m   // specific coefficients first
        | _                 -> 0.67m   // fallback default
