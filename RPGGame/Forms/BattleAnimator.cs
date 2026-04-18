using System.Drawing.Drawing2D;

namespace RPGGame.Forms;

public enum BattleEffectType
{
    PlayerSlash, PlayerHeavy, MonsterHit, Heal, Critical, MonsterDefeat
}

public class BattleAnimator : Panel
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private readonly System.Windows.Forms.Timer _idleTimer = new() { Interval = 16 };
    private readonly List<BattleEffect> _effects = [];
    private readonly Random _rng = new();

    private bool _showChars;
    private string _monsterSymbol = "";
    private Color _monsterColor = Color.White;
    private float _idleTick;
    private float _playerDash, _monsterDash, _swingAngle;
    private bool _playerSwing;

    public BattleAnimator()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        _timer.Tick += (_, _) => Tick();
        _idleTimer.Tick += (_, _) => IdleTick();
        _idleTimer.Start();
    }

    public void ShowCharacters(string symbol, Color color) { _showChars = true; _monsterSymbol = symbol; _monsterColor = color; }
    public void HideCharacters() { _showChars = false; _playerDash = 0; _monsterDash = 0; _playerSwing = false; }

    // ── Play Effects ──

    public void Play(BattleEffectType type, int damage = 0)
    {
        int px = (int)(Width * 0.22f), py = (int)(Height * 0.55f);
        int mx = (int)(Width * 0.65f), my = (int)(Height * 0.35f);

        switch (type)
        {
            case BattleEffectType.PlayerSlash:
                _playerDash = 1f; _playerSwing = true; _swingAngle = 0;
                AddSlash(mx, my, Color.Cyan, 3);
                AddNum(mx, my - 50, damage, Color.Cyan);
                AddParticles(mx, my, Color.FromArgb(100, 200, 255), 8);
                break;
            case BattleEffectType.PlayerHeavy:
                _playerDash = 1f; _playerSwing = true; _swingAngle = 0;
                AddSlash(mx, my, Color.Orange, 5);
                AddNum(mx, my - 50, damage, Color.Orange);
                AddParticles(mx, my, Color.FromArgb(255, 180, 50), 15);
                AddWave(mx, my, Color.FromArgb(255, 150, 0));
                break;
            case BattleEffectType.Critical:
                _playerDash = 1f; _playerSwing = true; _swingAngle = 0;
                AddSlash(mx, my, Color.Yellow, 6);
                AddNum(mx, my - 50, damage, Color.Yellow);
                AddParticles(mx, my, Color.Yellow, 20);
                AddWave(mx, my, Color.Yellow);
                AddFlash(Color.FromArgb(80, 255, 255, 0));
                break;
            case BattleEffectType.MonsterHit:
                _monsterDash = 1f;
                AddParticles(px, py, Color.FromArgb(255, 80, 80), 10);
                AddNum(px, py - 60, damage, Color.Red);
                _effects.Add(new ScreenShake { Life = 1f, Decay = 0.12f, Intensity = 6 });
                break;
            case BattleEffectType.Heal:
                AddHealFx(px, py);
                AddNum(px, py - 60, damage, Color.LimeGreen, "+");
                break;
            case BattleEffectType.MonsterDefeat:
                AddParticles(mx, my, Color.Gold, 30);
                AddWave(mx, my, Color.Gold);
                AddFlash(Color.FromArgb(60, 255, 215, 0));
                break;
        }
        if (!_timer.Enabled) _timer.Start();
    }

    // ── Effect Helpers ──

    private void AddSlash(int cx, int cy, Color c, int n)
    {
        for (int i = 0; i < n; i++)
        {
            float a = (-45 + _rng.Next(-30, 30)) * MathF.PI / 180f;
            float len = 60 + _rng.Next(40);
            float ox = _rng.Next(-20, 20), oy = _rng.Next(-20, 20);
            _effects.Add(new SlashLine
            {
                X1 = cx + ox - MathF.Cos(a) * len / 2, Y1 = cy + oy - MathF.Sin(a) * len / 2,
                X2 = cx + ox + MathF.Cos(a) * len / 2, Y2 = cy + oy + MathF.Sin(a) * len / 2,
                Color = c, Life = 1f, Decay = 0.04f + (float)_rng.NextDouble() * 0.02f,
                Thickness = 2f + (float)_rng.NextDouble() * 2f, Delay = i * 2
            });
        }
    }

    private void AddNum(int cx, int cy, int dmg, Color c, string pre = "")
    {
        if (dmg <= 0) return;
        _effects.Add(new DmgNum { X = cx + _rng.Next(-15, 15), Y = cy, Text = $"{pre}{dmg}", Color = c, Life = 1f, Decay = 0.02f, VY = -1.5f });
    }

    private void AddParticles(int cx, int cy, Color c, int n)
    {
        for (int i = 0; i < n; i++)
        {
            float a = (float)(_rng.NextDouble() * Math.PI * 2);
            float sp = 1.5f + (float)_rng.NextDouble() * 4f;
            _effects.Add(new Particle
            {
                X = cx + _rng.Next(-10, 10), Y = cy + _rng.Next(-10, 10),
                VX = MathF.Cos(a) * sp, VY = MathF.Sin(a) * sp,
                Color = c, Life = 1f, Decay = 0.03f + (float)_rng.NextDouble() * 0.02f,
                Size = 2f + (float)_rng.NextDouble() * 4f, Delay = _rng.Next(4)
            });
        }
    }

    private void AddWave(int cx, int cy, Color c) =>
        _effects.Add(new Wave { X = cx, Y = cy, Color = c, Life = 1f, Decay = 0.04f, R = 5, Grow = 4f });

    private void AddFlash(Color c) =>
        _effects.Add(new Flash { Color = c, Life = 1f, Decay = 0.08f });

    private void AddHealFx(int cx, int cy)
    {
        for (int i = 0; i < 12; i++)
            _effects.Add(new Particle
            {
                X = cx + _rng.Next(-30, 30), Y = cy + 40,
                VX = _rng.Next(-1, 2) * 0.3f, VY = -1f - (float)_rng.NextDouble() * 2f,
                Color = Color.FromArgb(50, 255, 100), Life = 1f,
                Decay = 0.02f + (float)_rng.NextDouble() * 0.01f,
                Size = 3f + (float)_rng.NextDouble() * 3f, Delay = i * 2
            });
    }

    // ── Update Loop ──

    private void IdleTick()
    {
        _idleTick += 0.06f;
        if (_playerDash > 0) { _playerDash -= 0.08f; if (_playerDash < 0) _playerDash = 0; }
        if (_monsterDash > 0) { _monsterDash -= 0.06f; if (_monsterDash < 0) _monsterDash = 0; }
        if (_playerSwing) { _swingAngle += 15f; if (_swingAngle > 90f) { _playerSwing = false; _swingAngle = 0; } }
        Invalidate();
    }

    private void Tick()
    {
        bool any = false;
        for (int i = _effects.Count - 1; i >= 0; i--)
        {
            var e = _effects[i];
            if (e.Delay > 0) { e.Delay--; any = true; continue; }
            e.Life -= e.Decay; e.Update();
            if (e.Life <= 0) _effects.RemoveAt(i); else any = true;
        }
        if (Parent != null)
        {
            var shake = _effects.OfType<ScreenShake>().FirstOrDefault();
            if (shake is { Delay: <= 0 })
            {
                int s = (int)(shake.Intensity * shake.Life);
                Parent.Padding = new Padding(_rng.Next(-s, s + 1), _rng.Next(-s, s + 1), 0, 0);
            }
            else if (!_effects.OfType<ScreenShake>().Any()) Parent.Padding = Padding.Empty;
        }
        Invalidate();
        if (!any) { _timer.Stop(); if (Parent != null) Parent.Padding = Padding.Empty; }
    }

    // ── Painting ──

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        if (_showChars) { DrawGround(g); DrawPlayer(g); DrawMonster(g); }

        foreach (var fx in _effects) { if (fx.Delay <= 0) fx.Draw(g); }
    }

    // ── Draw Battleground ──

    private void DrawGround(Graphics g)
    {
        int gy = (int)(Height * 0.75f);
        using var gb = new LinearGradientBrush(new Point(0, gy - 5), new Point(0, Height),
            Color.FromArgb(20, 80, 80, 120), Color.FromArgb(0, 0, 0, 0));
        g.FillRectangle(gb, 0, gy - 5, Width, Height - gy + 5);

        DrawShadow(g, (int)(Width * 0.22f), (int)(Height * 0.68f), 80, 20, Color.FromArgb(40, 100, 200, 255));
        DrawShadow(g, (int)(Width * 0.65f), (int)(Height * 0.55f), 90, 22, Color.FromArgb(40, 255, 100, 100));
    }

    private static void DrawShadow(Graphics g, int cx, int cy, int w, int h, Color c)
    {
        using var b = new SolidBrush(c);
        g.FillEllipse(b, cx - w / 2, cy - h / 2, w, h);
    }

    // ── Draw Player ──

    private void DrawPlayer(Graphics g)
    {
        float bx = Width * 0.22f + _playerDash * Width * 0.15f;
        float by = Height * 0.55f + MathF.Sin(_idleTick * 1.2f) * 3f;

        // Shadow
        using var sh = new SolidBrush(Color.FromArgb(40, 0, 0, 0));
        g.FillEllipse(sh, bx - 18, by + 45, 36, 10);

        // Legs
        float ls = MathF.Sin(_idleTick * 2.5f) * 4f;
        using var lp = new Pen(Color.FromArgb(60, 80, 140), 3f);
        g.DrawLine(lp, bx - 5, by + 22, bx - 8 + ls, by + 42);
        g.DrawLine(lp, bx + 5, by + 22, bx + 8 - ls, by + 42);

        // Body
        using var bp = new GraphicsPath();
        bp.AddArc(bx - 12, by - 2, 10, 10, 180, 90);
        bp.AddArc(bx + 2, by - 2, 10, 10, 270, 90);
        bp.AddArc(bx + 2, by + 16, 10, 10, 0, 90);
        bp.AddArc(bx - 12, by + 16, 10, 10, 90, 90);
        bp.CloseFigure();
        using var bb = new SolidBrush(Color.FromArgb(50, 90, 160));
        g.FillPath(bb, bp);
        using var belt = new Pen(Color.FromArgb(140, 100, 40), 2f);
        g.DrawLine(belt, bx - 12, by + 18, bx + 12, by + 18);

        // Arms
        float aw = MathF.Sin(_idleTick * 2f) * 6f;
        using var ap = new Pen(Color.FromArgb(70, 110, 180), 3f);
        g.DrawLine(ap, bx - 12, by + 5, bx - 20, by + 20 + aw);

        // Right arm + sword
        float sa = _playerSwing ? -30 + _swingAngle : -20 + aw;
        float sr = sa * MathF.PI / 180f;
        float hx = bx + 18, hy = by + 8;
        g.DrawLine(ap, bx + 12, by + 5, hx, hy);
        using var sp = new Pen(Color.FromArgb(200, 220, 255), 2.5f);
        g.DrawLine(sp, hx, hy, hx + MathF.Cos(sr) * 28, hy + MathF.Sin(sr) * 28);
        using var hp = new Pen(Color.FromArgb(180, 140, 50), 3f);
        g.DrawLine(hp, hx - 4, hy + 2, hx + 4, hy - 2);

        // Shield
        using var sb = new SolidBrush(Color.FromArgb(60, 100, 170));
        using var sbo = new Pen(Color.FromArgb(120, 160, 220), 1.5f);
        g.FillEllipse(sb, bx - 30, by + 12 + aw, 16, 20);
        g.DrawEllipse(sbo, bx - 30, by + 12 + aw, 16, 20);

        // Head
        using var hb = new SolidBrush(Color.FromArgb(255, 210, 170));
        g.FillEllipse(hb, bx - 10, by - 22, 20, 22);
        using var eb = new SolidBrush(Color.FromArgb(40, 40, 60));
        g.FillEllipse(eb, bx - 5, by - 15, 4, 5);
        g.FillEllipse(eb, bx + 2, by - 15, 4, 5);

        // Helmet
        using var hep = new Pen(Color.FromArgb(100, 130, 180), 2.5f);
        g.DrawArc(hep, bx - 12, by - 26, 24, 18, 180, 180);
        using var cp = new Pen(Color.FromArgb(200, 60, 60), 2f);
        g.DrawLine(cp, bx, by - 26, bx, by - 34);
        g.DrawLine(cp, bx - 4, by - 30, bx + 4, by - 30);

        // Label
        using var lf = new Font("Microsoft JhengHei UI", 7.5f, FontStyle.Bold);
        using var lb = new SolidBrush(Color.FromArgb(180, 200, 255));
        var txt = "⚔ PLAYER";
        var sz = g.MeasureString(txt, lf);
        g.DrawString(txt, lf, lb, bx - sz.Width / 2, by - 50);
    }

    // ── Draw Monster ──

    private void DrawMonster(Graphics g)
    {
        float bx = Width * 0.65f - _monsterDash * Width * 0.15f;
        float by = Height * 0.35f + MathF.Sin(_idleTick * 1.0f + 1f) * 4f;

        // Shadow
        using var sh = new SolidBrush(Color.FromArgb(40, 0, 0, 0));
        g.FillEllipse(sh, bx - 25, by + 55, 50, 12);

        // Glow aura
        int ga = (int)(30 + MathF.Sin(_idleTick * 1.5f) * 15);
        using var gb = new SolidBrush(Color.FromArgb(ga, _monsterColor));
        g.FillEllipse(gb, bx - 45, bx - 45, 90, 90);

        // Monster emoji
        using var ef = new Font("Segoe UI Emoji", 42f);
        var es = g.MeasureString(_monsterSymbol, ef);
        g.DrawString(_monsterSymbol, ef, Brushes.White, bx - es.Width / 2, by - es.Height / 2 - 5);

        // Aura particles
        for (int i = 0; i < 3; i++)
        {
            float a = _idleTick * 0.8f + i * MathF.PI * 2f / 3f;
            float r = 35 + MathF.Sin(_idleTick + i) * 8;
            float px = bx + MathF.Cos(a) * r, py = by + MathF.Sin(a) * r * 0.6f;
            int pa = (int)(60 + MathF.Sin(_idleTick * 2 + i) * 30);
            float ps = 3 + MathF.Sin(_idleTick * 3 + i) * 1.5f;
            using var pb = new SolidBrush(Color.FromArgb(pa, _monsterColor));
            g.FillEllipse(pb, px - ps / 2, py - ps / 2, ps, ps);
        }

        // Circle indicator
        using var ip = new Pen(Color.FromArgb(40, _monsterColor), 1f);
        g.DrawEllipse(ip, bx - 40, by - 40, 80, 80);
    }

    // ── Effect Types ──

    private abstract class BattleEffect
    {
        public float Life { get; set; }
        public float Decay { get; set; }
        public Color Color { get; set; }
        public int Delay { get; set; }
        public abstract void Draw(Graphics g);
        public virtual void Update() { }
    }

    private class SlashLine : BattleEffect
    {
        public float X1, Y1, X2, Y2, Thickness;
        public override void Draw(Graphics g)
        {
            int a = (int)(255 * Life);
            using var p = new Pen(Color.FromArgb(a, Color), Thickness * Life + 1);
            g.DrawLine(p, X1, Y1, X2, Y2);
            using var p2 = new Pen(Color.FromArgb(a / 3, Color.White), Thickness * Life + 4);
            g.DrawLine(p2, X1, Y1, X2, Y2);
        }
    }

    private class Particle : BattleEffect
    {
        public float X, Y, VX, VY, Size;
        public override void Update() { X += VX; Y += VY; VY += 0.05f; VX *= 0.98f; }
        public override void Draw(Graphics g)
        {
            int a = (int)(255 * Life);
            float s = Size * (0.5f + Life * 0.5f);
            using var b = new SolidBrush(Color.FromArgb(a, Color));
            g.FillEllipse(b, X - s / 2, Y - s / 2, s, s);
        }
    }

    private class DmgNum : BattleEffect
    {
        public float X, Y, VY;
        public string Text = "";
        public override void Update() { Y += VY; VY *= 0.96f; }
        public override void Draw(Graphics g)
        {
            int a = (int)(255 * Math.Min(1, Life * 2));
            float sc = 1f + (1f - Life) * 0.3f;
            using var f = new Font("Microsoft JhengHei UI", 18f * sc, FontStyle.Bold);
            using var b = new SolidBrush(Color.FromArgb(a, Color));
            var sz = g.MeasureString(Text, f);
            using var s = new SolidBrush(Color.FromArgb(a / 2, 0, 0, 0));
            g.DrawString(Text, f, s, X - sz.Width / 2 + 2, Y + 2);
            g.DrawString(Text, f, b, X - sz.Width / 2, Y);
        }
    }

    private class Wave : BattleEffect
    {
        public float X, Y, R, Grow;
        public override void Update() { R += Grow; }
        public override void Draw(Graphics g)
        {
            int a = (int)(120 * Life);
            using var p = new Pen(Color.FromArgb(a, Color), 2f * Life + 0.5f);
            g.DrawEllipse(p, X - R, Y - R, R * 2, R * 2);
        }
    }

    private class Flash : BattleEffect
    {
        public override void Draw(Graphics g)
        {
            int a = (int)(Color.A * Life);
            using var b = new SolidBrush(Color.FromArgb(a, Color));
            g.FillRectangle(b, g.ClipBounds);
        }
    }

    private class ScreenShake : BattleEffect
    {
        public float Intensity;
        public override void Draw(Graphics g) { }
    }
}
