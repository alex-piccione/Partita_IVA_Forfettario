namespace PartitaIva.Core

open System
open System.IO
open System.Text.Json

module SettingsManager =

    [<Literal>]
    let EnvVarName = "PARTITAIVA_SETTINGS_FILE"

    [<Literal>]
    let FileName = "settings.json"

    // ------------------------------------------------------------------
    // Path resolution helpers
    // ------------------------------------------------------------------

    /// Resolve the absolute path where settings should be read/written.
    /// Priority: explicit arg → env var → exe-dir → null (use defaults).
    let private resolvePath (explicitPath:string option) : string option =
        match explicitPath with
        | Some p when File.Exists p -> Some (Path.GetFullPath p)
        | Some _ -> None
        | None ->
            match Environment.GetEnvironmentVariable EnvVarName with
            | null | "" ->
                let baseDir = AppContext.BaseDirectory
                let candidate = Path.Combine(baseDir, FileName)
                if File.Exists candidate then Some (Path.GetFullPath candidate) else None
            | p when File.Exists p -> Some (Path.GetFullPath p)
            | _ -> None

    // ------------------------------------------------------------------
    // JSON options
    // ------------------------------------------------------------------

    let private makeJsonOptions () : JsonSerializerOptions =
        let opts = JsonSerializerOptions()
        opts.PropertyNamingPolicy      <- JsonNamingPolicy.CamelCase
        opts.WriteIndented             <- true
        opts.PropertyNameCaseInsensitive <- true
        opts

    // ------------------------------------------------------------------
    // Public API — uses 'path' as regular parameter (not optional '?')
    // because F# modules cannot declare optional params at top level.
    // ------------------------------------------------------------------

    /// Load settings from disk or return defaults.
    /// Validates loaded config; returns defaults on any error.
    let Load (path: string option) : Settings =
        let resolved = resolvePath path
        match resolved with
        | None ->
            eprintfn "[Attenzione] I parametri non sono stati impostati, si stanno usando i valori predefiniti."
            SettingsValidator.defaultSettings
        | Some filePath ->
            try
                let raw = File.ReadAllText filePath
                let parsed = JsonSerializer.Deserialize<Settings>(raw, makeJsonOptions ()) |> Option.ofObj
                match parsed with
                | Some cfg ->
                    match SettingsValidator.validate cfg with
                    | Ok validated -> validated
                    | Error errs ->
                        for err in errs do
                            eprintfn "[error] Validation failed: %s" err
                        SettingsValidator.defaultSettings
                | None ->
                    eprintfn "[error] Failed to deserialize settings.json."
                    SettingsValidator.defaultSettings
            with ex ->
                eprintfn "[error] Could not read '%s': %A" filePath ex
                SettingsValidator.defaultSettings

    /// Persist a configuration object to disk at the resolved location.
    let Save (config: Settings) (path: string option) : unit =
        let targetPath =
            match resolvePath path with
            | Some p -> p
            | None ->
                let baseDir = AppContext.BaseDirectory
                Path.Combine(baseDir, FileName)
        let serialized = JsonSerializer.Serialize(config, makeJsonOptions ())
        File.WriteAllText(targetPath, serialized)
