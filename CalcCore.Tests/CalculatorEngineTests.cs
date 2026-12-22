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
    }
}
