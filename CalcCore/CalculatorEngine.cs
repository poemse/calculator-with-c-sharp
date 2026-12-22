using System;
using System.Globalization;

namespace CalcCore
{
    /// <summary>
    /// The four basic binary operations.
    /// </summary>
    public enum CalcOp
    {
        None = 0,
        Add,
        Subtract,
        Multiply,
        Divide,
        Modulo
    }

    /// <summary>
    /// Locale-independent calculator engine with no UI dependency.
    /// Fixes the legacy issues: division by zero, culture-sensitive parsing,
    /// duplicate decimal point, and repeated "=" behaviour.
    /// All parsing/formatting uses InvariantCulture so the "." decimal button
    /// behaves identically on every regional setting (including fa-IR / de-DE).
    /// </summary>
    public sealed class CalculatorEngine
    {
        private const char DecimalSep = '.';
        private const int MaxDisplayLength = 16;

        public string Display { get; private set; } = "0";
        public bool HasError { get; private set; }

        private double _accumulator;
        private CalcOp _pending = CalcOp.None;
        private bool _startNewEntry = true;
        private CalcOp _lastOp = CalcOp.None;
        private double _lastOperand;

        public void Clear()
        {
            Display = "0";
            HasError = false;
            _accumulator = 0;
            _pending = CalcOp.None;
            _startNewEntry = true;
            _lastOp = CalcOp.None;
            _lastOperand = 0;
        }

        public void ClearEntry()
        {
            if (HasError)
            {
                Clear();
                return;
            }
            Display = "0";
            _startNewEntry = true;
        }

        public void PressDigit(char d)
        {
            if (d < '0' || d > '9')
                return;

            if (HasError)
                Clear();

            if (_startNewEntry)
            {
                Display = d.ToString(CultureInfo.InvariantCulture);
                _startNewEntry = false;
                // A genuinely new number started after a completed calculation
                // (no pending operator): invalidate the previous repeat-equals state
                // so the new entry is independent.
                if (_pending == CalcOp.None)
                {
                    _lastOp = CalcOp.None;
                    _lastOperand = 0;
                }
                return;
            }

            if (Display == "0")
                Display = d.ToString(CultureInfo.InvariantCulture);
            else if (Display == "-0")
                Display = "-" + d.ToString(CultureInfo.InvariantCulture);
            else if (Display.Length < MaxDisplayLength)
                Display += d.ToString(CultureInfo.InvariantCulture);
        }

        public void PressDecimal()
        {
            if (HasError)
                Clear();

            if (_startNewEntry)
            {
                Display = "0" + DecimalSep;
                _startNewEntry = false;
                if (_pending == CalcOp.None)
                {
                    _lastOp = CalcOp.None;
                    _lastOperand = 0;
                }
                return;
            }

            if (Display.IndexOf(DecimalSep) < 0 && Display.Length < MaxDisplayLength)
                Display += DecimalSep;
        }

        public void PressOperator(CalcOp op)
        {
            if (op == CalcOp.None)
                return;

            if (HasError)
                return;

            double current = ParseDisplay();

            if (_pending != CalcOp.None)
            {
                if (_startNewEntry)
                {
                    // Operator changed before a new number was typed: just swap the operator.
                    _pending = op;
                    return;
                }

                if (!Apply(_accumulator, current, _pending, out _accumulator))
                    return; // error raised
            }
            else
            {
                _accumulator = current;
            }

            _pending = op;
            _startNewEntry = true;
            Display = Format(_accumulator);
        }

        public void PressEquals()
        {
            if (HasError)
                return;

            double current = ParseDisplay();

            if (_pending != CalcOp.None)
            {
                if (!Apply(_accumulator, current, _pending, out _accumulator))
                    return;
                _lastOp = _pending;
                _lastOperand = current;
                _pending = CalcOp.None;
            }
            else if (_lastOp != CalcOp.None)
            {
                if (!Apply(_accumulator, _lastOperand, _lastOp, out _accumulator))
                    return;
            }
            else
            {
                _accumulator = current;
            }

            Display = Format(_accumulator);
            _startNewEntry = true;
        }

        public void Backspace()
        {
            if (HasError)
            {
                Clear();
                return;
            }
            if (_startNewEntry)
                return;

            if (Display.Length <= 1 || (Display.Length == 2 && Display[0] == '-'))
            {
                Display = "0";
                _startNewEntry = true;
                return;
            }

            Display = Display.Substring(0, Display.Length - 1);
            if (Display.Length == 0 || Display == "-")
            {
                Display = "0";
                _startNewEntry = true;
            }
        }

        public void Negate()
        {
            if (HasError)
                return;
            if (Display == "0")
                return;

            if (Display.StartsWith("-", StringComparison.Ordinal))
                Display = Display.Substring(1);
            else
                Display = "-" + Display;
        }

        // Percent (Windows-style):
        //  - with a pending + or -:  A + B%  ->  B percent of A  (100 - 10% = 90)
        //  - otherwise (standalone, or pending * /):  B%  ->  B / 100  (25% = 0.25)
        public void Percent()
        {
            if (HasError)
            {
                Clear();
                return;
            }

            double current = ParseDisplay();
            double v;
            if (_pending == CalcOp.Add || _pending == CalcOp.Subtract)
                v = _accumulator * current / 100.0;
            else
                v = current / 100.0;

            if (double.IsNaN(v) || double.IsInfinity(v))
            {
                SetError("Invalid input");
                return;
            }

            Display = Format(v);
            _startNewEntry = false;
        }

        // Recall loads a previously saved value as the current entry (validated).
        public void Recall(string value)
        {
            if (HasError)
                Clear();

            if (!string.IsNullOrEmpty(value) &&
                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) &&
                !double.IsNaN(v) && !double.IsInfinity(v))
            {
                Display = Format(v);
                _startNewEntry = true;
            }
        }

        private double ParseDisplay()
        {
            if (double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                return v;
            return 0;
        }

        private bool Apply(double a, double b, CalcOp op, out double result)
        {
            switch (op)
            {
                case CalcOp.Add:
                    result = a + b;
                    break;
                case CalcOp.Subtract:
                    result = a - b;
                    break;
                case CalcOp.Multiply:
                    result = a * b;
                    break;
                case CalcOp.Divide:
                    if (b == 0)
                    {
                        SetError("Cannot divide by zero");
                        result = 0;
                        return false;
                    }
                    result = a / b;
                    break;
                case CalcOp.Modulo:
                    if (b == 0)
                    {
                        SetError("Cannot divide by zero");
                        result = 0;
                        return false;
                    }
                    result = a % b;
                    break;
                default:
                    result = a;
                    break;
            }

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                SetError("Invalid input");
                result = 0;
                return false;
            }
            return true;
        }

        private void SetError(string message)
        {
            HasError = true;
            Display = message;
            _accumulator = 0;
            _pending = CalcOp.None;
            _lastOp = CalcOp.None;
            _lastOperand = 0;
            _startNewEntry = true;
        }

        private static string Format(double v)
        {
            if (v == 0)
                return "0";

            string s = v.ToString("G15", CultureInfo.InvariantCulture);

            if (s.IndexOf('E') >= 0 || s.IndexOf('e') >= 0)
                return s;

            if (s.IndexOf(DecimalSep) >= 0)
                s = s.TrimEnd('0').TrimEnd(DecimalSep);

            if (s.Length > MaxDisplayLength)
                s = v.ToString("G" + (MaxDisplayLength - 3), CultureInfo.InvariantCulture);

            return s;
        }
    }
}
