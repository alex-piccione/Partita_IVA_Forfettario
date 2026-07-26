namespace PartitaIva.Core

open System.IO
open System.Text.Json

module SettingsManager =

    [<Literal>]
    private EnvVarName = "PARTITAIVA_SETTINGS_FILE"

    [<Literal>]
    private FileName = "settings.json"

    // ------------------------------------------------------------------
    // Path resolution helpers
    // ------------------------------------------------------------------

    /// Resolve the absolute path where settings should be read/written.
    /// Priority: explicit arg → env var → exe-dir → null (use defaults).
    private resolvePath (explicitPath:string option) : string option =
        match explicitPath with
        | Some p when File.Exists p -> Some (Path.GetFullPath p)
        | Some _ -> None
        | None ->
            match Environment.GetEnvironmentVariable EnvVarName with
            | null | "" -> None
            | p when File.Exists p -> Some (Path.GetFullPath p)
            | _ -> None
        | None ->
            let baseDir = AppContext.BaseDirectory
            let candidate = Path.Combine(baseDir, FileName)
            if File.Exists candidate then Some (Path.GetFullPath candidate) else None

    // ------------------------------------------------------------------
    // JSON options
    // ------------------------------------------------------------------

    private jsonOptions : JsonSerializerOptions =
        {
            PropertyNamingPolicy      = JsonNamingPolicy.CamelCase
            WriteIndented             = true
            PropertyNameCaseInsensitive = true
        }

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// Load settings from disk or return defaults.
    /// Validates loaded config; returns defaults on any error.
    let Load ?(path:string) : Settings =
        match resolvePath path with
        | None ->
            eprintfn "[warn] No settings file found — using embedded defaults."
            Settings.defaultSettings
        | Some filePath ->
            try
                let raw = File.ReadAllText filePath
                let parsed = JsonSerializer.Deserialize<Settings>(raw, jsonOptions) |> Option.ofObj
                match parsed with
                | Some cfg ->
                    match Settings.validate cfg with
                    | Ok validated -> validated
                    | Error errs ->
                        for err in errs do
                            eprintfn "[error] Validation failed: %s" err
                        Settings.defaultSettings
                | None ->
                    eprintfn "[error] Failed to deserialize settings.json."
                    Settings.defaultSettings
            with ex ->
                eprintfn "[error] Could not read '%s': %A" filePath ex
                Settings.defaultSettings

    /// Persist a configuration object to disk at the resolved location.
    let Save (config:Settings) ?(path:string) : unit =
        let targetPath =
            match resolvePath path with
            | Some p -> p
            | None ->
                let baseDir = AppContext.BaseDirectory
                Path.Combine(baseDir, FileName)
        let serialized = JsonSerializer.Serialize(config, jsonOptions)
        File.WriteAllText(targetPath, serialized)
