#nullable enable
namespace CarolKids
{
    public partial class MazeForm : Form
    {
        // ════════════════════════════════════════
        //  CONSTANTS
        // ════════════════════════════════════════
        private const int CellPx = 28;
        private const int WallThick = 2;
        private const int TotalLevels = 10;

        // ════════════════════════════════════════
        //  CELL FLAGS  (bitmask for walls)
        // ════════════════════════════════════════
        [Flags]
        private enum Wall { None = 0, Top = 1, Right = 2, Bottom = 4, Left = 8, All = 15 }

        // ════════════════════════════════════════
        //  TILE OVERLAY
        // ════════════════════════════════════════
        private enum Tile { Empty, Start, Exit, Key, Door, Trap, Teleport }

        // ════════════════════════════════════════
        //  LEVEL CONFIG
        // ════════════════════════════════════════
        private record LevelCfg(int Cols, int Rows, bool HasFog, int FogRadius,
                                int Keys, int Traps, int Teleports, string Theme);

        private static readonly LevelCfg[] Levels =
        [
            new(11, 11, false, 0, 0, 0,  0, "\u65B0\u624B\u6751"),              // 1
            new(13, 13, false, 0, 0, 2,  0, "\u68EE\u6797\u5C0F\u5F91"),        // 2
            new(15, 13, false, 0, 1, 2,  0, "\u9396\u8207\u9470\u5319"),        // 3
            new(15, 15, true,  5, 1, 3,  0, "\u8FF7\u9727\u68EE\u6797"),        // 4
            new(17, 15, true,  4, 1, 4,  2, "\u50B3\u9001\u8FF7\u57CE"),        // 5
            new(19, 17, true,  4, 2, 4,  2, "\u5730\u4E0B\u57CE\u5821"),        // 6
            new(21, 17, true,  3, 2, 5,  2, "\u5E7D\u6697\u5730\u7A96"),        // 7
            new(23, 19, true,  3, 2, 6,  3, "\u7570\u7A7A\u9593\u88C2\u7E2B"),  // 8
            new(25, 19, true,  3, 3, 7,  3, "\u6DF7\u6C8C\u4E4B\u57DF"),        // 9
            new(27, 21, true,  2, 3, 8,  4, "\u6700\u7D42\u8A66\u7149"),        // 10
        ];

        // ════════════════════════════════════════
        //  STATE
        // ════════════════════════════════════════
        private Wall[,] _maze = null!;
        private Tile[,] _tiles = null!;
        private bool[,] _visited = null!;
        private int _cols, _rows;
        private int _px, _py;           // player cell
        private int _exitX, _exitY;
        private int _level;
        private int _steps;
        private int _keysHeld;
        private int _keysNeeded;
        private bool _showHint;
        private List<Point>? _hintPath;
        private bool _isRunning;
        private bool _levelComplete;
        private bool _allComplete;
        private readonly System.Windows.Forms.Timer _timer = new();
        private int _elapsedSec;
        private readonly Random _rng = new();

        // Teleport pairs
        private readonly List<(Point A, Point B)> _teleports = [];

        // ════════════════════════════════════════
        //  INIT
        // ════════════════════════════════════════
        public MazeForm()
        {
            InitializeComponent();

            _timer.Interval = 1000;
            _timer.Tick += (_, _) => { _elapsedSec++; UpdateHud(); };
            this.KeyDown += OnKeyDown;

            LoadLevel(0);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosed(e);
        }

        // ════════════════════════════════════════
        //  LEVEL LOADING
        // ════════════════════════════════════════
        private void LoadLevel(int lvl)
        {
            _level = lvl;
            var cfg = Levels[_level];
            _cols = cfg.Cols;
            _rows = cfg.Rows;

            // Generate maze
            _maze = new Wall[_rows, _cols];
            _tiles = new Tile[_rows, _cols];
            _visited = new bool[_rows, _cols];
            GenerateMaze();

            // Place start & exit
            _px = 0; _py = 0;
            _tiles[0, 0] = Tile.Start;
            _exitX = _cols - 1; _exitY = _rows - 1;
            _tiles[_exitY, _exitX] = Tile.Exit;

            // Place keys & doors
            _keysHeld = 0;
            _keysNeeded = cfg.Keys;
            PlaceKeysAndDoors(cfg.Keys);

            // Place traps
            PlaceTraps(cfg.Traps);

            // Place teleports
            _teleports.Clear();
            PlaceTeleports(cfg.Teleports);

            // Reset state
            _steps = 0;
            _elapsedSec = 0;
            _showHint = false;
            _hintPath = null;
            _levelComplete = false;
            _allComplete = false;
            _isRunning = true;
            _visited = new bool[_rows, _cols];
            _visited[_py, _px] = true;

            // Resize canvas & form
            int canvasW = _cols * CellPx + WallThick;
            int canvasH = _rows * CellPx + WallThick;
            pnlGame.Size = new Size(canvasW, canvasH);
            pnlGame.Location = new Point(0, 52);

            pnlFooter.Location = new Point(0, 52 + canvasH);
            pnlFooter.Size = new Size(canvasW, 42);

            int formW = Math.Max(canvasW, 640);
            int formH = 52 + canvasH + 42;
            this.ClientSize = new Size(formW, formH);

            _timer.Start();
            UpdateHud();
            pnlGame.Invalidate();
            pnlGame.Focus();
        }

        // ════════════════════════════════════════
        //  MAZE GENERATION (Recursive backtracker)
        // ════════════════════════════════════════
        private void GenerateMaze()
        {
            // Init all walls
            for (int r = 0; r < _rows; r++)
                for (int c = 0; c < _cols; c++)
                    _maze[r, c] = Wall.All;

            var stack = new Stack<(int c, int r)>();
            var vis = new bool[_rows, _cols];
            vis[0, 0] = true;
            stack.Push((0, 0));

            int[] dc = [0, 1, 0, -1];
            int[] dr = [-1, 0, 1, 0];
            Wall[] wallFrom = [Wall.Top, Wall.Right, Wall.Bottom, Wall.Left];
            Wall[] wallTo = [Wall.Bottom, Wall.Left, Wall.Top, Wall.Right];

            while (stack.Count > 0)
            {
                var (cx, cy) = stack.Peek();
                // Find unvisited neighbours
                var neighbors = new List<int>();
                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + dc[d], ny = cy + dr[d];
                    if (nx >= 0 && nx < _cols && ny >= 0 && ny < _rows && !vis[ny, nx])
                        neighbors.Add(d);
                }

                if (neighbors.Count == 0)
                {
                    stack.Pop();
                    continue;
                }

                int dir = neighbors[_rng.Next(neighbors.Count)];
                int nnx = cx + dc[dir], nny = cy + dr[dir];

                // Remove walls between cells
                _maze[cy, cx] &= ~wallFrom[dir];
                _maze[nny, nnx] &= ~wallTo[dir];

                vis[nny, nnx] = true;
                stack.Push((nnx, nny));
            }
        }

        // ════════════════════════════════════════
        //  PLACE ITEMS
        // ════════════════════════════════════════
        private Point RandomEmptyCell()
        {
            for (int attempt = 0; attempt < 500; attempt++)
            {
                int c = _rng.Next(_cols);
                int r = _rng.Next(_rows);
                if (_tiles[r, c] == Tile.Empty && !(c == 0 && r == 0))
                    return new Point(c, r);
            }
            return new Point(_cols / 2, _rows / 2);
        }

        private void PlaceKeysAndDoors(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var kp = RandomEmptyCell();
                _tiles[kp.Y, kp.X] = Tile.Key;

                // Place door along path to exit (roughly in the middle-to-end area)
                for (int attempt = 0; attempt < 100; attempt++)
                {
                    int dc = _rng.Next(_cols / 2, _cols);
                    int dr = _rng.Next(_rows / 2, _rows);
                    if (_tiles[dr, dc] == Tile.Empty && !(dc == _exitX && dr == _exitY))
                    {
                        _tiles[dr, dc] = Tile.Door;
                        break;
                    }
                }
            }
        }

        private void PlaceTraps(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var p = RandomEmptyCell();
                _tiles[p.Y, p.X] = Tile.Trap;
            }
        }

        private void PlaceTeleports(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var a = RandomEmptyCell();
                _tiles[a.Y, a.X] = Tile.Teleport;
                var b = RandomEmptyCell();
                _tiles[b.Y, b.X] = Tile.Teleport;
                _teleports.Add((a, b));
            }
        }

        // ════════════════════════════════════════
        //  INPUT
        // ════════════════════════════════════════
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (_allComplete)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.R)
                    LoadLevel(0);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (_levelComplete)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                {
                    if (_level + 1 < TotalLevels)
                        LoadLevel(_level + 1);
                    else
                    {
                        _allComplete = true;
                        pnlGame.Invalidate();
                    }
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            int dx = 0, dy = 0;
            switch (e.KeyCode)
            {
                case Keys.Up or Keys.W: dy = -1; break;
                case Keys.Down or Keys.S: dy = 1; break;
                case Keys.Left or Keys.A: dx = -1; break;
                case Keys.Right or Keys.D: dx = 1; break;
                case Keys.H:
                    ToggleHint(); break;
                case Keys.R:
                    LoadLevel(_level); break;
            }

            if (dx != 0 || dy != 0)
                TryMove(dx, dy);

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            LoadLevel(_levelComplete && _level + 1 < TotalLevels ? _level + 1 : 0);
        }

        private void BtnHint_Click(object? sender, EventArgs e) => ToggleHint();

        // ════════════════════════════════════════
        //  MOVEMENT
        // ════════════════════════════════════════
        private void TryMove(int dx, int dy)
        {
            if (!_isRunning) return;

            // Check wall
            var walls = _maze[_py, _px];
            if (dx == 1 && walls.HasFlag(Wall.Right)) return;
            if (dx == -1 && walls.HasFlag(Wall.Left)) return;
            if (dy == 1 && walls.HasFlag(Wall.Bottom)) return;
            if (dy == -1 && walls.HasFlag(Wall.Top)) return;

            int nx = _px + dx, ny = _py + dy;
            if (nx < 0 || nx >= _cols || ny < 0 || ny >= _rows) return;

            // Door check
            if (_tiles[ny, nx] == Tile.Door)
            {
                if (_keysHeld > 0)
                {
                    _keysHeld--;
                    _tiles[ny, nx] = Tile.Empty; // unlock
                }
                else return; // blocked
            }

            _px = nx; _py = ny;
            _steps++;
            _visited[_py, _px] = true;
            _showHint = false;

            // Tile effects
            switch (_tiles[_py, _px])
            {
                case Tile.Key:
                    _keysHeld++;
                    _tiles[_py, _px] = Tile.Empty;
                    break;
                case Tile.Trap:
                    // Teleport back to start
                    _tiles[_py, _px] = Tile.Empty;
                    _px = 0; _py = 0;
                    break;
                case Tile.Teleport:
                    DoTeleport();
                    break;
                case Tile.Exit:
                    LevelComplete();
                    break;
            }

            UpdateHud();
            pnlGame.Invalidate();
        }

        private void DoTeleport()
        {
            var cur = new Point(_px, _py);
            foreach (var (a, b) in _teleports)
            {
                if (a == cur) { _px = b.X; _py = b.Y; return; }
                if (b == cur) { _px = a.X; _py = a.Y; return; }
            }
        }

        private void LevelComplete()
        {
            _timer.Stop();
            _isRunning = false;
            _levelComplete = true;

            if (_level + 1 >= TotalLevels)
                _allComplete = true;

            btnStart.Text = _allComplete
                ? "\u25B6 \u91CD\u65B0\u958B\u59CB"
                : $"\u25B6 \u7B2C {_level + 2} \u95DC";

            pnlGame.Invalidate();
        }

        // ════════════════════════════════════════
        //  HINT (BFS shortest path)
        // ════════════════════════════════════════
        private void ToggleHint()
        {
            _showHint = !_showHint;
            if (_showHint)
                _hintPath = FindPath(_px, _py, _exitX, _exitY);
            pnlGame.Invalidate();
        }

        private List<Point>? FindPath(int sx, int sy, int ex, int ey)
        {
            var prev = new Dictionary<Point, Point>();
            var queue = new Queue<Point>();
            var start = new Point(sx, sy);
            var end = new Point(ex, ey);
            queue.Enqueue(start);
            prev[start] = new Point(-1, -1);

            int[] ddx = [0, 1, 0, -1];
            int[] ddy = [-1, 0, 1, 0];
            Wall[] wallCheck = [Wall.Top, Wall.Right, Wall.Bottom, Wall.Left];

            while (queue.Count > 0)
            {
                var cur = queue.Dequeue();
                if (cur == end)
                {
                    // Reconstruct
                    var path = new List<Point>();
                    var p = end;
                    while (p.X >= 0)
                    {
                        path.Add(p);
                        p = prev[p];
                    }
                    path.Reverse();
                    return path;
                }

                for (int d = 0; d < 4; d++)
                {
                    if (_maze[cur.Y, cur.X].HasFlag(wallCheck[d])) continue;
                    var np = new Point(cur.X + ddx[d], cur.Y + ddy[d]);
                    if (np.X < 0 || np.X >= _cols || np.Y < 0 || np.Y >= _rows) continue;
                    if (prev.ContainsKey(np)) continue;
                    if (_tiles[np.Y, np.X] == Tile.Door) continue; // can't path through locked doors
                    prev[np] = cur;
                    queue.Enqueue(np);
                }
            }
            return null;
        }

        // ════════════════════════════════════════
        //  HUD
        // ════════════════════════════════════════
        private void UpdateHud()
        {
            var cfg = Levels[_level];
            lblLevel.Text = $"\u7B2C {_level + 1} \u95DC: {cfg.Theme}";
            int min = _elapsedSec / 60, sec = _elapsedSec % 60;
            lblTime.Text = $"\u23F1 {min:D2}:{sec:D2}";
            lblSteps.Text = $"\u6B65\u6578: {_steps}";
            string keyStr = "";
            if (cfg.Keys > 0)
                keyStr = $"\U0001F511 {_keysHeld}";
            lblKeys.Text = keyStr;
        }

        // ════════════════════════════════════════════
        //  PAINTING
        // ════════════════════════════════════════════
        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var cfg = Levels[_level];

            // ── Background ──
            g.Clear(Color.FromArgb(10, 8, 20));

            // ── Draw cells ──
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    int x = c * CellPx;
                    int y = r * CellPx;

                    // Fog of war
                    if (cfg.HasFog)
                    {
                        int dist = Math.Abs(c - _px) + Math.Abs(r - _py);
                        if (dist > cfg.FogRadius && !_visited[r, c])
                            continue; // don't draw at all
                        if (dist > cfg.FogRadius - 1 && !_visited[r, c])
                        {
                            // dim
                            using var dimBrush = new SolidBrush(Color.FromArgb(18, 14, 32));
                            g.FillRectangle(dimBrush, x, y, CellPx, CellPx);
                            continue;
                        }
                    }

                    // Cell floor
                    Color floor = _visited[r, c]
                        ? Color.FromArgb(24, 20, 44)
                        : Color.FromArgb(16, 13, 32);
                    using (var fb = new SolidBrush(floor))
                        g.FillRectangle(fb, x, y, CellPx, CellPx);

                    // Tile overlays
                    DrawTile(g, c, r, x, y);
                }
            }

            // ── Hint path ──
            if (_showHint && _hintPath != null)
            {
                using var hintPen = new Pen(Color.FromArgb(80, 100, 255, 100), 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
                for (int i = 0; i < _hintPath.Count - 1; i++)
                {
                    var a = _hintPath[i];
                    var b = _hintPath[i + 1];
                    g.DrawLine(hintPen,
                        a.X * CellPx + CellPx / 2, a.Y * CellPx + CellPx / 2,
                        b.X * CellPx + CellPx / 2, b.Y * CellPx + CellPx / 2);
                }
            }

            // ── Walls ──
            using var wallPen = new Pen(Color.FromArgb(100, 80, 160), WallThick);
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    int x = c * CellPx;
                    int y = r * CellPx;
                    var w = _maze[r, c];

                    // Fog check
                    if (cfg.HasFog)
                    {
                        int dist = Math.Abs(c - _px) + Math.Abs(r - _py);
                        if (dist > cfg.FogRadius && !_visited[r, c]) continue;
                    }

                    if (w.HasFlag(Wall.Top))
                        g.DrawLine(wallPen, x, y, x + CellPx, y);
                    if (w.HasFlag(Wall.Right))
                        g.DrawLine(wallPen, x + CellPx, y, x + CellPx, y + CellPx);
                    if (w.HasFlag(Wall.Bottom))
                        g.DrawLine(wallPen, x, y + CellPx, x + CellPx, y + CellPx);
                    if (w.HasFlag(Wall.Left))
                        g.DrawLine(wallPen, x, y, x, y + CellPx);
                }
            }

            // ── Player ──
            DrawPlayer(g);

            // ── Overlays ──
            DrawOverlays(g);
        }

        private void DrawTile(Graphics g, int c, int r, int x, int y)
        {
            int pad = 4;
            int sz = CellPx - pad * 2;

            switch (_tiles[r, c])
            {
                case Tile.Start:
                    using (var b = new SolidBrush(Color.FromArgb(40, 76, 175, 80)))
                        g.FillRectangle(b, x, y, CellPx, CellPx);
                    break;

                case Tile.Exit:
                    // Pulsing green glow
                    using (var b = new SolidBrush(Color.FromArgb(50, 76, 175, 80)))
                        g.FillRectangle(b, x, y, CellPx, CellPx);
                    using (var b = new SolidBrush(Color.FromArgb(76, 175, 80)))
                        g.FillEllipse(b, x + pad, y + pad, sz, sz);
                    using (var f = new Font("Consolas", 10F, FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("\u2605", f, Brushes.White, new RectangleF(x, y, CellPx, CellPx), sf);
                    break;

                case Tile.Key:
                    using (var b = new SolidBrush(Color.FromArgb(255, 215, 0)))
                        g.FillEllipse(b, x + pad + 2, y + pad + 2, sz - 4, sz - 4);
                    using (var f = new Font("Consolas", 9F, FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("\U0001F511", f, Brushes.White, new RectangleF(x, y, CellPx, CellPx), sf);
                    break;

                case Tile.Door:
                    using (var b = new SolidBrush(Color.FromArgb(139, 90, 43)))
                        g.FillRectangle(b, x + 2, y + 2, CellPx - 4, CellPx - 4);
                    using (var p = new Pen(Color.FromArgb(101, 67, 33), 2))
                        g.DrawRectangle(p, x + 2, y + 2, CellPx - 4, CellPx - 4);
                    using (var f = new Font("Consolas", 9F, FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("\U0001F512", f, Brushes.White, new RectangleF(x, y, CellPx, CellPx), sf);
                    break;

                case Tile.Trap:
                    var pts = new PointF[]
                    {
                        new(x + CellPx / 2f, y + pad),
                        new(x + CellPx - pad, y + CellPx - pad),
                        new(x + pad, y + CellPx - pad)
                    };
                    using (var b = new SolidBrush(Color.FromArgb(200, 50, 50)))
                        g.FillPolygon(b, pts);
                    break;

                case Tile.Teleport:
                    using (var b = new SolidBrush(Color.FromArgb(80, 130, 200, 255)))
                        g.FillEllipse(b, x + pad, y + pad, sz, sz);
                    using (var p = new Pen(Color.FromArgb(130, 200, 255), 1.5f))
                        g.DrawEllipse(p, x + pad, y + pad, sz, sz);
                    using (var f = new Font("Consolas", 8F, FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("\u26A1", f, Brushes.Cyan, new RectangleF(x, y, CellPx, CellPx), sf);
                    break;
            }
        }

        private void DrawPlayer(Graphics g)
        {
            int x = _px * CellPx;
            int y = _py * CellPx;
            int pad = 4;
            int sz = CellPx - pad * 2;

            // Glow
            using var glow = new SolidBrush(Color.FromArgb(40, 52, 152, 219));
            g.FillEllipse(glow, x + pad - 4, y + pad - 4, sz + 8, sz + 8);

            // Body
            using var body = new SolidBrush(Color.FromArgb(52, 152, 219));
            g.FillEllipse(body, x + pad, y + pad, sz, sz);

            // Shine
            using var shine = new SolidBrush(Color.FromArgb(80, 255, 255, 255));
            g.FillEllipse(shine, x + pad + 3, y + pad + 3, sz / 2, sz / 2);
        }

        private void DrawOverlays(Graphics g)
        {
            var canvasW = _cols * CellPx;
            var canvasH = _rows * CellPx;

            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            var area = new RectangleF(0, 0, canvasW, canvasH);

            if (_levelComplete && !_allComplete)
            {
                using var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
                g.FillRectangle(overlay, area);

                using var titleFont = new Font("Microsoft JhengHei UI", 26F, FontStyle.Bold);
                g.DrawString($"\u2705 \u7B2C {_level + 1} \u95DC\u904E\u95DC\uFF01", titleFont,
                    new SolidBrush(Color.FromArgb(76, 175, 80)),
                    new RectangleF(0, -40, canvasW, canvasH), sf);

                int min = _elapsedSec / 60, sec = _elapsedSec % 60;
                using var statFont = new Font("Microsoft JhengHei UI", 14F);
                g.DrawString($"\u6642\u9593: {min:D2}:{sec:D2}   \u6B65\u6578: {_steps}", statFont,
                    new SolidBrush(Color.FromArgb(255, 215, 0)),
                    new RectangleF(0, 10, canvasW, canvasH), sf);

                using var hintFont = new Font("Microsoft JhengHei UI", 12F);
                g.DrawString("\u6309 Space \u9032\u5165\u4E0B\u4E00\u95DC", hintFont, Brushes.Gray,
                    new RectangleF(0, 50, canvasW, canvasH), sf);
            }

            if (_allComplete)
            {
                using var overlay = new SolidBrush(Color.FromArgb(200, 0, 0, 0));
                g.FillRectangle(overlay, area);

                using var titleFont = new Font("Microsoft JhengHei UI", 30F, FontStyle.Bold);
                g.DrawString("\U0001F3C6 \u606D\u559C\u901A\u95DC\uFF01", titleFont,
                    new SolidBrush(Color.FromArgb(255, 215, 0)),
                    new RectangleF(0, -40, canvasW, canvasH), sf);

                using var subFont = new Font("Microsoft JhengHei UI", 16F);
                g.DrawString("\u4F60\u5DF2\u5B8C\u6210\u5168\u90E8 10 \u95DC\u8FF7\u5BAE\uFF01", subFont,
                    new SolidBrush(Color.FromArgb(186, 104, 200)),
                    new RectangleF(0, 10, canvasW, canvasH), sf);

                using var hintFont = new Font("Microsoft JhengHei UI", 12F);
                g.DrawString("\u6309 Space \u91CD\u65B0\u958B\u59CB", hintFont, Brushes.Gray,
                    new RectangleF(0, 50, canvasW, canvasH), sf);
            }
        }
    }
}
