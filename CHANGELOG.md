# Changelog

All notable changes to this project are documented here.

## 1.0.0

Modernization pass over the original `WindowsFormsApp1` calculator.

### Architecture
- Extracted all numeric logic from the form into a UI-free, testable `CalcCore` library (`CalculatorEngine`).
- Added `CalcCore.Tests` (xUnit) with 28 tests covering operations and the fixed bugs.
- Kept a faithful `LegacyCalculatorEngine` port purely so the bug-catching tests can prove they fail on the old logic.

### Fixes
- Division by zero is now reported as an error instead of leaking `Infinity`/`NaN` into the display.
- All parsing/formatting uses `InvariantCulture`, so the decimal `.` behaves correctly on every regional setting (previously broke on fa-IR / de-DE).
- Duplicate decimal points are ignored (previously produced malformed values).
- Repeated `=` now repeats the last operation.
- The key-press animation no longer blocks the UI thread (was `Task.Delay(...).Wait()`).

### UI
- Migrated the project to a modern SDK-style `.NET 8` WinForms build.
- Replaced absolute positioning with a responsive `TableLayoutPanel` grid.
- Windows 11-style dark theme, rounded keys, right-aligned auto-fitting display, proper `× − ÷` glyphs.
- High-DPI (PerMonitorV2) enabled.
- Full keyboard support: top-row and numpad digits, operators (including `Shift` combinations), `Enter`, `Backspace`, `Esc`, `F9`.
- `MOD`, `%`, and `S` are honestly disabled placeholders.

### Cleanup
- Renamed Persian-transliterated control identifiers to English.
- Removed unused `Properties/` scaffolding, the empty `Form1.resx`, and the obsolete `App.config`.
- Split documentation into separate English and Persian READMEs.
