using System;
using System.Globalization;
using System.Threading;
using CalcCore;
using Xunit;

namespace CalcCore.Tests
{
    public class CalculatorEngineTests
    {
        private static CalculatorEngine Type(CalculatorEngine e, string seq)
        {
            foreach (char c in seq)
            {
                if (c >= '0' && c <= '9') e.PressDigit(c);
                else if (c == '.') e.PressDecimal();
            }
            return e;
        }

        private static CalculatorEngine Run(string left, CalcOp op, string right)
        {
            var e = new CalculatorEngine();
            Type(e, left);
            e.PressOperator(op);
            Type(e, right);
            e.PressEquals();
            return e;
        }

        [Theory]
        [InlineData("2", CalcOp.Add, "3", "5")]
        [InlineData("9", CalcOp.Subtract, "4", "5")]
        [InlineData("6", CalcOp.Multiply, "7", "42")]
        [InlineData("8", CalcOp.Divide, "2", "4")]
        [InlineData("1.5", CalcOp.Add, "2.25", "3.75")]
        [InlineData("10", CalcOp.Subtract, "25", "-15")]
        [InlineData("100", CalcOp.Divide, "8", "12.5")]
        [InlineData("0", CalcOp.Add, "0", "0")]
        public void BasicOperations(string l, CalcOp op, string r, string expected)
        {
            Assert.Equal(expected, Run(l, op, r).Display);
        }

        [Fact]
        public void ChainedAddition_FoldsCorrectly()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressOperator(CalcOp.Add);
            Type(e, "4"); e.PressEquals();
            Assert.Equal("9", e.Display);
        }

        [Fact]
        public void FloatingNoise_IsTrimmed()
        {
            Assert.Equal("0.3", Run("0.1", CalcOp.Add, "0.2").Display);
        }

        [Fact]
        public void LeadingZero_IsReplaced()
        {
            var e = new CalculatorEngine();
            e.PressDigit('0');
            e.PressDigit('5');
            Assert.Equal("5", e.Display);
        }

        [Fact]
        public void DecimalFirst_BecomesZeroDot()
        {
            var e = new CalculatorEngine();
            e.PressDecimal();
            Assert.Equal("0.", e.Display);
            e.PressDigit('5');
            Assert.Equal("0.5", e.Display);
        }

        // ---- Fix 1: division by zero must not crash / must not leak Infinity ----
        [Fact]
        public void DivideByZero_SetsError_NoCrash()
        {
            var e = Run("8", CalcOp.Divide, "0");
            Assert.True(e.HasError);
            Assert.Equal("Cannot divide by zero", e.Display);
        }

        // ---- Fix 2: duplicate decimal point guard ----
        [Fact]
        public void DuplicateDecimal_IsIgnored()
        {
            var e = new CalculatorEngine();
            Type(e, "2..5");
            Assert.Equal("2.5", e.Display);
        }

        // ---- Fix 3: repeated "=" repeats the last operation ----
        [Fact]
        public void RepeatEquals_RepeatsLastOperation()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("5", e.Display);
            e.PressEquals();
            Assert.Equal("8", e.Display);
            e.PressEquals();
            Assert.Equal("11", e.Display);
        }

        // ---- Fix 4: locale-independent parsing ----
        [Theory]
        [InlineData("de-DE")]
        [InlineData("fa-IR")]
        [InlineData("fr-FR")]
        public void Parsing_IsCultureIndependent(string culture)
        {
            var saved = CultureInfo.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
                Assert.Equal("3.75", Run("1.5", CalcOp.Add, "2.25").Display);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = saved;
            }
        }

        [Fact]
        public void Backspace_RemovesLastDigit()
        {
            var e = new CalculatorEngine();
            Type(e, "123");
            e.Backspace();
            Assert.Equal("12", e.Display);
            e.Backspace();
            e.Backspace();
            Assert.Equal("0", e.Display);
        }

        [Fact]
        public void Negate_TogglesSign()
        {
            var e = new CalculatorEngine();
            Type(e, "5");
            e.Negate();
            Assert.Equal("-5", e.Display);
            e.Negate();
            Assert.Equal("5", e.Display);
        }

        [Fact]
        public void ClearEntry_ResetsDisplay_KeepsPending()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "9"); e.ClearEntry();
            Assert.Equal("0", e.Display);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("5", e.Display);
        }

        [Fact]
        public void Clear_ResetsEverything()
        {
            var e = Run("8", CalcOp.Divide, "0");
            Assert.True(e.HasError);
            e.Clear();
            Assert.False(e.HasError);
            Assert.Equal("0", e.Display);
        }

        [Fact]
        public void OperatorChange_BeforeSecondNumber_ReplacesOperator()
        {
            var e = new CalculatorEngine();
            Type(e, "5"); e.PressOperator(CalcOp.Add);
            e.PressOperator(CalcOp.Multiply);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("15", e.Display);
        }

        [Fact]
        public void DigitAfterError_Recovers()
        {
            var e = Run("8", CalcOp.Divide, "0");
            Assert.True(e.HasError);
            e.PressDigit('7');
            Assert.False(e.HasError);
            Assert.Equal("7", e.Display);
        }

        // ---- Percent (divide current entry by 100) ----
        [Theory]
        [InlineData("25", "0.25")]
        [InlineData("200", "2")]
        [InlineData("0.5", "0.005")]
        [InlineData("1", "0.01")]
        public void Percent_DividesBy100(string input, string expected)
        {
            var e = new CalculatorEngine();
            Type(e, input);
            e.Percent();
            Assert.Equal(expected, e.Display);
        }

        [Fact]
        public void Percent_ThenOperator_UsesResult()
        {
            var e = new CalculatorEngine();
            Type(e, "50"); e.Percent();          // 0.5 (no pending op -> /100)
            e.PressOperator(CalcOp.Multiply);
            Type(e, "10"); e.PressEquals();       // 0.5 * 10 = 5
            Assert.Equal("5", e.Display);
        }

        // Windows-style percent with a pending operator
        [Theory]
        [InlineData(CalcOp.Subtract, "100", "10", "90")]   // 100 - 10% = 90
        [InlineData(CalcOp.Add, "100", "10", "110")]       // 100 + 10% = 110
        [InlineData(CalcOp.Multiply, "100", "10", "10")]   // 100 * 10% = 10
        [InlineData(CalcOp.Divide, "200", "10", "2000")]   // 200 / 10% = 2000
        public void Percent_ContextAware(CalcOp op, string a, string b, string expected)
        {
            var e = new CalculatorEngine();
            Type(e, a); e.PressOperator(op);
            Type(e, b); e.Percent();
            e.PressEquals();
            Assert.Equal(expected, e.Display);
        }

        // ---- Modulo ----
        [Theory]
        [InlineData("10", "3", "1")]
        [InlineData("7", "2", "1")]
        [InlineData("9", "3", "0")]
        [InlineData("100", "7", "2")]
        public void Modulo_ReturnsRemainder(string l, string r, string expected)
        {
            Assert.Equal(expected, Run(l, CalcOp.Modulo, r).Display);
        }

        [Fact]
        public void Modulo_NegativeDividend_KeepsSign()
        {
            var e = new CalculatorEngine();
            Type(e, "7"); e.Negate();             // -7
            e.PressOperator(CalcOp.Modulo);
            Type(e, "3"); e.PressEquals();        // -7 mod 3 = -1
            Assert.Equal("-1", e.Display);
        }

        [Fact]
        public void Modulo_ByZero_SetsError()
        {
            var e = Run("8", CalcOp.Modulo, "0");
            Assert.True(e.HasError);
            Assert.Equal("Cannot divide by zero", e.Display);
        }

        [Fact]
        public void Modulo_Chained()
        {
            // 10 mod 3 = 1, then + 1 = 2
            var e = new CalculatorEngine();
            Type(e, "10"); e.PressOperator(CalcOp.Modulo);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("1", e.Display);
            e.PressOperator(CalcOp.Add);
            Type(e, "1"); e.PressEquals();
            Assert.Equal("2", e.Display);
        }

        [Fact]
        public void ClearEntry_ResetsDisplayOnly()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "9"); e.ClearEntry();
            Assert.Equal("0", e.Display);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("5", e.Display);
        }

        // ---- Recall (memory load) ----
        [Theory]
        [InlineData("42", "42")]
        [InlineData("-3.5", "-3.5")]
        [InlineData("0.25", "0.25")]
        public void Recall_LoadsValidValue(string value, string expected)
        {
            var e = new CalculatorEngine();
            e.Recall(value);
            Assert.Equal(expected, e.Display);
        }

        [Fact]
        public void Recall_InvalidValue_Ignored()
        {
            var e = new CalculatorEngine();
            Type(e, "7");
            e.Recall("not a number");
            Assert.Equal("7", e.Display);
        }

        [Fact]
        public void Recall_ThenOperator_UsesResult()
        {
            var e = new CalculatorEngine();
            e.Recall("10");
            e.PressOperator(CalcOp.Multiply);
            Type(e, "5"); e.PressEquals();
            Assert.Equal("50", e.Display);
        }

        // ---- Fix 1 regression: a new number after Equals must start an independent calc ----
        [Fact]
        public void EqualsAfterNewDigit_StartsIndependent()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();
            Assert.Equal("5", e.Display);
            Type(e, "7"); e.PressEquals();
            Assert.Equal("7", e.Display); // must NOT reuse the previous "+ 3"
        }

        [Fact]
        public void EqualsAfterNewDigit_RepeatedEquals()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            Type(e, "7"); e.PressEquals();          // 7
            e.PressEquals();                        // still 7 (no operation to repeat)
            Assert.Equal("7", e.Display);
        }

        [Fact]
        public void EqualsWithoutNewInput_RepeatsLastOperation()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            e.PressEquals();                        // 5 + 3 = 8
            Assert.Equal("8", e.Display);
        }

        [Fact]
        public void EqualsAfterNewDecimal_StartsIndependent()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            Type(e, "1.5"); e.PressEquals();        // 1.5 (independent)
            Assert.Equal("1.5", e.Display);
        }

        [Fact]
        public void EqualsThenNegate()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            e.Negate();
            Assert.Equal("-5", e.Display);
        }

        [Fact]
        public void EqualsThenPercent()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            e.Percent();
            Assert.Equal("0.05", e.Display);
        }

        [Fact]
        public void EqualsThenNewOperator_StartsIndependent()
        {
            var e = new CalculatorEngine();
            Type(e, "2"); e.PressOperator(CalcOp.Add);
            Type(e, "3"); e.PressEquals();          // 5
            e.PressOperator(CalcOp.Multiply);
            Type(e, "4"); e.PressEquals();          // 5 * 4 = 20
            Assert.Equal("20", e.Display);
        }
    }
}
