using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CalcCore;

namespace WindowsFormsApp1
{
    public partial class frmMain : Form
    {
        // All numeric logic lives in the testable CalcCore.CalculatorEngine.
        private readonly CalculatorEngine _engine = new CalculatorEngine();

        // Cosmetic running-expression line (lblHistory).
        private string _expression = "";
        private bool _awaitingOperand = false;
        private bool _justEqualled = false;

        // ---- theme ----
        private const float DisplayBaseSize = 42f;
        private static readonly Color BgForm = Color.FromArgb(0x20, 0x20, 0x20);
        private static readonly Color BgDigit = Color.FromArgb(0x3B, 0x3B, 0x3B);
        private static readonly Color BgOperator = Color.FromArgb(0x32, 0x32, 0x32);
        private static readonly Color BgFunction = Color.FromArgb(0x2D, 0x2D, 0x2D);
        private static readonly Color BgEquals = Color.FromArgb(0x00, 0x67, 0xC0);
        private static readonly Color BgDisabled = Color.FromArgb(0x2A, 0x2A, 0x2A);
        private static readonly Color BgFlash = Color.FromArgb(0x5A, 0x8D, 0xC2);
        private static readonly Color FgNormal = Color.White;
        private static readonly Color FgHistory = Color.FromArgb(0x9A, 0x9A, 0x9A);

        private readonly Dictionary<Button, Color> _baseColor = new Dictionary<Button, Color>();

        public frmMain()
        {
            InitializeComponent();
            ApplyFonts();
            ApplyTheme();
            lblHistory.Text = "";
            SetDisplay(_engine.Display);
        }

        // ---------------- core actions (shared by mouse clicks and keyboard) ----------------
        private void DoDigit(char d)
        {
            if (_justEqualled)
            {
                _expression = "";
                _justEqualled = false;
            }
            _awaitingOperand = false;
            _engine.PressDigit(d);
            SetDisplay(_engine.Display);
        }

        private void DoDecimal()
        {
            if (_justEqualled)
            {
                _expression = "";
                _justEqualled = false;
            }
            _awaitingOperand = false;
            _engine.PressDecimal();
            SetDisplay(_engine.Display);
        }

        private void DoOperator(CalcOp op, string symbol)
        {
            if (_justEqualled)
            {
                _expression = "";
                _justEqualled = false;
                _awaitingOperand = false;
            }

            string operand = lblDisplay.Text;
            if (_awaitingOperand && _expression.Length > 0)
            {
                _expression = RemoveTrailingOperator(_expression) + symbol;
            }
            else
            {
                if (_expression.Length > 0)
                    _expression += " ";
                _expression += operand + " " + symbol;
            }

            _engine.PressOperator(op);
            _awaitingOperand = true;
            SetDisplay(_engine.Display);
            lblHistory.Text = _expression;
        }

        private void DoEquals()
        {
            if (!_justEqualled)
            {
                string operand = lblDisplay.Text;
                if (_awaitingOperand && _expression.Length > 0)
                    _expression = _expression + " " + operand + " =";
                else
                    _expression = (_expression.Length > 0 ? _expression + " " : "") + operand + " =";
            }

            _engine.PressEquals();
            _awaitingOperand = false;
            _justEqualled = true;
            SetDisplay(_engine.Display);
            lblHistory.Text = _expression;
        }

        private void DoClear()
        {
            _engine.Clear();
            _expression = "";
            _awaitingOperand = false;
            _justEqualled = false;
            SetDisplay(_engine.Display);
            lblHistory.Text = "";
        }

        private void DoBackspace()
        {
            if (_justEqualled)
                return;
            _engine.Backspace();
            SetDisplay(_engine.Display);
        }

        private void DoNegate()
        {
            _engine.Negate();
            SetDisplay(_engine.Display);
        }

        private static string RemoveTrailingOperator(string s)
        {
            int i = s.LastIndexOf(' ');
            return i >= 0 ? s.Substring(0, i + 1) : s;
        }

        // ---------------- mouse handlers ----------------
        private void btnDigit1_Click(object sender, EventArgs e) => DoDigit('1');
        private void btnDigit2_Click(object sender, EventArgs e) => DoDigit('2');
        private void btnDigit3_Click(object sender, EventArgs e) => DoDigit('3');
        private void btnDigit4_Click(object sender, EventArgs e) => DoDigit('4');
        private void btnDigit5_Click(object sender, EventArgs e) => DoDigit('5');
        private void btnDigit6_Click(object sender, EventArgs e) => DoDigit('6');
        private void btnDigit7_Click(object sender, EventArgs e) => DoDigit('7');
        private void btnDigit8_Click(object sender, EventArgs e) => DoDigit('8');
        private void btnDigit9_Click(object sender, EventArgs e) => DoDigit('9');
        private void btnDigit0_Click(object sender, EventArgs e) => DoDigit('0');
        private void btnDecimal_Click(object sender, EventArgs e) => DoDecimal();
        private void btnEquals_Click(object sender, EventArgs e) => DoEquals();
        private void btnAdd_Click(object sender, EventArgs e) => DoOperator(CalcOp.Add, "+");
        private void btnSubtract_Click(object sender, EventArgs e) => DoOperator(CalcOp.Subtract, "\u2212");
        private void btnMultiply_Click(object sender, EventArgs e) => DoOperator(CalcOp.Multiply, "\u00D7");
        private void btnDivide_Click(object sender, EventArgs e) => DoOperator(CalcOp.Divide, "\u00F7");
        private void btnClear_Click(object sender, EventArgs e) => DoClear();

        // Not implemented yet (deferred by user's decision) -> honestly disabled.
        private void btnPercent_Click(object sender, EventArgs e) { }
        private void btnMod_Click(object sender, EventArgs e) { }
        private void btnSave_Click(object sender, EventArgs e) { }

        // ---------------- keyboard ----------------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Let system shortcuts (Ctrl/Alt combos) through untouched.
            if ((keyData & (Keys.Control | Keys.Alt)) != 0)
                return base.ProcessCmdKey(ref msg, keyData);

            Keys k = keyData & Keys.KeyCode;
            bool shift = (keyData & Keys.Shift) == Keys.Shift;

            switch (k)
            {
                // digits: numpad and top row
                case Keys.NumPad0: Press(btnDigit0, () => DoDigit('0')); return true;
                case Keys.NumPad1: Press(btnDigit1, () => DoDigit('1')); return true;
                case Keys.NumPad2: Press(btnDigit2, () => DoDigit('2')); return true;
                case Keys.NumPad3: Press(btnDigit3, () => DoDigit('3')); return true;
                case Keys.NumPad4: Press(btnDigit4, () => DoDigit('4')); return true;
                case Keys.NumPad5: Press(btnDigit5, () => DoDigit('5')); return true;
                case Keys.NumPad6: Press(btnDigit6, () => DoDigit('6')); return true;
                case Keys.NumPad7: Press(btnDigit7, () => DoDigit('7')); return true;
                case Keys.NumPad8: Press(btnDigit8, () => DoDigit('8')); return true;
                case Keys.NumPad9: Press(btnDigit9, () => DoDigit('9')); return true;
                case Keys.D0: Press(btnDigit0, () => DoDigit('0')); return true;
                case Keys.D1: Press(btnDigit1, () => DoDigit('1')); return true;
                case Keys.D2: Press(btnDigit2, () => DoDigit('2')); return true;
                case Keys.D3: Press(btnDigit3, () => DoDigit('3')); return true;
                case Keys.D4: Press(btnDigit4, () => DoDigit('4')); return true;
                case Keys.D5: Press(btnDigit5, () => DoDigit('5')); return true;
                case Keys.D6: Press(btnDigit6, () => DoDigit('6')); return true;
                case Keys.D7: Press(btnDigit7, () => DoDigit('7')); return true;
                case Keys.D9: Press(btnDigit9, () => DoDigit('9')); return true;
                // top-row "8" is "*" when Shift is held
                case Keys.D8:
                    if (shift) Press(btnMultiply, () => DoOperator(CalcOp.Multiply, "\u00D7"));
                    else Press(btnDigit8, () => DoDigit('8'));
                    return true;

                // decimal point
                case Keys.Decimal: Press(btnDecimal, DoDecimal); return true;
                case Keys.OemPeriod: Press(btnDecimal, DoDecimal); return true;

                // operators
                case Keys.Add: Press(btnAdd, () => DoOperator(CalcOp.Add, "+")); return true;
                // top-row: "=" (no shift) -> equals, "+" (shift) -> add
                case Keys.Oemplus:
                    if (shift) Press(btnAdd, () => DoOperator(CalcOp.Add, "+"));
                    else Press(btnEquals, DoEquals);
                    return true;
                case Keys.Subtract: Press(btnSubtract, () => DoOperator(CalcOp.Subtract, "\u2212")); return true;
                case Keys.OemMinus: Press(btnSubtract, () => DoOperator(CalcOp.Subtract, "\u2212")); return true;
                case Keys.Multiply: Press(btnMultiply, () => DoOperator(CalcOp.Multiply, "\u00D7")); return true;
                case Keys.Divide: Press(btnDivide, () => DoOperator(CalcOp.Divide, "\u00F7")); return true;
                case Keys.OemQuestion: Press(btnDivide, () => DoOperator(CalcOp.Divide, "\u00F7")); return true;

                // equals / clear / edit
                case Keys.Return: Press(btnEquals, DoEquals); return true;
                case Keys.Escape: Press(btnClear, DoClear); return true;
                case Keys.Back: DoBackspace(); return true;
                case Keys.F9: DoNegate(); return true;

                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        // Runs an action and gives a brief, non-blocking color flash on the button.
        private void Press(Button b, Action action)
        {
            action();
            Flash(b);
        }

        private void Flash(Button b)
        {
            if (b == null || !b.Enabled || !_baseColor.ContainsKey(b))
                return;

            b.BackColor = BgFlash;
            Timer t = new Timer { Interval = 110 };
            t.Tick += (s, e) =>
            {
                b.BackColor = _baseColor[b];
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        // ---------------- display rendering ----------------
        private void SetDisplay(string value)
        {
            lblDisplay.Text = value;
            AutoFitDisplay();
        }

        private void AutoFitDisplay()
        {
            if (lblDisplay.ClientSize.Width <= 0 || string.IsNullOrEmpty(lblDisplay.Text))
                return;

            float size = DisplayBaseSize;
            string text = lblDisplay.Text;
            while (size > 12f)
            {
                using (Font f = new Font(lblDisplay.Font.FontFamily, size, lblDisplay.Font.Style, lblDisplay.Font.Unit))
                {
                    Size measured = TextRenderer.MeasureText(text, f);
                    if (measured.Width <= lblDisplay.ClientSize.Width - 4)
                        break;
                }
                size -= 1f;
            }

            if (Math.Abs(lblDisplay.Font.Size - size) > 0.01f)
            {
                Font old = lblDisplay.Font;
                lblDisplay.Font = new Font(old.FontFamily, size, old.Style, old.Unit);
                old.Dispose();
            }
        }

        // ---------------- theming ----------------
        private void ApplyFonts()
        {
            lblDisplay.Font = new Font("Segoe UI", DisplayBaseSize, FontStyle.Regular, GraphicsUnit.Point);
            lblHistory.Font = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Point);
            foreach (Control c in buttonPanel.Controls)
            {
                c.Font = new Font("Segoe UI", 15f, FontStyle.Regular, GraphicsUnit.Point);
            }
        }

        private void ApplyTheme()
        {
            BackColor = BgForm;
            ForeColor = FgNormal;
            root.BackColor = Color.Transparent;
            displayPanel.BackColor = Color.Transparent;
            buttonPanel.BackColor = Color.Transparent;

            lblDisplay.ForeColor = FgNormal;
            lblDisplay.BackColor = Color.Transparent;
            lblHistory.ForeColor = FgHistory;
            lblHistory.BackColor = Color.Transparent;

            HashSet<Button> digits = new HashSet<Button>
            {
                btnDigit0, btnDigit1, btnDigit2, btnDigit3, btnDigit4,
                btnDigit5, btnDigit6, btnDigit7, btnDigit8, btnDigit9, btnDecimal
            };
            HashSet<Button> operators = new HashSet<Button> { btnAdd, btnSubtract, btnMultiply, btnDivide };

            foreach (Control c in buttonPanel.Controls)
            {
                if (!(c is Button b))
                    continue;

                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.TabStop = false;

                Color bg;
                if (b == btnEquals) bg = BgEquals;
                else if (operators.Contains(b)) bg = BgOperator;
                else if (digits.Contains(b)) bg = BgDigit;
                else bg = BgFunction; // MOD, %, S, C

                b.BackColor = bg;
                b.ForeColor = FgNormal;
                b.FlatAppearance.MouseOverBackColor = Lighten(bg, 18);
                b.FlatAppearance.MouseDownBackColor = Lighten(bg, 30);

                bool disabled = (b == btnMod || b == btnPercent || b == btnSave);
                if (disabled)
                {
                    b.BackColor = BgDisabled;
                    b.Enabled = false;
                    b.Cursor = Cursors.Default;
                }
                else
                {
                    _baseColor[b] = bg;
                    b.Cursor = Cursors.Hand;
                }

                EventHandler round = (s, e) => RoundControl(b, 10);
                b.SizeChanged += round;
                RoundControl(b, 10);
            }

            lblDisplay.SizeChanged += (s, e) => AutoFitDisplay();
        }

        private static Color Lighten(Color c, int amount)
        {
            return Color.FromArgb(
                c.A,
                Math.Min(255, c.R + amount),
                Math.Min(255, c.G + amount),
                Math.Min(255, c.B + amount));
        }

        private static void RoundControl(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0)
                return;

            int d = radius * 2;
            if (d > c.Width) d = c.Width;
            if (d > c.Height) d = c.Height;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(c.Width - d, 0, d, d, 270, 90);
                path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                path.AddArc(0, c.Height - d, d, d, 90, 90);
                path.CloseFigure();
                Region old = c.Region;
                c.Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }
    }
}
