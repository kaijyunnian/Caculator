#nullable enable
namespace CarolKids
{
    partial class FpsForm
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

            // ── HUD top bar ──
            pnlHud = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(10, 10, 16)
            };

            lblHp = new Label
            {
                Text = "\u2764 100",
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(244, 67, 54),
                Location = new Point(14, 8),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblHp);

            lblAmmo = new Label
            {
                Text = "\U0001F4A3 30 / 90",
                Font = new Font("Consolas", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(140, 9),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblAmmo);

            lblScore = new Label
            {
                Text = "\u2605 0",
                Font = new Font("Consolas", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(340, 9),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblScore);

            lblWave = new Label
            {
                Text = "Wave 1",
                Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Location = new Point(460, 9),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblWave);

            lblEnemies = new Label
            {
                Text = "\u6575\u4EBA: 0",
                Font = new Font("Microsoft JhengHei UI", 10F),
                ForeColor = Color.FromArgb(180, 180, 200),
                Location = new Point(570, 11),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblEnemies);

            lblFps = new Label
            {
                Text = "",
                Font = new Font("Consolas", 9F),
                ForeColor = Color.FromArgb(80, 80, 100),
                Location = new Point(680, 13),
                AutoSize = true
            };
            pnlHud.Controls.Add(lblFps);

            this.Controls.Add(pnlHud);

            // ── 3D viewport (raycaster) ──
            pnlView = new DoubleBufferedPanel
            {
                Location = new Point(0, 40),
                Size = new Size(ViewW, ViewH),
                BackColor = Color.Black
            };
            pnlView.Paint += Viewport_Paint;
            pnlView.MouseMove += Viewport_MouseMove;
            pnlView.MouseDown += Viewport_MouseDown;
            this.Controls.Add(pnlView);

            // ── Minimap overlay (drawn in Paint) ──

            // ── Bottom bar ──
            pnlBottom = new Panel
            {
                Location = new Point(0, 40 + ViewH),
                Size = new Size(ViewW, 36),
                BackColor = Color.FromArgb(10, 10, 16)
            };

            lblHint = new Label
            {
                Text = "WASD \u79FB\u52D5 | \u6ED1\u9F20\u7784\u6E96 | \u5DE6\u9375\u5C04\u64CA | R \u63DB\u5F48 | Tab \u5730\u5716 | Esc \u9078\u55AE",
                Font = new Font("Microsoft JhengHei UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 130),
                Location = new Point(14, 9),
                AutoSize = true
            };
            pnlBottom.Controls.Add(lblHint);

            this.Controls.Add(pnlBottom);

            // ── Form ──
            int formH = 40 + ViewH + 36;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Black;
            this.ClientSize = new Size(ViewW, formH);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F52B FPS \u5C04\u64CA\u904A\u6232 - Raycaster";
            this.Name = "FpsForm";
            this.ResumeLayout(false);
        }

        // ── Fields ──
        private Panel pnlHud = null!;
        private Panel pnlBottom = null!;
        private DoubleBufferedPanel pnlView = null!;
        private Label lblHp = null!;
        private Label lblAmmo = null!;
        private Label lblScore = null!;
        private Label lblWave = null!;
        private Label lblEnemies = null!;
        private Label lblFps = null!;
        private Label lblHint = null!;

        private sealed class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.OptimizedDoubleBuffer, true);
            }
        }
    }
}
