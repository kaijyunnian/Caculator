#nullable enable
namespace CarolKids
{
    partial class DrcForm
    {
        private System.ComponentModel.IContainer? components = null;
        private const string FF = "Microsoft JhengHei UI";

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ═══════════════════════════════════════════
            //  HEADER BAR
            // ═══════════════════════════════════════════

            var pnlHeader = new Panel
            {
                BackColor = Color.FromArgb(48, 63, 159),
                Location = new Point(0, 0),
                Size = new Size(1200, 58)
            };

            pnlHeader.Controls.Add(new Label
            {
                Text = "\U0001F50D \u8A2D\u8A08\u898F\u5247\u9A57\u8B49 (DRC)",
                Font = new Font(FF, 22F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 0),
                Size = new Size(1200, 58)
            });

            var btnBack = new Button
            {
                Text = "\u2190 \u8FD4\u56DE",
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(63, 81, 181),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 10),
                Size = new Size(110, 38),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(92, 107, 192);
            btnBack.Click += BtnBack_Click;
            pnlHeader.Controls.Add(btnBack);
            btnBack.BringToFront();

            this.Controls.Add(pnlHeader);

            // ═══════════════════════════════════════════
            //  LEFT: RULES PANEL
            // ═══════════════════════════════════════════

            var pnlRules = new Panel
            {
                Location = new Point(10, 66),
                Size = new Size(350, 430),
                BackColor = Color.FromArgb(250, 250, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            AddSectionHeader(pnlRules, "\U0001F4DD SVRF \u898F\u5247\u7DE8\u8F2F\u5668", 350);

            this.txtRules = new TextBox
            {
                Font = new Font("Consolas", 11F),
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.FromArgb(200, 220, 255),
                Location = new Point(5, 42),
                Size = new Size(338, 255),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true,
                WordWrap = false,
                BorderStyle = BorderStyle.None,
                Text = "// \u8F38\u5165 SVRF \u898F\u5247\r\n// \u4F8B: WIDTH M1 < 2\r\n// \u4F8B: SPACE M1 M2 < 1.5\r\n// \u4F8B: EXT M1 M2 < 1 REGION\r\n// \u4F8B: AND M1 M2 -> OUT\r\n// \u4F8B: OR M1 M2 -> OUT\r\n// \u4F8B: NOT M1 -> OUT"
            };
            pnlRules.Controls.Add(this.txtRules);

            var btnParse = MakeSmallBtn(5, 303, "\u25B6 \u89E3\u6790", Color.FromArgb(48, 63, 159));
            btnParse.Click += BtnParse_Click;
            pnlRules.Controls.Add(btnParse);

            var btnSample = MakeSmallBtn(115, 303, "\U0001F4CB \u7BC4\u4F8B", Color.FromArgb(96, 125, 139));
            btnSample.Click += BtnSample_Click;
            pnlRules.Controls.Add(btnSample);

            var btnClearRules = MakeSmallBtn(225, 303, "\u2715 \u6E05\u9664", Color.FromArgb(158, 158, 158));
            btnClearRules.Click += (s, e) => txtRules.Text = "";
            pnlRules.Controls.Add(btnClearRules);

            this.lblRuleStatus = new Label
            {
                Text = "",
                Font = new Font(FF, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(5, 345),
                Size = new Size(338, 30)
            };
            pnlRules.Controls.Add(this.lblRuleStatus);

            var btnStartVerify = new Button
            {
                Text = "\u25B6 \u958B\u59CB\u9A57\u8B49",
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 111, 0),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(5, 383),
                Size = new Size(338, 38),
                Cursor = Cursors.Hand
            };
            btnStartVerify.FlatAppearance.BorderSize = 0;
            btnStartVerify.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 145, 50);
            btnStartVerify.Click += BtnStartVerify_Click;
            pnlRules.Controls.Add(btnStartVerify);

            this.Controls.Add(pnlRules);

            // ═══════════════════════════════════════════
            //  LEFT: LAYER PANEL
            // ═══════════════════════════════════════════

            var pnlLayers = new Panel
            {
                Location = new Point(10, 504),
                Size = new Size(350, 130),
                BackColor = Color.FromArgb(250, 250, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            AddSectionHeader(pnlLayers, "\U0001F4D0 \u5716\u5C64\u7BA1\u7406", 350);

            pnlLayers.Controls.Add(new Label
            {
                Text = "\u540D\u7A31",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(5, 44),
                Size = new Size(45, 30)
            });

            this.txtLayerName = new TextBox
            {
                Font = new Font(FF, 11F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(55, 46),
                Size = new Size(165, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlLayers.Controls.Add(this.txtLayerName);

            var btnAddLayer = MakeSmallBtn(228, 44, "\uFF0B \u65B0\u589E", Color.FromArgb(46, 125, 50));
            btnAddLayer.Click += BtnAddLayer_Click;
            pnlLayers.Controls.Add(btnAddLayer);

            pnlLayers.Controls.Add(new Label
            {
                Text = "\u4F5C\u7528",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(5, 84),
                Size = new Size(45, 30)
            });

            this.cboLayer = new ComboBox
            {
                Font = new Font(FF, 11F),
                Location = new Point(55, 86),
                Size = new Size(165, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnlLayers.Controls.Add(this.cboLayer);

            this.lblShapeCount = new Label
            {
                Text = "\u5716\u5F62: 0",
                Font = new Font(FF, 10F),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(228, 84),
                Size = new Size(110, 30)
            };
            pnlLayers.Controls.Add(this.lblShapeCount);

            this.Controls.Add(pnlLayers);

            // ═══════════════════════════════════════════
            //  RIGHT: CANVAS PANEL
            // ═══════════════════════════════════════════

            var pnlCanvasWrap = new Panel
            {
                Location = new Point(370, 66),
                Size = new Size(820, 526),
                BackColor = Color.FromArgb(250, 250, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            AddSectionHeader(pnlCanvasWrap,
                "\U0001F3A8 \u4F48\u5C40\u756B\u5E03 \u2014 \u5728\u4F5C\u7528\u5716\u5C64\u4E0A\u62D6\u66F3\u4EE5\u7E6A\u88FD\u77E9\u5F62", 820);

            this.lblCoords = new Label
            {
                Text = "(0, 0)",
                Font = new Font("Consolas", 10F),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(5, 38),
                Size = new Size(150, 26)
            };
            pnlCanvasWrap.Controls.Add(this.lblCoords);

            var btnClearShapes = new Button
            {
                Text = "\u6E05\u9664\u5716\u5F62",
                Font = new Font(FF, 9F),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(158, 158, 158),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(620, 38),
                Size = new Size(90, 26),
                Cursor = Cursors.Hand
            };
            btnClearShapes.FlatAppearance.BorderSize = 0;
            btnClearShapes.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 180, 180);
            btnClearShapes.Click += BtnClearShapes_Click;
            pnlCanvasWrap.Controls.Add(btnClearShapes);

            pnlCanvasWrap.Controls.Add(new Label
            {
                Text = "\u53F3\u9375\u62D6\u66F3:\u5E73\u79FB  Shift+\u53F3\u9375:Zoom  M:\u6E2C\u91CF",
                Font = new Font(FF, 8F),
                ForeColor = Color.FromArgb(130, 130, 150),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(310, 38),
                Size = new Size(305, 26)
            });

            // Zoom buttons
            var btnZoomIn = MakeZoomBtn(160, 38, "\uFF0B", Color.FromArgb(48, 63, 159));
            btnZoomIn.Click += BtnZoomIn_Click;
            pnlCanvasWrap.Controls.Add(btnZoomIn);

            var btnZoomOut = MakeZoomBtn(194, 38, "\uFF0D", Color.FromArgb(48, 63, 159));
            btnZoomOut.Click += BtnZoomOut_Click;
            pnlCanvasWrap.Controls.Add(btnZoomOut);

            var btnZoomAll = MakeZoomBtn(228, 38, "\u2922", Color.FromArgb(46, 125, 50));
            btnZoomAll.Click += BtnZoomAll_Click;
            pnlCanvasWrap.Controls.Add(btnZoomAll);

            var btnMeasure = new Button
            {
                Text = "\U0001F4CF",
                Font = new Font(FF, 11F),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 150, 136),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(266, 38),
                Size = new Size(30, 26),
                Cursor = Cursors.Hand
            };
            btnMeasure.FlatAppearance.BorderSize = 0;
            btnMeasure.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 180, 166);
            btnMeasure.Click += (s, ev) => ToggleMeasure();
            this.toolTip = new ToolTip();
            toolTip.SetToolTip(btnMeasure, "\u6E2C\u91CF\u8DDD\u96E2 (M)");
            pnlCanvasWrap.Controls.Add(btnMeasure);

            this.canvas = new DoubleBufferedPanel
            {
                Location = new Point(2, 66),
                Size = new Size(814, 456),
                BackColor = Color.FromArgb(20, 20, 30)
            };
            this.canvas.Paint += Canvas_Paint;
            this.canvas.MouseDown += Canvas_MouseDown;
            this.canvas.MouseMove += Canvas_MouseMove;
            this.canvas.MouseUp += Canvas_MouseUp;
            this.canvas.MouseWheel += Canvas_MouseWheel;
            this.canvas.MouseEnter += (s, e) => canvas.Focus();
            pnlCanvasWrap.Controls.Add(this.canvas);

            this.Controls.Add(pnlCanvasWrap);

            // ═══════════════════════════════════════════
            //  BOTTOM: VIOLATIONS PANEL
            // ═══════════════════════════════════════════

            var pnlViolations = new Panel
            {
                Location = new Point(10, 600),
                Size = new Size(1180, 220),
                BackColor = Color.FromArgb(250, 250, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            AddSectionHeader(pnlViolations, "\u26A0 \u9055\u898F\u7D50\u679C", 1180);

            this.dgvViolations = new DataGridView
            {
                Location = new Point(5, 40),
                Size = new Size(1168, 132),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font(FF, 10F),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font(FF, 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(48, 63, 159),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                EnableHeadersVisualStyles = false
            };
            this.dgvViolations.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "vCmd",  HeaderText = "\u547D\u4EE4",  FillWeight = 10 },
                new DataGridViewTextBoxColumn { Name = "vRule", HeaderText = "\u898F\u5247",  FillWeight = 20 },
                new DataGridViewTextBoxColumn { Name = "vLoc",  HeaderText = "\u4F4D\u7F6E",  FillWeight = 12 },
                new DataGridViewTextBoxColumn { Name = "vDesc", HeaderText = "\u8AAA\u660E",  FillWeight = 58 }
            ]);
            pnlViolations.Controls.Add(this.dgvViolations);

            var btnRunDrc = new Button
            {
                Text = "\u25B6 \u57F7\u884C DRC",
                Font = new Font(FF, 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 125, 50),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(5, 180),
                Size = new Size(160, 34),
                Cursor = Cursors.Hand
            };
            btnRunDrc.FlatAppearance.BorderSize = 0;
            btnRunDrc.FlatAppearance.MouseOverBackColor = Color.FromArgb(76, 155, 80);
            btnRunDrc.Click += BtnRunDrc_Click;
            pnlViolations.Controls.Add(btnRunDrc);

            var btnClearAll = new Button
            {
                Text = "\u2715 \u6E05\u9664\u5168\u90E8",
                Font = new Font(FF, 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(229, 57, 53),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(175, 180),
                Size = new Size(140, 34),
                Cursor = Cursors.Hand
            };
            btnClearAll.FlatAppearance.BorderSize = 0;
            btnClearAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 87, 83);
            btnClearAll.Click += BtnClearAll_Click;
            pnlViolations.Controls.Add(btnClearAll);

            this.lblViolationCount = new Label
            {
                Text = "",
                Font = new Font(FF, 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(700, 180),
                Size = new Size(470, 34)
            };
            pnlViolations.Controls.Add(this.lblViolationCount);

            this.Controls.Add(pnlViolations);

            // ═══════════════════════════════════════════
            //  FORM
            // ═══════════════════════════════════════════

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(235, 238, 250);
            this.ClientSize = new Size(1200, 830);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F50D \u8A2D\u8A08\u898F\u5247\u9A57\u8B49 (DRC)";
            this.Name = "DrcForm";
            this.ResumeLayout(false);
        }

        // ─── Helper: Section Header ───────────────────

        private static void AddSectionHeader(Panel p, string text, int width)
        {
            p.Controls.Add(new Label
            {
                Text = text,
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(48, 63, 159),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 0),
                Size = new Size(width, 36)
            });
        }

        // ─── Helper: Small Button ─────────────────────

        private static Button MakeSmallBtn(int x, int y, string text, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font(FF, 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(105, 32),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(bg.R + 30, 255),
                Math.Min(bg.G + 30, 255),
                Math.Min(bg.B + 30, 255));
            return btn;
        }

        // ─── Helper: Zoom Button ─────────────────────

        private static Button MakeZoomBtn(int x, int y, string text, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font(FF, 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(30, 26),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(bg.R + 30, 255),
                Math.Min(bg.G + 30, 255),
                Math.Min(bg.B + 30, 255));
            return btn;
        }

        // ─── Double-Buffered Panel for flicker-free canvas ──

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

        // ─── Designer Fields ──────────────────────────

        private TextBox txtRules = null!;
        private TextBox txtLayerName = null!;
        private ComboBox cboLayer = null!;
        private Panel canvas = null!;
        private DataGridView dgvViolations = null!;
        private Label lblRuleStatus = null!, lblViolationCount = null!;
        private Label lblShapeCount = null!, lblCoords = null!;
        private ToolTip toolTip = null!;
    }
}
