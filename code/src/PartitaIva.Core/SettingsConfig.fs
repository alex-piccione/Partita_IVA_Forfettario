namespace PartitaIva.Core

open System.Text.Json

/// User-provided settings persisted in settings.json.
type Settings = {
    YearsOfPartitaIva : int
    PreviousYearFatturato : decimal
    WorkingDaysPerMonth : float
    HolidayAccrualPerMonth : float
    AnnualGeneralCosts : decimal
    AtecoCode : string
}

module Settings =

    /// Default values for every field.
    let defaultSettings : SettingsConfig = {
        YearsOfPartitaIva      = 1
        PreviousYearFatturato  = 0m
        WorkingDaysPerMonth    = 22.0
        HolidayAccrualPerMonth = 2.5
        AnnualGeneralCosts     = 0m
        AtecoCode              = "62.01"
    }

    // ------------------------------------------------------------------
    // Validation rules
    // ------------------------------------------------------------------

    private validateYears (y:int) : Result<int,string list> =
        if y >= 0 then Ok y else Error ["Years must be >= 0"]

    private validateFatturato (f:decimal) : Result<decimal,string list> =
        if f >= 0m then Ok f else Error ["Fatturato must be >= 0"]

    private validateWorkingDays (d:float) : Result<float,string list> =
        if d > 0.0 then Ok d else Error ["Working days must be > 0"]

    private validateHolidays (h:float) : Result<float,string list> =
        if h >= 0.0 then Ok h else Error ["Holiday accrual must be >= 0"]

    private validateCosts (c:decimal) : Result<decimal,string list> =
        if c >= 0m then Ok c else Error ["Annual costs must be >= 0"]

    private knownCodes = set [ "62.01"; "62.02"; "62.09"; "62.10"; "62.11"; "62.12"; "62.13"; "62.14"; "62.15"; "62.19"; "62.20"; "62.29"; "62.30"; "62.39"; "63.11"; "63.12"; "63.19"; "63.21"; "63.29"; "63.99" ]

    private validateAteco (a:string) : Result<string,string list> =
        if a |> Set.contains >> knownCodes then Ok a else Error ["Unknown ATECO code"]

    /// Validate all fields; returns errors or validated settings.
    let validate (cfg:Settings) : Result<Settings,string list> =
        let errs =
            [ yield! validateYears cfg.YearsOfPartitaIva |> Result.toList
              yield! validateFatturato cfg.PreviousYearFatturato |> Result.toList
              yield! validateWorkingDays cfg.WorkingDaysPerMonth |> Result.toList
              yield! validateHolidays cfg.HolidayAccrualPerMonth |> Result.toList
              yield! validateCosts cfg.AnnualGeneralCosts |> Result.toList
              yield! validateAteco cfg.AtecoCode |> Result.toList ]
        match errs with
        | [] -> Ok cfg
        | _  -> Error errs

    // ------------------------------------------------------------------
    // Derived FullConfig builder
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
        | "62.01" | "62.02" | "62.03" | "62.10" | "62.11" | "62.12" | "62.13" | "62.14" | "62.15" | "62.19" | "62.20" | "62.29" | "62.30" | "62.39" | "63.11" | "63.12" | "63.19" | "63.21" | "63.29" | "63.99" | "70.22" | "85" | "86" | "87" | "88" | "89" | "90" | "91" | "92" | "93" | "94" | "95" | "96" | "97" | "98" | "99" -> 0.67m
        | "62.09" | "63.99" -> 0.78m
        | _                 -> 0.67m   // fallback default

    type FullConfig = {
        User                   : SettingsConfig
        CoefficienteRedditivita : decimal
        AliquotaINPS           : decimal
        AliquotaSostitutive     : decimal
    }

    /// Build FullConfig from user-provided settings by deriving fiscal rates.
    let toFullConfig (cfg:Settings) : FullConfig
        {
            User                    = cfg
            CoefficienteRedditivita = resolveCoefficient cfg.AtecoCode
            AliquotaINPS            = resolveInpsRate cfg.YearsOfPartitaIva
            AliquotaSostitutive     = resolveSubstituteTaxRate cfg.YearsOfPartitaIva
        }
