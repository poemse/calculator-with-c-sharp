# Call-Culator

A modern, dark-themed desktop calculator written in C# on **.NET 8 WinForms**.

**Read this in:** English | [فارسی](README-fa.md)

![theme](assets/screenshots/calculator.png)

## Features

- Basic operations: add, subtract, multiply, divide
- Decimal point, sign toggle (+/-), backspace, clear
- Windows 11-style dark UI with rounded keys and an auto-fitting display
- Full keyboard support: numpad and top-row digits, operators, `Enter` (equals), `Backspace`, `Esc` (clear), `F9` (sign)
- Locale-independent math (parsing/formatting with `InvariantCulture`, so the `.` key works on any regional setting)
- Division-by-zero and overflow handled gracefully (no crash, no `Infinity` leaking into the display)
- Clean separation between UI and logic, with unit tests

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

The `MOD`, `%`, and `S` (save) keys are intentionally present but disabled. They are honest placeholders for future work, not broken features.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## License

See [LICENSE.txt](LICENSE.txt).
