#nullable enable
namespace CarolKids
{
    partial class ParkourForm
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
                BackColor = Color.FromArgb(20, 20, 35)
            };

            lblTitle = new Label
            {
                Text = "\U0001F3C3 \u8DD1\u9177\u904A\u6232",
                Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 167, 38),
                Location = new Point(14, 10),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            lblScore = new Label
            {
                Text = "\u5206\u6578: 0",
                Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(200, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblScore);

            lblHighScore = new Label
            {
                Text = "\u6700\u9AD8: 0",
                Font = new Font("Microsoft JhengHei UI", 11F),
                ForeColor = Color.FromArgb(170, 170, 195),
                Location = new Point(370, 16),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblHighScore);

            lblDistance = new Label
            {
                Text = "\u8DDD\u96E2: 0 m",
                Font = new Font("Microsoft JhengHei UI", 10F),
                ForeColor = Color.FromArgb(130, 200, 255),
                Location = new Point(510, 18),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblDistance);

            lblCombo = new Label
            {
                Text = "",
                Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 82, 82),
                Location = new Point(660, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblCombo);

            this.Controls.Add(pnlHeader);

            // ── Game canvas ──
            pnlGame = new DoubleBufferedPanel
            {
                Location = new Point(0, 52),
                Size = new Size(CanvasW, CanvasH),
                BackColor = Color.FromArgb(12, 12, 24)
            };
            pnlGame.Paint += GamePanel_Paint;
            this.Controls.Add(pnlGame);

            // ── Footer panel ──
            pnlFooter = new Panel
            {
                Location = new Point(0, 52 + CanvasH),
                Size = new Size(CanvasW, 46),
                BackColor = Color.FromArgb(20, 20, 35)
            };

            btnStart = new Button
            {
                Text = "\u25B6 \u958B\u59CB",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(76, 175, 80),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 34),
                Location = new Point(14, 6),
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += BtnStart_Click;
            pnlFooter.Controls.Add(btnStart);

            btnPause = new Button
            {
                Text = "\u23F8 \u66AB\u505C",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 152, 0),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 34),
                Location = new Point(138, 6),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.Click += BtnPause_Click;
            pnlFooter.Controls.Add(btnPause);

            lblHint = new Label
            {
                Text = "Space/\u2191 \u8DF3\u8E8D  |  \u2193 \u6ED1\u884C  |  P \u66AB\u505C  |  R \u91CD\u4F86",
                Font = new Font("Microsoft JhengHei UI", 9F),
                ForeColor = Color.FromArgb(120, 120, 150),
                Location = new Point(254, 14),
                AutoSize = true
            };
            pnlFooter.Controls.Add(lblHint);

            this.Controls.Add(pnlFooter);

            // ── Form ──
            int formW = CanvasW;
            int formH = 52 + CanvasH + 46;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(12, 12, 24);
            this.ClientSize = new Size(formW, formH);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F3C3 \u8DD1\u9177\u904A\u6232 - Parkour Runner";
            this.Name = "ParkourForm";
            this.ResumeLayout(false);
        }

        // ── Fields ──
        private Panel pnlHeader = null!;
        private Panel pnlFooter = null!;
        private DoubleBufferedPanel pnlGame = null!;
        private Label lblTitle = null!;
        private Label lblScore = null!;
        private Label lblHighScore = null!;
        private Label lblDistance = null!;
        private Label lblCombo = null!;
        private Label lblHint = null!;
        private Button btnStart = null!;
        private Button btnPause = null!;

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
