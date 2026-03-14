namespace CarolKids.Form
{
    partial class CaculatorForm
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

            // ═══════════════════════════════════════════
            //  DISPLAY AREA
            // ═══════════════════════════════════════════

            this.lblExpression = new Label
            {
                AutoSize = false,
                BackColor = Color.FromArgb(28, 28, 28),
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(140, 140, 140),
                Location = new Point(12, 12),
                Size = new Size(517, 28),
                TextAlign = ContentAlignment.MiddleRight,
                Text = ""
            };

            this.txtDisplay = new TextBox
            {
                BackColor = Color.FromArgb(28, 28, 28),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 42),
                Size = new Size(517, 52),
                ReadOnly = true,
                Text = "0",
                TextAlign = HorizontalAlignment.Right
            };

            this.Controls.Add(this.lblExpression);
            this.Controls.Add(this.txtDisplay);

            // ═══════════════════════════════════════════
            //  COLOR PALETTE
            // ═══════════════════════════════════════════

            var cMem   = Color.FromArgb(126, 87, 194);    // Purple – memory
            var cMode  = Color.FromArgb(96, 125, 139);    // Blue-gray – DEG/RAD
            var cParen = Color.FromArgb(66, 165, 245);    // Blue – parentheses
            var cSci   = Color.FromArgb(0, 137, 123);     // Teal – scientific
            var cConst = Color.FromArgb(30, 136, 229);    // Blue – constants
            var cClr   = Color.FromArgb(229, 57, 53);     // Red – clear
            var cBack  = Color.FromArgb(255, 112, 67);    // Deep orange – backspace
            var cMisc  = Color.FromArgb(171, 71, 188);    // Purple – misc
            var cNum   = Color.FromArgb(55, 55, 55);      // Dark gray – numbers
            var cOp    = Color.FromArgb(255, 159, 10);    // Orange – operators
            var cEq    = Color.FromArgb(67, 160, 71);     // Green – equals

            // ═══════════════════════════════════════════
            //  BUTTON GRID  (6 cols × 9 rows)
            // ═══════════════════════════════════════════

            int[] cx = [12, 99, 186, 273, 360, 447];
            int[] ry = [100, 157, 214, 271, 328, 390, 447, 504, 561];

            // Row 0 — Memory & Mode
            Btn(cx[0], ry[0], "MC",  cMem,   Memory_Click);
            Btn(cx[1], ry[0], "MR",  cMem,   Memory_Click);
            Btn(cx[2], ry[0], "M+",  cMem,   Memory_Click);
            Btn(cx[3], ry[0], "DEG", cMode,  DegRad_Click);
            Btn(cx[4], ry[0], "(",   cParen, Paren_Click);
            Btn(cx[5], ry[0], ")",   cParen, Paren_Click);

            // Row 1 — Trig & basic scientific
            Btn(cx[0], ry[1], "sin", cSci, Scientific_Click);
            Btn(cx[1], ry[1], "cos", cSci, Scientific_Click);
            Btn(cx[2], ry[1], "tan", cSci, Scientific_Click);
            Btn(cx[3], ry[1], "x\u00B2",  cSci, Scientific_Click);
            Btn(cx[4], ry[1], "\u221A",   cSci, Scientific_Click);
            Btn(cx[5], ry[1], "C",   cClr, Clear_Click);

            // Row 2 — Inverse trig & cube
            Btn(cx[0], ry[2], "sin\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[1], ry[2], "cos\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[2], ry[2], "tan\u207B\u00B9", cSci, Scientific_Click);
            Btn(cx[3], ry[2], "x\u00B3",    cSci, Scientific_Click);
            Btn(cx[4], ry[2], "\u221B",     cSci, Scientific_Click);
            Btn(cx[5], ry[2], "CE",    cClr, ClearEntry_Click);

            // Row 3 — Logarithms & power
            Btn(cx[0], ry[3], "ln",  cSci,  Scientific_Click);
            Btn(cx[1], ry[3], "log", cSci,  Scientific_Click);
            Btn(cx[2], ry[3], "e\u02E3",  cSci,  Scientific_Click);
            Btn(cx[3], ry[3], "10\u02E3", cSci,  Scientific_Click);
            Btn(cx[4], ry[3], "x\u207F",  cSci,  TwoOperandScientific_Click);
            Btn(cx[5], ry[3], "\u2190",   cBack, Back_Click);

            // Row 4 — Constants & misc
            Btn(cx[0], ry[4], "\u03C0",   cConst, Constant_Click);
            Btn(cx[1], ry[4], "e",   cConst, Constant_Click);
            Btn(cx[2], ry[4], "n!",  cSci,   Scientific_Click);
            Btn(cx[3], ry[4], "|x|", cSci,   Scientific_Click);
            Btn(cx[4], ry[4], "1/x", cSci,   Scientific_Click);
            Btn(cx[5], ry[4], "%",   cMisc,  Percent_Click);

            // ── separator gap between scientific & numpad ──

            // Row 5 — Toggle, mod, 7 8 9 ÷
            Btn(cx[0], ry[5], "\u00B1",   cMisc, ToggleSign_Click);
            Btn(cx[1], ry[5], "mod", cMisc, TwoOperandScientific_Click);
            Btn(cx[2], ry[5], "7",   cNum,  NumberButton_Click);
            Btn(cx[3], ry[5], "8",   cNum,  NumberButton_Click);
            Btn(cx[4], ry[5], "9",   cNum,  NumberButton_Click);
            Btn(cx[5], ry[5], "\u00F7",   cOp,   Operator_Click);

            // Row 6 — Hyperbolic, 4 5 6 ×
            Btn(cx[0], ry[6], "sinh", cSci, Scientific_Click);
            Btn(cx[1], ry[6], "cosh", cSci, Scientific_Click);
            Btn(cx[2], ry[6], "4",    cNum, NumberButton_Click);
            Btn(cx[3], ry[6], "5",    cNum, NumberButton_Click);
            Btn(cx[4], ry[6], "6",    cNum, NumberButton_Click);
            Btn(cx[5], ry[6], "\u00D7",    cOp,  Operator_Click);

            // Row 7 — More scientific, 1 2 3 -
            Btn(cx[0], ry[7], "tanh", cSci, Scientific_Click);
            Btn(cx[1], ry[7], "2\u02E3",   cSci, Scientific_Click);
            Btn(cx[2], ry[7], "1",    cNum, NumberButton_Click);
            Btn(cx[3], ry[7], "2",    cNum, NumberButton_Click);
            Btn(cx[4], ry[7], "3",    cNum, NumberButton_Click);
            Btn(cx[5], ry[7], "-",    cOp,  Operator_Click);

            // Row 8 — Floor, Ceil, 0 . = +
            Btn(cx[0], ry[8], "\u230Ax\u230B", cSci,  Scientific_Click);
            Btn(cx[1], ry[8], "\u2308x\u2309", cSci,  Scientific_Click);
            Btn(cx[2], ry[8], "0",    cNum,  NumberButton_Click);
            Btn(cx[3], ry[8], ".",    cNum,  NumberButton_Click);
            Btn(cx[4], ry[8], "=",    cEq,   Equals_Click);
            Btn(cx[5], ry[8], "+",    cOp,   Operator_Click);

            // ═══════════════════════════════════════════
            //  FORM SETTINGS
            // ═══════════════════════════════════════════

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.ClientSize = new Size(541, 625);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CaculatorForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F52C CarolKids Engineering Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Creates a styled, rounded button and adds it to the form.
        /// </summary>
        private void Btn(int x, int y, string text, Color bg, EventHandler handler, int w = 82, int h = 52)
        {
            var btn = new Button
            {
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Text = text,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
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
            int r = 10;
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(w - r, 0, r, r, 270, 90);
            path.AddArc(w - r, h - r, r, r, 0, 90);
            path.AddArc(0, h - r, r, r, 90, 90);
            path.CloseAllFigures();
            btn.Region = new Region(path);

            this.Controls.Add(btn);
        }

        private Label lblExpression = null!;
        private TextBox txtDisplay = null!;
    }
}
