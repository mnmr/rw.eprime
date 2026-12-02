# Mod test history

| Date | Mod | Version | Readouts | Tested | Outcome |
|---|---|---|---|---|---|
| 2026-11-29 | Storage Network | 3846227962 (2026-11-29) | 1.5.10 | Fresh colony on 1.7 with a real network (two units, input station): contents alone, next to stockpiled and scattered steel, an item the game does not count, rotten meat, a stack absorbed by the input station, published panel data (`temp/storage-network/after-fix-plain-4703b8b0…`; failing before the fix: `before-fix-plain-6049fe89…`) | Passed: network contents count as stored stock and agree with the game's own readout. |
| 2026-11-29 | Storage Network | 3846227962 (2026-11-29) | 1.5.10 | Same mod with Strata: networks on two linked floors, combined resources on, off and on again (`temp/storage-network/after-fix-strata-42772a4b…`; failing before the fix: `before-fix-strata-236f8351…`) | Passed: both floors publish equal totals, each network counted once. |
| 2026-11-29 | Strata | 4.2.2 | 1.5.10 | Linked floors with Storage Network units on both, combined resources toggled (`temp/storage-network/after-fix-strata-42772a4b…`) | Passed: combined and per-floor counts follow the option immediately. |
