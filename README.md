# Call-Culator

A modern, dark-themed desktop calculator written in C# on **.NET 8 WinForms**.

**Read this in:** English | [فارسی](README-fa.md)

Article (فارسی): [poemse.com/advanced-calculator-calculator-code-in-c](https://poemse.com/advanced-calculator-calculator-code-in-c/)

![calculator](assets/screenshots/calculator.png)
![result](assets/screenshots/result.png)
![memory](assets/screenshots/memory.png)

## Features

- Operations: add, subtract, multiply, divide, **modulo (MOD)**
- **Percent (%)** in Windows style: `100 - 10%` = 90, `100 + 10%` = 110, `100 * 10%` = 10, standalone `25%` = 0.25
- Sign toggle (±), backspace (⌫), clear (C) and clear-entry (CE)
- **Memory panel** on the right: save the current value, recall it by clicking, delete any entry; saved items persist to a JSON file across restarts
- Windows 11-style dark UI with rounded keys and an auto-fitting display
- Full keyboard support: numpad and top-row digits, operators (including `Shift` combinations), `Enter`/`=` (equals), `Backspace` (⌫), `Delete` (CE), `Esc` (clear), `F9` (sign)
- Locale-independent math (parsing/formatting with `InvariantCulture`, so the `.` key works on any regional setting)
- Division-by-zero and overflow handled gracefully (no crash, no `Infinity` leaking into the display)
- Clean separation between UI and logic, with unit tests

## Memory file location

Saved values are stored at:

```
%LOCALAPPDATA%\CallCulator\memory.json
```

## Project structure

| Path | Description |
| --- | --- |
| `CalcCore/` | Calculator engine (pure logic, no UI dependency) |
| `CalcCore/LegacyCalculatorEngine.cs` | Faithful port of the old algorithm, kept only for regression-proof tests |
| `CalcCore.Tests/` | xUnit test suite |
| `WindowsFormsApp1/` | WinForms UI (`frmMain`) |

> Note: the UI project folder and namespace are still named `WindowsFormsApp1` (kept for a low-risk, behavior-preserving rename of the control identifiers only).

## Build and run

Requires the .NET 8 SDK on Windows.

```
dotnet build
dotnet test
dotnet run --project WindowsFormsApp1
```

## Not implemented yet

None of the visible keys are currently disabled; all of them work.

## Tips

- **C vs CE:** `C` clears everything (value, pending operator and the history line). `CE` clears only the number you are currently typing, keeping the running calculation.
- **History line:** the top line is display-only and never affects the result. It auto-clears when you start a new number after `=`. You can also double-click it to clear it at any time.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## License

See [LICENSE.txt](LICENSE.txt).
