# Changelog

All notable changes to this project are documented here.

## 1.2.1

### Fixed
- Equals after a new number or decimal now starts an independent calculation (`2 + 3 = 5`, then `7 =` gives `7`, not `8`). Repeated Equals with no new input still repeats the last operation.
- Memory persistence is atomic (temp file + in-place replace), so an interrupted write can no longer corrupt the saved file.
- A corrupted or unreadable memory file is reported instead of being silently treated as empty, and is never silently overwritten; saving stays blocked until the file is fixed.

### Tests
- Added engine regression tests for the Equals-after-new-input state (`CalcCore.Tests`).
- Added a new `WindowsFormsApp1.Tests` project with 11 `MemoryStore` tests (load states, atomic save, corruption handling, temp cleanup).

## 1.2.0

### Changed
- Percent is now Windows-style: `100 - 10%` = 90, `100 + 10%` = 110, `100 * 10%` = 10, standalone `25%` = 0.25 (previously plain divide-by-100 gave `100 - 10%` = 99.9).

### Fixed
- The history line no longer lingers after `=` when you start a new number; it clears automatically.
- You can double-click the history line to clear it at any time (it is display-only and never affects results).

## 1.1.0

New features on top of 1.0.0.

### Added
- `MOD` (modulo) operator with divide-by-zero handling.
- `%` (percent) as divide-current-entry-by-100.
- `±` (sign), `⌫` (backspace) and `CE` (clear entry) keys added to the grid.
- Memory ("note") panel on the right: save the current value, click an item to recall it into the display, and delete any item.
- Persistence: saved values are written to `%LOCALAPPDATA%\CallCulator\memory.json` and reloaded on startup.
- Engine methods `Percent()`, `Recall()`, and `CalcOp.Modulo`, covered by unit tests (45 total).
- Keyboard: `Shift+5` for `%`, `Delete` for `CE`.

### Changed
- Button grid is now 6 rows x 4 columns; `=` spans two columns.
- Display area enlarged and the auto-fit now constrains both width and height (fixes clipped numbers).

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
