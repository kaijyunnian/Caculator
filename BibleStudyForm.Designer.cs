#nullable enable
namespace CarolKids
{
    partial class BibleStudyForm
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
                BackColor = Color.FromArgb(121, 85, 72),
                Location = new Point(0, 0),
                Size = new Size(1200, 58)
            };

            var lblTitle = new Label
            {
                Text = "\U0001F4D6 \u8056\u7D93\u5B78\u7FD2\u7CFB\u7D71",
                Font = new Font(FF, 22F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 0),
                Size = new Size(1200, 58)
            };
            pnlHeader.Controls.Add(lblTitle);

            var btnBack = new Button
            {
                Text = "\u2190 \u8FD4\u56DE",
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(141, 110, 99),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 10),
                Size = new Size(110, 38),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 136, 127);
            btnBack.Click += BtnBack_Click;
            pnlHeader.Controls.Add(btnBack);
            btnBack.BringToFront();

            this.Controls.Add(pnlHeader);

            // ═══════════════════════════════════════════
            //  LEFT PANEL  ─  日誌列表
            // ═══════════════════════════════════════════

            var pnlList = new Panel
            {
                Location = new Point(15, 66),
                Size = new Size(380, 695),
                BackColor = Color.FromArgb(255, 253, 248),
                BorderStyle = BorderStyle.FixedSingle
            };
            AddSectionHeader(pnlList, "\U0001F4CB \u65E5\u8A8C\u5217\u8868");

            this.dgvEntries = new DataGridView
            {
                Location = new Point(5, 48),
                Size = new Size(368, 590),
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
                    BackColor = Color.FromArgb(121, 85, 72),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                EnableHeadersVisualStyles = false
            };
            this.dgvEntries.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "colDate",    HeaderText = "\u65E5\u671F",   FillWeight = 22 },
                new DataGridViewTextBoxColumn { Name = "colTime",    HeaderText = "\u6642\u9593",   FillWeight = 12 },
                new DataGridViewTextBoxColumn { Name = "colAuthor",  HeaderText = "\u4F5C\u8005",   FillWeight = 16 },
                new DataGridViewTextBoxColumn { Name = "colPreview", HeaderText = "\u9810\u89BD",   FillWeight = 50 }
            ]);
            pnlList.Controls.Add(this.dgvEntries);

            var btnNew = new Button
            {
                Text = "\u2795 \u65B0\u589E",
                Font = new Font(FF, 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 125, 50),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(5, 648),
                Size = new Size(178, 38),
                Cursor = Cursors.Hand
            };
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(76, 155, 80);
            btnNew.Click += BtnNew_Click;
            pnlList.Controls.Add(btnNew);

            var btnDelete = new Button
            {
                Text = "\U0001F5D1 \u522A\u9664",
                Font = new Font(FF, 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(229, 57, 53),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(190, 648),
                Size = new Size(178, 38),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 87, 83);
            btnDelete.Click += BtnDelete_Click;
            pnlList.Controls.Add(btnDelete);

            this.Controls.Add(pnlList);

            // ═══════════════════════════════════════════
            //  RIGHT PANEL  ─  編輯日誌
            // ═══════════════════════════════════════════

            var pnlEdit = new Panel
            {
                Location = new Point(410, 66),
                Size = new Size(775, 695),
                BackColor = Color.FromArgb(255, 253, 248),
                BorderStyle = BorderStyle.FixedSingle
            };
            AddSectionHeader(pnlEdit, "\u270F\uFE0F \u7DE8\u8F2F\u65E5\u8A8C");

            // Date
            pnlEdit.Controls.Add(new Label
            {
                Text = "\u65E5\u671F",
                Font = new Font(FF, 12F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(10, 52), Size = new Size(50, 32)
            });
            this.dtpEntryDate = new DateTimePicker
            {
                Font = new Font(FF, 11F),
                Location = new Point(65, 54),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            this.dtpEntryDate.ValueChanged += (s, e) =>
            {
                this.lblDayOfWeek.Text = GetChineseDayOfWeek(this.dtpEntryDate.Value);
            };
            pnlEdit.Controls.Add(this.dtpEntryDate);

            this.lblDayOfWeek = new Label
            {
                Text = GetChineseDayOfWeek(DateTime.Today),
                Font = new Font(FF, 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(121, 85, 72),
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(220, 52), Size = new Size(70, 32)
            };
            pnlEdit.Controls.Add(this.lblDayOfWeek);

            // Time
            pnlEdit.Controls.Add(new Label
            {
                Text = "\u6642\u9593",
                Font = new Font(FF, 12F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(300, 52), Size = new Size(50, 32)
            });
            this.txtEntryTime = new TextBox
            {
                Font = new Font(FF, 11F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(355, 54),
                Size = new Size(80, 30),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };
            this.txtEntryTime.GotFocus += (s, e) => this.txtEntryTime.BackColor = Color.FromArgb(255, 255, 230);
            this.txtEntryTime.LostFocus += (s, e) => this.txtEntryTime.BackColor = Color.White;
            pnlEdit.Controls.Add(this.txtEntryTime);

            // Author
            pnlEdit.Controls.Add(new Label
            {
                Text = "\u4F5C\u8005",
                Font = new Font(FF, 12F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(445, 52), Size = new Size(50, 32)
            });
            this.txtEntryAuthor = new TextBox
            {
                Font = new Font(FF, 11F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(500, 54),
                Size = new Size(120, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtEntryAuthor.GotFocus += (s, e) => this.txtEntryAuthor.BackColor = Color.FromArgb(255, 255, 230);
            this.txtEntryAuthor.LostFocus += (s, e) => this.txtEntryAuthor.BackColor = Color.White;
            pnlEdit.Controls.Add(this.txtEntryAuthor);

            // Content
            this.txtEntryContent = new TextBox
            {
                Font = new Font(FF, 13F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(10, 96),
                Size = new Size(753, 540),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true,
                WordWrap = true
            };
            this.txtEntryContent.GotFocus += (s, e) => this.txtEntryContent.BackColor = Color.FromArgb(255, 255, 248);
            this.txtEntryContent.LostFocus += (s, e) => this.txtEntryContent.BackColor = Color.White;
            pnlEdit.Controls.Add(this.txtEntryContent);

            // Save button
            var btnSave = new Button
            {
                Text = "\U0001F4BE \u5132\u5B58\u4FEE\u6539",
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 118, 210),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 648),
                Size = new Size(200, 38),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 148, 240);
            btnSave.Click += BtnSave_Click;
            pnlEdit.Controls.Add(btnSave);

            this.lblStatus = new Label
            {
                Text = "",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(220, 648),
                Size = new Size(543, 38)
            };
            pnlEdit.Controls.Add(this.lblStatus);

            this.Controls.Add(pnlEdit);

            // ═══════════════════════════════════════════
            //  FORM
            // ═══════════════════════════════════════════

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 232);
            this.ClientSize = new Size(1200, 780);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F4D6 \u8056\u7D93\u5B78\u7FD2\u7CFB\u7D71";
            this.Name = "BibleStudyForm";
            this.ResumeLayout(false);
        }

        // ─── Helper: Section Header ───────────────────

        private static void AddSectionHeader(Panel p, string text)
        {
            p.Controls.Add(new Label
            {
                Text = text,
                Font = new Font(FF, 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(121, 85, 72),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 0),
                Size = new Size(p.Width, 42)
            });
        }

        // ─── Designer Fields ──────────────────────────

        private DataGridView dgvEntries = null!;
        private DateTimePicker dtpEntryDate = null!;
        private Label lblDayOfWeek = null!;
        private TextBox txtEntryTime = null!, txtEntryAuthor = null!, txtEntryContent = null!;
        private Label lblStatus = null!;
    }
}
