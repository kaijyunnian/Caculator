#nullable enable
namespace CarolKids
{
    public partial class ParkourForm : Form
    {
        // ── Constants ──
        private const int CanvasW = 800;
        private const int CanvasH = 400;
        private const int GroundY = 330;             // ground line Y
        private const int PlayerX = 120;              // fixed horizontal position
        private const int PlayerW = 36;
        private const int PlayerH = 56;
        private const int SlideH = 28;               // crouched height
        private const float Gravity = 0.65f;
        private const float JumpStrength = -13.0f;
        private const float DoubleJumpStrength = -11.0f;
        private const int TickMs = 16;               // ~60 fps

        // ── Obstacle types ──
        private enum ObsType { Crate, Spike, Bird, DoubleStack, LongSpike }

        private class Obstacle
        {
            public float X;
            public float Y;
            public int W;
            public int H;
            public ObsType Type;
            public bool Scored;
        }

        // ── Collectible (coin) ──
        private class Coin
        {
            public float X;
            public float Y;
            public bool Collected;
        }

        // ── Particle (on death / coin collect) ──
        private class Particle
        {
            public float X, Y, Vx, Vy;
            public int Life;
            public Color Color;
        }

        // ── Background layer for parallax ──
        private class BgLayer
        {
            public float Offset;
            public float Speed;
            public Color Color;
            public int[] Heights;
            public BgLayer(float speed, Color color, int count, int minH, int maxH, Random rng)
            {
                Speed = speed;
                Color = color;
                Heights = new int[count];
                for (int i = 0; i < count; i++)
                    Heights[i] = rng.Next(minH, maxH);
            }
        }

        // ── Player state ──
        private float _playerY;
        private float _playerVy;
        private bool _isJumping;
        private bool _canDoubleJump;
        private bool _isSliding;
        private int _slideTicks;
        private int _animFrame;
        private bool _isInvincible;
        private int _invincibleTicks;

        // ── Game state ──
        private readonly List<Obstacle> _obstacles = [];
        private readonly List<Coin> _coins = [];
        private readonly List<Particle> _particles = [];
        private float _gameSpeed;
        private float _baseSpeed;
        private int _score;
        private int _highScore;
        private int _distance;
        private int _combo;
        private int _maxCombo;
        private bool _isRunning;
        private bool _isPaused;
        private bool _isGameOver;
        private int _tickCount;
        private int _nextObsTick;
        private int _nextCoinTick;
        private readonly System.Windows.Forms.Timer _timer = new();
        private readonly Random _rng = new();

        // ── Background ──
        private readonly BgLayer[] _bgLayers;
        private float _groundOffset;
        private readonly float[] _starX;
        private readonly float[] _starY;

        // ── Keys held ──
        private bool _keyUp;
        private bool _keyDown;

        public ParkourForm()
        {
            // Init background layers before InitializeComponent
            _bgLayers =
            [
                new BgLayer(0.3f, Color.FromArgb(25, 25, 50), 12, 60, 160, _rng),   // far buildings
                new BgLayer(0.7f, Color.FromArgb(35, 35, 60), 16, 40, 120, _rng),   // mid buildings
                new BgLayer(1.2f, Color.FromArgb(50, 45, 70), 20, 20, 80, _rng),    // near buildings
            ];
            _starX = new float[50];
            _starY = new float[50];
            for (int i = 0; i < 50; i++)
            {
                _starX[i] = _rng.Next(0, CanvasW);
                _starY[i] = _rng.Next(0, GroundY - 40);
            }

            InitializeComponent();

            _timer.Interval = TickMs;
            _timer.Tick += GameTick;
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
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
            _obstacles.Clear();
            _coins.Clear();
            _particles.Clear();
            _playerY = GroundY - PlayerH;
            _playerVy = 0;
            _isJumping = false;
            _canDoubleJump = false;
            _isSliding = false;
            _slideTicks = 0;
            _animFrame = 0;
            _isInvincible = false;
            _invincibleTicks = 0;
            _gameSpeed = 4.5f;
            _baseSpeed = 4.5f;
            _score = 0;
            _distance = 0;
            _combo = 0;
            _maxCombo = 0;
            _isPaused = false;
            _isGameOver = false;
            _tickCount = 0;
            _nextObsTick = 60;
            _nextCoinTick = 90;
            _groundOffset = 0;

            _timer.Start();
            _isRunning = true;

            btnStart.Text = "\u21BB \u91CD\u4F86";
            btnPause.Enabled = true;
            btnPause.Text = "\u23F8 \u66AB\u505C";

            UpdateLabels();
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

        // ── Input ──
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up or Keys.W or Keys.Space:
                    _keyUp = true;
                    if (_isGameOver) { StartGame(); return; }
                    if (!_isRunning) { StartGame(); return; }
                    break;
                case Keys.Down or Keys.S:
                    _keyDown = true;
                    break;
                case Keys.P:
                    TogglePause();
                    break;
                case Keys.R:
                    StartGame();
                    break;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up or Keys.W or Keys.Space:
                    _keyUp = false;
                    break;
                case Keys.Down or Keys.S:
                    _keyDown = false;
                    break;
            }
        }

        // ── Game loop (~60fps) ──
        private void GameTick(object? sender, EventArgs e)
        {
            if (_isPaused || _isGameOver) return;
            _tickCount++;
            _animFrame++;

            // Gradually increase speed
            _gameSpeed = _baseSpeed + _distance / 500f;
            if (_gameSpeed > 14f) _gameSpeed = 14f;

            // ── Player physics ──
            HandleJump();
            HandleSlide();
            HandleGravity();

            // Invincibility countdown
            if (_isInvincible)
            {
                _invincibleTicks--;
                if (_invincibleTicks <= 0) _isInvincible = false;
            }

            // ── Spawn obstacles ──
            if (_tickCount >= _nextObsTick)
            {
                SpawnObstacle();
                int gap = _rng.Next(55, 100);
                gap = (int)(gap / (_gameSpeed / 4.5f));
                if (gap < 30) gap = 30;
                _nextObsTick = _tickCount + gap;
            }

            // ── Spawn coins ──
            if (_tickCount >= _nextCoinTick)
            {
                SpawnCoin();
                _nextCoinTick = _tickCount + _rng.Next(40, 80);
            }

            // ── Move obstacles ──
            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                var o = _obstacles[i];
                o.X -= _gameSpeed;

                // Score if passed
                if (!o.Scored && o.X + o.W < PlayerX)
                {
                    o.Scored = true;
                    _score += 5;
                    _combo++;
                    if (_combo > _maxCombo) _maxCombo = _combo;
                }

                // Remove off screen
                if (o.X + o.W < -50)
                    _obstacles.RemoveAt(i);
            }

            // ── Move coins ──
            for (int i = _coins.Count - 1; i >= 0; i--)
            {
                var c = _coins[i];
                c.X -= _gameSpeed;
                if (c.X < -30) _coins.RemoveAt(i);
            }

            // ── Particles ──
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.X += p.Vx;
                p.Y += p.Vy;
                p.Vy += 0.3f;
                p.Life--;
                if (p.Life <= 0) _particles.RemoveAt(i);
            }

            // ── Collision detection ──
            CheckCollisions();

            // ── Distance ──
            _distance += (int)(_gameSpeed * 0.5f);

            // ── Background scroll ──
            _groundOffset += _gameSpeed;
            if (_groundOffset >= 40) _groundOffset -= 40;

            foreach (var layer in _bgLayers)
            {
                layer.Offset += _gameSpeed * layer.Speed;
                float layerTotalW = layer.Heights.Length * 60f;
                if (layer.Offset >= layerTotalW) layer.Offset -= layerTotalW;
            }

            UpdateLabels();
            pnlGame.Invalidate();
        }

        // ── Jump logic ──
        private void HandleJump()
        {
            if (!_keyUp) return;
            if (!_isJumping && !_isSliding)
            {
                _playerVy = JumpStrength;
                _isJumping = true;
                _canDoubleJump = true;
                _keyUp = false; // consume
            }
            else if (_isJumping && _canDoubleJump)
            {
                _playerVy = DoubleJumpStrength;
                _canDoubleJump = false;
                _keyUp = false;
                // Double jump particles
                SpawnParticles(_playerY + PlayerH, Color.FromArgb(130, 200, 255), 6);
            }
        }

        // ── Slide logic ──
        private void HandleSlide()
        {
            if (_keyDown && !_isJumping && !_isSliding)
            {
                _isSliding = true;
                _slideTicks = 0;
            }
            if (_isSliding)
            {
                _slideTicks++;
                if (_slideTicks > 30 || (!_keyDown && _slideTicks > 8))
                    _isSliding = false;
            }
        }

        // ── Gravity ──
        private void HandleGravity()
        {
            _playerVy += Gravity;
            _playerY += _playerVy;

            float ground = GroundY - (_isSliding ? SlideH : PlayerH);
            if (_playerY >= ground)
            {
                _playerY = ground;
                _playerVy = 0;
                _isJumping = false;
                _canDoubleJump = false;
            }
        }

        // ── Collision ──
        private void CheckCollisions()
        {
            int ph = _isSliding ? SlideH : PlayerH;
            var playerRect = new RectangleF(PlayerX + 4, _playerY + 4, PlayerW - 8, ph - 8);

            // Obstacles
            if (!_isInvincible)
            {
                foreach (var o in _obstacles)
                {
                    var obsRect = new RectangleF(o.X + 2, o.Y + 2, o.W - 4, o.H - 4);
                    if (playerRect.IntersectsWith(obsRect))
                    {
                        GameOver();
                        return;
                    }
                }
            }

            // Coins
            foreach (var c in _coins)
            {
                if (c.Collected) continue;
                var coinRect = new RectangleF(c.X, c.Y, 20, 20);
                if (playerRect.IntersectsWith(coinRect))
                {
                    c.Collected = true;
                    _score += 15;
                    _combo++;
                    if (_combo > _maxCombo) _maxCombo = _combo;
                    SpawnParticles(c.Y + 10, Color.FromArgb(255, 215, 0), 8);
                }
            }
        }

        // ── Spawn obstacle ──
        private void SpawnObstacle()
        {
            var types = Enum.GetValues<ObsType>();
            var type = types[_rng.Next(types.Length)];

            // At low speed, avoid hard obstacles
            if (_gameSpeed < 6f)
                type = _rng.Next(2) == 0 ? ObsType.Crate : ObsType.Spike;

            int w, h;
            float y;
            switch (type)
            {
                case ObsType.Crate:
                    w = 36; h = 36; y = GroundY - h; break;
                case ObsType.Spike:
                    w = 28; h = 28; y = GroundY - h; break;
                case ObsType.Bird:
                    w = 40; h = 24;
                    y = GroundY - (_rng.Next(2) == 0 ? 70 : 100);
                    break;
                case ObsType.DoubleStack:
                    w = 36; h = 72; y = GroundY - h; break;
                case ObsType.LongSpike:
                    w = 60; h = 24; y = GroundY - h; break;
                default:
                    w = 36; h = 36; y = GroundY - h; break;
            }

            _obstacles.Add(new Obstacle
            {
                X = CanvasW + _rng.Next(0, 80),
                Y = y,
                W = w,
                H = h,
                Type = type
            });
        }

        // ── Spawn coin ──
        private void SpawnCoin()
        {
            float y = GroundY - _rng.Next(40, 140);
            _coins.Add(new Coin
            {
                X = CanvasW + _rng.Next(20, 100),
                Y = y
            });
        }

        // ── Particles ──
        private void SpawnParticles(float y, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                _particles.Add(new Particle
                {
                    X = PlayerX + PlayerW / 2,
                    Y = y,
                    Vx = (float)(_rng.NextDouble() * 6 - 3),
                    Vy = (float)(_rng.NextDouble() * -5 - 1),
                    Life = _rng.Next(15, 30),
                    Color = color
                });
            }
        }

        // ── Game Over ──
        private void GameOver()
        {
            _timer.Stop();
            _isGameOver = true;
            _isRunning = false;
            if (_score > _highScore) _highScore = _score;
            _combo = 0;
            btnPause.Enabled = false;
            btnStart.Text = "\u25B6 \u518D\u73A9\u4E00\u6B21";

            // Death particles
            for (int i = 0; i < 20; i++)
            {
                _particles.Add(new Particle
                {
                    X = PlayerX + PlayerW / 2,
                    Y = _playerY + PlayerH / 2,
                    Vx = (float)(_rng.NextDouble() * 10 - 5),
                    Vy = (float)(_rng.NextDouble() * -8 - 2),
                    Life = _rng.Next(20, 45),
                    Color = Color.FromArgb(244, 67, 54)
                });
            }

            UpdateLabels();
            pnlGame.Invalidate();
        }

        // ── Labels ──
        private void UpdateLabels()
        {
            lblScore.Text = $"\u5206\u6578: {_score}";
            lblHighScore.Text = $"\u6700\u9AD8: {_highScore}";
            lblDistance.Text = $"\u8DDD\u96E2: {_distance} m";
            lblCombo.Text = _combo > 1 ? $"\u00D7{_combo} COMBO!" : "";
        }

        // ══════════════════════════════════════════════
        //  PAINTING
        // ══════════════════════════════════════════════

        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawSky(g);
            DrawStars(g);
            DrawParallaxBuildings(g);
            DrawGround(g);
            DrawObstacles(g);
            DrawCoins(g);
            DrawPlayer(g);
            DrawParticles(g);
            DrawOverlays(g);
        }

        // ── Sky gradient ──
        private void DrawSky(Graphics g)
        {
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Point(0, 0), new Point(0, GroundY),
                Color.FromArgb(8, 8, 30),
                Color.FromArgb(20, 15, 50));
            g.FillRectangle(brush, 0, 0, CanvasW, GroundY);
        }

        // ── Stars ──
        private void DrawStars(Graphics g)
        {
            using var brush = new SolidBrush(Color.FromArgb(100, 255, 255, 255));
            for (int i = 0; i < _starX.Length; i++)
            {
                int sz = (i % 3 == 0) ? 2 : 1;
                g.FillRectangle(brush, _starX[i], _starY[i], sz, sz);
            }
        }

        // ── Parallax city buildings ──
        private void DrawParallaxBuildings(Graphics g)
        {
            foreach (var layer in _bgLayers)
            {
                using var brush = new SolidBrush(layer.Color);
                float bw = 60;
                int count = layer.Heights.Length;
                float totalW = count * bw;

                for (int i = 0; i < count + 2; i++)
                {
                    float x = i * bw - (layer.Offset % totalW);
                    if (x > CanvasW + bw) continue;
                    if (x + bw < -bw) continue;
                    int idx = (int)(((i % count) + count) % count);
                    int h = layer.Heights[idx];
                    g.FillRectangle(brush, x, GroundY - h, bw - 4, h);

                    // Windows
                    using var winBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 180));
                    for (int wy = GroundY - h + 6; wy < GroundY - 8; wy += 14)
                        for (float wx = x + 6; wx < x + bw - 10; wx += 12)
                            g.FillRectangle(winBrush, wx, wy, 5, 7);
                }
            }
        }

        // ── Ground ──
        private void DrawGround(Graphics g)
        {
            // Ground fill
            using var groundBrush = new SolidBrush(Color.FromArgb(40, 40, 60));
            g.FillRectangle(groundBrush, 0, GroundY, CanvasW, CanvasH - GroundY);

            // Ground line
            using var linePen = new Pen(Color.FromArgb(80, 80, 110), 2);
            g.DrawLine(linePen, 0, GroundY, CanvasW, GroundY);

            // Moving dashes
            using var dashPen = new Pen(Color.FromArgb(60, 60, 85), 1);
            for (float x = -_groundOffset; x < CanvasW; x += 40)
                g.DrawLine(dashPen, x, GroundY + 10, x + 20, GroundY + 10);
        }

        // ── Obstacles ──
        private void DrawObstacles(Graphics g)
        {
            foreach (var o in _obstacles)
            {
                switch (o.Type)
                {
                    case ObsType.Crate:
                        DrawCrate(g, o);
                        break;
                    case ObsType.Spike:
                        DrawSpike(g, o);
                        break;
                    case ObsType.Bird:
                        DrawBird(g, o);
                        break;
                    case ObsType.DoubleStack:
                        DrawDoubleStack(g, o);
                        break;
                    case ObsType.LongSpike:
                        DrawLongSpike(g, o);
                        break;
                }
            }
        }

        private static void DrawCrate(Graphics g, Obstacle o)
        {
            using var brush = new SolidBrush(Color.FromArgb(139, 90, 43));
            g.FillRectangle(brush, o.X, o.Y, o.W, o.H);
            using var pen = new Pen(Color.FromArgb(101, 67, 33), 2);
            g.DrawRectangle(pen, o.X, o.Y, o.W, o.H);
            // Cross
            g.DrawLine(pen, o.X, o.Y, o.X + o.W, o.Y + o.H);
            g.DrawLine(pen, o.X + o.W, o.Y, o.X, o.Y + o.H);
        }

        private static void DrawSpike(Graphics g, Obstacle o)
        {
            var pts = new PointF[]
            {
                new(o.X + o.W / 2f, o.Y),
                new(o.X + o.W, o.Y + o.H),
                new(o.X, o.Y + o.H)
            };
            using var brush = new SolidBrush(Color.FromArgb(200, 50, 50));
            g.FillPolygon(brush, pts);
            using var pen = new Pen(Color.FromArgb(160, 30, 30), 1.5f);
            g.DrawPolygon(pen, pts);
        }

        private void DrawBird(Graphics g, Obstacle o)
        {
            // Body
            using var brush = new SolidBrush(Color.FromArgb(100, 100, 180));
            g.FillEllipse(brush, o.X + 4, o.Y + 4, o.W - 8, o.H - 8);
            // Wings (flap animation)
            float wingY = (_animFrame / 6 % 2 == 0) ? -6 : 4;
            using var wingPen = new Pen(Color.FromArgb(120, 120, 200), 2.5f);
            g.DrawLine(wingPen, o.X + o.W / 2, o.Y + o.H / 2,
                o.X - 6, o.Y + wingY);
            g.DrawLine(wingPen, o.X + o.W / 2, o.Y + o.H / 2,
                o.X + o.W + 6, o.Y + wingY);
            // Eye
            g.FillEllipse(Brushes.White, o.X + o.W - 14, o.Y + 5, 7, 7);
            g.FillEllipse(Brushes.Black, o.X + o.W - 12, o.Y + 6, 4, 4);
        }

        private static void DrawDoubleStack(Graphics g, Obstacle o)
        {
            using var brush1 = new SolidBrush(Color.FromArgb(139, 90, 43));
            using var brush2 = new SolidBrush(Color.FromArgb(120, 75, 35));
            using var pen = new Pen(Color.FromArgb(101, 67, 33), 2);
            int half = o.H / 2;
            g.FillRectangle(brush1, o.X, o.Y + half, o.W, half);
            g.DrawRectangle(pen, o.X, o.Y + half, o.W, half);
            g.FillRectangle(brush2, o.X + 2, o.Y, o.W - 4, half);
            g.DrawRectangle(pen, o.X + 2, o.Y, o.W - 4, half);
        }

        private static void DrawLongSpike(Graphics g, Obstacle o)
        {
            int spikes = 3;
            float sw = o.W / (float)spikes;
            using var brush = new SolidBrush(Color.FromArgb(200, 50, 50));
            using var pen = new Pen(Color.FromArgb(160, 30, 30), 1.5f);
            for (int i = 0; i < spikes; i++)
            {
                var pts = new PointF[]
                {
                    new(o.X + i * sw + sw / 2f, o.Y),
                    new(o.X + (i + 1) * sw, o.Y + o.H),
                    new(o.X + i * sw, o.Y + o.H)
                };
                g.FillPolygon(brush, pts);
                g.DrawPolygon(pen, pts);
            }
        }

        // ── Coins ──
        private void DrawCoins(Graphics g)
        {
            foreach (var c in _coins)
            {
                if (c.Collected) continue;
                // Glow
                using var glow = new SolidBrush(Color.FromArgb(30, 255, 215, 0));
                g.FillEllipse(glow, c.X - 4, c.Y - 4, 28, 28);
                // Coin
                using var brush = new SolidBrush(Color.FromArgb(255, 215, 0));
                g.FillEllipse(brush, c.X, c.Y, 20, 20);
                // Shine
                using var shine = new SolidBrush(Color.FromArgb(80, 255, 255, 255));
                g.FillEllipse(shine, c.X + 3, c.Y + 3, 8, 8);
                // $ symbol
                using var font = new Font("Consolas", 9F, FontStyle.Bold);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("$", font, Brushes.DarkGoldenrod, new RectangleF(c.X, c.Y, 20, 20), sf);
            }
        }

        // ── Player ──
        private void DrawPlayer(Graphics g)
        {
            // Flash if invincible
            if (_isInvincible && _invincibleTicks / 3 % 2 == 0) return;

            int ph = _isSliding ? SlideH : PlayerH;
            float py = _isSliding ? GroundY - SlideH : _playerY;

            // Shadow
            using var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0));
            g.FillEllipse(shadowBrush, PlayerX - 2, GroundY - 4, PlayerW + 4, 8);

            // Body
            Color bodyColor = Color.FromArgb(52, 152, 219);
            if (_isSliding) bodyColor = Color.FromArgb(41, 128, 185);

            using var bodyBrush = new SolidBrush(bodyColor);
            g.FillRoundedRect(bodyBrush, PlayerX, (int)py, PlayerW, ph, 8);

            // Head
            if (!_isSliding)
            {
                using var headBrush = new SolidBrush(Color.FromArgb(236, 204, 160));
                g.FillEllipse(headBrush, PlayerX + 6, py - 2, 24, 24);

                // Eyes
                g.FillEllipse(Brushes.White, PlayerX + 20, py + 4, 8, 7);
                g.FillEllipse(Brushes.Black, PlayerX + 23, py + 5, 4, 4);

                // Hair
                using var hairPen = new Pen(Color.FromArgb(60, 40, 20), 2.5f);
                g.DrawArc(hairPen, PlayerX + 6, py - 6, 24, 16, 180, 180);
            }

            // Running legs animation
            if (!_isJumping && !_isSliding)
            {
                int legAnim = _animFrame / 4 % 4;
                using var legPen = new Pen(bodyColor, 4);
                float legY = py + ph;
                switch (legAnim)
                {
                    case 0:
                        g.DrawLine(legPen, PlayerX + 10, legY - 4, PlayerX + 4, legY + 8);
                        g.DrawLine(legPen, PlayerX + 26, legY - 4, PlayerX + 32, legY + 8);
                        break;
                    case 1:
                        g.DrawLine(legPen, PlayerX + 10, legY - 4, PlayerX + 10, legY + 8);
                        g.DrawLine(legPen, PlayerX + 26, legY - 4, PlayerX + 26, legY + 8);
                        break;
                    case 2:
                        g.DrawLine(legPen, PlayerX + 10, legY - 4, PlayerX + 16, legY + 8);
                        g.DrawLine(legPen, PlayerX + 26, legY - 4, PlayerX + 20, legY + 8);
                        break;
                    case 3:
                        g.DrawLine(legPen, PlayerX + 10, legY - 4, PlayerX + 10, legY + 8);
                        g.DrawLine(legPen, PlayerX + 26, legY - 4, PlayerX + 26, legY + 8);
                        break;
                }
            }

            // Jump trails
            if (_isJumping)
            {
                using var trailBrush = new SolidBrush(Color.FromArgb(25, 52, 152, 219));
                g.FillRoundedRect(trailBrush, PlayerX - 4, (int)py + 10, PlayerW, ph - 10, 6);
            }
        }

        // ── Particles ──
        private void DrawParticles(Graphics g)
        {
            foreach (var p in _particles)
            {
                int alpha = Math.Clamp(p.Life * 8, 0, 255);
                using var brush = new SolidBrush(Color.FromArgb(alpha, p.Color));
                g.FillEllipse(brush, p.X - 3, p.Y - 3, 6, 6);
            }
        }

        // ── Overlays ──
        private void DrawOverlays(Graphics g)
        {
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            var area = new RectangleF(0, 0, CanvasW, CanvasH);

            // Pause
            if (_isPaused && !_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
                g.FillRectangle(overlay, area);
                using var font = new Font("Microsoft JhengHei UI", 28F, FontStyle.Bold);
                g.DrawString("\u23F8 \u5DF2\u66AB\u505C", font, Brushes.White,
                    new RectangleF(0, -20, CanvasW, CanvasH), sf);
                using var sub = new Font("Microsoft JhengHei UI", 13F);
                g.DrawString("\u6309 P \u6216 Space \u7E7C\u7E8C", sub, Brushes.Gray,
                    new RectangleF(0, 30, CanvasW, CanvasH), sf);
            }

            // Game Over
            if (_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
                g.FillRectangle(overlay, area);

                using var titleFont = new Font("Microsoft JhengHei UI", 30F, FontStyle.Bold);
                g.DrawString("\U0001F4A5 \u904A\u6232\u7D50\u675F", titleFont,
                    new SolidBrush(Color.FromArgb(244, 67, 54)),
                    new RectangleF(0, -60, CanvasW, CanvasH), sf);

                using var scoreFont = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold);
                g.DrawString($"\u5F97\u5206: {_score}   \u8DDD\u96E2: {_distance} m", scoreFont,
                    new SolidBrush(Color.FromArgb(255, 215, 0)),
                    new RectangleF(0, 0, CanvasW, CanvasH), sf);

                if (_maxCombo > 1)
                {
                    using var comboFont = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
                    g.DrawString($"\u6700\u9AD8\u9023\u64CA: \u00D7{_maxCombo}", comboFont,
                        new SolidBrush(Color.FromArgb(255, 82, 82)),
                        new RectangleF(0, 40, CanvasW, CanvasH), sf);
                }

                using var hintFont = new Font("Microsoft JhengHei UI", 12F);
                g.DrawString("\u6309 Space \u6216 R \u91CD\u65B0\u958B\u59CB", hintFont, Brushes.Gray,
                    new RectangleF(0, 80, CanvasW, CanvasH), sf);
            }

            // Not started
            if (!_isRunning && !_isGameOver && _tickCount == 0)
            {
                using var font = new Font("Microsoft JhengHei UI", 26F, FontStyle.Bold);
                g.DrawString("\U0001F3C3 \u8DD1\u9177\u904A\u6232", font,
                    new SolidBrush(Color.FromArgb(255, 167, 38)),
                    new RectangleF(0, -30, CanvasW, CanvasH), sf);
                using var sub = new Font("Microsoft JhengHei UI", 14F);
                g.DrawString("\u9EDE\u64CA\u300C\u958B\u59CB\u300D\u6216\u6309 Space \u958B\u59CB\u904A\u6232", sub,
                    Brushes.Gray, new RectangleF(0, 20, CanvasW, CanvasH), sf);
            }
        }
    }
}
