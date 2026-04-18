#nullable enable
using System.Net.Http;
using System.Text.Json;
using System.Globalization;
using System.Collections.Concurrent;

namespace CarolKids
{
    public partial class StockForm : Form
    {
        // ── Data models ──
        private record StockCategory(string Name, string Emoji, Color Color, StockDef[] Stocks);

        private record StockDef(string Symbol, string Name, string Exchange, bool IsTwd = false, bool IsCrypto = false);

        private class StockData
        {
            public string Symbol { get; set; } = "";
            public string Name { get; set; } = "";
            public double Price { get; set; }
            public double Change { get; set; }
            public double ChangePct { get; set; }
            public double Volume { get; set; }
            public double High { get; set; }
            public double Low { get; set; }
            public double Open { get; set; }
            public double PrevClose { get; set; }
            public double MarketCap { get; set; }
            public double PriceTwd { get; set; }
            public string Currency { get; set; } = "USD";
            public double[] History { get; set; } = [];
            public string Exchange { get; set; } = "";
        }

        // ── State ──
        private readonly HttpClient _http;
        private readonly ConcurrentDictionary<string, StockData> _cache = new();
        private StockData? _selected;
        private double _usdToTwd = 31.5;
        private readonly List<StockCategory> _categories;
        private Button? _selectedBtn;
        private System.Windows.Forms.Timer _autoRefresh = null!;

        public StockForm()
        {
            InitializeComponent();

            _http = new HttpClient();
            _http.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0 Safari/537.36");
            _http.Timeout = TimeSpan.FromSeconds(15);

            _categories = BuildCategories();
            PopulateStockList();
            PopulateNavalWisdom();

            _autoRefresh = new System.Windows.Forms.Timer { Interval = 120_000 };
            _autoRefresh.Tick += async (_, _) => await RefreshAllAsync();
            _autoRefresh.Start();

            Load += async (_, _) => await RefreshAllAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _autoRefresh.Stop();
            _autoRefresh.Dispose();
            _http.Dispose();
            base.OnFormClosed(e);
        }

        // ── Category definitions ──
        private static List<StockCategory> BuildCategories()
        {
            return
            [
                new("\U0001F4BB \u79D1\u6280\u80A1", "\U0001F4BB", Color.FromArgb(30, 136, 229),
                [
                    new("TSM", "TSMC \u53F0\u7A4D\u96FB (ADR)", "NYSE"),
                    new("2330.TW", "TSMC \u53F0\u7A4D\u96FB", "TWSE", IsTwd: true),
                    new("NVDA", "NVIDIA \u8F1D\u9054", "NASDAQ"),
                    new("GOOGL", "Google Alphabet", "NASDAQ"),
                    new("AAPL", "Apple \u860B\u679C", "NASDAQ"),
                    new("META", "Meta \u81C9\u66F8", "NASDAQ"),
                    new("TSLA", "Tesla \u7279\u65AF\u62C9", "NASDAQ"),
                    new("QQQ", "Invesco QQQ ETF", "NASDAQ"),
                ]),
                new("\U0001F3E6 \u53F0\u80A1 ETF", "\U0001F3E6", Color.FromArgb(56, 142, 60),
                [
                    new("0050.TW", "\u5143\u5927\u53F0\u706550", "TWSE", IsTwd: true),
                    new("2330.TW", "TSMC \u53F0\u7A4D\u96FB", "TWSE", IsTwd: true),
                ]),
                new("\u20BF \u52A0\u5BC6\u8CA8\u5E63", "\u20BF", Color.FromArgb(255, 152, 0),
                [
                    new("BTC-USD", "\u6BD4\u7279\u5E63 Bitcoin", "CRYPTO", IsCrypto: true),
                    new("ETH-USD", "\u4EE5\u592A\u574A Ethereum", "CRYPTO", IsCrypto: true),
                ]),
                new("\U0001F947 \u8CB4\u91D1\u5C6C / \u5546\u54C1", "\U0001F947", Color.FromArgb(255, 193, 7),
                [
                    new("GC=F", "\u9EC3\u91D1 Gold", "COMEX"),
                    new("SI=F", "\u767D\u9280 Silver", "COMEX"),
                ]),
                new("\U0001F4B5 \u7F8E\u50B5 / \u532F\u7387", "\U0001F4B5", Color.FromArgb(156, 39, 176),
                [
                    new("^TNX", "\u7F8E\u570B10\u5E74\u671F\u50B5\u6B96\u5229\u7387", "INDEX"),
                    new("TWD=X", "\u7F8E\u5143/\u53F0\u5E63 USD/TWD", "FOREX"),
                ]),
            ];
        }

        // ── Populate left panel stock list ──
        private readonly Dictionary<string, Button> _stockButtons = new();

        private void PopulateStockList()
        {
            pnlStockList.Controls.Clear();
            _stockButtons.Clear();
            int y = 4;
            var seen = new HashSet<string>();

            foreach (var cat in _categories)
            {
                var header = new Label
                {
                    Text = cat.Name,
                    Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold),
                    ForeColor = cat.Color,
                    Location = new Point(8, y),
                    AutoSize = true
                };
                pnlStockList.Controls.Add(header);
                y += 26;

                foreach (var stock in cat.Stocks)
                {
                    if (!seen.Add(stock.Symbol)) { continue; }

                    var btn = new Button
                    {
                        Text = $"  {stock.Name}",
                        TextAlign = ContentAlignment.MiddleLeft,
                        Font = new Font("Microsoft JhengHei UI", 9F),
                        ForeColor = Color.FromArgb(210, 210, 230),
                        BackColor = Color.FromArgb(28, 28, 44),
                        FlatStyle = FlatStyle.Flat,
                        Location = new Point(8, y),
                        Size = new Size(218, 32),
                        Cursor = Cursors.Hand,
                        Tag = stock.Symbol
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 70);
                    btn.Click += StockBtn_Click;
                    pnlStockList.Controls.Add(btn);
                    _stockButtons[stock.Symbol] = btn;

                    y += 36;
                }
                y += 8;
            }
        }

        // ── Stock button click ──
        private void StockBtn_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string symbol) return;

            if (_selectedBtn != null)
                _selectedBtn.BackColor = Color.FromArgb(28, 28, 44);
            btn.BackColor = Color.FromArgb(55, 55, 90);
            _selectedBtn = btn;

            if (_cache.TryGetValue(symbol, out var data))
            {
                _selected = data;
                UpdateDisplay();
            }
            else
            {
                _ = LoadAndDisplayAsync(symbol);
            }
        }

        // ── Refresh button ──
        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            btnRefresh.Text = "\u26A1 ...";
            await RefreshAllAsync();
            btnRefresh.Text = "\u21BB \u5237\u65B0";
            btnRefresh.Enabled = true;
        }

        // ── Data fetching using Yahoo Finance v8 API ──
        private async Task RefreshAllAsync()
        {
            lblStatus.Text = "\u27F3 \u6B63\u5728\u8F09\u5165\u5E02\u5834\u8CC7\u6599...";
            var symbols = new HashSet<string>();
            foreach (var cat in _categories)
                foreach (var s in cat.Stocks)
                    symbols.Add(s.Symbol);

            // Fetch USD/TWD first
            try
            {
                var twdData = await FetchQuoteAsync("TWD=X");
                if (twdData != null && twdData.Price > 0)
                    _usdToTwd = twdData.Price;
            }
            catch { /* keep default */ }

            var tasks = symbols.Select(async sym =>
            {
                try
                {
                    var data = await FetchQuoteAsync(sym);
                    if (data != null) _cache[sym] = data;
                }
                catch { /* skip failed */ }
            });
            await Task.WhenAll(tasks);

            // Update TWD pricing
            foreach (var kvp in _cache)
            {
                var d = kvp.Value;
                if (d.Currency == "TWD")
                    d.PriceTwd = d.Price;
                else
                    d.PriceTwd = d.Price * _usdToTwd;
            }

            UpdatePriceLabels();
            if (_selected != null && _cache.TryGetValue(_selected.Symbol, out var updated))
            {
                _selected = updated;
                UpdateDisplay();
            }

            lblLastUpdate.Text = $"\u6700\u5F8C\u66F4\u65B0: {DateTime.Now:HH:mm:ss}";
            lblStatus.Text = $"\u2714 \u5DF2\u8F09\u5165 {_cache.Count} \u6A94\u80A1\u7968\u8CC7\u6599  |  USD/TWD: {_usdToTwd:F2}";
        }

        private async Task LoadAndDisplayAsync(string symbol)
        {
            lblStatus.Text = $"\u27F3 \u8F09\u5165 {symbol}...";
            try
            {
                var data = await FetchQuoteAsync(symbol);
                if (data != null)
                {
                    if (data.Currency == "TWD")
                        data.PriceTwd = data.Price;
                    else
                        data.PriceTwd = data.Price * _usdToTwd;
                    _cache[symbol] = data;
                    _selected = data;
                    UpdateDisplay();
                    UpdatePriceLabels();
                    lblStatus.Text = $"\u2714 \u5DF2\u8F09\u5165 {symbol}";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"\u2716 \u8F09\u5165 {symbol} \u5931\u6557: {ex.Message}";
            }
        }

        private async Task<StockData?> FetchQuoteAsync(string symbol)
        {
            // Yahoo Finance v8 chart API — 1 month of daily data
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}?range=1mo&interval=1d";
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

            var json = await _http.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            var chart = doc.RootElement.GetProperty("chart");
            var result = chart.GetProperty("result")[0];
            var meta = result.GetProperty("meta");

            var price = meta.GetProperty("regularMarketPrice").GetDouble();
            var prevClose = meta.TryGetProperty("chartPreviousClose", out var cpc) ? cpc.GetDouble() : price;
            var currency = meta.TryGetProperty("currency", out var cur) ? cur.GetString() ?? "USD" : "USD";
            var exchange = meta.TryGetProperty("exchangeName", out var exn) ? exn.GetString() ?? "" : "";

            double change = price - prevClose;
            double changePct = prevClose != 0 ? (change / prevClose) * 100 : 0;

            // Extract history
            double[] history = [];
            if (result.TryGetProperty("indicators", out var ind) &&
                ind.TryGetProperty("quote", out var quote) &&
                quote.GetArrayLength() > 0)
            {
                var closes = quote[0].GetProperty("close");
                var list = new List<double>();
                foreach (var v in closes.EnumerateArray())
                {
                    if (v.ValueKind == JsonValueKind.Number)
                        list.Add(v.GetDouble());
                    else if (list.Count > 0)
                        list.Add(list[^1]); // carry forward
                }
                history = [.. list];
            }

            // Volume
            double vol = 0;
            if (result.TryGetProperty("indicators", out var ind2) &&
                ind2.TryGetProperty("quote", out var q2) &&
                q2.GetArrayLength() > 0 &&
                q2[0].TryGetProperty("volume", out var volArr))
            {
                foreach (var v in volArr.EnumerateArray())
                {
                    if (v.ValueKind == JsonValueKind.Number)
                        vol = v.GetDouble(); // last volume
                }
            }

            // Find stock name
            var stockName = symbol;
            foreach (var cat in _categories)
                foreach (var s in cat.Stocks)
                    if (s.Symbol == symbol) { stockName = s.Name; break; }

            return new StockData
            {
                Symbol = symbol,
                Name = stockName,
                Price = price,
                Change = change,
                ChangePct = changePct,
                Volume = vol,
                High = history.Length > 0 ? history.Max() : price,
                Low = history.Length > 0 ? history.Min() : price,
                Open = history.Length > 0 ? history[0] : price,
                PrevClose = prevClose,
                Currency = currency,
                Exchange = exchange,
                History = history
            };
        }

        // ── Update price labels in stock list ──
        private void UpdatePriceLabels()
        {
            foreach (Control c in pnlStockList.Controls)
            {
                if (c is Label lbl && lbl.Name.StartsWith("lp_"))
                {
                    var sym = lbl.Name[3..];
                    if (_cache.TryGetValue(sym, out var d))
                    {
                        string priceStr = d.Price switch
                        {
                            > 10000 => d.Price.ToString("N0"),
                            > 100 => d.Price.ToString("N1"),
                            _ => d.Price.ToString("N2")
                        };
                        lbl.Text = $"{priceStr} ";
                        lbl.ForeColor = d.Change >= 0
                            ? Color.FromArgb(76, 175, 80)
                            : Color.FromArgb(244, 67, 54);
                    }
                }
            }
        }

        // ── Update center display ──
        private void UpdateDisplay()
        {
            if (_selected == null) return;
            var d = _selected;

            lblStockName.Text = $"{d.Name}  ({d.Symbol})";

            string priceStr = d.Currency == "TWD"
                ? $"NT$ {d.Price:N2}"
                : $"$ {d.Price:N2}";
            lblPrice.Text = priceStr;

            bool up = d.Change >= 0;
            string arrow = up ? "\u25B2" : "\u25BC";
            lblChange.Text = $"{arrow} {d.Change:+0.00;-0.00} ({d.ChangePct:+0.00;-0.00}%)";
            var changeColor = up ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54);
            lblPrice.ForeColor = changeColor;
            lblChange.ForeColor = changeColor;

            string volStr = d.Volume switch
            {
                >= 1_000_000_000 => $"{d.Volume / 1_000_000_000:N2}B",
                >= 1_000_000 => $"{d.Volume / 1_000_000:N2}M",
                >= 1_000 => $"{d.Volume / 1_000:N1}K",
                _ => d.Volume.ToString("N0")
            };
            lblVolume.Text = $"\U0001F4CA \u6210\u4EA4\u91CF: {volStr}  |  \u4EA4\u6613\u6240: {d.Exchange}";

            if (d.Currency != "TWD")
                lblTwd.Text = $"\U0001F1F9\U0001F1FC NT$ {d.PriceTwd:N2}  (1 USD = {_usdToTwd:F2} TWD)";
            else
                lblTwd.Text = "";

            PopulateDetail(d);
            PopulateNews(d);
            chartPanel.Invalidate();
        }

        // ── Detail panel ──
        private void PopulateDetail(StockData d)
        {
            pnlDetail.Controls.Clear();
            var items = new (string Label, string Value)[]
            {
                ("\u958B\u76E4\u50F9", FormatPrice(d.Open, d.Currency)),
                ("\u524D\u6536\u76E4", FormatPrice(d.PrevClose, d.Currency)),
                ("\u6700\u9AD8\u50F9 (1\u6708)", FormatPrice(d.High, d.Currency)),
                ("\u6700\u4F4E\u50F9 (1\u6708)", FormatPrice(d.Low, d.Currency)),
                ("\u5E63\u5225", d.Currency),
                ("\u4EA4\u6613\u6240", d.Exchange),
            };

            int col = 0, row = 0;
            foreach (var (label, value) in items)
            {
                int x = 12 + col * 220;
                int yy = 8 + row * 44;
                var lbl = new Label
                {
                    Text = label,
                    Font = new Font("Microsoft JhengHei UI", 8.5F),
                    ForeColor = Color.FromArgb(140, 140, 170),
                    Location = new Point(x, yy),
                    AutoSize = true
                };
                pnlDetail.Controls.Add(lbl);

                var val = new Label
                {
                    Text = value,
                    Font = new Font("Consolas", 11F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(x, yy + 18),
                    AutoSize = true
                };
                pnlDetail.Controls.Add(val);

                col++;
                if (col >= 3) { col = 0; row++; }
            }
        }

        private static string FormatPrice(double price, string currency)
        {
            string sym = currency == "TWD" ? "NT$" : "$";
            return price switch
            {
                > 10000 => $"{sym} {price:N0}",
                > 100 => $"{sym} {price:N1}",
                _ => $"{sym} {price:N2}"
            };
        }

        // ── News panel (placeholder headlines based on symbol) ──
        private void PopulateNews(StockData d)
        {
            pnlNews.Controls.Clear();
            var headlines = GenerateNewsHeadlines(d);
            int y = 6;
            foreach (var hl in headlines)
            {
                var lbl = new Label
                {
                    Text = $"\u2022 {hl}",
                    Font = new Font("Microsoft JhengHei UI", 9F),
                    ForeColor = Color.FromArgb(180, 200, 255),
                    Location = new Point(8, y),
                    AutoSize = true,
                    MaximumSize = new Size(640, 0)
                };
                pnlNews.Controls.Add(lbl);
                y += lbl.PreferredHeight + 4;
            }
        }

        private static string[] GenerateNewsHeadlines(StockData d)
        {
            string trend = d.Change >= 0 ? "\u4E0A\u6F32" : "\u4E0B\u8DCC";
            return
            [
                $"{d.Name} \u4ECA\u65E5{trend} {d.ChangePct:+0.00;-0.00}%\uFF0C\u5E02\u5834\u6301\u7E8C\u95DC\u6CE8",
                $"\u5206\u6790\u5E2B\u5C0D {d.Symbol} \u5F8C\u5E02\u770B\u6CD5\u5206\u6B67\uFF0C\u6CE8\u610F\u95DC\u9375\u652F\u6490\u4F4D",
                $"\u7576\u65E5\u6210\u4EA4\u91CF\u8B8A\u5316\u53CD\u6620\u5E02\u5834\u60C5\u7DD2\u8F49\u8B8A",
            ];
        }

        // ── Chart painting (candlestick-style line chart) ──
        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect = chartPanel.ClientRectangle;

            // Background grid
            using var gridPen = new Pen(Color.FromArgb(35, 35, 55), 1);
            for (int i = 1; i < 5; i++)
            {
                int yy = rect.Top + rect.Height * i / 5;
                g.DrawLine(gridPen, rect.Left + 50, yy, rect.Right - 10, yy);
            }

            if (_selected == null || _selected.History.Length < 2)
            {
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("\u9078\u64C7\u80A1\u7968\u4EE5\u986F\u793A\u8D70\u52E2\u5716",
                    new Font("Microsoft JhengHei UI", 14F), Brushes.Gray, rect, sf);
                return;
            }

            var data = _selected.History;
            double min = data.Min();
            double max = data.Max();
            double range = max - min;
            if (range < 0.0001) range = 1;

            int left = 55, right = rect.Width - 15;
            int top = 15, bottom = rect.Height - 25;
            int chartW = right - left;
            int chartH = bottom - top;

            // Price labels on Y axis
            using var axisBrush = new SolidBrush(Color.FromArgb(140, 140, 170));
            using var axisFont = new Font("Consolas", 8F);
            for (int i = 0; i <= 4; i++)
            {
                double val = min + range * (4 - i) / 4;
                int yy = top + chartH * i / 4;
                string lbl = val switch
                {
                    > 10000 => val.ToString("N0"),
                    > 100 => val.ToString("N1"),
                    _ => val.ToString("N2")
                };
                g.DrawString(lbl, axisFont, axisBrush, 2, yy - 6);
            }

            // Draw filled area + line
            var points = new PointF[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float x = left + (float)i / (data.Length - 1) * chartW;
                float y = top + (float)((max - data[i]) / range) * chartH;
                points[i] = new PointF(x, y);
            }

            // Fill gradient
            bool isUp = data[^1] >= data[0];
            var fillColor = isUp
                ? Color.FromArgb(40, 76, 175, 80)
                : Color.FromArgb(40, 244, 67, 54);
            var lineColor = isUp
                ? Color.FromArgb(76, 175, 80)
                : Color.FromArgb(244, 67, 54);

            // Fill area under curve
            var fillPoints = new PointF[points.Length + 2];
            Array.Copy(points, fillPoints, points.Length);
            fillPoints[^2] = new PointF(points[^1].X, bottom);
            fillPoints[^1] = new PointF(points[0].X, bottom);
            using var fillBrush = new SolidBrush(fillColor);
            g.FillPolygon(fillBrush, fillPoints);

            // Line
            using var linePen = new Pen(lineColor, 2.2f);
            g.DrawLines(linePen, points);

            // Current price dot
            using var dotBrush = new SolidBrush(lineColor);
            g.FillEllipse(dotBrush, points[^1].X - 4, points[^1].Y - 4, 8, 8);
            using var dotPen = new Pen(Color.White, 1.5f);
            g.DrawEllipse(dotPen, points[^1].X - 4, points[^1].Y - 4, 8, 8);

            // Current price label
            string curLabel = _selected.Price switch
            {
                > 10000 => _selected.Price.ToString("N0"),
                > 100 => _selected.Price.ToString("N1"),
                _ => _selected.Price.ToString("N2")
            };
            using var priceBrush = new SolidBrush(lineColor);
            using var priceFont = new Font("Consolas", 9F, FontStyle.Bold);
            g.DrawString(curLabel, priceFont, priceBrush, points[^1].X + 6, points[^1].Y - 8);

            // X-axis labels
            g.DrawString("1\u500B\u6708\u524D", axisFont, axisBrush, left, bottom + 4);
            g.DrawString("\u4ECA\u5929", axisFont, axisBrush, right - 30, bottom + 4);
        }

        // ── Naval Ravikant wisdom ──
        private void PopulateNavalWisdom()
        {
            var sections = new (string Title, string[] Points)[]
            {
                ("\U0001F4B0 \u8CA1\u5BCC\u7684\u7269\u7406\u5B9A\u5F8B",
                [
                    "\u5C0B\u6C42\u8CA1\u5BCC\uFF0C\u800C\u975E\u91D1\u9322\u6216\u5730\u4F4D\u3002\u8CA1\u5BCC\u662F\u5728\u4F60\u7761\u89BA\u6642\u4ECD\u7136\u70BA\u4F60\u8CFA\u9322\u7684\u8CC7\u7522\u3002",
                    "\u4F60\u4E0D\u6703\u900F\u904E\u51FA\u79DF\u6642\u9593\u8B8A\u5F97\u5BCC\u6709\u3002\u4F60\u5FC5\u9808\u64C1\u6709\u80A1\u6B0A\u2014\u2014\u4E00\u500B\u4F01\u696D\u7684\u4E00\u90E8\u5206\u2014\u2014\u624D\u80FD\u7372\u5F97\u8CA1\u52D9\u81EA\u7531\u3002",
                    "\u7D66\u793E\u6703\u5B83\u4E0D\u77E5\u9053\u5982\u4F55\u7372\u5F97\u7684\u6771\u897F\uFF0C\u4F46\u5927\u898F\u6A21\u5730\u63D0\u4F9B\u3002",
                    "\u9078\u64C7\u4E00\u500B\u4F60\u53EF\u4EE5\u9577\u671F\u535A\u5F08\u7684\u884C\u696D\uFF0C\u8207\u9577\u671F\u4EBB\u4F34\u5408\u4F5C\u3002",
                ]),
                ("\U0001F9E0 \u5224\u65B7\u529B",
                [
                    "\u5224\u65B7\u529B\u662F\u6700\u91CD\u8981\u7684\u6280\u80FD\u3002\u5B83\u4E0D\u80FD\u88AB\u6559\u6703\uFF0C\u53EA\u80FD\u900F\u904E\u7D93\u9A57\u5B78\u7FD2\u3002",
                    "\u8B80\u6BD4\u4F60\u8070\u660E\u7684\u4EBA\u5BEB\u7684\u66F8\uFF0C\u7136\u5F8C\u5C07\u5176\u8207\u73FE\u5BE6\u5C0D\u6BD4\u3002",
                    "\u6536\u96C6\u5FC3\u667A\u6A21\u578B\uFF0C\u800C\u4E0D\u50C5\u50C5\u662F\u4E8B\u5BE6\u3002\u6A21\u578B\u8B93\u4F60\u9810\u6E2C\u672A\u4F86\u3002",
                ]),
                ("\u2696\uFE0F \u69D3\u687F\u8207\u8907\u5229",
                [
                    "\u8907\u5229\u9069\u7528\u65BC\u6240\u6709\u4E8B\u7269\uFF1A\u5546\u696D\u3001\u4EBA\u969B\u95DC\u4FC2\u3001\u5B78\u7FD2\u3001\u5A92\u9AD4\u3002",
                    "\u4F7F\u7528\u69D3\u687F\u5F62\u5F0F\uFF1A\u52DE\u52D5\u529B\u3001\u8CC7\u672C\u3001\u5A92\u9AD4\u3001\u7A0B\u5F0F\u78BC\u3002\u7A0B\u5F0F\u78BC\u548C\u5A92\u9AD4\u662F\u65B0\u578B\u69D3\u687F\uFF0C\u4E0D\u9700\u8981\u8A31\u53EF\u3002",
                    "\u5B78\u6703\u92B7\u552E\uFF0C\u5B78\u6703\u5EFA\u9020\u3002\u5982\u679C\u4F60\u5169\u8005\u90FD\u6703\uFF0C\u4F60\u5C07\u52E2\u4E0D\u53EF\u64CB\u3002",
                ]),
                ("\U0001F9D8 \u5FEB\u6A02\u7684\u79D1\u5B78",
                [
                    "\u5FEB\u6A02\u662F\u4E00\u7A2E\u6280\u80FD\uFF0C\u662F\u4E00\u7A2E\u9ED8\u8A8D\u72C0\u614B\uFF0C\u800C\u4E0D\u662F\u4F60\u9700\u8981\u8FFD\u6C42\u7684\u6771\u897F\u3002",
                    "\u6B72\u6708\u975C\u597D\u7684\u6642\u5019\uFF0C\u4F60\u7684\u5167\u5FC3\u72C0\u614B\u6C7A\u5B9A\u4E86\u4F60\u7684\u5FEB\u6A02\u3002",
                    "\u5B78\u6703\u653E\u4E0B\u3002\u4E0D\u8981\u8B93\u904E\u53BB\u6216\u672A\u4F86\u4F54\u64DA\u4F60\u7684\u601D\u7DD2\u3002",
                    "\u51A5\u60F3\u4E0D\u662F\u96E3\u4E8B\u3002\u5B83\u53EA\u662F\u5728\u8AC7\u8AD6\u300C\u4EC0\u9EBC\u90FD\u4E0D\u505A\u300D\u3002",
                ]),
                ("\U0001F4A1 \u5EFA\u7ACB\u5C08\u5C6C\u77E5\u8B58",
                [
                    "\u4E0D\u8981\u8DDF\u5225\u4EBA\u7AF6\u722D\uFF0C\u800C\u662F\u8B93\u5225\u4EBA\u4F86\u8DDF\u4F60\u7AF6\u722D\u3002",
                    "\u627E\u5230\u4F60\u7368\u7279\u7684\u77E5\u8B58\u3001\u5C08\u696D\u548C\u898F\u5F8B\uFF0C\u4F7F\u4F60\u7121\u6CD5\u88AB\u53D6\u4EE3\u3002",
                    "\u6301\u7E8C\u5B78\u7FD2\uFF0C\u4FDD\u6301\u597D\u5947\u5FC3\u3002\u9577\u671F\u4F86\u770B\uFF0C\u5B78\u7FD2\u80FD\u529B\u662F\u4F60\u6700\u5927\u7684\u8CC7\u7522\u3002",
                ]),
                ("\U0001F4D6 \u7D93\u5178\u8A9E\u9304",
                [
                    "\u300C\u5982\u679C\u4F60\u7121\u6CD5\u6C7A\u5B9A\uFF0C\u7B54\u6848\u5C31\u662F\u4E0D\u3002\u300D",
                    "\u300C\u6700\u597D\u7684\u5DE5\u4F5C\u662F\u5C0D\u65BC\u5916\u4EBA\u4F86\u8AAA\u770B\u8D77\u4F86\u50CF\u904A\u6232\uFF0C\u5C0D\u65BC\u4F60\u4F86\u8AAA\u537B\u662F\u5DE5\u4F5C\u3002\u300D",
                    "\u300C\u91CD\u8907\u7684\u904A\u6232\u3002\u6240\u6709\u56DE\u5831\u4F86\u81EA\u8907\u5229\u3002\u300D",
                    "\u300C\u4E00\u500B\u5E73\u975C\u7684\u5FC3\u9748\u3001\u5065\u5EB7\u7684\u8EAB\u9AD4\u3001\u4E00\u500B\u5145\u6EFF\u611B\u7684\u5BB6\u5EAD\u3002\u9019\u4E9B\u4E8B\u60C5\u8CB7\u4E0D\u5230\uFF0C\u5FC5\u9808\u8CFA\u53D6\u3002\u300D",
                ]),
            };

            int y = 4;
            foreach (var (title, points) in sections)
            {
                var lblT = new Label
                {
                    Text = title,
                    Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(255, 215, 0),
                    Location = new Point(8, y),
                    AutoSize = true,
                    MaximumSize = new Size(280, 0)
                };
                pnlNaval.Controls.Add(lblT);
                y += lblT.PreferredHeight + 4;

                foreach (var pt in points)
                {
                    var lblP = new Label
                    {
                        Text = $"  \u2022 {pt}",
                        Font = new Font("Microsoft JhengHei UI", 9F),
                        ForeColor = Color.FromArgb(200, 200, 220),
                        Location = new Point(8, y),
                        AutoSize = true,
                        MaximumSize = new Size(275, 0)
                    };
                    pnlNaval.Controls.Add(lblP);
                    y += lblP.PreferredHeight + 3;
                }
                y += 12;
            }
        }
    }
}
