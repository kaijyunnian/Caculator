#nullable enable
namespace CarolKids
{
    partial class MazeForm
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

            // ── Header panel ──
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(18, 18, 30)
            };

            lblLevel = new Label
            {
                Text = "第 1 關",
                Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(186, 104, 200),
                Location = new Point(16, 10),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblLevel);

            lblTime = new Label
            {
                Text = "⏱ 00:00",
                Font = new Font("Microsoft JhengHei UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(260, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTime);

            lblSteps = new Label
            {
                Text = "步數: 0",
                Font = new Font("Microsoft JhengHei UI", 11F),
                ForeColor = Color.FromArgb(140, 200, 255),
                Location = new Point(400, 16),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblSteps);

            lblKeys = new Label
            {
                Text = "",
                Font = new Font("Microsoft JhengHei UI", 11F),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(530, 16),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblKeys);

            this.Controls.Add(pnlHeader);

            // ── Game canvas ──
            pnlGame = new DoubleBufferedPanel
            {
                Location = new Point(0, 52),
                Size = new Size(640, 400),
                BackColor = Color.FromArgb(10, 8, 20)
            };
            pnlGame.Paint += GamePanel_Paint;
            this.Controls.Add(pnlGame);

            // ── Footer panel ──
            pnlFooter = new Panel
            {
                Location = new Point(0, 452),
                Size = new Size(640, 42),
                BackColor = Color.FromArgb(18, 18, 30)
            };

            btnStart = new Button
            {
                Text = "▶ 重新開始",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(76, 175, 80),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 34),
                Location = new Point(16, 4),
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += BtnStart_Click;
            pnlFooter.Controls.Add(btnStart);

            btnHint = new Button
            {
                Text = "\U0001F4A1 提示 (H)",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 152, 0),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(130, 34),
                Location = new Point(170, 4),
                Cursor = Cursors.Hand
            };
            btnHint.FlatAppearance.BorderSize = 0;
            btnHint.Click += BtnHint_Click;
            pnlFooter.Controls.Add(btnHint);

            lblHint = new Label
            {
                Text = "←↑→↓ 或 WASD 移動  |  H 提示  |  R 重來",
                Font = new Font("Microsoft JhengHei UI", 9F),
                ForeColor = Color.FromArgb(120, 120, 150),
                Location = new Point(316, 12),
                AutoSize = true
            };
            pnlFooter.Controls.Add(lblHint);

            this.Controls.Add(pnlFooter);

            // ── Form ──
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(12, 12, 20);
            this.ClientSize = new Size(640, 494);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F9E9 迷宮冒險 - Maze Adventure";
            this.Name = "MazeForm";
            this.ResumeLayout(false);
        }

        // ── Fields ──
        private Panel pnlHeader = null!;
        private Panel pnlFooter = null!;
        private DoubleBufferedPanel pnlGame = null!;
        private Label lblLevel = null!;
        private Label lblTime = null!;
        private Label lblSteps = null!;
        private Label lblKeys = null!;
        private Label lblHint = null!;
        private Button btnStart = null!;
        private Button btnHint = null!;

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
