using System.Text.Json;

namespace CarolKids
{
    public partial class BibleStudyForm : System.Windows.Forms.Form
    {
        // ═══════════════════════════════════════════
        //  STORAGE
        // ═══════════════════════════════════════════

        private static readonly string RecordsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CarolKids");
        private static readonly string DataPath = Path.Combine(RecordsDir, "bible_study.json");
        private List<BibleStudyEntry> entries = [];
        private int currentIndex = -1;

        // ═══════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════

        public BibleStudyForm()
        {
            InitializeComponent();
            LoadEntries();
            if (entries.Count == 0)
            {
                entries = GetSeedEntries();
                SaveEntries();
            }
            RefreshGrid();
            dgvEntries.SelectionChanged += DgvEntries_SelectionChanged;
            if (entries.Count > 0)
                LoadEntryToEditor(0);
        }

        // ═══════════════════════════════════════════
        //  NAVIGATION
        // ═══════════════════════════════════════════

        private void BtnBack_Click(object? sender, EventArgs e) => Close();

        // ═══════════════════════════════════════════
        //  GRID SELECTION
        // ═══════════════════════════════════════════

        private void DgvEntries_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEntries.SelectedRows.Count > 0)
            {
                int idx = dgvEntries.SelectedRows[0].Index;
                if (idx >= 0 && idx < entries.Count)
                    LoadEntryToEditor(idx);
            }
        }

        private void LoadEntryToEditor(int index)
        {
            currentIndex = index;
            var entry = entries[index];
            if (DateTime.TryParseExact(entry.Date, "yyyy.MM.dd", null,
                System.Globalization.DateTimeStyles.None, out var dt))
            {
                dtpEntryDate.Value = dt;
            }
            lblDayOfWeek.Text = entry.DayOfWeek;
            txtEntryTime.Text = entry.Time;
            txtEntryAuthor.Text = entry.Author;
            txtEntryContent.Text = entry.Content;
            lblStatus.Text = $"\u7B2C {index + 1}/{entries.Count} \u7B46";
        }

        // ═══════════════════════════════════════════
        //  SAVE
        // ═══════════════════════════════════════════

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (currentIndex < 0 || currentIndex >= entries.Count)
            {
                MessageBox.Show("\u8ACB\u5148\u9078\u53D6\u4E00\u7B46\u7D00\u9304\uFF01", "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entry = entries[currentIndex];
            entry.Date = dtpEntryDate.Value.ToString("yyyy.MM.dd");
            entry.DayOfWeek = GetChineseDayOfWeek(dtpEntryDate.Value);
            entry.Time = txtEntryTime.Text.Trim();
            entry.Author = txtEntryAuthor.Text.Trim();
            entry.Content = txtEntryContent.Text;

            SaveEntries();

            int savedIdx = currentIndex;
            RefreshGrid();
            if (savedIdx < dgvEntries.Rows.Count)
            {
                dgvEntries.ClearSelection();
                dgvEntries.Rows[savedIdx].Selected = true;
            }

            MessageBox.Show("\u2705 \u5DF2\u5132\u5B58\u4FEE\u6539\uFF01", "\u5132\u5B58\u6210\u529F",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ═══════════════════════════════════════════
        //  NEW
        // ═══════════════════════════════════════════

        private void BtnNew_Click(object? sender, EventArgs e)
        {
            var entry = new BibleStudyEntry
            {
                Date = DateTime.Today.ToString("yyyy.MM.dd"),
                DayOfWeek = GetChineseDayOfWeek(DateTime.Today),
                Time = DateTime.Now.ToString("HH:mm"),
                Author = "",
                Content = ""
            };

            entries.Add(entry);
            SaveEntries();
            RefreshGrid();

            int idx = entries.Count - 1;
            dgvEntries.ClearSelection();
            dgvEntries.Rows[idx].Selected = true;
            dgvEntries.FirstDisplayedScrollingRowIndex = idx;
            txtEntryAuthor.Focus();
        }

        // ═══════════════════════════════════════════
        //  DELETE
        // ═══════════════════════════════════════════

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (currentIndex < 0 || currentIndex >= entries.Count)
            {
                MessageBox.Show("\u8ACB\u5148\u9078\u53D6\u4E00\u7B46\u7D00\u9304\uFF01", "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("\u78BA\u5B9A\u8981\u522A\u9664\u9019\u7B46\u7D00\u9304\u55CE\uFF1F", "\u78BA\u8A8D\u522A\u9664",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                entries.RemoveAt(currentIndex);
                SaveEntries();
                RefreshGrid();
                currentIndex = -1;
                if (entries.Count > 0)
                {
                    dgvEntries.ClearSelection();
                    dgvEntries.Rows[0].Selected = true;
                }
                else
                {
                    ClearEditor();
                }
            }
        }

        // ═══════════════════════════════════════════
        //  REFRESH GRID
        // ═══════════════════════════════════════════

        private void RefreshGrid()
        {
            dgvEntries.Rows.Clear();
            foreach (var entry in entries)
            {
                string preview = entry.Content.Replace("\r\n", " ").Replace("\n", " ");
                if (preview.Length > 40) preview = preview[..40] + "...";
                dgvEntries.Rows.Add(entry.Date, entry.Time, entry.Author, preview);
            }
            lblStatus.Text = $"\u5171 {entries.Count} \u7B46\u7D00\u9304";
        }

        // ═══════════════════════════════════════════
        //  CLEAR EDITOR
        // ═══════════════════════════════════════════

        private void ClearEditor()
        {
            dtpEntryDate.Value = DateTime.Today;
            lblDayOfWeek.Text = GetChineseDayOfWeek(DateTime.Today);
            txtEntryTime.Text = "";
            txtEntryAuthor.Text = "";
            txtEntryContent.Text = "";
            lblStatus.Text = "\u5C1A\u7121\u7D00\u9304";
        }

        // ═══════════════════════════════════════════
        //  PERSISTENCE (JSON)
        // ═══════════════════════════════════════════

        private void LoadEntries()
        {
            if (!File.Exists(DataPath)) return;
            try
            {
                var json = File.ReadAllText(DataPath);
                entries = JsonSerializer.Deserialize<List<BibleStudyEntry>>(json) ?? [];
            }
            catch { entries = []; }
        }

        private void SaveEntries()
        {
            Directory.CreateDirectory(RecordsDir);
            var opts = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(DataPath, JsonSerializer.Serialize(entries, opts));
        }

        // ═══════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════

        private static string GetChineseDayOfWeek(DateTime dt) => dt.DayOfWeek switch
        {
            System.DayOfWeek.Monday    => "\u661F\u671F\u4E00",
            System.DayOfWeek.Tuesday   => "\u661F\u671F\u4E8C",
            System.DayOfWeek.Wednesday => "\u661F\u671F\u4E09",
            System.DayOfWeek.Thursday  => "\u661F\u671F\u56DB",
            System.DayOfWeek.Friday    => "\u661F\u671F\u4E94",
            System.DayOfWeek.Saturday  => "\u661F\u671F\u516D",
            System.DayOfWeek.Sunday    => "\u661F\u671F\u65E5",
            _ => ""
        };

        // ═══════════════════════════════════════════
        //  SEED DATA  ─  所有初始紀錄
        //  優先從 bible_seed.json 載入；
        //  若無 JSON 但有 bible_seed.txt（LINE 聊天格式），
        //  則自動解析並產生 JSON。
        // ═══════════════════════════════════════════

        private static readonly string SeedJsonPath = Path.Combine(
            AppContext.BaseDirectory, "bible_seed.json");

        private static readonly string SeedTxtPath = Path.Combine(
            AppContext.BaseDirectory, "bible_seed.txt");

        private static List<BibleStudyEntry> GetSeedEntries()
        {
            // 1) 已有 JSON → 直接載入
            if (File.Exists(SeedJsonPath))
            {
                try
                {
                    var json = File.ReadAllText(SeedJsonPath);
                    var list = JsonSerializer.Deserialize<List<BibleStudyEntry>>(json);
                    if (list is { Count: > 0 }) return list;
                }
                catch { }
            }

            // 2) 有原始 LINE 聊天 txt → 解析
            if (File.Exists(SeedTxtPath))
            {
                try
                {
                    var parsed = ParseLineChatLog(File.ReadAllText(SeedTxtPath));
                    if (parsed.Count > 0)
                    {
                        // 同時寫出 JSON 方便下次直接載入
                        var opts = new JsonSerializerOptions { WriteIndented = true };
                        File.WriteAllText(SeedJsonPath, JsonSerializer.Serialize(parsed, opts));
                    }
                    return parsed;
                }
                catch { }
            }

            return [];
        }

        /// <summary>
        /// 解析 LINE 聊天記錄匯出格式。
        /// 支援兩種日期行格式：
        ///   「2025/11/28（五）」  或  「2026.03.06 星期五」
        /// 訊息行格式：
        ///   「HH:mm\tAuthor\tContent」  （下午01:18  愷均  內容…）
        ///   時間可含「上午/下午」前綴。
        /// 系統訊息（已收回、已新增、已將…退出）會被略過。
        /// </summary>
        private static List<BibleStudyEntry> ParseLineChatLog(string text)
        {
            var result = new List<BibleStudyEntry>();
            string currentDate = "";
            string currentDow = "";

            var lines = text.Split('\n');
            int i = 0;
            while (i < lines.Length)
            {
                var line = lines[i].TrimEnd('\r').TrimEnd();
                i++;

                if (string.IsNullOrWhiteSpace(line)) continue;

                // --- 日期行 格式一: 2025/11/28（五）---
                var mDate1 = System.Text.RegularExpressions.Regex.Match(line,
                    @"^(\d{4})/(\d{1,2})/(\d{1,2})（(.)）");
                if (mDate1.Success)
                {
                    int y = int.Parse(mDate1.Groups[1].Value);
                    int m = int.Parse(mDate1.Groups[2].Value);
                    int d = int.Parse(mDate1.Groups[3].Value);
                    currentDate = $"{y:D4}.{m:D2}.{d:D2}";
                    currentDow = "星期" + mDate1.Groups[4].Value switch
                    {
                        "一" => "一", "二" => "二", "三" => "三",
                        "四" => "四", "五" => "五", "六" => "六",
                        "日" => "日", _ => mDate1.Groups[4].Value
                    };
                    continue;
                }

                // --- 日期行 格式二: 2026.03.06 星期五 ---
                var mDate2 = System.Text.RegularExpressions.Regex.Match(line,
                    @"^(\d{4})\.(\d{2})\.(\d{2})\s+(星期[一二三四五六日])");
                if (mDate2.Success)
                {
                    currentDate = $"{mDate2.Groups[1].Value}.{mDate2.Groups[2].Value}.{mDate2.Groups[3].Value}";
                    currentDow = mDate2.Groups[4].Value;
                    continue;
                }

                // --- 略過系統訊息 ---
                if (line.Contains("已收回訊息") || line.Contains("已新增") ||
                    line.Contains("已將") || line.Contains("已更名") ||
                    line.Contains("已將群組名稱改為") ||
                    line.Contains("已新增新的記事本"))
                    continue;

                // --- 訊息行 ---
                // 格式: 「上午HH:MM\tAuthor\tContent」 or 「HH:MM\tAuthor\tContent」
                var mMsg = System.Text.RegularExpressions.Regex.Match(line,
                    @"^(?:上午|下午)?(\d{1,2}):(\d{2})\t(.+?)\t(.*)$");
                if (!mMsg.Success)
                {
                    // 嘗試空格分隔 (第二種格式)
                    mMsg = System.Text.RegularExpressions.Regex.Match(line,
                        @"^(\d{1,2}):(\d{2})\s+(.+?)\s{2,}(.*)$");
                }
                if (mMsg.Success && !string.IsNullOrEmpty(currentDate))
                {
                    int hour = int.Parse(mMsg.Groups[1].Value);
                    int minute = int.Parse(mMsg.Groups[2].Value);

                    // 處理上午/下午
                    if (line.StartsWith("下午") && hour < 12) hour += 12;
                    if (line.StartsWith("上午") && hour == 12) hour = 0;

                    string time24 = $"{hour:D2}:{minute:D2}";
                    string author = mMsg.Groups[3].Value.Trim();
                    string content = mMsg.Groups[4].Value.Trim();

                    // 跳過空內容、貼圖、照片、檔案
                    if (string.IsNullOrEmpty(content) ||
                        content == "[貼圖]" || content == "[照片]" || content == "[檔案]" ||
                        content == "(heart hands)" || content == "(thumbs up)" || content == "👏")
                    {
                        i--; i++; // no-op, skip
                        continue;
                    }

                    // 去除引號包裹
                    if (content.StartsWith("\"") || content.StartsWith("\u201C"))
                    {
                        // 多行內容：收集後續行直到結束引號
                        var sb = new System.Text.StringBuilder();
                        // 移除開頭引號
                        content = content.TrimStart('"', '\u201C');
                        sb.Append(content);
                        bool closed = content.EndsWith("\"") || content.EndsWith("\u201D");
                        if (closed)
                        {
                            var s = sb.ToString();
                            sb.Clear();
                            sb.Append(s.TrimEnd('"', '\u201D'));
                        }
                        while (!closed && i < lines.Length)
                        {
                            var nextLine = lines[i].TrimEnd('\r').TrimEnd();
                            i++;
                            if (nextLine.EndsWith("\"") || nextLine.EndsWith("\u201D"))
                            {
                                sb.AppendLine();
                                sb.Append(nextLine.TrimEnd('"', '\u201D'));
                                closed = true;
                            }
                            else
                            {
                                sb.AppendLine();
                                sb.Append(nextLine);
                            }
                        }
                        content = sb.ToString().Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        result.Add(new BibleStudyEntry
                        {
                            Date = currentDate,
                            DayOfWeek = currentDow,
                            Time = time24,
                            Author = author,
                            Content = content
                        });
                    }
                }
            }
            return result;
        }

        // ═══════════════════════════════════════════
        //  DATA CLASS
        // ═══════════════════════════════════════════

        private sealed class BibleStudyEntry
        {
            public string Date { get; set; } = "";
            public string DayOfWeek { get; set; } = "";
            public string Time { get; set; } = "";
            public string Author { get; set; } = "";
            public string Content { get; set; } = "";
        }
    }
}
