namespace CarolKids.Form
{
    public partial class CaculatorForm : System.Windows.Forms.Form
    {
        // ── State ──────────────────────────────────
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;
        bool isNewCalculation = true;
        double memoryValue = 0;
        bool isDegreeMode = true;
        private readonly Stack<(double value, string op)> parenStack = new();

        public CaculatorForm()
        {
            InitializeComponent();
        }

        // ── Number & Decimal ───────────────────────
        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || isOperationPerformed || isNewCalculation)
            {
                txtDisplay.Clear();
                isNewCalculation = false;
            }
            isOperationPerformed = false;
            var btn = (Button)sender;
            if (btn.Text == ".")
            {
                if (!txtDisplay.Text.Contains('.'))
                    txtDisplay.Text += ".";
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        // ── Binary Operators (+, -, ×, ÷) ─────────
        private void Operator_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (!double.TryParse(txtDisplay.Text, out double val)) return;
            resultValue = val;
            operationPerformed = btn.Text;
            lblExpression.Text = $"{FormatResult(resultValue)} {operationPerformed}";
            isOperationPerformed = true;
            isNewCalculation = false;
        }

        // ── Equals ─────────────────────────────────
        private void Equals_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double second)) return;

            double result = operationPerformed switch
            {
                "+"  => resultValue + second,
                "-"  => resultValue - second,
                "\u00D7"  => resultValue * second,
                "\u00F7"  => second != 0 ? resultValue / second : double.NaN,
                "mod" => second != 0 ? resultValue % second : double.NaN,
                "x\u207F"  => Math.Pow(resultValue, second),
                _    => second
            };

            lblExpression.Text = $"{FormatResult(resultValue)} {operationPerformed} {FormatResult(second)} =";
            txtDisplay.Text = double.IsNaN(result) || double.IsInfinity(result) ? "Error" : FormatResult(result);
            isOperationPerformed = true;
            isNewCalculation = true;
        }

        // ── Clear / Clear Entry / Backspace ────────
        private void Clear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            lblExpression.Text = "";
            isNewCalculation = true;
            parenStack.Clear();
        }

        private void ClearEntry_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
                txtDisplay.Text = txtDisplay.Text[..^1];
            if (string.IsNullOrEmpty(txtDisplay.Text) || txtDisplay.Text == "-")
                txtDisplay.Text = "0";
        }

        // ── Single-Operand Scientific Functions ────
        private void Scientific_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            string f = btn.Text;

            double result = f switch
            {
                "sin"   => isDegreeMode ? Math.Sin(DegToRad(v)) : Math.Sin(v),
                "cos"   => isDegreeMode ? Math.Cos(DegToRad(v)) : Math.Cos(v),
                "tan"   => isDegreeMode ? Math.Tan(DegToRad(v)) : Math.Tan(v),
                "sin\u207B\u00B9" => isDegreeMode ? RadToDeg(Math.Asin(v)) : Math.Asin(v),
                "cos\u207B\u00B9" => isDegreeMode ? RadToDeg(Math.Acos(v)) : Math.Acos(v),
                "tan\u207B\u00B9" => isDegreeMode ? RadToDeg(Math.Atan(v)) : Math.Atan(v),
                "sinh"  => Math.Sinh(v),
                "cosh"  => Math.Cosh(v),
                "tanh"  => Math.Tanh(v),
                "ln"    => Math.Log(v),
                "log"   => Math.Log10(v),
                "n!"    => Factorial(v),
                "x\u00B2"   => v * v,
                "x\u00B3"   => v * v * v,
                "\u221A"    => Math.Sqrt(v),
                "\u221B"    => Math.Cbrt(v),
                "e\u02E3"   => Math.Exp(v),
                "10\u02E3"  => Math.Pow(10, v),
                "2\u02E3"   => Math.Pow(2, v),
                "|x|"  => Math.Abs(v),
                "1/x"  => v != 0 ? 1.0 / v : double.NaN,
                "\u230Ax\u230B"  => Math.Floor(v),
                "\u2308x\u2309"  => Math.Ceiling(v),
                _      => v
            };

            lblExpression.Text = $"{f}({FormatResult(v)})";
            txtDisplay.Text = double.IsNaN(result) || double.IsInfinity(result)
                ? "Error"
                : FormatResult(result);
            isOperationPerformed = true;
            isNewCalculation = true;
        }

        // ── Two-Operand Scientific (xⁿ, mod) ──────
        private void TwoOperandScientific_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (!double.TryParse(txtDisplay.Text, out double val)) return;
            resultValue = val;
            operationPerformed = btn.Text;
            lblExpression.Text = $"{FormatResult(resultValue)} {operationPerformed}";
            isOperationPerformed = true;
            isNewCalculation = false;
        }

        // ── Constants (π, e) ───────────────────────
        private void Constant_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            txtDisplay.Text = btn.Text switch
            {
                "\u03C0" => FormatResult(Math.PI),
                "e"  => FormatResult(Math.E),
                _    => txtDisplay.Text
            };
            isNewCalculation = true;
        }

        // ── Toggle Sign (±) ───────────────────────
        private void ToggleSign_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            txtDisplay.Text = FormatResult(-v);
        }

        // ── Percent ────────────────────────────────
        private void Percent_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            txtDisplay.Text = FormatResult(v / 100.0);
            isNewCalculation = true;
        }

        // ── Memory (MC, MR, M+) ───────────────────
        private void Memory_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            switch (btn.Text)
            {
                case "MC":
                    memoryValue = 0;
                    break;
                case "MR":
                    txtDisplay.Text = FormatResult(memoryValue);
                    isNewCalculation = true;
                    break;
                case "M+":
                    if (double.TryParse(txtDisplay.Text, out double val))
                        memoryValue += val;
                    break;
            }
        }

        // ── DEG / RAD Toggle ───────────────────────
        private void DegRad_Click(object sender, EventArgs e)
        {
            isDegreeMode = !isDegreeMode;
            var btn = (Button)sender;
            btn.Text = isDegreeMode ? "DEG" : "RAD";
        }

        // ── Parentheses (basic stack-based) ────────
        private void Paren_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (btn.Text == "(")
            {
                parenStack.Push((resultValue, operationPerformed));
                resultValue = 0;
                operationPerformed = "";
                txtDisplay.Text = "0";
                isNewCalculation = true;
                lblExpression.Text += " (";
            }
            else if (btn.Text == ")" && parenStack.Count > 0)
            {
                if (!string.IsNullOrEmpty(operationPerformed) && !isNewCalculation)
                    Equals_Click(sender, e);

                double current = double.TryParse(txtDisplay.Text, out double v) ? v : 0;
                var (savedValue, savedOp) = parenStack.Pop();
                resultValue = savedValue;
                operationPerformed = savedOp;
                txtDisplay.Text = FormatResult(current);
                lblExpression.Text += " )";
                isOperationPerformed = true;
                isNewCalculation = true;
            }
        }

        // ── Helpers ────────────────────────────────
        private static double DegToRad(double deg) => deg * Math.PI / 180.0;
        private static double RadToDeg(double rad) => rad * 180.0 / Math.PI;

        private static double Factorial(double n)
        {
            if (n < 0 || n != Math.Floor(n) || n > 170) return double.NaN;
            double result = 1;
            for (int i = 2; i <= (int)n; i++)
                result *= i;
            return result;
        }

        private static string FormatResult(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "Error";
            if (value == Math.Floor(value) && Math.Abs(value) < 1e15)
                return ((long)value).ToString();
            return value.ToString("G10");
        }
    }
}
