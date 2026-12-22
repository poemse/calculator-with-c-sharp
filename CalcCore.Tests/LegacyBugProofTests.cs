using System;
using System.Globalization;
using System.Threading;
using CalcCore;
using Xunit;

namespace CalcCore.Tests
{
    /// <summary>
    /// Revert-test evidence: these tests run the SAME scenarios against the
    /// faithful port of the OLD algorithm (LegacyCalculatorEngine) and assert the
    /// old behaviour is broken (crashes or wrong). The new CalculatorEngine passes
    /// the equivalent assertions in CalculatorEngineTests. This proves each
    /// bug-catching test is non-vacuous: it genuinely fails on the buggy code.
    /// </summary>
    public class LegacyBugProofTests
    {
        private static LegacyCalculatorEngine Type(LegacyCalculatorEngine l, string seq)
        {
            foreach (char c in seq)
            {
                if (c >= '0' && c <= '9') l.PressDigit(c);
                else if (c == '.') l.PressDecimal();
            }
            return l;
        }

        [Fact]
        public void Legacy_DivideByZero_LeaksNonNumeric()
        {
            var l = new LegacyCalculatorEngine();
            Type(l, "8");
            l.PressOperator('/');
            Type(l, "0");
            l.PressEquals();
            // Old code has no divide-by-zero guard: it leaves a non-finite garbage
            // value in the display (e.g. "Infinity" under .NET 8), which then breaks
            // every following operation. The fixed engine shows a clean error instead.
            Assert.DoesNotMatch(@"^-?\d+(\.\d+)?$", l.Display);
        }

        [Fact]
        public void Legacy_DuplicateDecimal_NoGuard_ThenThrowsOnOperator()
        {
            var l = new LegacyCalculatorEngine();
            Type(l, "2..5");
            Assert.Equal("2..5", l.Display); // no guard: malformed display kept
            Assert.Throws<FormatException>(() => l.PressOperator('+')); // Convert.ToDouble("2..5") throws
        }

        [Fact]
        public void Legacy_RepeatEquals_IsStuck_NotRepeating()
        {
            var l = new LegacyCalculatorEngine();
            Type(l, "2"); l.PressOperator('+');
            Type(l, "3"); l.PressEquals();
            Assert.Equal("5", l.Display);
            l.PressEquals();
            // Old code repeats "inputSum + current" with inputSum reset to 0 -> stuck at 5,
            // whereas the fixed engine advances to 8.
            Assert.Equal("5", l.Display);
        }

        [Fact]
        public void Legacy_Parsing_IsCultureSensitive()
        {
            var saved = CultureInfo.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

                var l = new LegacyCalculatorEngine();
                Type(l, "1.5");
                string legacyResult;
                try
                {
                    l.PressOperator('+');
                    Type(l, "2.25");
                    l.PressEquals();
                    legacyResult = l.Display;
                }
                catch (FormatException)
                {
                    legacyResult = null; // crashed on culture-sensitive parse
                }

                // Old behaviour is either a crash or a wrong number, never the correct 3.75.
                Assert.NotEqual("3.75", legacyResult ?? string.Empty);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = saved;
            }
        }
    }
}
