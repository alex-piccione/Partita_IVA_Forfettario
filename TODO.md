# TODO

---

## In Progress: feat/08_cli_flags

**Goal:** Add CLI flags to override configuration values and optionally run calculator non-interactively.

**Steps:**
- [x] Plan flags: `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help`
- [x] Add arg parsing + `CliOverrides` record in `Program.fs`
- [x] Merge overrides into loaded settings
- [x] If `--daily-net` given, run calculator and exit immediately
- [x] If `--help` given, show usage and exit
- [x] Update interactive menu: overrides prefilled as defaults in editor
- [x] Run `dotnet test` — all 22 green
- [ ] PR → merge → CHANGELOG + TODO cleanup