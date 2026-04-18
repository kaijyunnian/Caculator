#nullable enable
using System.Diagnostics;

namespace CarolKids
{
    public partial class FpsForm : Form
    {
        // ════════════════════════════════════════════
        //  CONSTANTS
        // ════════════════════════════════════════════
        private const int ViewW = 800;
        private const int ViewH = 500;
        private const int MapSize = 24;
        private const int MiniMapCellSize = 8;
        private const int TickMs = 16;            // ~60 fps
        private const float MoveSpeed = 0.06f;
        private const float RotSpeed = 0.04f;
        private const float MouseSensitivity = 0.003f;
        private const int MaxHp = 100;
        private const int MagSize = 30;
        private const int MaxReserve = 120;
        private const int ReloadTicks = 60;       // ~1 sec

        // ════════════════════════════════════════════
        //  MAP — 0=empty, 1-5=wall colors
        // ════════════════════════════════════════════
        private static readonly int[,] Map = new int[MapSize, MapSize];

        // ════════════════════════════════════════════
        //  ENTITIES
        // ════════════════════════════════════════════
        private class Enemy
        {
            public float X, Y;
            public int Hp;
            public int MaxHp;
            public float Speed;
            public int AttackCooldown;
            public int HitFlash;
            public bool Alive = true;
            public int Type;           // 0=normal, 1=fast, 2=tank
        }

        private class Bullet
        {
            public float X, Y;
            public float Dx, Dy;
            public int Life;
        }

        private class Pickup
        {
            public float X, Y;
            public int Type;  // 0=health, 1=ammo
            public bool Active = true;
        }

        private class HitMarker
        {
            public int Life;
            public bool Kill;
        }

        // ════════════════════════════════════════════
        //  PLAYER STATE
        // ════════════════════════════════════════════
        private float _px, _py;            // position
        private float _dirX, _dirY;        // direction vector
        private float _planeX, _planeY;    // camera plane (FOV)
        private int _hp;
        private int _ammo;
        private int _reserve;
        private bool _isReloading;
        private int _reloadTick;
        private int _shootCooldown;
        private int _score;
        private int _wave;
        private int _damageFlash;

        // ════════════════════════════════════════════
        //  GAME STATE
        // ════════════════════════════════════════════
        private readonly List<Enemy> _enemies = [];
        private readonly List<Bullet> _bullets = [];
        private readonly List<Pickup> _pickups = [];
        private readonly List<HitMarker> _hitMarkers = [];
        private readonly float[] _zBuffer = new float[ViewW];
        private bool _isRunning;
        private bool _isGameOver;
        private bool _showMap = true;
        private bool _showMenu;
        private int _tickCount;
        private int _enemiesKilled;
        private int _totalSpawned;

        // Input
        private bool _keyW, _keyA, _keyS, _keyD;
        private bool _keyLeft, _keyRight;
        private bool _mouseDown;
        private int _mouseX;
        private bool _mouseLocked;

        private readonly System.Windows.Forms.Timer _timer = new();
        private readonly Random _rng = new();
        private readonly Stopwatch _fpsWatch = new();
        private int _frameCount;
        private float _currentFps;

        // Wall colors
        private static readonly Color[] WallColors =
        [
            Color.Empty,
            Color.FromArgb(180, 50, 50),    // 1 red
            Color.FromArgb(50, 50, 180),    // 2 blue
            Color.FromArgb(50, 160, 50),    // 3 green
            Color.FromArgb(180, 150, 40),   // 4 yellow
            Color.FromArgb(140, 80, 180),   // 5 purple
        ];

        // ════════════════════════════════════════════
        //  INIT
        // ════════════════════════════════════════════
        public FpsForm()
        {
            InitializeComponent();

            GenerateMap();

            _timer.Interval = TickMs;
            _timer.Tick += GameTick;
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;

            _fpsWatch.Start();
            StartGame();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosed(e);
        }

        // ════════════════════════════════════════════
        //  MAP GENERATION (random rooms + corridors)
        // ════════════════════════════════════════════
        private void GenerateMap()
        {
            // Fill all walls
            for (int y = 0; y < MapSize; y++)
                for (int x = 0; x < MapSize; x++)
                    Map[y, x] = 1;

            // Carve rooms
            var rooms = new List<Rectangle>();
            for (int i = 0; i < 8; i++)
            {
                int rw = _rng.Next(3, 7);
                int rh = _rng.Next(3, 7);
                int rx = _rng.Next(1, MapSize - rw - 1);
                int ry = _rng.Next(1, MapSize - rh - 1);
                var room = new Rectangle(rx, ry, rw, rh);
                rooms.Add(room);
                int wallType = _rng.Next(1, WallColors.Length);
                for (int yy = ry; yy < ry + rh; yy++)
                    for (int xx = rx; xx < rx + rw; xx++)
                        Map[yy, xx] = 0;
                // Walls around room get the color
                for (int yy = Math.Max(0, ry - 1); yy <= Math.Min(MapSize - 1, ry + rh); yy++)
                    for (int xx = Math.Max(0, rx - 1); xx <= Math.Min(MapSize - 1, rx + rw); xx++)
                        if (Map[yy, xx] != 0)
                            Map[yy, xx] = wallType;
            }

            // Connect rooms with corridors
            for (int i = 0; i < rooms.Count - 1; i++)
            {
                int x1 = rooms[i].X + rooms[i].Width / 2;
                int y1 = rooms[i].Y + rooms[i].Height / 2;
                int x2 = rooms[i + 1].X + rooms[i + 1].Width / 2;
                int y2 = rooms[i + 1].Y + rooms[i + 1].Height / 2;

                while (x1 != x2)
                {
                    if (x1 >= 0 && x1 < MapSize && y1 >= 0 && y1 < MapSize)
                        Map[y1, x1] = 0;
                    x1 += x1 < x2 ? 1 : -1;
                }
                while (y1 != y2)
                {
                    if (x1 >= 0 && x1 < MapSize && y1 >= 0 && y1 < MapSize)
                        Map[y1, x1] = 0;
                    y1 += y1 < y2 ? 1 : -1;
                }
            }

            // Ensure border walls
            for (int i = 0; i < MapSize; i++)
            {
                if (Map[0, i] == 0) Map[0, i] = 1;
                if (Map[MapSize - 1, i] == 0) Map[MapSize - 1, i] = 1;
                if (Map[i, 0] == 0) Map[i, 0] = 1;
                if (Map[i, MapSize - 1] == 0) Map[i, MapSize - 1] = 1;
            }
        }

        // ════════════════════════════════════════════
        //  START / RESTART
        // ════════════════════════════════════════════
        private void StartGame()
        {
            GenerateMap();
            _enemies.Clear();
            _bullets.Clear();
            _pickups.Clear();
            _hitMarkers.Clear();

            // Find open spawn position
            (_px, _py) = FindOpenCell();
            _dirX = -1; _dirY = 0;
            _planeX = 0; _planeY = 0.66f;

            _hp = MaxHp;
            _ammo = MagSize;
            _reserve = MaxReserve;
            _isReloading = false;
            _reloadTick = 0;
            _shootCooldown = 0;
            _score = 0;
            _wave = 1;
            _damageFlash = 0;
            _isGameOver = false;
            _showMenu = false;
            _tickCount = 0;
            _enemiesKilled = 0;
            _totalSpawned = 0;

            SpawnWave();
            SpawnPickups(3);
            UpdateHud();

            _timer.Start();
            _isRunning = true;
            pnlView.Focus();
        }

        private (float, float) FindOpenCell()
        {
            for (int attempt = 0; attempt < 500; attempt++)
            {
                int x = _rng.Next(1, MapSize - 1);
                int y = _rng.Next(1, MapSize - 1);
                if (Map[y, x] == 0)
                    return (x + 0.5f, y + 0.5f);
            }
            return (2.5f, 2.5f);
        }

        // ════════════════════════════════════════════
        //  WAVE SPAWNING
        // ════════════════════════════════════════════
        private void SpawnWave()
        {
            int count = 3 + _wave * 2;
            for (int i = 0; i < count; i++)
            {
                var (ex, ey) = FindOpenCell();
                // Don't spawn too close to player
                if (MathF.Sqrt((_px - ex) * (_px - ex) + (_py - ey) * (_py - ey)) < 4)
                {
                    (ex, ey) = FindOpenCell();
                }

                int type = _rng.Next(0, Math.Min(_wave, 3));
                var enemy = new Enemy
                {
                    X = ex,
                    Y = ey,
                    Type = type,
                    Hp = type switch { 1 => 20, 2 => 80, _ => 40 },
                    MaxHp = type switch { 1 => 20, 2 => 80, _ => 40 },
                    Speed = type switch { 1 => 0.035f, 2 => 0.015f, _ => 0.022f },
                    AttackCooldown = 0,
                };
                _enemies.Add(enemy);
                _totalSpawned++;
            }
        }

        private void SpawnPickups(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var (px, py) = FindOpenCell();
                _pickups.Add(new Pickup
                {
                    X = px, Y = py,
                    Type = _rng.Next(2),
                    Active = true
                });
            }
        }

        // ════════════════════════════════════════════
        //  INPUT
        // ════════════════════════════════════════════
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W: _keyW = true; break;
                case Keys.A: _keyA = true; break;
                case Keys.S: _keyS = true; break;
                case Keys.D: _keyD = true; break;
                case Keys.Left: _keyLeft = true; break;
                case Keys.Right: _keyRight = true; break;
                case Keys.R:
                    if (_isGameOver) StartGame();
                    else TryReload();
                    break;
                case Keys.Tab:
                    _showMap = !_showMap;
                    break;
                case Keys.Escape:
                    if (_isGameOver) StartGame();
                    else _showMenu = !_showMenu;
                    break;
                case Keys.Space:
                    if (_isGameOver) StartGame();
                    break;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W: _keyW = false; break;
                case Keys.A: _keyA = false; break;
                case Keys.S: _keyS = false; break;
                case Keys.D: _keyD = false; break;
                case Keys.Left: _keyLeft = false; break;
                case Keys.Right: _keyRight = false; break;
            }
        }

        private void Viewport_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_isRunning || _showMenu) return;
            int dx = e.X - ViewW / 2;
            if (Math.Abs(dx) > 1)
                RotatePlayer(-dx * MouseSensitivity);
            if (_mouseLocked)
                Cursor.Position = pnlView.PointToScreen(new Point(ViewW / 2, ViewH / 2));
        }

        private void Viewport_MouseDown(object? sender, MouseEventArgs e)
        {
            if (_isGameOver) { StartGame(); return; }
            if (e.Button == MouseButtons.Left)
            {
                _mouseDown = true;
                _mouseLocked = true;
                Cursor.Position = pnlView.PointToScreen(new Point(ViewW / 2, ViewH / 2));
                Shoot();
            }
        }

        // ════════════════════════════════════════════
        //  GAME LOOP
        // ════════════════════════════════════════════
        private void GameTick(object? sender, EventArgs e)
        {
            if (_isGameOver || _showMenu)
            {
                pnlView.Invalidate();
                return;
            }
            _tickCount++;

            // ── Player movement ──
            MovePlayer();

            // ── Keyboard rotation ──
            if (_keyLeft) RotatePlayer(RotSpeed);
            if (_keyRight) RotatePlayer(-RotSpeed);

            // ── Reload countdown ──
            if (_isReloading)
            {
                _reloadTick--;
                if (_reloadTick <= 0)
                {
                    int need = MagSize - _ammo;
                    int take = Math.Min(need, _reserve);
                    _ammo += take;
                    _reserve -= take;
                    _isReloading = false;
                }
            }

            if (_shootCooldown > 0) _shootCooldown--;
            if (_damageFlash > 0) _damageFlash--;

            // ── Bullets ──
            UpdateBullets();

            // ── Enemies ──
            UpdateEnemies();

            // ── Pickups ──
            CheckPickups();

            // ── Hit markers ──
            for (int i = _hitMarkers.Count - 1; i >= 0; i--)
            {
                _hitMarkers[i].Life--;
                if (_hitMarkers[i].Life <= 0) _hitMarkers.RemoveAt(i);
            }

            // ── Wave check ──
            if (_enemies.All(en => !en.Alive))
            {
                _wave++;
                SpawnWave();
                SpawnPickups(2);
            }

            // ── FPS counter ──
            _frameCount++;
            if (_fpsWatch.ElapsedMilliseconds >= 1000)
            {
                _currentFps = _frameCount * 1000f / _fpsWatch.ElapsedMilliseconds;
                _frameCount = 0;
                _fpsWatch.Restart();
            }

            UpdateHud();
            pnlView.Invalidate();
        }

        // ════════════════════════════════════════════
        //  PLAYER MOVEMENT (with wall sliding)
        // ════════════════════════════════════════════
        private void MovePlayer()
        {
            float moveX = 0, moveY = 0;
            if (_keyW) { moveX += _dirX; moveY += _dirY; }
            if (_keyS) { moveX -= _dirX; moveY -= _dirY; }
            if (_keyA) { moveX -= _dirY; moveY += _dirX; }
            if (_keyD) { moveX += _dirY; moveY -= _dirX; }

            float len = MathF.Sqrt(moveX * moveX + moveY * moveY);
            if (len > 0.001f)
            {
                moveX = moveX / len * MoveSpeed;
                moveY = moveY / len * MoveSpeed;

                float margin = 0.2f;
                // X movement
                float nx = _px + moveX;
                if (Map[(int)_py, (int)(nx + margin * MathF.Sign(moveX))] == 0)
                    _px = nx;
                // Y movement
                float ny = _py + moveY;
                if (Map[(int)(ny + margin * MathF.Sign(moveY)), (int)_px] == 0)
                    _py = ny;
            }
        }

        private void RotatePlayer(float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);
            float oldDirX = _dirX;
            _dirX = _dirX * cos - _dirY * sin;
            _dirY = oldDirX * sin + _dirY * cos;
            float oldPlaneX = _planeX;
            _planeX = _planeX * cos - _planeY * sin;
            _planeY = oldPlaneX * sin + _planeY * cos;
        }

        // ════════════════════════════════════════════
        //  SHOOTING
        // ════════════════════════════════════════════
        private void Shoot()
        {
            if (_isReloading || _shootCooldown > 0 || _ammo <= 0) return;
            _ammo--;
            _shootCooldown = 5;

            // Hitscan with slight spread
            float spread = (float)(_rng.NextDouble() - 0.5) * 0.03f;
            float dx = _dirX + _planeX * spread;
            float dy = _dirY + _planeY * spread;

            // Raycast for bullet
            if (RaycastHit(dx, dy, out float hitDist, out Enemy? hitEnemy))
            {
                if (hitEnemy != null)
                {
                    int dmg = 20;
                    hitEnemy.Hp -= dmg;
                    hitEnemy.HitFlash = 6;
                    if (hitEnemy.Hp <= 0)
                    {
                        hitEnemy.Alive = false;
                        _enemiesKilled++;
                        int points = hitEnemy.Type switch { 2 => 30, 1 => 15, _ => 10 };
                        _score += points;
                        _hitMarkers.Add(new HitMarker { Life = 20, Kill = true });
                    }
                    else
                    {
                        _hitMarkers.Add(new HitMarker { Life = 12, Kill = false });
                    }
                }
            }

            if (_ammo == 0) TryReload();
        }

        private void TryReload()
        {
            if (_isReloading || _ammo == MagSize || _reserve <= 0) return;
            _isReloading = true;
            _reloadTick = ReloadTicks;
        }

        private bool RaycastHit(float rdx, float rdy, out float dist, out Enemy? hitEnemy)
        {
            dist = 0;
            hitEnemy = null;

            float len = MathF.Sqrt(rdx * rdx + rdy * rdy);
            rdx /= len; rdy /= len;

            // Step through ray
            for (float t = 0.1f; t < 20f; t += 0.15f)
            {
                float rx = _px + rdx * t;
                float ry = _py + rdy * t;
                int mx = (int)rx, my = (int)ry;

                if (mx < 0 || mx >= MapSize || my < 0 || my >= MapSize) break;
                if (Map[my, mx] != 0)
                {
                    dist = t;
                    return true; // wall hit
                }

                // Check enemies
                foreach (var en in _enemies)
                {
                    if (!en.Alive) continue;
                    float edx = en.X - rx;
                    float edy = en.Y - ry;
                    if (edx * edx + edy * edy < 0.25f)
                    {
                        dist = t;
                        hitEnemy = en;
                        return true;
                    }
                }
            }
            return false;
        }

        // ════════════════════════════════════════════
        //  BULLETS (visual tracers for decoration)
        // ════════════════════════════════════════════
        private void UpdateBullets()
        {
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var b = _bullets[i];
                b.X += b.Dx;
                b.Y += b.Dy;
                b.Life--;
                int mx = (int)b.X, my = (int)b.Y;
                if (b.Life <= 0 || mx < 0 || mx >= MapSize || my < 0 || my >= MapSize || Map[my, mx] != 0)
                    _bullets.RemoveAt(i);
            }
        }

        // ════════════════════════════════════════════
        //  ENEMY AI
        // ════════════════════════════════════════════
        private void UpdateEnemies()
        {
            foreach (var en in _enemies)
            {
                if (!en.Alive) continue;
                if (en.HitFlash > 0) en.HitFlash--;

                float dx = _px - en.X;
                float dy = _py - en.Y;
                float dist = MathF.Sqrt(dx * dx + dy * dy);

                if (dist < 0.6f)
                {
                    // Melee attack
                    en.AttackCooldown--;
                    if (en.AttackCooldown <= 0)
                    {
                        int dmg = en.Type switch { 2 => 15, 1 => 8, _ => 10 };
                        TakeDamage(dmg);
                        en.AttackCooldown = en.Type switch { 1 => 20, 2 => 50, _ => 35 };
                    }
                }
                else if (dist < 15f)
                {
                    // Move toward player
                    float ndx = dx / dist * en.Speed;
                    float ndy = dy / dist * en.Speed;

                    float nx = en.X + ndx;
                    float ny = en.Y + ndy;
                    if ((int)nx >= 0 && (int)nx < MapSize && (int)ny >= 0 && (int)ny < MapSize)
                    {
                        if (Map[(int)en.Y, (int)nx] == 0) en.X = nx;
                        if (Map[(int)ny, (int)en.X] == 0) en.Y = ny;
                    }
                }
            }
        }

        private void TakeDamage(int dmg)
        {
            _hp -= dmg;
            _damageFlash = 10;
            if (_hp <= 0)
            {
                _hp = 0;
                GameOver();
            }
        }

        private void GameOver()
        {
            _isGameOver = true;
            _timer.Stop();
            _isRunning = false;
            _mouseLocked = false;
            UpdateHud();
            pnlView.Invalidate();
        }

        // ════════════════════════════════════════════
        //  PICKUPS
        // ════════════════════════════════════════════
        private void CheckPickups()
        {
            foreach (var p in _pickups)
            {
                if (!p.Active) continue;
                float dx = _px - p.X;
                float dy = _py - p.Y;
                if (dx * dx + dy * dy < 0.5f)
                {
                    p.Active = false;
                    if (p.Type == 0)
                        _hp = Math.Min(_hp + 25, MaxHp);
                    else
                        _reserve = Math.Min(_reserve + 30, MaxReserve);
                }
            }
        }

        // ════════════════════════════════════════════
        //  HUD
        // ════════════════════════════════════════════
        private void UpdateHud()
        {
            lblHp.Text = $"\u2764 {_hp}";
            lblHp.ForeColor = _hp > 60 ? Color.FromArgb(76, 175, 80)
                : _hp > 30 ? Color.FromArgb(255, 152, 0)
                : Color.FromArgb(244, 67, 54);
            string reloadStr = _isReloading ? " [R]" : "";
            lblAmmo.Text = $"\U0001F4A3 {_ammo} / {_reserve}{reloadStr}";
            lblScore.Text = $"\u2605 {_score}";
            lblWave.Text = $"Wave {_wave}";
            int alive = _enemies.Count(en => en.Alive);
            lblEnemies.Text = $"\u6575\u4EBA: {alive}";
            lblFps.Text = $"{_currentFps:F0} fps";
        }

        // ════════════════════════════════════════════
        //  RAYCASTING RENDERER
        // ════════════════════════════════════════════
        private void Viewport_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

            DrawCeilingFloor(g);
            DrawWalls(g);
            DrawSprites(g);
            DrawWeapon(g);
            DrawCrosshair(g);
            DrawHitMarkers(g);
            DrawDamageFlash(g);

            if (_showMap) DrawMiniMap(g);

            DrawOverlays(g);
        }

        // ── Ceiling & floor ──
        private static void DrawCeilingFloor(Graphics g)
        {
            using var ceilBrush = new SolidBrush(Color.FromArgb(20, 20, 40));
            g.FillRectangle(ceilBrush, 0, 0, ViewW, ViewH / 2);
            using var floorBrush = new SolidBrush(Color.FromArgb(50, 50, 55));
            g.FillRectangle(floorBrush, 0, ViewH / 2, ViewW, ViewH / 2);
        }

        // ── Walls (DDA raycasting) ──
        private void DrawWalls(Graphics g)
        {
            for (int x = 0; x < ViewW; x++)
            {
                float cameraX = 2f * x / ViewW - 1f;
                float rayDirX = _dirX + _planeX * cameraX;
                float rayDirY = _dirY + _planeY * cameraX;

                int mapX = (int)_px, mapY = (int)_py;

                float deltaDistX = rayDirX == 0 ? float.MaxValue : MathF.Abs(1f / rayDirX);
                float deltaDistY = rayDirY == 0 ? float.MaxValue : MathF.Abs(1f / rayDirY);

                int stepX, stepY;
                float sideDistX, sideDistY;

                if (rayDirX < 0) { stepX = -1; sideDistX = (_px - mapX) * deltaDistX; }
                else { stepX = 1; sideDistX = (mapX + 1f - _px) * deltaDistX; }
                if (rayDirY < 0) { stepY = -1; sideDistY = (_py - mapY) * deltaDistY; }
                else { stepY = 1; sideDistY = (mapY + 1f - _py) * deltaDistY; }

                bool hit = false;
                int side = 0;
                int wallType = 1;

                while (!hit)
                {
                    if (sideDistX < sideDistY)
                    { sideDistX += deltaDistX; mapX += stepX; side = 0; }
                    else
                    { sideDistY += deltaDistY; mapY += stepY; side = 1; }

                    if (mapX < 0 || mapX >= MapSize || mapY < 0 || mapY >= MapSize) break;
                    if (Map[mapY, mapX] > 0)
                    {
                        hit = true;
                        wallType = Map[mapY, mapX];
                    }
                }

                if (!hit) { _zBuffer[x] = float.MaxValue; continue; }

                float perpDist = side == 0
                    ? sideDistX - deltaDistX
                    : sideDistY - deltaDistY;
                if (perpDist < 0.01f) perpDist = 0.01f;
                _zBuffer[x] = perpDist;

                int lineHeight = (int)(ViewH / perpDist);
                int drawStart = -lineHeight / 2 + ViewH / 2;
                int drawEnd = lineHeight / 2 + ViewH / 2;

                Color wc = wallType >= 1 && wallType < WallColors.Length
                    ? WallColors[wallType] : WallColors[1];

                // Darken side walls
                if (side == 1)
                    wc = Color.FromArgb(wc.R * 2 / 3, wc.G * 2 / 3, wc.B * 2 / 3);

                // Distance fog
                float fog = Math.Clamp(1f - perpDist / 12f, 0.15f, 1f);
                wc = Color.FromArgb(
                    (int)(wc.R * fog), (int)(wc.G * fog), (int)(wc.B * fog));

                using var pen = new Pen(wc, 1);
                g.DrawLine(pen, x, Math.Max(drawStart, 0), x, Math.Min(drawEnd, ViewH));
            }
        }

        // ── Sprites (enemies & pickups) ──
        private void DrawSprites(Graphics g)
        {
            // Build sprite list with distances
            var sprites = new List<(float X, float Y, float Dist, Color Color, float Size, bool Flash, float HpPct)>();

            foreach (var en in _enemies)
            {
                if (!en.Alive) continue;
                float dx = en.X - _px;
                float dy = en.Y - _py;
                float dist = dx * dx + dy * dy;
                Color c = en.Type switch
                {
                    1 => Color.FromArgb(255, 152, 0),     // fast=orange
                    2 => Color.FromArgb(120, 60, 160),     // tank=purple
                    _ => Color.FromArgb(220, 50, 50)        // normal=red
                };
                if (en.HitFlash > 0) c = Color.White;
                sprites.Add((en.X, en.Y, dist, c, 0.6f, en.HitFlash > 0,
                    (float)en.Hp / en.MaxHp));
            }

            foreach (var p in _pickups)
            {
                if (!p.Active) continue;
                float dx = p.X - _px;
                float dy = p.Y - _py;
                float dist = dx * dx + dy * dy;
                Color c = p.Type == 0
                    ? Color.FromArgb(76, 175, 80)
                    : Color.FromArgb(255, 215, 0);
                sprites.Add((p.X, p.Y, dist, c, 0.35f, false, -1));
            }

            // Sort far-to-near
            sprites.Sort((a, b) => b.Dist.CompareTo(a.Dist));

            foreach (var (sx, sy, _, color, size, flash, hpPct) in sprites)
            {
                float relX = sx - _px;
                float relY = sy - _py;

                float invDet = 1f / (_planeX * _dirY - _dirX * _planeY);
                float txf = invDet * (_dirY * relX - _dirX * relY);
                float tyf = invDet * (-_planeY * relX + _planeX * relY);

                if (tyf <= 0.1f) continue;

                int sprScreenX = (int)(ViewW / 2f * (1f + txf / tyf));
                int sprH = (int)(ViewH / tyf * size);
                int sprW = sprH;

                int drawStartX = sprScreenX - sprW / 2;
                int drawEndX = sprScreenX + sprW / 2;
                int drawStartY = ViewH / 2 - sprH / 2;
                int drawEndY = ViewH / 2 + sprH / 2;

                // Distance fog
                float fog = Math.Clamp(1f - MathF.Sqrt(tyf * tyf) / 12f, 0.2f, 1f);
                var fc = Color.FromArgb(
                    (int)(color.R * fog), (int)(color.G * fog), (int)(color.B * fog));

                // Draw vertical strips (clipped by z-buffer)
                for (int stripe = Math.Max(drawStartX, 0); stripe < Math.Min(drawEndX, ViewW); stripe++)
                {
                    if (tyf < _zBuffer[stripe])
                    {
                        using var pen = new Pen(fc, 1);
                        g.DrawLine(pen, stripe, Math.Max(drawStartY, 0),
                            stripe, Math.Min(drawEndY, ViewH));
                    }
                }

                // HP bar for enemies
                if (hpPct >= 0 && hpPct < 1f && sprW > 6)
                {
                    int barW = Math.Min(sprW, 40);
                    int barX = sprScreenX - barW / 2;
                    int barY = drawStartY - 6;
                    if (barY > 0 && barX > 0 && barX + barW < ViewW)
                    {
                        g.FillRectangle(Brushes.DarkRed, barX, barY, barW, 4);
                        g.FillRectangle(Brushes.Lime, barX, barY, (int)(barW * hpPct), 4);
                    }
                }
            }
        }

        // ── Weapon (bottom-center gun) ──
        private void DrawWeapon(Graphics g)
        {
            int gunW = 80, gunH = 100;
            int gx = ViewW / 2 - gunW / 2;
            int gy = ViewH - gunH + 10;

            // Recoil
            if (_shootCooldown > 3)
                gy -= 8;

            // Gun body
            using var gunBrush = new SolidBrush(Color.FromArgb(70, 70, 80));
            g.FillRectangle(gunBrush, gx + 30, gy, 20, gunH - 10);

            // Barrel
            using var barrelBrush = new SolidBrush(Color.FromArgb(90, 90, 100));
            g.FillRectangle(barrelBrush, gx + 33, gy - 20, 14, 30);

            // Grip
            using var gripBrush = new SolidBrush(Color.FromArgb(50, 40, 30));
            g.FillRectangle(gripBrush, gx + 28, gy + gunH - 30, 24, 30);

            // Muzzle flash
            if (_shootCooldown > 3)
            {
                using var flashBrush = new SolidBrush(Color.FromArgb(200, 255, 200, 50));
                g.FillEllipse(flashBrush, gx + 28, gy - 35, 24, 20);
            }

            // Reload indicator
            if (_isReloading)
            {
                using var rf = new Font("Consolas", 12F, FontStyle.Bold);
                using var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("RELOADING...", rf,
                    new SolidBrush(Color.FromArgb(255, 200, 50)),
                    ViewW / 2f, ViewH - 130, sf);
            }
        }

        // ── Crosshair ──
        private static void DrawCrosshair(Graphics g)
        {
            int cx = ViewW / 2, cy = ViewH / 2;
            using var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 1.5f);
            g.DrawLine(pen, cx - 12, cy, cx - 4, cy);
            g.DrawLine(pen, cx + 4, cy, cx + 12, cy);
            g.DrawLine(pen, cx, cy - 12, cx, cy - 4);
            g.DrawLine(pen, cx, cy + 4, cx, cy + 12);
            // Center dot
            g.FillEllipse(Brushes.White, cx - 1, cy - 1, 3, 3);
        }

        // ── Hit markers ──
        private void DrawHitMarkers(Graphics g)
        {
            foreach (var hm in _hitMarkers)
            {
                int cx = ViewW / 2, cy = ViewH / 2;
                int sz = hm.Kill ? 18 : 12;
                Color c = hm.Kill
                    ? Color.FromArgb(Math.Min(hm.Life * 12, 255), 244, 67, 54)
                    : Color.FromArgb(Math.Min(hm.Life * 18, 255), 255, 255, 255);
                using var pen = new Pen(c, hm.Kill ? 3f : 2f);
                g.DrawLine(pen, cx - sz, cy - sz, cx - sz / 2, cy - sz / 2);
                g.DrawLine(pen, cx + sz, cy - sz, cx + sz / 2, cy - sz / 2);
                g.DrawLine(pen, cx - sz, cy + sz, cx - sz / 2, cy + sz / 2);
                g.DrawLine(pen, cx + sz, cy + sz, cx + sz / 2, cy + sz / 2);
            }
        }

        // ── Damage flash ──
        private void DrawDamageFlash(Graphics g)
        {
            if (_damageFlash > 0)
            {
                int alpha = Math.Min(_damageFlash * 20, 120);
                using var brush = new SolidBrush(Color.FromArgb(alpha, 200, 0, 0));
                g.FillRectangle(brush, 0, 0, ViewW, ViewH);
            }
        }

        // ── Minimap ──
        private void DrawMiniMap(Graphics g)
        {
            int mmSize = MapSize * MiniMapCellSize;
            int ox = ViewW - mmSize - 10;
            int oy = 10;

            // Background
            using var bgBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
            g.FillRectangle(bgBrush, ox - 2, oy - 2, mmSize + 4, mmSize + 4);

            for (int y = 0; y < MapSize; y++)
            {
                for (int x = 0; x < MapSize; x++)
                {
                    int v = Map[y, x];
                    if (v > 0)
                    {
                        Color wc = v < WallColors.Length ? WallColors[v] : WallColors[1];
                        wc = Color.FromArgb(160, wc);
                        using var brush = new SolidBrush(wc);
                        g.FillRectangle(brush, ox + x * MiniMapCellSize, oy + y * MiniMapCellSize,
                            MiniMapCellSize, MiniMapCellSize);
                    }
                }
            }

            // Enemies
            foreach (var en in _enemies)
            {
                if (!en.Alive) continue;
                g.FillEllipse(Brushes.Red,
                    ox + en.X * MiniMapCellSize - 2,
                    oy + en.Y * MiniMapCellSize - 2, 5, 5);
            }

            // Pickups
            foreach (var p in _pickups)
            {
                if (!p.Active) continue;
                var c = p.Type == 0 ? Brushes.Lime : Brushes.Gold;
                g.FillRectangle(c,
                    ox + p.X * MiniMapCellSize - 2,
                    oy + p.Y * MiniMapCellSize - 2, 4, 4);
            }

            // Player
            float ppx = ox + _px * MiniMapCellSize;
            float ppy = oy + _py * MiniMapCellSize;
            g.FillEllipse(Brushes.Cyan, ppx - 3, ppy - 3, 7, 7);

            // Direction
            using var dirPen = new Pen(Color.Cyan, 2);
            g.DrawLine(dirPen, ppx, ppy,
                ppx + _dirX * 12, ppy + _dirY * 12);
        }

        // ── Overlays ──
        private void DrawOverlays(Graphics g)
        {
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            var area = new RectangleF(0, 0, ViewW, ViewH);

            if (_showMenu && !_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
                g.FillRectangle(overlay, area);
                using var font = new Font("Microsoft JhengHei UI", 26F, FontStyle.Bold);
                g.DrawString("\u2699 \u66AB\u505C\u9078\u55AE", font, Brushes.White,
                    new RectangleF(0, -30, ViewW, ViewH), sf);
                using var sub = new Font("Microsoft JhengHei UI", 14F);
                g.DrawString("\u6309 Esc \u7E7C\u7E8C  |  R \u91CD\u65B0\u958B\u59CB", sub,
                    Brushes.Gray, new RectangleF(0, 20, ViewW, ViewH), sf);
            }

            if (_isGameOver)
            {
                using var overlay = new SolidBrush(Color.FromArgb(200, 0, 0, 0));
                g.FillRectangle(overlay, area);

                using var titleFont = new Font("Microsoft JhengHei UI", 32F, FontStyle.Bold);
                g.DrawString("\U0001F480 \u4F60\u9663\u4EA1\u4E86", titleFont,
                    new SolidBrush(Color.FromArgb(244, 67, 54)),
                    new RectangleF(0, -60, ViewW, ViewH), sf);

                using var statFont = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold);
                g.DrawString(
                    $"\u5F97\u5206: {_score}   \u6CE2\u6578: {_wave}   \u64CA\u6BBA: {_enemiesKilled}",
                    statFont, new SolidBrush(Color.FromArgb(255, 215, 0)),
                    new RectangleF(0, -5, ViewW, ViewH), sf);

                using var hintFont = new Font("Microsoft JhengHei UI", 13F);
                g.DrawString("\u6309 Space / R / \u6ED1\u9F20\u5DE6\u9375 \u91CD\u65B0\u958B\u59CB",
                    hintFont, Brushes.Gray,
                    new RectangleF(0, 50, ViewW, ViewH), sf);
            }
        }
    }
}
