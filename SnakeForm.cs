#nullable enable
namespace CarolKids
{
    public partial class SnakeForm : Form
    {
        // ── Constants ──
        private const int CellSize = 24;
        private const int GridCols = 30;
        private const int GridRows = 22;
        private const int InitialSpeed = 150;   // ms per tick
        private const int MinSpeed = 50;
        private const int SpeedStep = 8;         // ms faster per food eaten

        // ── Direction ──
        private enum Dir { Up, Down, Left, Right }

        // ── State ──
        private readonly LinkedList<Point> _snake = new();
        private Dir _direction = Dir.Right;
        private Dir _nextDirection = Dir.Right;
        private Point _food;
        private Point? _bonusFood;
        private int _bonusTicks;
        private int _score;
        private int _highScore;
        private int _level;
        private bool _isRunning;
        private bool _isPaused;
        private bool _isGameOver;
        private readonly System.Windows.Forms.Timer _timer = new();
        private readonly Random _rng = new();

        // ── Visual ──
        private readonly Color _bgColor = Color.FromArgb(12, 12, 20);
        private readonly Color _gridColor = Color.FromArgb(22, 22, 34);
        private readonly Color _snakeHead = Color.FromArgb(76, 175, 80);
        private readonly Color _snakeBody = Color.FromArgb(56, 142, 60);
        private readonly Color _snakeTail = Color.FromArgb(46, 125, 50);
        private readonly Color _foodColor = Color.FromArgb(244, 67, 54);
        private readonly Color _bonusColor = Color.FromArgb(255, 215, 0);
        private readonly Color _wallColor = Color.FromArgb(60, 60, 80);

        // ── Walls (obstacles at higher levels) ──
        private readonly HashSet<Point> _walls = [];

        public SnakeForm()
        {
            InitializeComponent();

            _timer.Tick += GameTick;
            this.KeyDown += SnakeForm_KeyDown;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosed(e);
        }

        // ── Start / Restart ──
        private void BtnStart_Click(object? sender, EventArgs e) => StartGame();

        private void StartGame()
        {
            _snake.Clear();
            _walls.Clear();
            _direction = Dir.Right;
            _nextDirection = Dir.Right;
            _score = 0;
            _level = 1;
            _isPaused = false;
            _isGameOver = false;
            _bonusFood = null;
            _bonusTicks = 0;

            // Initial snake: 4 segments in center
            int startX = GridCols / 2 - 2;
            int startY = GridRows / 2;
            for (int i = 0; i < 4; i++)
                _snake.AddFirst(new Point(startX + i, startY));

            SpawnFood();
            UpdateLabels();

            _timer.Interval = InitialSpeed;
            _timer.Start();
            _isRunning = true;

            btnStart.Text = "\u21BB \u91CD\u65B0\u958B\u59CB";
            btnPause.Enabled = true;
            btnPause.Text = "\u23F8 \u66AB\u505C";

            pnlGame.Focus();
            pnlGame.Invalidate();
        }

        // ── Pause ──
        private void BtnPause_Click(object? sender, EventArgs e) => TogglePause();

        private void TogglePause()
        {
            if (!_isRunning || _isGameOver) return;
            _isPaused = !_isPaused;
            if (_isPaused)
            {
                _timer.Stop();
                btnPause.Text = "\u25B6 \u7E7C\u7E8C";
            }
            else
            {
                _timer.Start();
                btnPause.Text = "\u23F8 \u66AB\u505C";
            }
            pnlGame.Invalidate();
        }

        // ── Keyboard ──
        private void SnakeForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up or Keys.W:
                    if (_direction != Dir.Down) _nextDirection = Dir.Up;
                    break;
                case Keys.Down or Keys.S:
                    if (_direction != Dir.Up) _nextDirection = Dir.Down;
                    break;
                case Keys.Left or Keys.A:
                    if (_direction != Dir.Right) _nextDirection = Dir.Left;
                    break;
                case Keys.Right or Keys.D:
                    if (_direction != Dir.Left) _nextDirection = Dir.Right;
                    break;
                case Keys.Space:
                    if (_isGameOver) StartGame();
                    else TogglePause();
                    break;
                case Keys.R:
                    StartGame();
                    break;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // ── Game loop ──
        private void GameTick(object? sender, EventArgs e)
        {
            if (_isPaused || _isGameOver) return;

            _direction = _nextDirection;

            // Calculate new head
            var head = _snake.First!.Value;
            var newHead = _direction switch
            {
                Dir.Up => new Point(head.X, head.Y - 1),
                Dir.Down => new Point(head.X, head.Y + 1),
                Dir.Left => new Point(head.X - 1, head.Y),
                Dir.Right => new Point(head.X + 1, head.Y),
                _ => head
            };

            // Wall wrap or collision check
            if (newHead.X < 0 || newHead.X >= GridCols ||
                newHead.Y < 0 || newHead.Y >= GridRows)
            {
                GameOver();
                return;
            }

            // Self collision
            if (_snake.Contains(newHead))
            {
                GameOver();
                return;
            }

            // Obstacle collision
            if (_walls.Contains(newHead))
            {
                GameOver();
                return;
            }

            _snake.AddFirst(newHead);

            // Check food
            bool ate = false;
            if (newHead == _food)
            {
                _score += 10;
                ate = true;
                SpawnFood();

                // Speed up
                int newInterval = InitialSpeed - (_score / 10) * SpeedStep;
                if (newInterval < MinSpeed) newInterval = MinSpeed;
                _timer.Interval = newInterval;

                // Level up every 50 points
                int newLevel = _score / 50 + 1;
                if (newLevel > _level)
                {
                    _level = newLevel;
                    AddWalls();
                }

                // Random bonus food chance
                if (_bonusFood == null && _rng.Next(100) < 30)
                    SpawnBonusFood();
            }
            else if (_bonusFood.HasValue && newHead == _bonusFood.Value)
            {
                _score += 30;
                ate = true;
                _bonusFood = null;
                _bonusTicks = 0;
            }

            if (!ate)
                _snake.RemoveLast();

            // Bonus food timeout
            if (_bonusFood.HasValue)
            {
                _bonusTicks++;
                if (_bonusTicks > 40)
                {
                    _bonusFood = null;
                    _bonusTicks = 0;
                }
            }

            UpdateLabels();
            pnlGame.Invalidate();
        }

        // ── Game over ──
        private void GameOver()
        {
            _timer.Stop();
            _isGameOver = true;
            _isRunning = false;
            if (_score > _highScore) _highScore = _score;
            btnPause.Enabled = false;
            btnStart.Text = "\u25B6 \u518D\u73A9\u4E00\u6B21";
            UpdateLabels();
            pnlGame.Invalidate();
        }

        // ── Spawn food at random empty cell ──
        private void SpawnFood()
        {
            var occupied = new HashSet<Point>(_snake);
            foreach (var w in _walls) occupied.Add(w);
            if (_bonusFood.HasValue) occupied.Add(_bonusFood.Value);

            var candidates = new List<Point>();
            for (int x = 0; x < GridCols; x++)
                for (int y = 0; y < GridRows; y++)
                {
                    var p = new Point(x, y);
                    if (!occupied.Contains(p)) candidates.Add(p);
                }

            if (candidates.Count > 0)
                _food = candidates[_rng.Next(candidates.Count)];
        }

        private void SpawnBonusFood()
        {
            var occupied = new HashSet<Point>(_snake) { _food };
            foreach (var w in _walls) occupied.Add(w);

            var candidates = new List<Point>();
            for (int x = 0; x < GridCols; x++)
                for (int y = 0; y < GridRows; y++)
                {
                    var p = new Point(x, y);
                    if (!occupied.Contains(p)) candidates.Add(p);
                }

            if (candidates.Count > 0)
            {
                _bonusFood = candidates[_rng.Next(candidates.Count)];
                _bonusTicks = 0;
            }
        }

        // ── Add walls at level up ──
        private void AddWalls()
        {
            var occupied = new HashSet<Point>(_snake) { _food };
            if (_bonusFood.HasValue) occupied.Add(_bonusFood.Value);

            // Add a few random wall segments
            int count = Math.Min(_level - 1, 6) * 3;
            for (int i = 0; i < count; i++)
            {
                for (int attempt = 0; attempt < 50; attempt++)
                {
                    var p = new Point(_rng.Next(2, GridCols - 2), _rng.Next(2, GridRows - 2));
                    if (!occupied.Contains(p) && !_walls.Contains(p))
                    {
                        _walls.Add(p);
                        break;
                    }
                }
            }
        }

        // ── Update UI labels ──
        private void UpdateLabels()
        {
            lblScore.Text = $"\u5206\u6578: {_score}";
            lblHighScore.Text = $"\u6700\u9AD8: {_highScore}";
            int speedLevel = (_score / 10) + 1;
            lblSpeed.Text = $"\u901F\u5EA6: {speedLevel}  \u7B49\u7D1A: {_level}";
        }

        // ── Painting ──
        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Grid
            using var gridPen = new Pen(_gridColor, 1);
            for (int x = 0; x <= GridCols; x++)
                g.DrawLine(gridPen, x * CellSize, 0, x * CellSize, GridRows * CellSize);
            for (int y = 0; y <= GridRows; y++)
                g.DrawLine(gridPen, 0, y * CellSize, GridCols * CellSize, y * CellSize);

            // Walls
            using var wallBrush = new SolidBrush(_wallColor);
            foreach (var w in _walls)
            {
                g.FillRectangle(wallBrush, w.X * CellSize + 1, w.Y * CellSize + 1,
                    CellSize - 2, CellSize - 2);
                // X pattern on wall
                using var wp = new Pen(Color.FromArgb(90, 90, 110), 1.5f);
                g.DrawLine(wp, w.X * CellSize + 3, w.Y * CellSize + 3,
                    (w.X + 1) * CellSize - 3, (w.Y + 1) * CellSize - 3);
                g.DrawLine(wp, (w.X + 1) * CellSize - 3, w.Y * CellSize + 3,
                    w.X * CellSize + 3, (w.Y + 1) * CellSize - 3);
            }

            // Food — pulsing red circle
            DrawFood(g, _food, _foodColor, "\U0001F34E");

            // Bonus food — golden star (blinking)
            if (_bonusFood.HasValue && (_bonusTicks % 4 < 3))
                DrawFood(g, _bonusFood.Value, _bonusColor, "\u2B50");

            // Snake
            if (_snake.Count > 0)
            {
                int idx = 0;
                int total = _snake.Count;
                foreach (var seg in _snake)
                {
                    Color c;
                    if (idx == 0)
                        c = _snakeHead;
                    else if (idx == total - 1)
                        c = _snakeTail;
                    else
                    {
                        // Gradient from head to tail
                        float t = (float)idx / total;
                        c = Color.FromArgb(
                            (int)(_snakeHead.R + (_snakeTail.R - _snakeHead.R) * t),
                            (int)(_snakeHead.G + (_snakeTail.G - _snakeHead.G) * t),
                            (int)(_snakeHead.B + (_snakeTail.B - _snakeHead.B) * t));
                    }

                    int pad = idx == 0 ? 1 : 2;
                    int sz = CellSize - pad * 2;
                    using var brush = new SolidBrush(c);
                    g.FillRoundedRect(brush, seg.X * CellSize + pad, seg.Y * CellSize + pad, sz, sz, 6);

                    // Eyes on head
                    if (idx == 0)
                        DrawEyes(g, seg);

                    idx++;
                }
            }

            // Pause overlay
            if (_isPaused && !_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
                g.FillRectangle(overlay, 0, 0, GridCols * CellSize, GridRows * CellSize);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var font = new Font("Microsoft JhengHei UI", 28F, FontStyle.Bold);
                g.DrawString("\u23F8 \u5DF2\u66AB\u505C", font, Brushes.White,
                    new RectangleF(0, 0, GridCols * CellSize, GridRows * CellSize), sf);
                using var subFont = new Font("Microsoft JhengHei UI", 13F);
                g.DrawString("\u6309 Space \u7E7C\u7E8C", subFont, Brushes.Gray,
                    new RectangleF(0, 50, GridCols * CellSize, GridRows * CellSize), sf);
            }

            // Game Over overlay
            if (_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
                g.FillRectangle(overlay, 0, 0, GridCols * CellSize, GridRows * CellSize);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                using var font = new Font("Microsoft JhengHei UI", 30F, FontStyle.Bold);
                g.DrawString("\U0001F480 \u904A\u6232\u7D50\u675F", font,
                    new SolidBrush(Color.FromArgb(244, 67, 54)),
                    new RectangleF(0, -40, GridCols * CellSize, GridRows * CellSize), sf);

                using var scoreFont = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold);
                g.DrawString($"\u5F97\u5206: {_score}", scoreFont,
                    new SolidBrush(Color.FromArgb(255, 215, 0)),
                    new RectangleF(0, 20, GridCols * CellSize, GridRows * CellSize), sf);

                using var hintFont = new Font("Microsoft JhengHei UI", 13F);
                g.DrawString("\u6309 Space \u6216 R \u91CD\u65B0\u958B\u59CB", hintFont, Brushes.Gray,
                    new RectangleF(0, 70, GridCols * CellSize, GridRows * CellSize), sf);
            }

            // Not started
            if (!_isRunning && !_isGameOver && _snake.Count == 0)
            {
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Bold);
                g.DrawString("\U0001F40D \u8CEA\u5403\u86C7", font,
                    new SolidBrush(Color.FromArgb(76, 175, 80)),
                    new RectangleF(0, -30, GridCols * CellSize, GridRows * CellSize), sf);
                using var subFont = new Font("Microsoft JhengHei UI", 14F);
                g.DrawString("\u9EDE\u64CA\u300C\u958B\u59CB\u904A\u6232\u300D\u6216\u6309 Space", subFont,
                    Brushes.Gray,
                    new RectangleF(0, 20, GridCols * CellSize, GridRows * CellSize), sf);
            }
        }

        // ── Draw food icon ──
        private void DrawFood(Graphics g, Point cell, Color color, string emoji)
        {
            int cx = cell.X * CellSize + CellSize / 2;
            int cy = cell.Y * CellSize + CellSize / 2;
            int r = CellSize / 2 - 2;

            // Glow
            using var glow = new SolidBrush(Color.FromArgb(40, color));
            g.FillEllipse(glow, cx - r - 3, cy - r - 3, (r + 3) * 2, (r + 3) * 2);

            // Circle
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);

            // Shine
            using var shine = new SolidBrush(Color.FromArgb(80, 255, 255, 255));
            g.FillEllipse(shine, cx - r + 2, cy - r + 2, r - 2, r - 2);
        }

        // ── Draw snake eyes on head ──
        private void DrawEyes(Graphics g, Point head)
        {
            int cx = head.X * CellSize;
            int cy = head.Y * CellSize;
            int es = 5; // eye size

            int ex1, ey1, ex2, ey2;
            switch (_direction)
            {
                case Dir.Up:
                    ex1 = cx + 5; ey1 = cy + 4;
                    ex2 = cx + CellSize - 5 - es; ey2 = cy + 4;
                    break;
                case Dir.Down:
                    ex1 = cx + 5; ey1 = cy + CellSize - 4 - es;
                    ex2 = cx + CellSize - 5 - es; ey2 = cy + CellSize - 4 - es;
                    break;
                case Dir.Left:
                    ex1 = cx + 4; ey1 = cy + 5;
                    ex2 = cx + 4; ey2 = cy + CellSize - 5 - es;
                    break;
                default: // Right
                    ex1 = cx + CellSize - 4 - es; ey1 = cy + 5;
                    ex2 = cx + CellSize - 4 - es; ey2 = cy + CellSize - 5 - es;
                    break;
            }

            g.FillEllipse(Brushes.White, ex1, ey1, es, es);
            g.FillEllipse(Brushes.White, ex2, ey2, es, es);
            int ps = 3; // pupil
            g.FillEllipse(Brushes.Black, ex1 + 1, ey1 + 1, ps, ps);
            g.FillEllipse(Brushes.Black, ex2 + 1, ey2 + 1, ps, ps);
        }
    }

    // ── Extension: rounded rectangle ──
    internal static class GraphicsExtensions
    {
        public static void FillRoundedRect(this Graphics g, Brush brush,
            int x, int y, int w, int h, int r)
        {
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            if (r < 1)
            {
                path.AddRectangle(new Rectangle(x, y, w, h));
            }
            else
            {
                r = Math.Min(r, Math.Min(w, h) / 2);
                path.AddArc(x, y, r * 2, r * 2, 180, 90);
                path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
                path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
                path.CloseAllFigures();
            }
            g.FillPath(brush, path);
        }
    }
}
