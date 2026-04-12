#nullable enable
namespace CarolKids
{
    partial class CarolKidsForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ═══════════════════════════════════════════════
            //  MENU STRIP  (dark themed)
            // ═══════════════════════════════════════════════

            this.menuStrip = new MenuStrip();
            this.menuStrip.Renderer = new DarkMenuRenderer();
            this.menuStrip.BackColor = Color.FromArgb(30, 30, 30);
            this.menuStrip.ForeColor = Color.White;
            this.menuStrip.Font = new Font("Segoe UI", 10F);
            this.menuStrip.Padding = new Padding(8, 3, 0, 3);

            // ── File menu ──
            this.mnuFile = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuExit = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuExit.Click += MnuExit_Click;
            this.mnuFile.DropDownItems.Add(this.mnuExit);

            // ── Language menu ──
            this.mnuLang = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuEN = new ToolStripMenuItem("English") { ForeColor = Color.White };
            this.mnuEN.Click += (s, e) => SwitchLanguage(Lang.EN);
            this.mnuZH = new ToolStripMenuItem("\u4E2D\u6587(\u7E41\u9AD4)") { ForeColor = Color.White, Checked = true };
            this.mnuZH.Click += (s, e) => SwitchLanguage(Lang.ZH);
            this.mnuJA = new ToolStripMenuItem("\u65E5\u672C\u8A9E") { ForeColor = Color.White };
            this.mnuJA.Click += (s, e) => SwitchLanguage(Lang.JA);
            this.mnuLang.DropDownItems.AddRange([mnuEN, mnuZH, mnuJA]);

            // ── Help menu ──
            this.mnuHelp = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuGuide = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuGuide.Click += MnuGuide_Click;
            this.mnuShortcuts = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuShortcuts.Click += MnuShortcuts_Click;
            this.mnuFuncList = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuFuncList.Click += MnuFuncList_Click;
            this.mnuAbout = new ToolStripMenuItem { ForeColor = Color.White };
            this.mnuAbout.Click += MnuAbout_Click;
            this.mnuHelp.DropDownItems.AddRange([
                mnuGuide, mnuShortcuts, mnuFuncList,
                new ToolStripSeparator(),
                mnuAbout
            ]);

            this.menuStrip.Items.AddRange([mnuFile, mnuLang, mnuHelp]);
            this.MainMenuStrip = this.menuStrip;
            this.Controls.Add(this.menuStrip);

            // Style all dropdown backgrounds
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem mi)
                    foreach (ToolStripItem sub in mi.DropDownItems)
                        sub.BackColor = Color.FromArgb(38, 38, 38);
            }

            // ═══════════════════════════════════════════════
            //  DISPLAY AREA
            // ═══════════════════════════════════════════════

            this.lblExpression = new Label
            {
                AutoSize = false,
                BackColor = Color.FromArgb(28, 28, 28),
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(150, 150, 150),
                Location = new Point(16, 32),
                Size = new Size(630, 30),
                TextAlign = ContentAlignment.MiddleRight,
                Text = ""
            };

            this.txtDisplay = new TextBox
            {
                BackColor = Color.FromArgb(28, 28, 28),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 64),
                Size = new Size(630, 58),
                ReadOnly = true,
                Text = "0",
                TextAlign = HorizontalAlignment.Right
            };

            this.Controls.Add(this.lblExpression);
            this.Controls.Add(this.txtDisplay);

            // ═══════════════════════════════════════════════
            //  COLOR PALETTE
            // ═══════════════════════════════════════════════

            var cMem   = Color.FromArgb(126, 87, 194);    // Purple   – memory
            var cMode  = Color.FromArgb(96, 125, 139);    // BlueGray – mode/rand
            var cParen = Color.FromArgb(66, 165, 245);    // Blue     – parentheses
            var cSci   = Color.FromArgb(0, 137, 123);     // Teal     – scientific
            var cConst = Color.FromArgb(30, 136, 229);    // Blue     – constants
            var cClr   = Color.FromArgb(229, 57, 53);     // Red      – clear
            var cBack  = Color.FromArgb(255, 112, 67);    // Orange   – backspace
            var cMisc  = Color.FromArgb(171, 71, 188);    // Purple   – misc
            var cNum   = Color.FromArgb(55, 55, 55);      // DkGray   – numbers
            var cOp    = Color.FromArgb(255, 159, 10);    // Orange   – operators
            var cEq    = Color.FromArgb(67, 160, 71);     // Green    – equals

            // ═══════════════════════════════════════════════
            //  BUTTON GRID   6 cols  ×  10 rows
            //  Button 100 × 58,  gap 6 (extra 12 gap row 4→5)
            // ═══════════════════════════════════════════════

            int[] cx = [16, 122, 228, 334, 440, 546];
            int[] ry = [134, 198, 262, 326, 390, 460, 524, 588, 652, 716];

            // ── Row 0 : Mode & Memory ──
            Btn(cx[0], ry[0], "DEG",  cMode,  DegRad_Click);
            Btn(cx[1], ry[0], "MC",   cMem,   Memory_Click);
            Btn(cx[2], ry[0], "MR",   cMem,   Memory_Click);
            Btn(cx[3], ry[0], "M+",   cMem,   Memory_Click);
            Btn(cx[4], ry[0], "(",    cParen, Paren_Click);
            Btn(cx[5], ry[0], ")",    cParen, Paren_Click);

            // ── Row 1 : Trigonometric ──
            Btn(cx[0], ry[1], "sin",  cSci, Scientific_Click);
            Btn(cx[1], ry[1], "cos",  cSci, Scientific_Click);
            Btn(cx[2], ry[1], "tan",  cSci, Scientific_Click);
            Btn(cx[3], ry[1], "sec",  cSci, Scientific_Click);
            Btn(cx[4], ry[1], "csc",  cSci, Scientific_Click);
            Btn(cx[5], ry[1], "cot",  cSci, Scientific_Click);

            // ── Row 2 : Inverse & Hyperbolic ──
            Btn(cx[0], ry[2], "sin\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[1], ry[2], "cos\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[2], ry[2], "tan\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[3], ry[2], "sinh", cSci, Scientific_Click);
            Btn(cx[4], ry[2], "cosh", cSci, Scientific_Click);
            Btn(cx[5], ry[2], "tanh", cSci, Scientific_Click);

            // ── Row 3 : Logarithm & Exponential ──
            Btn(cx[0], ry[3], "ln",       cSci, Scientific_Click);
            Btn(cx[1], ry[3], "log",      cSci, Scientific_Click);
            Btn(cx[2], ry[3], "log\u2082", cSci, Scientific_Click);
            Btn(cx[3], ry[3], "e\u02E3",  cSci, Scientific_Click);
            Btn(cx[4], ry[3], "10\u02E3", cSci, Scientific_Click);
            Btn(cx[5], ry[3], "2\u02E3",  cSci, Scientific_Click);

            // ── Row 4 : Power & Root ──
            Btn(cx[0], ry[4], "x\u00B2",              cSci, Scientific_Click);
            Btn(cx[1], ry[4], "x\u00B3",              cSci, Scientific_Click);
            Btn(cx[2], ry[4], "x\u207F",              cSci, TwoOperandScientific_Click);
            Btn(cx[3], ry[4], "\u221A",                cSci, Scientific_Click);
            Btn(cx[4], ry[4], "\u221B",                cSci, Scientific_Click);
            Btn(cx[5], ry[4], "\u207F\u221Ax",         cSci, TwoOperandScientific_Click);

            // ── Row 5 : Constants & Misc ──
            Btn(cx[0], ry[5], "\u03C0",              cConst, Constant_Click);
            Btn(cx[1], ry[5], "e",                   cConst, Constant_Click);
            Btn(cx[2], ry[5], "n!",                  cSci,   Scientific_Click);
            Btn(cx[3], ry[5], "|x|",                 cSci,   Scientific_Click);
            Btn(cx[4], ry[5], "\u230Ax\u230B",       cSci,   Scientific_Click);
            Btn(cx[5], ry[5], "\u2308x\u2309",       cSci,   Scientific_Click);

            // ── Row 6 : 1/x  ←  7 8 9  ÷ ──
            Btn(cx[0], ry[6], "1/x",                 cSci,  Scientific_Click);
            Btn(cx[1], ry[6], "\u2190",              cBack, Back_Click);
            Btn(cx[2], ry[6], "7",                   cNum,  NumberButton_Click);
            Btn(cx[3], ry[6], "8",                   cNum,  NumberButton_Click);
            Btn(cx[4], ry[6], "9",                   cNum,  NumberButton_Click);
            Btn(cx[5], ry[6], "\u00F7",              cOp,   Operator_Click);

            // ── Row 7 : %  C  4 5 6  × ──
            Btn(cx[0], ry[7], "%",                   cMisc, Percent_Click);
            Btn(cx[1], ry[7], "C",                   cClr,  Clear_Click);
            Btn(cx[2], ry[7], "4",                   cNum,  NumberButton_Click);
            Btn(cx[3], ry[7], "5",                   cNum,  NumberButton_Click);
            Btn(cx[4], ry[7], "6",                   cNum,  NumberButton_Click);
            Btn(cx[5], ry[7], "\u00D7",              cOp,   Operator_Click);

            // ── Row 8 : ±  CE  1 2 3  - ──
            Btn(cx[0], ry[8], "\u00B1",              cMisc, ToggleSign_Click);
            Btn(cx[1], ry[8], "CE",                  cClr,  ClearEntry_Click);
            Btn(cx[2], ry[8], "1",                   cNum,  NumberButton_Click);
            Btn(cx[3], ry[8], "2",                   cNum,  NumberButton_Click);
            Btn(cx[4], ry[8], "3",                   cNum,  NumberButton_Click);
            Btn(cx[5], ry[8], "-",                   cOp,   Operator_Click);

            // ── Row 9 : mod  rand  0 .  =  + ──
            Btn(cx[0], ry[9], "mod",                 cMisc, TwoOperandScientific_Click);
            Btn(cx[1], ry[9], "rand",                cMode, Random_Click);
            Btn(cx[2], ry[9], "0",                   cNum,  NumberButton_Click);
            Btn(cx[3], ry[9], ".",                   cNum,  NumberButton_Click);
            Btn(cx[4], ry[9], "=",                   cEq,   Equals_Click);
            Btn(cx[5], ry[9], "+",                   cOp,   Operator_Click);

            // ═══════════════════════════════════════════════
            //  FORM SETTINGS
            // ═══════════════════════════════════════════════

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.ClientSize = new Size(662, 790);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.Name = "CarolKidsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F52C \u5DE5\u7A0B\u8A08\u7B97\u6A5F";
            this.KeyDown += Form_KeyDown;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Creates a colour-coded, rounded button and adds it to the form.
        /// </summary>
        private void Btn(int x, int y, string text, Color bg, EventHandler handler,
                         int w = 100, int h = 58)
        {
            var btn = new Button
            {
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Text = text,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                TabStop = false
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(bg.R + 35, 255),
                Math.Min(bg.G + 35, 255),
                Math.Min(bg.B + 35, 255));
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                Math.Max(bg.R - 25, 0),
                Math.Max(bg.G - 25, 0),
                Math.Max(bg.B - 25, 0));
            btn.Click += handler;

            // Rounded corners
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int r = 12;
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(w - r, 0, r, r, 270, 90);
            path.AddArc(w - r, h - r, r, r, 0, 90);
            path.AddArc(0, h - r, r, r, 90, 90);
            path.CloseAllFigures();
            btn.Region = new Region(path);

            this.Controls.Add(btn);
        }

        // ── Designer fields ──
        private Label lblExpression = null!;
        private TextBox txtDisplay = null!;
        private MenuStrip menuStrip = null!;
        private ToolStripMenuItem mnuFile = null!, mnuExit = null!;
        private ToolStripMenuItem mnuLang = null!, mnuEN = null!, mnuZH = null!, mnuJA = null!;
        private ToolStripMenuItem mnuHelp = null!, mnuGuide = null!,
                                  mnuShortcuts = null!, mnuFuncList = null!, mnuAbout = null!;
    }
}
