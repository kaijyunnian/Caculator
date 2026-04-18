using System.Text.Json;

namespace CarolKids
{
    public partial class FarmForm : System.Windows.Forms.Form
    {
        // ═══════════════════════════════════════════
        //  RECORD STORAGE
        // ═══════════════════════════════════════════

        private static readonly string RecordsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CarolKids");
        private static readonly string RecordsPath = Path.Combine(RecordsDir, "farm_records.json");
        private static readonly string DiaryPath = Path.Combine(RecordsDir, "farm_diary.json");
        private List<FarmRecord> records = [];
        private List<DiaryEntry> diaryEntries = [];

        // ═══════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════

        public FarmForm()
        {
            InitializeComponent();
            LoadRecords();
            LoadDiaryEntries();
            RefreshDiaryGrid();
        }

        // ═══════════════════════════════════════════
        //  NAVIGATION
        // ═══════════════════════════════════════════

        private void BtnBack_Click(object? sender, EventArgs e) => Close();

        private void BtnOpenCalc_Click(object? sender, EventArgs e)
        {
            using var calc = new CarolKidsForm();
            calc.ShowDialog(this);
        }

        // ═══════════════════════════════════════════
        //  CALCULATE
        // ═══════════════════════════════════════════

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            double land     = P(txtLandArea);
            double seeding  = P(txtSeeding);
            double fert     = P(txtFertilizer);
            double tea      = P(txtTeaSeed);
            double pest     = P(txtPesticide);
            double labor    = P(txtLabor);
            double other    = P(txtOther);
            double yieldJ   = P(txtYieldPerJia);
            double price    = P(txtPrice);

            double totalExp   = seeding + fert + tea + pest + labor + other;
            double totalYield = land * yieldJ;
            double totalInc   = totalYield * price;
            double net        = totalInc - totalExp;

            lblTotalExpense.Text  = totalExp.ToString("N0");
            lblTotalYield.Text    = totalYield.ToString("N0");
            lblTotalIncome.Text   = totalInc.ToString("N0");
            lblTotalExpenseR.Text = totalExp.ToString("N0");
            lblNetProfit.Text     = net.ToString("N0");

            lblNetProfit.ForeColor = net >= 0
                ? Color.FromArgb(46, 125, 50)
                : Color.FromArgb(198, 40, 40);
        }

        // ═══════════════════════════════════════════
        //  CLEAR
        // ═══════════════════════════════════════════

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            foreach (var t in new[] { txtLandArea, txtSeeding, txtFertilizer,
                                      txtTeaSeed, txtPesticide, txtLabor,
                                      txtOther, txtYieldPerJia, txtPrice })
                t.Text = "";

            foreach (var l in new[] { lblTotalExpense, lblTotalYield,
                                      lblTotalIncome, lblTotalExpenseR, lblNetProfit })
            {
                l.Text = "0";
                l.ForeColor = Color.FromArgb(21, 101, 192);
            }

            dtpHarvest.Value = DateTime.Today.AddMonths(4);

            foreach (var d in new[] { dtpSeeding, dtpFertilizer, dtpTeaSeed,
                                      dtpPesticide, dtpLabor, dtpOther })
                d.Value = DateTime.Today;
        }

        // ═══════════════════════════════════════════
        //  SAVE RECORD
        // ═══════════════════════════════════════════

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            BtnCalculate_Click(sender, e);

            var r = new FarmRecord
            {
                Date           = DateTime.Now.ToString("yyyy/MM/dd HH:mm"),
                LandArea       = P(txtLandArea),
                HarvestDate    = dtpHarvest.Value.ToString("yyyy/MM/dd"),
                SeedingCost    = P(txtSeeding),
                SeedingDate    = dtpSeeding.Value.ToString("yyyy/MM/dd"),
                FertilizerCost = P(txtFertilizer),
                FertilizerDate = dtpFertilizer.Value.ToString("yyyy/MM/dd"),
                TeaSeedCost    = P(txtTeaSeed),
                TeaSeedDate    = dtpTeaSeed.Value.ToString("yyyy/MM/dd"),
                PesticideCost  = P(txtPesticide),
                PesticideDate  = dtpPesticide.Value.ToString("yyyy/MM/dd"),
                LaborCost      = P(txtLabor),
                LaborDate      = dtpLabor.Value.ToString("yyyy/MM/dd"),
                OtherCost      = P(txtOther),
                OtherDate      = dtpOther.Value.ToString("yyyy/MM/dd"),
                TotalExpense   = PL(lblTotalExpense),
                YieldPerJia    = P(txtYieldPerJia),
                PricePerJin    = P(txtPrice),
                TotalYield     = PL(lblTotalYield),
                TotalIncome    = PL(lblTotalIncome),
                NetProfit      = PL(lblNetProfit)
            };

            records.Add(r);
            SaveRecords();

            MessageBox.Show(
                "\u2705 \u8A18\u9304\u5DF2\u5132\u5B58\uFF01",
                "\u5132\u5B58\u6210\u529F",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ═══════════════════════════════════════════
        //  VIEW RECORDS
        // ═══════════════════════════════════════════

        private void BtnRecords_Click(object? sender, EventArgs e)
        {
            int loadIndex = -1;

            using var frm = new System.Windows.Forms.Form
            {
                Text = "\U0001F4CB \u6B77\u53F2\u8A18\u9304  \u2500  \u652F\u51FA\u8868",
                ClientSize = new Size(1100, 520),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(245, 240, 232),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var dgv = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(1080, 450),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Microsoft JhengHei UI", 11F),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                    BackColor = Color.FromArgb(46, 125, 50),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                EnableHeadersVisualStyles = false
            };

            dgv.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "c0",  HeaderText = "\u65E5\u671F" },
                new DataGridViewTextBoxColumn { Name = "c1",  HeaderText = "\u9762\u7A4D(\u7532)" },
                new DataGridViewTextBoxColumn { Name = "c2",  HeaderText = "\u64AD\u7A2E" },
                new DataGridViewTextBoxColumn { Name = "c3",  HeaderText = "\u65BD\u80A5" },
                new DataGridViewTextBoxColumn { Name = "c4",  HeaderText = "\u82E6\u8336\u7C95" },
                new DataGridViewTextBoxColumn { Name = "c5",  HeaderText = "\u8FB2\u85E5" },
                new DataGridViewTextBoxColumn { Name = "c6",  HeaderText = "\u4EBA\u5DE5" },
                new DataGridViewTextBoxColumn { Name = "c7",  HeaderText = "\u5176\u4ED6" },
                new DataGridViewTextBoxColumn { Name = "c8",  HeaderText = "\u7E3D\u652F\u51FA" },
                new DataGridViewTextBoxColumn { Name = "c9",  HeaderText = "\u6536\u6210(\u53F0\u65A4)" },
                new DataGridViewTextBoxColumn { Name = "c10", HeaderText = "\u55AE\u50F9" },
                new DataGridViewTextBoxColumn { Name = "c11", HeaderText = "\u7E3D\u6536\u5165" },
                new DataGridViewTextBoxColumn { Name = "c12", HeaderText = "\u6DE8\u5229\u6F64" }
            ]);

            foreach (var rec in records)
            {
                dgv.Rows.Add(
                    rec.Date, rec.LandArea,
                    F(rec.SeedingCost), F(rec.FertilizerCost), F(rec.TeaSeedCost),
                    F(rec.PesticideCost), F(rec.LaborCost), F(rec.OtherCost),
                    F(rec.TotalExpense), F(rec.TotalYield), F(rec.PricePerJin),
                    F(rec.TotalIncome), F(rec.NetProfit));
            }

            dgv.CellFormatting += (s, ev) =>
            {
                if (ev.ColumnIndex == 12 && ev.Value is string val
                    && double.TryParse(val.Replace(",", ""), out double n))
                {
                    ev.CellStyle.ForeColor = n >= 0
                        ? Color.FromArgb(46, 125, 50)
                        : Color.FromArgb(198, 40, 40);
                    ev.CellStyle.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
                }
            };

            // ── Load into editor button ──
            var btnLoad = new Button
            {
                Text = "\U0001F4DD \u5957\u5165\u7DE8\u8F2F\u9801\u9762",
                Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 118, 210),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 470),
                Size = new Size(260, 42),
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 148, 240);
            btnLoad.Click += (s, ev) =>
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    int idx = dgv.SelectedRows[0].Index;
                    if (idx >= 0 && idx < records.Count)
                    {
                        loadIndex = idx;
                        frm.DialogResult = DialogResult.OK;
                        frm.Close();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "\u8ACB\u5148\u9078\u53D6\u4E00\u7B46\u8A18\u9304\uFF01",
                        "\u63D0\u793A",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // ── Delete button ──
            var btnDel = new Button
            {
                Text = "\U0001F5D1 \u522A\u9664\u9078\u53D6\u8A18\u9304",
                Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(229, 57, 53),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(285, 470),
                Size = new Size(260, 42),
                Cursor = Cursors.Hand
            };
            btnDel.FlatAppearance.BorderSize = 0;
            btnDel.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 87, 83);
            btnDel.Click += (s, ev) =>
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    int idx = dgv.SelectedRows[0].Index;
                    if (idx >= 0 && idx < records.Count)
                    {
                        var confirm = MessageBox.Show(
                            "\u78BA\u5B9A\u8981\u522A\u9664\u9019\u7B46\u8A18\u9304\u55CE\uFF1F",
                            "\u78BA\u8A8D\u522A\u9664",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirm == DialogResult.Yes)
                        {
                            records.RemoveAt(idx);
                            dgv.Rows.RemoveAt(idx);
                            SaveRecords();
                        }
                    }
                }
            };

            frm.Controls.AddRange([dgv, btnLoad, btnDel]);

            if (frm.ShowDialog(this) == DialogResult.OK
                && loadIndex >= 0 && loadIndex < records.Count)
            {
                LoadRecordToForm(records[loadIndex]);
            }
        }

        // ═══════════════════════════════════════════
        //  LOAD RECORD INTO FORM
        // ═══════════════════════════════════════════

        private void LoadRecordToForm(FarmRecord rec)
        {
            txtLandArea.Text   = V(rec.LandArea);
            txtSeeding.Text    = V(rec.SeedingCost);
            txtFertilizer.Text = V(rec.FertilizerCost);
            txtTeaSeed.Text    = V(rec.TeaSeedCost);
            txtPesticide.Text  = V(rec.PesticideCost);
            txtLabor.Text      = V(rec.LaborCost);
            txtOther.Text      = V(rec.OtherCost);
            txtYieldPerJia.Text = V(rec.YieldPerJia);
            txtPrice.Text      = V(rec.PricePerJin);

            if (DateTime.TryParse(rec.HarvestDate, out var dt))
                dtpHarvest.Value = dt;

            SetDate(dtpSeeding,    rec.SeedingDate);
            SetDate(dtpFertilizer, rec.FertilizerDate);
            SetDate(dtpTeaSeed,    rec.TeaSeedDate);
            SetDate(dtpPesticide,  rec.PesticideDate);
            SetDate(dtpLabor,      rec.LaborDate);
            SetDate(dtpOther,      rec.OtherDate);

            BtnCalculate_Click(null, EventArgs.Empty);
        }

        private static void SetDate(DateTimePicker dtp, string dateStr)
        {
            if (DateTime.TryParse(dateStr, out var d)) dtp.Value = d;
        }

        private static string V(double v) => v != 0 ? v.ToString("G") : "";

        // ═══════════════════════════════════════════
        //  PERSISTENCE (JSON)
        // ═══════════════════════════════════════════

        private void LoadRecords()
        {
            if (!File.Exists(RecordsPath)) return;
            try
            {
                var json = File.ReadAllText(RecordsPath);
                records = JsonSerializer.Deserialize<List<FarmRecord>>(json) ?? [];
            }
            catch { records = []; }
        }

        private void SaveRecords()
        {
            Directory.CreateDirectory(RecordsDir);
            var opts = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(RecordsPath, JsonSerializer.Serialize(records, opts));
        }

        // ═══════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════

        private static double P(TextBox t) =>
            double.TryParse(t.Text, out double v) ? v : 0;

        private static double PL(Label l) =>
            double.TryParse(l.Text.Replace(",", ""), out double v) ? v : 0;

        private static string F(double v) => v.ToString("N0");

        // ═══════════════════════════════════════════
        //  DIARY ─ ADD
        // ═══════════════════════════════════════════

        private void BtnDiaryAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiaryDesc.Text))
            {
                MessageBox.Show(
                    "\u8ACB\u8F38\u5165\u5DE5\u4F5C\u5167\u5BB9\uFF01",
                    "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaryDesc.Focus();
                return;
            }

            var entry = new DiaryEntry
            {
                Date = dtpDiaryDate.Value.ToString("yyyy/MM/dd"),
                WorkType = cboDiaryType.SelectedItem?.ToString() ?? "",
                Weather = cboDiaryWeather.SelectedItem?.ToString() ?? "",
                Hours = double.TryParse(txtDiaryHours.Text, out double h) ? h : 0,
                Description = txtDiaryDesc.Text.Trim()
            };

            diaryEntries.Add(entry);
            SaveDiaryEntries();
            RefreshDiaryGrid();

            dtpDiaryDate.Value = DateTime.Today;
            cboDiaryType.SelectedIndex = 0;
            cboDiaryWeather.SelectedIndex = 0;
            txtDiaryHours.Text = "";
            txtDiaryDesc.Text = "";

            MessageBox.Show(
                "\u2705 \u5DE5\u4F5C\u7D00\u9304\u5DF2\u65B0\u589E\uFF01",
                "\u65B0\u589E\u6210\u529F",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ═══════════════════════════════════════════
        //  DIARY ─ DELETE
        // ═══════════════════════════════════════════

        private void BtnDiaryDelete_Click(object? sender, EventArgs e)
        {
            if (dgvDiary.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "\u8ACB\u5148\u9078\u53D6\u4E00\u7B46\u7D00\u9304\uFF01",
                    "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = dgvDiary.SelectedRows[0].Index;
            if (idx < 0 || idx >= diaryEntries.Count) return;

            var confirm = MessageBox.Show(
                "\u78BA\u5B9A\u8981\u522A\u9664\u9019\u7B46\u7D00\u9304\u55CE\uFF1F",
                "\u78BA\u8A8D\u522A\u9664",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                diaryEntries.RemoveAt(idx);
                SaveDiaryEntries();
                RefreshDiaryGrid();
            }
        }

        // ═══════════════════════════════════════════
        //  DIARY ─ REFRESH / STATS
        // ═══════════════════════════════════════════

        private void RefreshDiaryGrid()
        {
            dgvDiary.Rows.Clear();
            foreach (var entry in diaryEntries)
            {
                dgvDiary.Rows.Add(
                    entry.Date,
                    entry.WorkType,
                    entry.Weather,
                    entry.Hours > 0 ? entry.Hours.ToString("0.#") : "",
                    entry.Description,
                    entry.Notes);
            }

            if (diaryEntries.Count == 0)
            {
                lblDiaryStats.Text = "\u5C1A\u7121\u7D00\u9304";
            }
            else
            {
                double totalHours = diaryEntries.Sum(x => x.Hours);
                lblDiaryStats.Text = $"\u5171 {diaryEntries.Count} \u7B46\u7D00\u9304  |  \u7E3D\u5DE5\u6642 {totalHours:0.#} \u5C0F\u6642";
            }
        }

        // ═══════════════════════════════════════════
        //  DIARY ─ PERSISTENCE
        // ═══════════════════════════════════════════

        private void LoadDiaryEntries()
        {
            if (!File.Exists(DiaryPath)) return;
            try
            {
                var json = File.ReadAllText(DiaryPath);
                diaryEntries = JsonSerializer.Deserialize<List<DiaryEntry>>(json) ?? [];
            }
            catch { diaryEntries = []; }
        }

        private void SaveDiaryEntries()
        {
            Directory.CreateDirectory(RecordsDir);
            var opts = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(DiaryPath, JsonSerializer.Serialize(diaryEntries, opts));
        }

        // ═══════════════════════════════════════════
        //  RECORD DATA CLASS
        // ═══════════════════════════════════════════

        private sealed class FarmRecord
        {
            public string Date { get; set; } = "";
            public double LandArea { get; set; }
            public string HarvestDate { get; set; } = "";
            public double SeedingCost { get; set; }
            public string SeedingDate { get; set; } = "";
            public double FertilizerCost { get; set; }
            public string FertilizerDate { get; set; } = "";
            public double TeaSeedCost { get; set; }
            public string TeaSeedDate { get; set; } = "";
            public double PesticideCost { get; set; }
            public string PesticideDate { get; set; } = "";
            public double LaborCost { get; set; }
            public string LaborDate { get; set; } = "";
            public double OtherCost { get; set; }
            public string OtherDate { get; set; } = "";
            public double TotalExpense { get; set; }
            public double YieldPerJia { get; set; }
            public double PricePerJin { get; set; }
            public double TotalYield { get; set; }
            public double TotalIncome { get; set; }
            public double NetProfit { get; set; }
        }

        // ═══════════════════════════════════════════
        //  DIARY ENTRY DATA CLASS
        // ═══════════════════════════════════════════

        private sealed class DiaryEntry
        {
            public string Date { get; set; } = "";
            public string WorkType { get; set; } = "";
            public string Weather { get; set; } = "";
            public double Hours { get; set; }
            public string Description { get; set; } = "";
            public string Notes { get; set; } = "";
        }
    }
}
