#nullable enable
using System.Drawing.Drawing2D;

namespace CarolKids
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel _scrollPanel = null!;
        private Panel _contentPanel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.DoubleBuffered = true;

            // ── Scroll body (the parchment area) ──
            _scrollPanel = new Panel
            {
                Location = new Point(40, 10),
                Size = new Size(560, 960),
                BackColor = Color.Transparent
            };
            _scrollPanel.Paint += ScrollPanel_Paint;

            // ── Scrollable content inside the parchment ──
            _contentPanel = new Panel
            {
                Location = new Point(45, 75),
                Size = new Size(470, 810),
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            int py = 10;

            // Title on scroll
            _contentPanel.Controls.Add(new Label
            {
                AutoSize = false,
                Text = "\U0001F3E0 CarolKids",
                Font = new Font("Microsoft JhengHei UI", 26F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 50, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, py),
                Size = new Size(450, 48)
            });
            py += 48;
            _contentPanel.Controls.Add(new Label
            {
                AutoSize = false,
                Text = "\u2500\u2500\u2500  \u61C9\u7528\u4E2D\u5FC3  \u2500\u2500\u2500",
                Font = new Font("Microsoft JhengHei UI", 12F),
                ForeColor = Color.FromArgb(150, 120, 80),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, py),
                Size = new Size(450, 28)
            });
            py += 42;

            // Menu buttons as scroll items
            py = MakeScrollBtn(py, "\U0001F52C  \u5DE5\u7A0B\u8A08\u7B97\u6A5F", Color.FromArgb(0, 137, 123), BtnCalc_Click);
            py = MakeScrollBtn(py, "\U0001F33E  \u8FB2\u696D\u7BA1\u7406\u7CFB\u7D71", Color.FromArgb(46, 125, 50), BtnFarm_Click);
            py = MakeScrollBtn(py, "\U0001F4D6  \u8056\u7D93\u5B78\u7FD2\u7CFB\u7D71", Color.FromArgb(121, 85, 72), BtnBible_Click);
            py = MakeScrollBtn(py, "\U0001F50D  \u8A2D\u8A08\u898F\u5247\u9A57\u8B49", Color.FromArgb(48, 63, 159), BtnDrc_Click);
            py = MakeScrollBtn(py, "\U0001F4C8  \u80A1\u7968\u5206\u6790\u7CFB\u7D71", Color.FromArgb(183, 28, 28), BtnStock_Click);
            py = MakeScrollBtn(py, "\U0001F40D  \u8CAA\u5403\u86C7\u904A\u6232", Color.FromArgb(0, 150, 136), BtnSnake_Click);
            py = MakeScrollBtn(py, "\U0001F3C3  \u8DD1\u9177\u904A\u6232", Color.FromArgb(230, 81, 0), BtnParkour_Click);
            py = MakeScrollBtn(py, "\U0001F52B  FPS \u5C04\u64CA\u904A\u6232", Color.FromArgb(198, 40, 40), BtnFps_Click);
            py = MakeScrollBtn(py, "\U0001F9E9  \u8FF7\u5BAE\u904A\u6232 (10\u95DC)", Color.FromArgb(81, 45, 168), BtnMaze_Click);
            py = MakeScrollBtn(py, "\u2694\uFE0F  \u6253\u602A\u7DF4\u7B49 RPG", Color.FromArgb(180, 60, 60), BtnRpg_Click);
            py = MakeScrollBtn(py, "\U0001F3CE\uFE0F  \u8CFD\u8ECA\u7529\u5C3E\u904A\u6232", Color.FromArgb(0, 100, 180), BtnDrift_Click);

            // Footer
            _contentPanel.Controls.Add(new Label
            {
                AutoSize = false,
                Text = "\u00A9 2025 CarolKids  v7.0",
                Font = new Font("Microsoft JhengHei UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(170, 145, 110),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, py + 5),
                Size = new Size(450, 20)
            });

            _scrollPanel.Controls.Add(_contentPanel);
            this.Controls.Add(_scrollPanel);
            this.Paint += HomeForm_Paint;

            // Form
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(62, 44, 30);
            this.ClientSize = new Size(640, 980);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "CarolKids";
            this.Name = "HomeForm";
            this.ResumeLayout(false);
        }

        // ── Draw the scroll parchment with top/bottom rollers ──
        private void ScrollPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = _scrollPanel.ClientRectangle;

            int rollerH = 54;
            int bodyTop = rollerH - 12;
            int bodyBottom = r.Height - rollerH + 12;

            // ── Parchment body ──
            using var parchBrush = new LinearGradientBrush(
                new Rectangle(0, bodyTop, r.Width, bodyBottom - bodyTop),
                Color.FromArgb(245, 230, 195),
                Color.FromArgb(235, 215, 175),
                LinearGradientMode.Horizontal);
            g.FillRectangle(parchBrush, 20, bodyTop, r.Width - 40, bodyBottom - bodyTop);

            // Parchment edge shadows
            using var edgePenL = new Pen(Color.FromArgb(60, 100, 70, 30), 2);
            using var edgePenR = new Pen(Color.FromArgb(40, 80, 50, 10), 1);
            g.DrawLine(edgePenL, 20, bodyTop, 20, bodyBottom);
            g.DrawLine(edgePenR, r.Width - 21, bodyTop, r.Width - 21, bodyBottom);

            // Aged stain effects
            using var stain = new SolidBrush(Color.FromArgb(15, 160, 120, 60));
            g.FillEllipse(stain, 60, bodyTop + 80, 120, 60);
            g.FillEllipse(stain, r.Width - 180, bodyBottom - 150, 100, 70);
            g.FillEllipse(stain, 150, bodyBottom - 80, 80, 40);

            // ── Top roller ──
            DrawRoller(g, 0, 0, r.Width, rollerH);

            // ── Bottom roller ──
            DrawRoller(g, 0, r.Height - rollerH, r.Width, rollerH);
        }

        private static void DrawRoller(Graphics g, int x, int y, int w, int h)
        {
            // Roller shadow
            using var shadowBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0));
            g.FillEllipse(shadowBrush, x + 6, y + 4, w - 12, h);

            // Main wood cylinder
            var rollerRect = new Rectangle(x + 4, y, w - 8, h);
            using var woodBrush = new LinearGradientBrush(
                rollerRect, Color.FromArgb(140, 90, 45), Color.FromArgb(95, 58, 28),
                LinearGradientMode.Vertical);
            g.FillEllipse(woodBrush, rollerRect);

            // Wood highlight (top shine)
            using var shine = new LinearGradientBrush(
                new Rectangle(x + 4, y, w - 8, h / 2),
                Color.FromArgb(80, 255, 220, 160),
                Color.FromArgb(0, 255, 220, 160),
                LinearGradientMode.Vertical);
            g.FillEllipse(shine, x + 20, y + 2, w - 44, h / 2);

            // Roller end caps (knobs)
            DrawKnob(g, x - 6, y - 4, 36, h + 8);
            DrawKnob(g, x + w - 30, y - 4, 36, h + 8);

            // Wood grain lines
            using var grainPen = new Pen(Color.FromArgb(25, 60, 30, 10), 1);
            for (int i = 0; i < 3; i++)
            {
                int gy = y + h / 4 + i * (h / 5);
                g.DrawLine(grainPen, x + 40, gy, x + w - 40, gy);
            }
        }

        private static void DrawKnob(Graphics g, int x, int y, int w, int h)
        {
            var knobRect = new Rectangle(x, y, w, h);
            using var knobBrush = new LinearGradientBrush(
                knobRect, Color.FromArgb(160, 105, 55), Color.FromArgb(80, 45, 18),
                LinearGradientMode.Vertical);
            g.FillEllipse(knobBrush, knobRect);
            using var knobShine = new SolidBrush(Color.FromArgb(50, 255, 230, 180));
            g.FillEllipse(knobShine, x + 4, y + 2, w - 8, h / 3);
            using var knobBorder = new Pen(Color.FromArgb(80, 50, 25, 5), 1.5f);
            g.DrawEllipse(knobBorder, knobRect);
        }

        // ── Dark wood background texture ──
        private void HomeForm_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            // Subtle wood grain on form background
            using var grainPen = new Pen(Color.FromArgb(18, 0, 0, 0), 1);
            for (int i = 0; i < this.ClientSize.Height; i += 6)
            {
                int offset = (int)(Math.Sin(i * 0.05) * 3);
                g.DrawLine(grainPen, offset, i, this.ClientSize.Width + offset, i);
            }
        }

        // ── Scroll-style menu button ──
        private int MakeScrollBtn(int y, string text, Color accent, EventHandler handler)
        {
            int w = 430, h = 62;
            var btn = new Button
            {
                Text = text,
                Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 45, 20),
                BackColor = Color.FromArgb(240, 222, 185),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, y),
                Size = new Size(w, h),
                Cursor = Cursors.Hand,
                TabStop = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                ImageAlign = ContentAlignment.MiddleRight
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 175, 130);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 200);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 200, 160);

            // Paint accent bar + separator
            btn.Paint += (s, pe) =>
            {
                var bg = (Button)s!;
                var gg = pe.Graphics;
                gg.SmoothingMode = SmoothingMode.AntiAlias;

                // Left accent bar
                using var accentBrush = new SolidBrush(accent);
                gg.FillRoundedRectangle(accentBrush, new Rectangle(4, 8, 6, bg.Height - 16), 3);

                // Bottom separator line (ink brush style)
                using var sepPen = new Pen(Color.FromArgb(40, 120, 90, 50), 1);
                gg.DrawLine(sepPen, 20, bg.Height - 1, bg.Width - 20, bg.Height - 1);

                // Right arrow
                using var arrowBrush = new SolidBrush(Color.FromArgb(80, 160, 130, 80));
                var arrowFont = new Font("Segoe UI", 14f);
                gg.DrawString("\u276F", arrowFont, arrowBrush, bg.Width - 35, bg.Height / 2 - 12);
                arrowFont.Dispose();
            };

            btn.Click += handler;
            _contentPanel.Controls.Add(btn);
            return y + h + 10;
        }
    }

    // ── Extension: FillRoundedRectangle ──
    static class GraphicsScrollExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(brush, path);
        }
    }
}
