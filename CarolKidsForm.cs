namespace CarolKids
{
    public partial class CarolKidsForm : System.Windows.Forms.Form
    {
        // ════════════════════════════════════════════
        //  LOCALISATION
        // ════════════════════════════════════════════

        private enum Lang { EN, ZH, JA }
        private Lang currentLang = Lang.ZH;

        private static readonly Dictionary<string, string[]> S = new()
        {
            ["title"]     = ["\U0001F52C Engineering Calculator",
                             "\U0001F52C \u5DE5\u7A0B\u8A08\u7B97\u6A5F",
                             "\U0001F52C \u5DE5\u5B66\u96FB\u5353"],
            ["file"]      = ["&File",        "\u6A94\u6848(&F)",          "\u30D5\u30A1\u30A4\u30EB(&F)"],
            ["exit"]      = ["E&xit",        "\u7D50\u675F(&X)",          "\u7D42\u4E86(&X)"],
            ["lang"]      = ["&Language",    "\u8A9E\u8A00(&L)",          "\u8A00\u8A9E(&L)"],
            ["help"]      = ["&Help",        "\u8AAA\u660E(&H)",          "\u30D8\u30EB\u30D7(&H)"],
            ["guide"]     = ["User Guide",   "\u4F7F\u7528\u8AAA\u660E", "\u4F7F\u3044\u65B9\u30AC\u30A4\u30C9"],
            ["shortcuts"] = ["Keyboard Shortcuts",
                             "\u5FEB\u6377\u9375\u4E00\u89BD",
                             "\u30B7\u30E7\u30FC\u30C8\u30AB\u30C3\u30C8\u4E00\u89A7"],
            ["funclist"]  = ["Function List",
                             "\u529F\u80FD\u5217\u8868",
                             "\u6A5F\u80FD\u4E00\u89A7"],
            ["about"]     = ["About",
                             "\u95DC\u65BC",
                             "\u30D0\u30FC\u30B8\u30E7\u30F3\u60C5\u5831"],

            // ── Help : User Guide ──
            ["guide_t"] = ["\U0001F4D6 User Guide",
                           "\U0001F4D6 \u4F7F\u7528\u8AAA\u660E",
                           "\U0001F4D6 \u4F7F\u3044\u65B9\u30AC\u30A4\u30C9"],
            ["guide_b"] = [
                "=== Basic Operations ===\n" +
                "\u2022 Click number buttons (0\u20139) to enter values\n" +
                "\u2022 Click an operator (+, \u2212, \u00D7, \u00F7) then the second value\n" +
                "\u2022 Press = to calculate the result\n\n" +
                "=== Scientific Functions ===\n" +
                "\u2022 Trig: sin, cos, tan, sec, csc, cot & inverses\n" +
                "\u2022 Hyperbolic: sinh, cosh, tanh\n" +
                "\u2022 Logarithms: ln, log, log\u2082\n" +
                "\u2022 Powers: x\u00B2, x\u00B3, x\u207F (custom power)\n" +
                "\u2022 Roots: \u221A, \u221B, \u207F\u221Ax (n-th root)\n" +
                "\u2022 Other: n!, |x|, 1/x, \u230Ax\u230B, \u2308x\u2309, e\u02E3, 10\u02E3, 2\u02E3\n\n" +
                "=== Memory ===\n" +
                "\u2022 M+ : Add to memory   \u2022 MR : Recall   \u2022 MC : Clear\n\n" +
                "=== Mode ===\n" +
                "\u2022 DEG / RAD : Toggle degrees \u2194 radians",

                "=== \u57FA\u672C\u904B\u7B97 ===\n" +
                "\u2022 \u9EDE\u64CA\u6578\u5B57\u6309\u9215\uFF080\uFF5E9\uFF09\u8F38\u5165\u6578\u503C\n" +
                "\u2022 \u9EDE\u64CA\u904B\u7B97\u7B26\uFF08+\u3001-\u3001\u00D7\u3001\u00F7\uFF09\u5F8C\u8F38\u5165\u7B2C\u4E8C\u500B\u6578\u503C\n" +
                "\u2022 \u6309 = \u8A08\u7B97\u7D50\u679C\n\n" +
                "=== \u79D1\u5B78\u51FD\u6578 ===\n" +
                "\u2022 \u4E09\u89D2\u51FD\u6578\uFF1Asin\u3001cos\u3001tan\u3001sec\u3001csc\u3001cot \u53CA\u5176\u53CD\u51FD\u6578\n" +
                "\u2022 \u96D9\u66F2\u51FD\u6578\uFF1Asinh\u3001cosh\u3001tanh\n" +
                "\u2022 \u5C0D\u6578\uFF1Aln\uFF08\u81EA\u7136\u5C0D\u6578\uFF09\u3001log\uFF08\u4EE510\u70BA\u5E95\uFF09\u3001log\u2082\uFF08\u4EE52\u70BA\u5E95\uFF09\n" +
                "\u2022 \u6B21\u65B9\uFF1Ax\u00B2\u3001x\u00B3\u3001x\u207F\uFF08\u81EA\u5B9A\u7FA9\u6B21\u65B9\uFF09\n" +
                "\u2022 \u958B\u6839\u865F\uFF1A\u221A\uFF08\u5E73\u65B9\u6839\uFF09\u3001\u221B\uFF08\u7ACB\u65B9\u6839\uFF09\u3001\u207F\u221Ax\uFF08n\u6B21\u6839\uFF09\n" +
                "\u2022 \u5176\u4ED6\uFF1An!\u3001|x|\u30011/x\u3001\u230Ax\u230B\u3001\u2308x\u2309\u3001e\u02E3\u300110\u02E3\u30012\u02E3\n\n" +
                "=== \u8A18\u61B6\u529F\u80FD ===\n" +
                "\u2022 M+ \uFF1A\u5C07\u986F\u793A\u503C\u52A0\u5165\u8A18\u61B6   \u2022 MR \uFF1A\u53EB\u51FA\u8A18\u61B6\u503C   \u2022 MC \uFF1A\u6E05\u9664\u8A18\u61B6\n\n" +
                "=== \u6A21\u5F0F ===\n" +
                "\u2022 DEG / RAD \uFF1A\u5207\u63DB\u89D2\u5EA6 \u2194 \u5F27\u5EA6\u6A21\u5F0F",

                "=== \u57FA\u672C\u64CD\u4F5C ===\n" +
                "\u2022 \u6570\u5B57\u30DC\u30BF\u30F3\uFF080\uFF5E9\uFF09\u3092\u30AF\u30EA\u30C3\u30AF\u3057\u3066\u5024\u3092\u5165\u529B\n" +
                "\u2022 \u6F14\u7B97\u5B50\uFF08+\u3001-\u3001\u00D7\u3001\u00F7\uFF09\u3092\u30AF\u30EA\u30C3\u30AF\u3057\u30012\u756A\u76EE\u306E\u5024\u3092\u5165\u529B\n" +
                "\u2022 = \u3092\u62BC\u3057\u3066\u7D50\u679C\u3092\u8A08\u7B97\n\n" +
                "=== \u79D1\u5B66\u95A2\u6570 ===\n" +
                "\u2022 \u4E09\u89D2\u95A2\u6570\uFF1Asin\u3001cos\u3001tan\u3001sec\u3001csc\u3001cot \u3068\u305D\u306E\u9006\u95A2\u6570\n" +
                "\u2022 \u53CC\u66F2\u7DDA\u95A2\u6570\uFF1Asinh\u3001cosh\u3001tanh\n" +
                "\u2022 \u5BFE\u6570\uFF1Aln\uFF08\u81EA\u7136\u5BFE\u6570\uFF09\u3001log\uFF08\u5E38\u7528\u5BFE\u6570\uFF09\u3001log\u2082\uFF08\u5E952\uFF09\n" +
                "\u2022 \u7D2F\u4E57\uFF1Ax\u00B2\u3001x\u00B3\u3001x\u207F\uFF08\u4EFB\u610F\u306E\u7D2F\u4E57\uFF09\n" +
                "\u2022 \u6839\u53F7\uFF1A\u221A\uFF08\u5E73\u65B9\u6839\uFF09\u3001\u221B\uFF08\u7ACB\u65B9\u6839\uFF09\u3001\u207F\u221Ax\uFF08n\u4E57\u6839\uFF09\n" +
                "\u2022 \u305D\u306E\u4ED6\uFF1An!\u3001|x|\u30011/x\u3001\u230Ax\u230B\u3001\u2308x\u2309\u3001e\u02E3\u300110\u02E3\u30012\u02E3\n\n" +
                "=== \u30E1\u30E2\u30EA\u6A5F\u80FD ===\n" +
                "\u2022 M+ \uFF1A\u8868\u793A\u5024\u3092\u30E1\u30E2\u30EA\u306B\u52A0\u7B97   \u2022 MR \uFF1A\u547C\u51FA   \u2022 MC \uFF1A\u30AF\u30EA\u30A2\n\n" +
                "=== \u30E2\u30FC\u30C9 ===\n" +
                "\u2022 DEG / RAD \uFF1A\u5EA6\u6570\u6CD5 \u2194 \u5F27\u5EA6\u6CD5\u306E\u5207\u66FF"
            ],

            // ── Help : Shortcuts ──
            ["sc_t"] = ["\u2328\uFE0F Keyboard Shortcuts",
                        "\u2328\uFE0F \u5FEB\u6377\u9375\u4E00\u89BD",
                        "\u2328\uFE0F \u30B7\u30E7\u30FC\u30C8\u30AB\u30C3\u30C8\u4E00\u89A7"],
            ["sc_b"] = [
                "0-9          Number input\n" +
                ".            Decimal point\n" +
                "+ - * /      Operators\n" +
                "Enter  or =  Calculate\n" +
                "Backspace    Delete last digit\n" +
                "Escape       Clear all  (C)\n" +
                "Delete       Clear entry (CE)",

                "0-9          \u6578\u5B57\u8F38\u5165\n" +
                ".            \u5C0F\u6578\u9EDE\n" +
                "+ - * /      \u904B\u7B97\u7B26\n" +
                "Enter \u6216 =  \u8A08\u7B97\n" +
                "Backspace    \u522A\u9664\u6700\u5F8C\u4E00\u4F4D\n" +
                "Escape       \u5168\u90E8\u6E05\u9664 (C)\n" +
                "Delete       \u6E05\u9664\u8F38\u5165 (CE)",

                "0-9          \u6570\u5B57\u5165\u529B\n" +
                ".            \u5C0F\u6570\u70B9\n" +
                "+ - * /      \u6F14\u7B97\u5B50\n" +
                "Enter \u307E\u305F\u306F =  \u8A08\u7B97\n" +
                "Backspace    \u6700\u5F8C\u306E\u6841\u3092\u524A\u9664\n" +
                "Escape       \u5168\u30AF\u30EA\u30A2 (C)\n" +
                "Delete       \u5165\u529B\u30AF\u30EA\u30A2 (CE)"
            ],

            // ── Help : Function List ──
            ["fn_t"] = ["\U0001F4CB Function List",
                        "\U0001F4CB \u529F\u80FD\u5217\u8868",
                        "\U0001F4CB \u6A5F\u80FD\u4E00\u89A7"],
            ["fn_b"] = [
                "\u2500\u2500 Trigonometric \u2500\u2500\n" +
                "sin  cos  tan  sec  csc  cot\n" +
                "sin\u207B\u00B9  cos\u207B\u00B9  tan\u207B\u00B9\nsinh  cosh  tanh\n\n" +
                "\u2500\u2500 Logarithmic \u2500\u2500\n" +
                "ln (natural)   log (base 10)   log\u2082 (base 2)\n\n" +
                "\u2500\u2500 Exponential \u2500\u2500\ne\u02E3   10\u02E3   2\u02E3\n\n" +
                "\u2500\u2500 Power & Root \u2500\u2500\n" +
                "x\u00B2   x\u00B3   x\u207F   \u221A   \u221B   \u207F\u221Ax\n\n" +
                "\u2500\u2500 Other \u2500\u2500\n" +
                "n!  |x|  1/x  %  \u00B1  mod  rand\n" +
                "\u230Ax\u230B (floor)   \u2308x\u2309 (ceiling)\n\n" +
                "\u2500\u2500 Constants \u2500\u2500\n" +
                "\u03C0 = 3.14159\u2026   e = 2.71828\u2026\n\n" +
                "\u2500\u2500 Memory \u2500\u2500\nMC (clear)  MR (recall)  M+ (add)",

                "\u2500\u2500 \u4E09\u89D2\u51FD\u6578 \u2500\u2500\n" +
                "sin  cos  tan  sec  csc  cot\n" +
                "sin\u207B\u00B9  cos\u207B\u00B9  tan\u207B\u00B9\nsinh  cosh  tanh\n\n" +
                "\u2500\u2500 \u5C0D\u6578\u51FD\u6578 \u2500\u2500\n" +
                "ln\uFF08\u81EA\u7136\u5C0D\u6578\uFF09  log\uFF08\u4EE510\u70BA\u5E95\uFF09  log\u2082\uFF08\u4EE52\u70BA\u5E95\uFF09\n\n" +
                "\u2500\u2500 \u6307\u6578\u51FD\u6578 \u2500\u2500\ne\u02E3   10\u02E3   2\u02E3\n\n" +
                "\u2500\u2500 \u6B21\u65B9\u8207\u6839\u865F \u2500\u2500\n" +
                "x\u00B2   x\u00B3   x\u207F   \u221A\uFF08\u5E73\u65B9\u6839\uFF09  \u221B\uFF08\u7ACB\u65B9\u6839\uFF09  \u207F\u221Ax\uFF08n\u6B21\u6839\uFF09\n\n" +
                "\u2500\u2500 \u5176\u4ED6\u529F\u80FD \u2500\u2500\n" +
                "n!\uFF08\u968E\u4E58\uFF09  |x|\uFF08\u7D55\u5C0D\u503C\uFF09  1/x\uFF08\u5012\u6578\uFF09  %\uFF08\u767E\u5206\u6BD4\uFF09\n" +
                "\u00B1\uFF08\u6B63\u8CA0\u865F\uFF09  mod\uFF08\u53D6\u9918\u6578\uFF09  rand\uFF08\u96A8\u6A5F\u6578\uFF09\n" +
                "\u230Ax\u230B\uFF08\u4E0B\u53D6\u6574\uFF09  \u2308x\u2309\uFF08\u4E0A\u53D6\u6574\uFF09\n\n" +
                "\u2500\u2500 \u5E38\u6578 \u2500\u2500\n" +
                "\u03C0 = 3.14159\u2026   e = 2.71828\u2026\n\n" +
                "\u2500\u2500 \u8A18\u61B6\u529F\u80FD \u2500\u2500\nMC\uFF08\u6E05\u9664\uFF09  MR\uFF08\u53EB\u51FA\uFF09  M+\uFF08\u52A0\u5165\uFF09",

                "\u2500\u2500 \u4E09\u89D2\u95A2\u6570 \u2500\u2500\n" +
                "sin  cos  tan  sec  csc  cot\n" +
                "sin\u207B\u00B9  cos\u207B\u00B9  tan\u207B\u00B9\nsinh  cosh  tanh\n\n" +
                "\u2500\u2500 \u5BFE\u6570\u95A2\u6570 \u2500\u2500\n" +
                "ln\uFF08\u81EA\u7136\u5BFE\u6570\uFF09  log\uFF08\u5E38\u7528\u5BFE\u6570\uFF09  log\u2082\uFF08\u5E952\uFF09\n\n" +
                "\u2500\u2500 \u6307\u6570\u95A2\u6570 \u2500\u2500\ne\u02E3   10\u02E3   2\u02E3\n\n" +
                "\u2500\u2500 \u7D2F\u4E57\u3068\u6839\u53F7 \u2500\u2500\n" +
                "x\u00B2   x\u00B3   x\u207F   \u221A\uFF08\u5E73\u65B9\u6839\uFF09  \u221B\uFF08\u7ACB\u65B9\u6839\uFF09  \u207F\u221Ax\uFF08n\u4E57\u6839\uFF09\n\n" +
                "\u2500\u2500 \u305D\u306E\u4ED6 \u2500\u2500\n" +
                "n!\uFF08\u968E\u4E57\uFF09  |x|\uFF08\u7D76\u5BFE\u5024\uFF09  1/x\uFF08\u9006\u6570\uFF09  %\uFF08\u30D1\u30FC\u30BB\u30F3\u30C8\uFF09\n" +
                "\u00B1\uFF08\u7B26\u53F7\u53CD\u8EE2\uFF09  mod\uFF08\u5270\u4F59\uFF09  rand\uFF08\u4E71\u6570\uFF09\n" +
                "\u230Ax\u230B\uFF08\u5207\u308A\u6368\u3066\uFF09  \u2308x\u2309\uFF08\u5207\u308A\u4E0A\u3052\uFF09\n\n" +
                "\u2500\u2500 \u5B9A\u6570 \u2500\u2500\n" +
                "\u03C0 = 3.14159\u2026   e = 2.71828\u2026\n\n" +
                "\u2500\u2500 \u30E1\u30E2\u30EA \u2500\u2500\nMC\uFF08\u30AF\u30EA\u30A2\uFF09  MR\uFF08\u547C\u51FA\uFF09  M+\uFF08\u52A0\u7B97\uFF09"
            ],

            // ── Help : About ──
            ["ab_t"] = ["\u2139\uFE0F About",
                        "\u2139\uFE0F \u95DC\u65BC",
                        "\u2139\uFE0F \u30D0\u30FC\u30B8\u30E7\u30F3\u60C5\u5831"],
            ["ab_b"] = [
                "CarolKids Engineering Calculator\nVersion 2.0\n\n\u00A9 2025 CarolKids\nAll Rights Reserved",
                "CarolKids \u5DE5\u7A0B\u8A08\u7B97\u6A5F\n\u7248\u672C 2.0\n\n\u00A9 2025 CarolKids\n\u4FDD\u7559\u6240\u6709\u6B0A\u5229",
                "CarolKids \u5DE5\u5B66\u96FB\u5353\n\u30D0\u30FC\u30B8\u30E7\u30F3 2.0\n\n\u00A9 2025 CarolKids\n\u5168\u8457\u4F5C\u6A29\u6240\u6709"
            ],
        };

        private string L(string key) => S[key][(int)currentLang];

        // ════════════════════════════════════════════
        //  STATE
        // ════════════════════════════════════════════

        private double resultValue;
        private string operationPerformed = "";
        private bool isOperationPerformed;
        private bool isNewCalculation = true;
        private double memoryValue;
        private bool isDegreeMode = true;
        private readonly Stack<(double value, string op)> parenStack = new();

        // ════════════════════════════════════════════
        //  CONSTRUCTOR
        // ════════════════════════════════════════════

        public CarolKidsForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        // ════════════════════════════════════════════
        //  LANGUAGE SWITCHING
        // ════════════════════════════════════════════

        private void SwitchLanguage(Lang lang)
        {
            currentLang = lang;
            mnuEN.Checked = lang == Lang.EN;
            mnuZH.Checked = lang == Lang.ZH;
            mnuJA.Checked = lang == Lang.JA;
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            Text = L("title");
            mnuFile.Text      = L("file");
            mnuExit.Text      = L("exit");
            mnuLang.Text      = L("lang");
            mnuHelp.Text      = L("help");
            mnuGuide.Text     = L("guide");
            mnuShortcuts.Text = L("shortcuts");
            mnuFuncList.Text  = L("funclist");
            mnuAbout.Text     = L("about");
        }

        // ════════════════════════════════════════════
        //  MENU HANDLERS
        // ════════════════════════════════════════════

        private void MnuExit_Click(object? sender, EventArgs e)
            => Close();

        private void MnuGuide_Click(object? sender, EventArgs e)
            => MessageBox.Show(L("guide_b"), L("guide_t"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void MnuShortcuts_Click(object? sender, EventArgs e)
            => MessageBox.Show(L("sc_b"), L("sc_t"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void MnuFuncList_Click(object? sender, EventArgs e)
            => MessageBox.Show(L("fn_b"), L("fn_t"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void MnuAbout_Click(object? sender, EventArgs e)
            => MessageBox.Show(L("ab_b"), L("ab_t"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ════════════════════════════════════════════
        //  KEYBOARD
        // ════════════════════════════════════════════

        private void Form_KeyDown(object? sender, KeyEventArgs e)
        {
            bool handled = true;

            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift)
                SimulateNumber(((int)(e.KeyCode - Keys.D0)).ToString());
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
                SimulateNumber(((int)(e.KeyCode - Keys.NumPad0)).ToString());
            else if (e.KeyCode is Keys.Decimal or Keys.OemPeriod)
                SimulateNumber(".");
            else if (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift))
                SimulateOperator("+");
            else if (e.KeyCode == Keys.Subtract || (e.KeyCode == Keys.OemMinus && !e.Shift))
                SimulateOperator("-");
            else if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift))
                SimulateOperator("\u00D7");
            else if (e.KeyCode == Keys.Divide || (e.KeyCode == Keys.OemQuestion && !e.Shift))
                SimulateOperator("\u00F7");
            else if (e.KeyCode == Keys.Enter || (e.KeyCode == Keys.Oemplus && !e.Shift))
                Equals_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.Back)
                Back_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.Escape)
                Clear_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.Delete)
                ClearEntry_Click(this, EventArgs.Empty);
            else
                handled = false;

            if (handled) e.SuppressKeyPress = true;
        }

        private void SimulateNumber(string n)
        {
            if (txtDisplay.Text == "0" || isOperationPerformed || isNewCalculation)
            {
                txtDisplay.Clear();
                isNewCalculation = false;
            }
            isOperationPerformed = false;
            if (n == ".")
            {
                if (!txtDisplay.Text.Contains('.')) txtDisplay.Text += ".";
            }
            else
                txtDisplay.Text += n;
        }

        private void SimulateOperator(string op)
        {
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            resultValue = v;
            operationPerformed = op;
            lblExpression.Text = $"{Fmt(resultValue)} {operationPerformed}";
            isOperationPerformed = true;
            isNewCalculation = false;
        }

        // ════════════════════════════════════════════
        //  NUMBER  &  DECIMAL
        // ════════════════════════════════════════════

        private void NumberButton_Click(object? sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || isOperationPerformed || isNewCalculation)
            {
                txtDisplay.Clear();
                isNewCalculation = false;
            }
            isOperationPerformed = false;
            var btn = (Button)sender!;
            if (btn.Text == ".")
            {
                if (!txtDisplay.Text.Contains('.')) txtDisplay.Text += ".";
            }
            else
                txtDisplay.Text += btn.Text;
        }

        // ════════════════════════════════════════════
        //  BINARY OPERATORS  +  -  ×  ÷
        // ════════════════════════════════════════════

        private void Operator_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            resultValue = v;
            operationPerformed = btn.Text;
            lblExpression.Text = $"{Fmt(resultValue)} {operationPerformed}";
            isOperationPerformed = true;
            isNewCalculation = false;
        }

        // ════════════════════════════════════════════
        //  EQUALS
        // ════════════════════════════════════════════

        private void Equals_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double b)) return;

            double result = operationPerformed switch
            {
                "+"    => resultValue + b,
                "-"    => resultValue - b,
                "\u00D7"    => resultValue * b,
                "\u00F7"    => b != 0 ? resultValue / b : double.NaN,
                "mod"  => b != 0 ? resultValue % b : double.NaN,
                "x\u207F"   => Math.Pow(resultValue, b),
                "\u207F\u221Ax" => b != 0 ? Math.Pow(resultValue, 1.0 / b) : double.NaN,
                _      => b
            };

            lblExpression.Text = $"{Fmt(resultValue)} {operationPerformed} {Fmt(b)} =";
            txtDisplay.Text = Bad(result) ? "Error" : Fmt(result);
            isOperationPerformed = true;
            isNewCalculation = true;
        }

        // ════════════════════════════════════════════
        //  CLEAR  /  BACKSPACE
        // ════════════════════════════════════════════

        private void Clear_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            lblExpression.Text = "";
            isNewCalculation = true;
            parenStack.Clear();
        }

        private void ClearEntry_Click(object? sender, EventArgs e)
            => txtDisplay.Text = "0";

        private void Back_Click(object? sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
                txtDisplay.Text = txtDisplay.Text[..^1];
            if (string.IsNullOrEmpty(txtDisplay.Text) || txtDisplay.Text == "-")
                txtDisplay.Text = "0";
        }

        // ════════════════════════════════════════════
        //  SINGLE-OPERAND  SCIENTIFIC
        // ════════════════════════════════════════════

        private void Scientific_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            string f = btn.Text;

            double r = f switch
            {
                "sin"   => isDegreeMode ? Math.Sin(D2R(v)) : Math.Sin(v),
                "cos"   => isDegreeMode ? Math.Cos(D2R(v)) : Math.Cos(v),
                "tan"   => isDegreeMode ? Math.Tan(D2R(v)) : Math.Tan(v),
                "sec"   => 1.0 / (isDegreeMode ? Math.Cos(D2R(v)) : Math.Cos(v)),
                "csc"   => 1.0 / (isDegreeMode ? Math.Sin(D2R(v)) : Math.Sin(v)),
                "cot"   => 1.0 / (isDegreeMode ? Math.Tan(D2R(v)) : Math.Tan(v)),
                "sin\u207B\u00B9" => isDegreeMode ? R2D(Math.Asin(v)) : Math.Asin(v),
                "cos\u207B\u00B9" => isDegreeMode ? R2D(Math.Acos(v)) : Math.Acos(v),
                "tan\u207B\u00B9" => isDegreeMode ? R2D(Math.Atan(v)) : Math.Atan(v),
                "sinh"  => Math.Sinh(v),
                "cosh"  => Math.Cosh(v),
                "tanh"  => Math.Tanh(v),
                "ln"    => Math.Log(v),
                "log"   => Math.Log10(v),
                "log\u2082" => Math.Log2(v),
                "e\u02E3"   => Math.Exp(v),
                "10\u02E3"  => Math.Pow(10, v),
                "2\u02E3"   => Math.Pow(2, v),
                "x\u00B2"   => v * v,
                "x\u00B3"   => v * v * v,
                "\u221A"    => Math.Sqrt(v),
                "\u221B"    => Math.Cbrt(v),
                "n!"    => Factorial(v),
                "|x|"   => Math.Abs(v),
                "1/x"   => v != 0 ? 1.0 / v : double.NaN,
                "\u230Ax\u230B" => Math.Floor(v),
                "\u2308x\u2309" => Math.Ceiling(v),
                _       => v
            };

            lblExpression.Text = $"{f}({Fmt(v)})";
            txtDisplay.Text = Bad(r) ? "Error" : Fmt(r);
            isOperationPerformed = true;
            isNewCalculation = true;
        }

        // ════════════════════════════════════════════
        //  TWO-OPERAND SCIENTIFIC  (xⁿ, ⁿ√x, mod)
        // ════════════════════════════════════════════

        private void TwoOperandScientific_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            resultValue = v;
            operationPerformed = btn.Text;
            lblExpression.Text = $"{Fmt(resultValue)} {operationPerformed}";
            isOperationPerformed = true;
            isNewCalculation = false;
        }

        // ════════════════════════════════════════════
        //  CONSTANTS  (π, e)
        // ════════════════════════════════════════════

        private void Constant_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            txtDisplay.Text = btn.Text switch
            {
                "\u03C0" => Fmt(Math.PI),
                "e"  => Fmt(Math.E),
                _    => txtDisplay.Text
            };
            isNewCalculation = true;
        }

        // ════════════════════════════════════════════
        //  TOGGLE  /  PERCENT  /  RANDOM
        // ════════════════════════════════════════════

        private void ToggleSign_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            txtDisplay.Text = Fmt(-v);
        }

        private void Percent_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double v)) return;
            txtDisplay.Text = Fmt(v / 100.0);
            isNewCalculation = true;
        }

        private void Random_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = Fmt(Random.Shared.NextDouble());
            isNewCalculation = true;
        }

        // ════════════════════════════════════════════
        //  MEMORY  (MC, MR, M+)
        // ════════════════════════════════════════════

        private void Memory_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            switch (btn.Text)
            {
                case "MC":
                    memoryValue = 0;
                    break;
                case "MR":
                    txtDisplay.Text = Fmt(memoryValue);
                    isNewCalculation = true;
                    break;
                case "M+":
                    if (double.TryParse(txtDisplay.Text, out double v))
                        memoryValue += v;
                    break;
            }
        }

        // ════════════════════════════════════════════
        //  DEG / RAD  TOGGLE
        // ════════════════════════════════════════════

        private void DegRad_Click(object? sender, EventArgs e)
        {
            isDegreeMode = !isDegreeMode;
            ((Button)sender!).Text = isDegreeMode ? "DEG" : "RAD";
        }

        // ════════════════════════════════════════════
        //  PARENTHESES  (stack-based)
        // ════════════════════════════════════════════

        private void Paren_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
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

                double cur = double.TryParse(txtDisplay.Text, out double v) ? v : 0;
                var (sv, so) = parenStack.Pop();
                resultValue = sv;
                operationPerformed = so;
                txtDisplay.Text = Fmt(cur);
                lblExpression.Text += " )";
                isOperationPerformed = true;
                isNewCalculation = true;
            }
        }

        // ════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════

        private static double D2R(double d) => d * Math.PI / 180.0;
        private static double R2D(double r) => r * 180.0 / Math.PI;
        private static bool Bad(double v) => double.IsNaN(v) || double.IsInfinity(v);

        private static double Factorial(double n)
        {
            if (n < 0 || n != Math.Floor(n) || n > 170) return double.NaN;
            double r = 1;
            for (int i = 2; i <= (int)n; i++) r *= i;
            return r;
        }

        private static string Fmt(double v)
        {
            if (Bad(v)) return "Error";
            if (v == Math.Floor(v) && Math.Abs(v) < 1e15)
                return ((long)v).ToString();
            return v.ToString("G10");
        }

        // ════════════════════════════════════════════
        //  DARK MENU RENDERER
        // ════════════════════════════════════════════

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColors()) { }
        }

        private sealed class DarkColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin           => Color.FromArgb(30, 30, 30);
            public override Color MenuStripGradientEnd             => Color.FromArgb(30, 30, 30);
            public override Color ToolStripDropDownBackground      => Color.FromArgb(38, 38, 38);
            public override Color ImageMarginGradientBegin         => Color.FromArgb(38, 38, 38);
            public override Color ImageMarginGradientMiddle        => Color.FromArgb(38, 38, 38);
            public override Color ImageMarginGradientEnd           => Color.FromArgb(38, 38, 38);
            public override Color MenuItemSelected                 => Color.FromArgb(65, 65, 65);
            public override Color MenuItemSelectedGradientBegin    => Color.FromArgb(65, 65, 65);
            public override Color MenuItemSelectedGradientEnd      => Color.FromArgb(65, 65, 65);
            public override Color MenuItemPressedGradientBegin     => Color.FromArgb(50, 50, 50);
            public override Color MenuItemPressedGradientEnd       => Color.FromArgb(50, 50, 50);
            public override Color MenuBorder                       => Color.FromArgb(55, 55, 55);
            public override Color MenuItemBorder                   => Color.FromArgb(80, 80, 80);
            public override Color SeparatorDark                    => Color.FromArgb(60, 60, 60);
            public override Color SeparatorLight                   => Color.FromArgb(60, 60, 60);
        }
    }
}
