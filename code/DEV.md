# Development Documentation

Questa sezione contiene informazioni tecniche relative all'implementazione del progetto.

## Project Overview
The primary goal of this documentation is to serve as a reference for understanding the rules of the Italian tax system regarding Partita IVA, specifically the *Regime Forfettario*. The software components are designed to assist in calculations based on these rules.

## Tech Stack
- **Language:** F# (.NET 10)
- **Architecture:** Clean Architecture (Separation of Core Logic from UI)
- **Solution Format:** `.slnx`
- **Dependency Management:** Central Package Management (`Directory.Packages.props`)

## Technical Notes for Agents
**CRITICAL:** This project uses **LOCAL GIT ONLY**. There is no remote repository configured. All version control history exists solely within the local `.git` folder of this workspace. Please do not attempt to push to any remote origin unless explicitly instructed otherwise.


## UI
For now is pure Console, we will add a Windows desktop App later.

### Spectre.Console 

Cross-platform, no native dependencies. Used for interactive menu, prompts, tables, and
settings editor.




## Tecnologie

- **Linguaggio:** F# (.NET)
- **Terminale UI:** Spectre.Console
- **PDF Export:** QuestPDF
- **Test:** NUnit + Unquote

## Come eseguire

```bash
cd code
dotnet run
```

**CLI (non interattivo):**
```bash
dotnet run -- --daily-net 150 --years 3 --ateco 62.01
```