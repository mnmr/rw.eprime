# Mod test history

| Date | Mod | Version | Quality Jobs | Tested | Outcome |
|---|---|---|---|---|---|
| 2026-11-23 | NANAME Floors | 3293767181 (2026-11-22) | 1.2.10 | Build-copy of a bed blueprint with a quality plan (real copy hotkey and click, two-cell placement, copy of a completed bed) on 1.7 after the single-player native-placement fix (`temp/copy-hang/evidence/fixed-all-9f27d7f7…`; failing before the fix: `all-dbf08745…`) | Passed: copies placed with their plan, the copy tool stays usable and the UI keeps drawing. |
| 2026-11-23 | Vanilla Gravship Expanded - Chapter 1 | 3609835606 (2026-11-22) | 1.2.10 | Same build-copy scenario with VEF, with and without NANAME (`temp/copy-hang/evidence/fixed-all-9f27d7f7…`, `fixed-nonaname-2eeea2ad…`) | Passed: copy placed with its plan, UI intact; VGE is not involved. |
| 2026-11-22 | NANAME Floors | 3293767181 (2026-11-22) | 1.2.10 | Build-copy of a bed blueprint with a quality plan, real copy hotkey and click on 1.7 (`temp/copy-hang/evidence/all-dbf08745…`, control `nonaname-13e4ea31…`) | Failed: placing the copy nulls the shared copy designator (QJ prefix skips NANAME's prefix, its postfix restores null), UI stops drawing; without NANAME or without QJ it works. |
| 2026-11-22 | Vanilla Gravship Expanded - Chapter 1 | 3609835606 (2026-11-22) | 1.2.10 | Same build-copy scenario with VEF; control without NANAME keeps VGE (`temp/copy-hang/evidence/nonaname-13e4ea31…`) | Passed: copy placed with its plan, UI intact; VGE is not involved. |
