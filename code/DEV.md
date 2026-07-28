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

## Console Library History

### Mire (v0.7.0) — ABANDONED

**Branch:** `feat/03_menu_settings`

**Reason:** Runtime crash — `DllNotFoundException` for `libc` when navigating with arrow keys.
The library relies on Kitty-compatible terminal features and native interop that fails outside
specific terminal environments (Ghostty). After fixing ~30 compilation errors, the application
built successfully but crashed on input.

**Decision:** Abandoned in favour of **Spectre.Console**, a mature, cross-platform .NET console
library that works on any terminal and requires no native dependencies.

### Spectre.Console — CURRENT

**Branch:** `feat/04_spectre_console`

Cross-platform, no native dependencies. Used for interactive menu, prompts, tables, and
settings editor.