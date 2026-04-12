#nullable enable
namespace CarolKids
{
    partial class FarmForm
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
                BackColor = Color.FromArgb(46, 125, 50),
                Location = new Point(0, 0),
                Size = new Size(1200, 58)
            };

            var lblTitle = new Label
            {
                Text = "\U0001F33E \u8FB2\u696D\u7BA1\u7406\u7CFB\u7D71",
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
                BackColor = Color.FromArgb(56, 142, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 10),
                Size = new Size(110, 38),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(76, 165, 80);
            btnBack.Click += BtnBack_Click;
            pnlHeader.Controls.Add(btnBack);
            btnBack.BringToFront();

            this.Controls.Add(pnlHeader);

            // ═══════════════════════════════════════════
            //  LEFT PANEL  \u2500  \u571F\u5730\u8207\u652F\u51FA
            // ═══════════════════════════════════════════

            var pnlLeft = new Panel
            {
                Location = new Point(15, 66),
                Size = new Size(650, 505),
                BackColor = Color.FromArgb(255, 253, 248),
                BorderStyle = BorderStyle.FixedSingle
            };
            AddSectionHeader(pnlLeft, "\U0001F3E1 \u571F\u5730\u8207\u652F\u51FA");

            this.txtLandArea = AddInputRow(pnlLeft, 52, "\u571F\u5730\u9762\u7A4D", "\u7532");

            // Column sub-headers for expense rows
            pnlLeft.Controls.Add(new Label
            {
                Text = "\u652F\u51FA\u9805\u76EE",
                Font = new Font(FF, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 120, 100),
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 96), Size = new Size(130, 22)
            });
            pnlLeft.Controls.Add(new Label
            {
                Text = "\u652F\u51FA\u65E5\u671F",
                Font = new Font(FF, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 120, 100),
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(145, 96), Size = new Size(140, 22)
            });
            pnlLeft.Controls.Add(new Label
            {
                Text = "\u91D1\u984D",
                Font = new Font(FF, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 120, 100),
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(295, 96), Size = new Size(160, 22)
            });

            (this.txtSeeding,    this.dtpSeeding)    = AddExpenseRow(pnlLeft, 122, "\u64AD\u7A2E\u8CBB\u7528");
            (this.txtFertilizer, this.dtpFertilizer) = AddExpenseRow(pnlLeft, 168, "\u65BD\u80A5\u8CBB\u7528");
            (this.txtTeaSeed,    this.dtpTeaSeed)    = AddExpenseRow(pnlLeft, 214, "\u82E6\u8336\u7C95(\u6BBA\u87BA)");
            (this.txtPesticide,  this.dtpPesticide)  = AddExpenseRow(pnlLeft, 260, "\u8FB2\u85E5\u8CBB\u7528");
            (this.txtLabor,      this.dtpLabor)      = AddExpenseRow(pnlLeft, 306, "\u4EBA\u5DE5\u8CBB\u7528");
            (this.txtOther,      this.dtpOther)      = AddExpenseRow(pnlLeft, 352, "\u5176\u4ED6\u652F\u51FA");

            AddSeparator(pnlLeft, 405);

            this.lblTotalExpense = AddResultRow(pnlLeft, 418,
                "\U0001F4B0 \u7E3D\u652F\u51FA\u5408\u8A08", "\u5143", false);

            this.Controls.Add(pnlLeft);

            // ═══════════════════════════════════════════
            //  RIGHT PANEL  \u2500  \u6536\u6210\u8207\u6536\u5165
            // ═══════════════════════════════════════════

            var pnlRight = new Panel
            {
                Location = new Point(680, 66),
                Size = new Size(500, 505),
                BackColor = Color.FromArgb(255, 253, 248),
                BorderStyle = BorderStyle.FixedSingle
            };
            AddSectionHeader(pnlRight, "\U0001F33F \u6536\u6210\u8207\u6536\u5165");

            this.dtpHarvest    = AddDateRow(pnlRight, 52,  "\u9810\u8A08\u6536\u6210\u65E5");
            this.txtYieldPerJia = AddInputRow(pnlRight, 104, "\u6BCF\u7532\u6536\u6210", "\u53F0\u65A4");
            this.txtPrice      = AddInputRow(pnlRight, 156, "\u6BCF\u53F0\u65A4\u55AE\u50F9", "\u5143");

            AddSeparator(pnlRight, 210);

            pnlRight.Controls.Add(new Label
            {
                Text = "\u2500\u2500  \u8A08\u7B97\u7D50\u679C  \u2500\u2500",
                Font = new Font(FF, 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 110, 100),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 220),
                Size = new Size(500, 25)
            });

            this.lblTotalYield    = AddResultRow(pnlRight, 252,
                "\U0001F33E \u7E3D\u6536\u6210\u91CF", "\u53F0\u65A4", false);
            this.lblTotalIncome   = AddResultRow(pnlRight, 302,
                "\U0001F4B5 \u7E3D\u6536\u5165", "\u5143", false);
            this.lblTotalExpenseR = AddResultRow(pnlRight, 352,
                "\U0001F4B8 \u7E3D\u652F\u51FA", "\u5143", false);

            AddSeparator(pnlRight, 400);

            this.lblNetProfit = AddResultRow(pnlRight, 418,
                "\U0001F4C8 \u6DE8\u5229\u6F64", "\u5143", true);

            this.Controls.Add(pnlRight);

            // ═══════════════════════════════════════════
            //  ACTION BUTTONS
            // ═══════════════════════════════════════════

            int by = 585;
            int[] bx = [100, 299, 498, 697, 896];
            var cGreen  = Color.FromArgb(67, 160, 71);
            var cOrange = Color.FromArgb(255, 152, 0);
            var cBlue   = Color.FromArgb(25, 118, 210);
            var cTeal   = Color.FromArgb(0, 137, 123);
            var cBrown  = Color.FromArgb(141, 110, 99);

            MakeActionBtn(bx[0], by, "\U0001F4CA \u8A08\u7B97",     cGreen,  BtnCalculate_Click);
            MakeActionBtn(bx[1], by, "\U0001F5D1 \u6E05\u9664",     cOrange, BtnClear_Click);
            MakeActionBtn(bx[2], by, "\U0001F4BE \u5132\u5B58\u8A18\u9304", cBlue,   BtnSave_Click);
            MakeActionBtn(bx[3], by, "\U0001F4CB \u67E5\u770B\u8A18\u9304", cTeal,   BtnRecords_Click);
            MakeActionBtn(bx[4], by, "\U0001F522 \u8A08\u7B97\u6A5F",       cBrown,  BtnOpenCalc_Click);

            // ═══════════════════════════════════════════
            //  DIARY PANEL  ─  工作日誌
            // ═══════════════════════════════════════════

            var pnlDiary = new Panel
            {
                Location = new Point(15, 650),
                Size = new Size(1168, 290),
                BackColor = Color.FromArgb(255, 253, 248),
                BorderStyle = BorderStyle.FixedSingle
            };
            AddSectionHeader(pnlDiary, "\U0001F4D3 \u8FB2\u696D\u5DE5\u4F5C\u65E5\u8A8C");

            // ── Input row ──
            pnlDiary.Controls.Add(new Label
            {
                Text = "\u65E5\u671F",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(5, 48), Size = new Size(50, 32)
            });
            this.dtpDiaryDate = new DateTimePicker
            {
                Font = new Font(FF, 10F),
                Location = new Point(58, 50),
                Size = new Size(140, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            pnlDiary.Controls.Add(this.dtpDiaryDate);

            pnlDiary.Controls.Add(new Label
            {
                Text = "\u985E\u578B",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(202, 48), Size = new Size(50, 32)
            });
            this.cboDiaryType = new ComboBox
            {
                Font = new Font(FF, 10F),
                Location = new Point(255, 50),
                Size = new Size(105, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.cboDiaryType.Items.AddRange(["\u64AD\u7A2E", "\u65BD\u80A5", "\u5674\u85E5", "\u9664\u8349", "\u704C\u6EA2", "\u6536\u6210", "\u5DE1\u7530", "\u5176\u4ED6"]);
            this.cboDiaryType.SelectedIndex = 0;
            pnlDiary.Controls.Add(this.cboDiaryType);

            pnlDiary.Controls.Add(new Label
            {
                Text = "\u5929\u6C23",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(364, 48), Size = new Size(50, 32)
            });
            this.cboDiaryWeather = new ComboBox
            {
                Font = new Font(FF, 10F),
                Location = new Point(417, 50),
                Size = new Size(105, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.cboDiaryWeather.Items.AddRange(["\u2600 \u6674", "\u26C5 \u591A\u96F2", "\U0001F327 \u96E8", "\u26C8 \u5927\u96E8", "\U0001F32B \u9727", "\U0001F4A8 \u5F37\u98A8"]);
            this.cboDiaryWeather.SelectedIndex = 0;
            pnlDiary.Controls.Add(this.cboDiaryWeather);

            pnlDiary.Controls.Add(new Label
            {
                Text = "\u5DE5\u6642",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(526, 48), Size = new Size(50, 32)
            });
            this.txtDiaryHours = new TextBox
            {
                Font = new Font(FF, 10F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(579, 50),
                Size = new Size(55, 30),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right
            };
            this.txtDiaryHours.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '\b')
                    e.Handled = true;
            };
            this.txtDiaryHours.GotFocus += (s, e) => this.txtDiaryHours.BackColor = Color.FromArgb(255, 255, 230);
            this.txtDiaryHours.LostFocus += (s, e) => this.txtDiaryHours.BackColor = Color.White;
            pnlDiary.Controls.Add(this.txtDiaryHours);

            pnlDiary.Controls.Add(new Label
            {
                Text = "hr",
                Font = new Font(FF, 10F),
                ForeColor = Color.FromArgb(120, 100, 85),
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(636, 48), Size = new Size(28, 32)
            });

            pnlDiary.Controls.Add(new Label
            {
                Text = "\u5167\u5BB9",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(662, 48), Size = new Size(50, 32)
            });
            this.txtDiaryDesc = new TextBox
            {
                Font = new Font(FF, 10F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(715, 50),
                Size = new Size(310, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtDiaryDesc.GotFocus += (s, e) => this.txtDiaryDesc.BackColor = Color.FromArgb(255, 255, 230);
            this.txtDiaryDesc.LostFocus += (s, e) => this.txtDiaryDesc.BackColor = Color.White;
            pnlDiary.Controls.Add(this.txtDiaryDesc);

            var btnDiaryAdd = new Button
            {
                Text = "\u2795 \u65B0\u589E",
                Font = new Font(FF, 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(56, 120, 82),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(1035, 48),
                Size = new Size(120, 34),
                Cursor = Cursors.Hand
            };
            btnDiaryAdd.FlatAppearance.BorderSize = 0;
            btnDiaryAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(76, 145, 102);
            btnDiaryAdd.Click += BtnDiaryAdd_Click;
            pnlDiary.Controls.Add(btnDiaryAdd);

            // ── DataGridView ──
            this.dgvDiary = new DataGridView
            {
                Location = new Point(5, 88),
                Size = new Size(1156, 152),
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
                    BackColor = Color.FromArgb(56, 120, 82),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                EnableHeadersVisualStyles = false
            };
            this.dgvDiary.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "dDate",    HeaderText = "\u65E5\u671F",     FillWeight = 12 },
                new DataGridViewTextBoxColumn { Name = "dType",    HeaderText = "\u5DE5\u4F5C\u985E\u578B", FillWeight = 10 },
                new DataGridViewTextBoxColumn { Name = "dWeather", HeaderText = "\u5929\u6C23",     FillWeight = 10 },
                new DataGridViewTextBoxColumn { Name = "dHours",   HeaderText = "\u5DE5\u6642(hr)", FillWeight = 8 },
                new DataGridViewTextBoxColumn { Name = "dDesc",    HeaderText = "\u5DE5\u4F5C\u5167\u5BB9", FillWeight = 30 },
                new DataGridViewTextBoxColumn { Name = "dNotes",   HeaderText = "\u5099\u8A3B",     FillWeight = 30 }
            ]);
            pnlDiary.Controls.Add(this.dgvDiary);

            // ── Bottom: delete + stats ──
            var btnDiaryDel = new Button
            {
                Text = "\U0001F5D1 \u522A\u9664\u9078\u53D6",
                Font = new Font(FF, 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(229, 57, 53),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(5, 248),
                Size = new Size(150, 34),
                Cursor = Cursors.Hand
            };
            btnDiaryDel.FlatAppearance.BorderSize = 0;
            btnDiaryDel.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 87, 83);
            btnDiaryDel.Click += BtnDiaryDelete_Click;
            pnlDiary.Controls.Add(btnDiaryDel);

            this.lblDiaryStats = new Label
            {
                Text = "",
                Font = new Font(FF, 11F),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(500, 248),
                Size = new Size(660, 34)
            };
            pnlDiary.Controls.Add(this.lblDiaryStats);

            this.Controls.Add(pnlDiary);

            // ═══════════════════════════════════════════
            //  FORM
            // ═══════════════════════════════════════════

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 232);
            this.ClientSize = new Size(1200, 955);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "\U0001F33E \u8FB2\u696D\u7BA1\u7406\u7CFB\u7D71";
            this.Name = "FarmForm";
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
                BackColor = Color.FromArgb(46, 125, 50),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 0),
                Size = new Size(p.Width, 42)
            });
        }

        // ─── Helper: Input Row  (Label + TextBox + Unit) ───

        private static TextBox AddInputRow(Panel p, int y, string label, string unit)
        {
            p.Controls.Add(new Label
            {
                Text = label,
                Font = new Font(FF, 14F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(10, y),
                Size = new Size(200, 38)
            });

            var txt = new TextBox
            {
                Font = new Font(FF, 14F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(220, y + 2),
                Size = new Size(185, 34),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right
            };
            txt.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '\b')
                    e.Handled = true;
            };
            txt.GotFocus += (s, e) => txt.BackColor = Color.FromArgb(255, 255, 230);
            txt.LostFocus += (s, e) => txt.BackColor = Color.White;
            p.Controls.Add(txt);

            p.Controls.Add(new Label
            {
                Text = unit,
                Font = new Font(FF, 13F),
                ForeColor = Color.FromArgb(120, 100, 85),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(415, y),
                Size = new Size(85, 38)
            });

            return txt;
        }

        // ─── Helper: Expense Row  (Label + DatePicker + TextBox + Unit) ───

        private static (TextBox txt, DateTimePicker dtp) AddExpenseRow(Panel p, int y, string label)
        {
            p.Controls.Add(new Label
            {
                Text = label,
                Font = new Font(FF, 13F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(5, y),
                Size = new Size(135, 38)
            });

            var dtp = new DateTimePicker
            {
                Font = new Font(FF, 11F),
                Location = new Point(145, y + 2),
                Size = new Size(140, 34),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            p.Controls.Add(dtp);

            var txt = new TextBox
            {
                Font = new Font(FF, 14F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(295, y + 2),
                Size = new Size(160, 34),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right
            };
            txt.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '\b')
                    e.Handled = true;
            };
            txt.GotFocus += (s, e) => txt.BackColor = Color.FromArgb(255, 255, 230);
            txt.LostFocus += (s, e) => txt.BackColor = Color.White;
            p.Controls.Add(txt);

            p.Controls.Add(new Label
            {
                Text = "\u5143",
                Font = new Font(FF, 13F),
                ForeColor = Color.FromArgb(120, 100, 85),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(463, y),
                Size = new Size(50, 38)
            });

            return (txt, dtp);
        }

        // ─── Helper: Date Row ─────────────────────────

        private static DateTimePicker AddDateRow(Panel p, int y, string label)
        {
            p.Controls.Add(new Label
            {
                Text = label,
                Font = new Font(FF, 14F),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(10, y),
                Size = new Size(200, 38)
            });

            var dtp = new DateTimePicker
            {
                Font = new Font(FF, 13F),
                Location = new Point(220, y + 2),
                Size = new Size(270, 34),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(4)
            };
            p.Controls.Add(dtp);
            return dtp;
        }

        // ─── Helper: Result Row  (Label + ValueLabel + Unit) ───

        private static Label AddResultRow(Panel p, int y, string label, string unit, bool large)
        {
            float fs = large ? 17F : 14F;
            int h = large ? 48 : 40;

            p.Controls.Add(new Label
            {
                Text = label,
                Font = new Font(FF, fs, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 39, 35),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(10, y),
                Size = new Size(200, h)
            });

            var val = new Label
            {
                Text = "0",
                Font = new Font(FF, fs, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                BackColor = large ? Color.FromArgb(232, 245, 233) : Color.FromArgb(240, 240, 255),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0),
                Location = new Point(220, y),
                Size = new Size(185, h),
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(val);

            p.Controls.Add(new Label
            {
                Text = unit,
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 100, 85),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(415, y),
                Size = new Size(85, h)
            });

            return val;
        }

        // ─── Helper: Separator ────────────────────────

        private static void AddSeparator(Panel p, int y)
        {
            p.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(210, 200, 185),
                Location = new Point(20, y),
                Size = new Size(p.Width - 42, 2)
            });
        }

        // ─── Helper: Action Button ────────────────────

        private void MakeActionBtn(int x, int y, string text, Color bg, EventHandler handler)
        {
            int w = 185, h = 54;
            var btn = new Button
            {
                Text = text,
                Font = new Font(FF, 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(bg.R + 30, 255), Math.Min(bg.G + 30, 255), Math.Min(bg.B + 30, 255));
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                Math.Max(bg.R - 20, 0), Math.Max(bg.G - 20, 0), Math.Max(bg.B - 20, 0));
            btn.Click += handler;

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

        // ─── Designer Fields ──────────────────────────

        private TextBox txtLandArea = null!, txtSeeding = null!, txtFertilizer = null!,
                        txtTeaSeed = null!, txtPesticide = null!, txtLabor = null!,
                        txtOther = null!;
        private TextBox txtYieldPerJia = null!, txtPrice = null!;
        private DateTimePicker dtpHarvest = null!;
        private DateTimePicker dtpSeeding = null!, dtpFertilizer = null!, dtpTeaSeed = null!,
                               dtpPesticide = null!, dtpLabor = null!, dtpOther = null!;
        private Label lblTotalExpense = null!, lblTotalYield = null!,
                      lblTotalIncome = null!, lblTotalExpenseR = null!,
                      lblNetProfit = null!;

        // ─── Diary Fields ─────────────────────────────

        private DateTimePicker dtpDiaryDate = null!;
        private ComboBox cboDiaryType = null!, cboDiaryWeather = null!;
        private TextBox txtDiaryHours = null!, txtDiaryDesc = null!;
        private DataGridView dgvDiary = null!;
        private Label lblDiaryStats = null!;
    }
}
