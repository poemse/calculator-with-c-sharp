using System;
using System.Globalization;

namespace CalcCore
{
    /// <summary>
    /// FAITHFUL PORT of the original (pre-refactor) Form1 numeric state machine,
    /// kept ONLY so the test suite can prove that the bug-catching tests actually
    /// fail against the old, buggy logic (revert-test evidence).
    ///
    /// It intentionally reproduces the legacy defects:
    ///   - Convert.ToDouble(...) with the CURRENT culture (locale-sensitive)
    ///   - no divide-by-zero guard (yields "Infinity"/"NaN", then crashes on next parse)
    ///   - no duplicate decimal-point guard
    ///   - broken repeated "=" (adds the result to itself)
    /// DO NOT use this in the UI. It exists for regression proof only.
    /// </summary>
    public sealed class LegacyCalculatorEngine
    {
        private double _inputsOld = 0;
        private double _inputSum = 0;
        private string _check = "";
        private string _ejraAmalgar = "no";
        private bool _checkAmalgarChenge = false;

        public string Display { get; private set; } = "0";

        public void PressDigit(char d)
        {
            Addition(d.ToString(CultureInfo.InvariantCulture));
        }

        public void PressDecimal()
        {
            Addition(".");
        }

        private void Addition(string init2)
        {
            string init1 = Display;
            if (init1 == "0" && init2 != "." || _ejraAmalgar == "ok")
            {
                Display = init2;
            }
            else if (init1 == "0" && init2 == ".")
            {
                Display = "0" + init2;
            }
            else
            {
                Display = init1 + init2;
            }
            _ejraAmalgar = "no";
            _checkAmalgarChenge = true;
        }

        public void PressOperator(char op)
        {
            if (_checkAmalgarChenge)
                Mohasebe(op.ToString(CultureInfo.InvariantCulture));
            // faithful numeric side-effects of the old funcShowProgram(...) call:
            _ejraAmalgar = "ok";
            _checkAmalgarChenge = false;
            _check = op.ToString(CultureInfo.InvariantCulture);
        }

        private void Mohasebe(string avalcheck)
        {
            _inputsOld = Convert.ToDouble(Display);
            if (_check == "") _check = avalcheck;

            if (_check == "+")
            {
                if (_inputSum == 0) { Display = "" + _inputsOld; _inputSum = Convert.ToDouble(Display); }
                else { Display = "" + (_inputSum + Convert.ToDouble(Display)); _inputSum = Convert.ToDouble(Display); }
            }
            else if (_check == "*")
            {
                if (_inputSum == 0) { Display = "" + _inputsOld; _inputSum = Convert.ToDouble(Display); }
                else { Display = "" + (_inputSum * Convert.ToDouble(Display)); _inputSum = Convert.ToDouble(Display); }
            }
            else if (_check == "/")
            {
                if (_inputSum == 0) { Display = "" + _inputsOld; _inputSum = Convert.ToDouble(Display); }
                else { Display = "" + (_inputSum / Convert.ToDouble(Display)); _inputSum = Convert.ToDouble(Display); }
            }
            else if (_check == "-")
            {
                if (_inputSum == 0) { Display = "" + _inputsOld; _inputSum = Convert.ToDouble(Display); }
                else { Display = "" + (_inputSum - Convert.ToDouble(Display)); _inputSum = Convert.ToDouble(Display); }
            }
        }

        public void PressEquals()
        {
            double currentInput = Convert.ToDouble(Display);
            // funcShowProgram("=", currentInput) numeric side-effects:
            _ejraAmalgar = "ok";
            _checkAmalgarChenge = false;

            switch (_check)
            {
                case "+": Display = $"{_inputSum + currentInput}"; break;
                case "*": Display = $"{_inputSum * currentInput}"; break;
                case "/": Display = $"{_inputSum / currentInput}"; break;
                case "-": Display = $"{_inputSum - currentInput}"; break;
            }

            _inputsOld = Convert.ToDouble(Display);
            _checkAmalgarChenge = true;
            _inputSum = 0;
        }

        public void Clear()
        {
            _inputsOld = 0;
            _inputSum = 0;
            _check = "";
            _ejraAmalgar = "no";
            _checkAmalgarChenge = false;
            Display = "0";
        }
    }
}
