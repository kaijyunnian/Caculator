#nullable enable
namespace CarolKids
{
    partial class SnakeForm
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
                Height = 60,
                BackColor = Color.FromArgb(18, 18, 30)
            };

            lblTitle = new Label
            {
                Text = "\U0001F40D \u8CEA\u5403\u86C7",
                Font = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(16, 10),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            lblScore = new Label
            {
                Text = "\u5206\u6578: 0",
                Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(200, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblScore);

            lblHighScore = new Label
            {
                Text = "\u6700\u9AD8: 0",
                Font = new Font("Microsoft JhengHei UI", 12F),
                ForeColor = Color.FromArgb(180, 180, 200),
                Location = new Point(370, 18),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblHighScore);

            lblSpeed = new Label
            {
                Text = "\u901F\u5EA6: 1",
                Font = new Font("Microsoft JhengHei UI", 10F),
                ForeColor = Color.FromArgb(140, 200, 255),
                Location = new Point(500, 20),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblSpeed);

            this.Controls.Add(pnlHeader);

            // ── Game canvas ──
            pnlGame = new DoubleBufferedPanel
            {
                Location = new Point(0, 60),
                Size = new Size(GridCols * CellSize, GridRows * CellSize),
                BackColor = Color.FromArgb(12, 12, 20)
            };
            pnlGame.Paint += GamePanel_Paint;
            this.Controls.Add(pnlGame);

            // ── Footer panel ──
            int footerY = 60 + GridRows * CellSize;
            pnlFooter = new Panel
            {
                Location = new Point(0, footerY),
                Size = new Size(GridCols * CellSize, 50),
                BackColor = Color.FromArgb(18, 18, 30)
            };

            btnStart = new Button
            {
                Text = "\u25B6 \u958B\u59CB\u904A\u6232",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(76, 175, 80),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 36),
                Location = new Point(16, 7),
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
                Size = new Size(100, 36),
                Location = new Point(170, 7),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.Click += BtnPause_Click;
            pnlFooter.Controls.Add(btnPause);

            lblHint = new Label
            {
                Text = "\u2190\u2191\u2192\u2193 \u6216 WASD \u63A7\u5236\u65B9\u5411  |  Space \u66AB\u505C  |  R \u91CD\u65B0\u958B\u59CB",
                Font = new Font("Microsoft JhengHei UI", 9F),
                ForeColor = Color.FromArgb(120, 120, 150),
                Location = new Point(286, 14),
                AutoSize = true
            };
            pnlFooter.Controls.Add(lblHint);

            this.Controls.Add(pnlFooter);

            // ── Form ──
            int formW = GridCols * CellSize;
            int formH = 60 + GridRows * CellSize + 50;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(12, 12, 20);
            this.ClientSize = new Size(formW, formH);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F40D \u8CEA\u5403\u86C7\u904A\u6232 - Snake Game";
            this.Name = "SnakeForm";
            this.ResumeLayout(false);
        }

        // ── Fields ──
        private Panel pnlHeader = null!;
        private Panel pnlFooter = null!;
        private DoubleBufferedPanel pnlGame = null!;
        private Label lblTitle = null!;
        private Label lblScore = null!;
        private Label lblHighScore = null!;
        private Label lblSpeed = null!;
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
