#nullable enable
namespace CarolKids
{
    partial class StockForm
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

            // ── Left panel: category tree + stock list ──
            pnlLeft = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(240, 780),
                BackColor = Color.FromArgb(18, 18, 28),
                AutoScroll = true
            };

            var lblTitle = new Label
            {
                Text = "\U0001F4C8 \u80A1\u7968\u5206\u6790\u7CFB\u7D71",
                Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(10, 10),
                AutoSize = true
            };
            pnlLeft.Controls.Add(lblTitle);

            lblLastUpdate = new Label
            {
                Text = "\u6700\u5F8C\u66F4\u65B0: --",
                Font = new Font("Microsoft JhengHei UI", 8F),
                ForeColor = Color.FromArgb(130, 130, 150),
                Location = new Point(10, 40),
                AutoSize = true
            };
            pnlLeft.Controls.Add(lblLastUpdate);

            btnRefresh = new Button
            {
                Text = "\u21BB \u5237\u65B0",
                Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 136, 229),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(150, 36),
                Size = new Size(80, 26),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += BtnRefresh_Click;
            pnlLeft.Controls.Add(btnRefresh);

            // Stock list panel (populated dynamically)
            pnlStockList = new Panel
            {
                Location = new Point(0, 68),
                Size = new Size(240, 710),
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            pnlLeft.Controls.Add(pnlStockList);

            this.Controls.Add(pnlLeft);

            // ── Center panel: chart + detail ──
            pnlCenter = new Panel
            {
                Location = new Point(240, 0),
                Size = new Size(700, 780),
                BackColor = Color.FromArgb(12, 12, 20)
            };

            lblStockName = new Label
            {
                Text = "\u9078\u64C7\u4E00\u6A94\u80A1\u7968\u67E5\u770B\u8A73\u60C5",
                Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 10),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblStockName);

            lblPrice = new Label
            {
                Text = "",
                Font = new Font("Consolas", 28F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(16, 48),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblPrice);

            lblChange = new Label
            {
                Text = "",
                Font = new Font("Microsoft JhengHei UI", 13F),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(16, 92),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblChange);

            lblVolume = new Label
            {
                Text = "",
                Font = new Font("Microsoft JhengHei UI", 10F),
                ForeColor = Color.FromArgb(180, 180, 200),
                Location = new Point(16, 120),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblVolume);

            lblTwd = new Label
            {
                Text = "",
                Font = new Font("Microsoft JhengHei UI", 10F),
                ForeColor = Color.FromArgb(255, 183, 77),
                Location = new Point(300, 120),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblTwd);

            // Chart area
            chartPanel = new DoubleBufferedPanel
            {
                Location = new Point(16, 150),
                Size = new Size(668, 300),
                BackColor = Color.FromArgb(22, 22, 36)
            };
            chartPanel.Paint += ChartPanel_Paint;
            pnlCenter.Controls.Add(chartPanel);

            // Detail info grid
            lblDetailHeader = new Label
            {
                Text = "\u2500\u2500 \u8A73\u7D30\u8CC7\u8A0A \u2500\u2500",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 220),
                Location = new Point(16, 462),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblDetailHeader);

            pnlDetail = new Panel
            {
                Location = new Point(16, 490),
                Size = new Size(668, 140),
                BackColor = Color.FromArgb(26, 26, 40),
                AutoScroll = true
            };
            pnlCenter.Controls.Add(pnlDetail);

            // News section
            lblNewsHeader = new Label
            {
                Text = "\U0001F4F0 \u76F8\u95DC\u65B0\u805E",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 220),
                Location = new Point(16, 640),
                AutoSize = true
            };
            pnlCenter.Controls.Add(lblNewsHeader);

            pnlNews = new Panel
            {
                Location = new Point(16, 668),
                Size = new Size(668, 100),
                BackColor = Color.FromArgb(26, 26, 40),
                AutoScroll = true
            };
            pnlCenter.Controls.Add(pnlNews);

            this.Controls.Add(pnlCenter);

            // ── Right panel: Naval Ravikant wisdom ──
            pnlRight = new Panel
            {
                Location = new Point(940, 0),
                Size = new Size(300, 780),
                BackColor = Color.FromArgb(15, 15, 25),
                AutoScroll = true
            };

            var lblNaval = new Label
            {
                Text = "\U0001F4DA \u7D0D\u74E6\u723E\u5BF6\u5178",
                Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(10, 10),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblNaval);

            var lblNavalSub = new Label
            {
                Text = "The Almanack of Naval Ravikant",
                Font = new Font("Microsoft JhengHei UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, 140, 170),
                Location = new Point(10, 38),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblNavalSub);

            pnlNaval = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(300, 720),
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            pnlRight.Controls.Add(pnlNaval);

            this.Controls.Add(pnlRight);

            // ── Status bar ──
            lblStatus = new Label
            {
                Text = "\u6B61\u8FCE\u4F7F\u7528\u80A1\u7968\u5206\u6790\u7CFB\u7D71",
                Font = new Font("Microsoft JhengHei UI", 9F),
                ForeColor = Color.FromArgb(160, 160, 180),
                BackColor = Color.FromArgb(10, 10, 18),
                Location = new Point(0, 780),
                Size = new Size(1240, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            this.Controls.Add(lblStatus);

            // ── Form settings ──
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(12, 12, 20);
            this.ClientSize = new Size(1240, 804);
            this.MinimumSize = new Size(1240, 804);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F4C8 \u80A1\u7968\u5206\u6790\u7CFB\u7D71 - Stock Analysis System";
            this.Name = "StockForm";
            this.ResumeLayout(false);
        }

        // ── Fields ──
        private Panel pnlLeft = null!;
        private Panel pnlStockList = null!;
        private Panel pnlCenter = null!;
        private Panel pnlRight = null!;
        private Panel pnlDetail = null!;
        private Panel pnlNews = null!;
        private Panel pnlNaval = null!;
        private DoubleBufferedPanel chartPanel = null!;
        private Label lblStockName = null!;
        private Label lblPrice = null!;
        private Label lblChange = null!;
        private Label lblVolume = null!;
        private Label lblTwd = null!;
        private Label lblDetailHeader = null!;
        private Label lblNewsHeader = null!;
        private Label lblLastUpdate = null!;
        private Label lblStatus = null!;
        private Button btnRefresh = null!;

        // ─── Double-Buffered Panel for flicker-free chart ──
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
