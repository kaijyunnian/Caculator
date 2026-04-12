using System.ComponentModel;
using DRC.Models;

namespace DRC.Controls;

public enum ToolMode
{
    Select,
    Draw
}

public class LayoutPanel : UserControl
{
    private float _zoom = 50f;
    private PointF _pan;
    private readonly List<Layer> _layers = [];
    private List<DrcViolation> _violations = [];
    private ToolMode _toolMode = ToolMode.Draw;
    private string _activeLayerName = string.Empty;

    private bool _isDrawing;
    private PointF _drawStart;
    private PointF _drawCurrent;

    private bool _isPanning;
    private Point _panMouseStart;
    private PointF _panOriginal;

    private Shape? _selectedShape;
    private bool _isDragging;
    private PointF _dragStartLayout;
    private RectangleF _dragOriginalBounds;

    public event EventHandler? LayoutChanged;
    public event EventHandler<Shape?>? SelectionChanged;

    public LayoutPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Black;
        TabStop = true;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Layer> Layers => _layers;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ToolMode ToolMode { get => _toolMode; set { _toolMode = value; Invalidate(); } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ActiveLayerName { get => _activeLayerName; set => _activeLayerName = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Shape? SelectedShape => _selectedShape;

    public void SetViolations(List<DrcViolation> violations) { _violations = violations; Invalidate(); }

    public void FitAll()
    {
        if (_layers.Count == 0 || _layers.All(l => l.Shapes.Count == 0))
        {
            _zoom = 50f;
            _pan = new PointF(Width / 2f, Height / 2f);
            Invalidate();
            return;
        }
        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        foreach (var layer in _layers)
            foreach (var shape in layer.Shapes)
            {
                minX = Math.Min(minX, shape.Bounds.Left); minY = Math.Min(minY, shape.Bounds.Top);
                maxX = Math.Max(maxX, shape.Bounds.Right); maxY = Math.Max(maxY, shape.Bounds.Bottom);
            }
        float lw = maxX - minX, lh = maxY - minY;
        if (lw <= 0 || lh <= 0) return;
        float margin = 40f;
        _zoom = Math.Min((Width - margin * 2) / lw, (Height - margin * 2) / lh);
        _pan = new PointF(Width / 2f - (minX + maxX) / 2f * _zoom, Height / 2f - (minY + maxY) / 2f * _zoom);
        Invalidate();
    }

    private PointF ScreenToLayout(Point s) => new((s.X - _pan.X) / _zoom, (s.Y - _pan.Y) / _zoom);
    private PointF LayoutToScreen(PointF l) => new(l.X * _zoom + _pan.X, l.Y * _zoom + _pan.Y);
    private RectangleF LayoutToScreenRect(RectangleF r)
    {
        var tl = LayoutToScreen(new PointF(r.Left, r.Top));
        return new RectangleF(tl.X, tl.Y, r.Width * _zoom, r.Height * _zoom);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width == 0 || Height == 0) return;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        DrawGrid(g);
        DrawShapes(g);
        DrawViolations(g);
        DrawCurrentDrawing(g);
        DrawHud(g);
    }

    private void DrawGrid(Graphics g)
    {
        float gridSize = 1f;
        while (gridSize * _zoom < 20) gridSize *= 2;
        while (gridSize * _zoom > 100) gridSize /= 2;
        using var pen = new Pen(Color.FromArgb(30, 255, 255, 255));
        using var penMaj = new Pen(Color.FromArgb(50, 255, 255, 255));
        var tl = ScreenToLayout(Point.Empty);
        var br = ScreenToLayout(new Point(Width, Height));
        float sx = (float)Math.Floor(tl.X / gridSize) * gridSize;
        float sy = (float)Math.Floor(tl.Y / gridSize) * gridSize;
        for (float x = sx; x <= br.X; x += gridSize)
        {
            float px = x * _zoom + _pan.X;
            g.DrawLine(Math.Abs(x % (gridSize * 5)) < 0.001f ? penMaj : pen, px, 0, px, Height);
        }
        for (float y = sy; y <= br.Y; y += gridSize)
        {
            float py = y * _zoom + _pan.Y;
            g.DrawLine(Math.Abs(y % (gridSize * 5)) < 0.001f ? penMaj : pen, 0, py, Width, py);
        }
        using var axisPen = new Pen(Color.FromArgb(80, 255, 255, 255));
        g.DrawLine(axisPen, _pan.X, 0, _pan.X, Height);
        g.DrawLine(axisPen, 0, _pan.Y, Width, _pan.Y);
    }

    private void DrawShapes(Graphics g)
    {
        foreach (var layer in _layers)
        {
            if (!layer.Visible) continue;
            using var brush = new SolidBrush(Color.FromArgb(60, layer.Color));
            using var pen = new Pen(layer.Color, 1.5f);
            using var selPen = new Pen(Color.White, 2f);
            foreach (var shape in layer.Shapes)
            {
                var r = LayoutToScreenRect(shape.Bounds);
                if (r.Width < 0.5f || r.Height < 0.5f) continue;
                g.FillRectangle(brush, r);
                g.DrawRectangle(shape.IsSelected ? selPen : pen, r.X, r.Y, r.Width, r.Height);
            }
        }
    }

    private void DrawViolations(Graphics g)
    {
        if (_violations.Count == 0) return;
        using var pen = new Pen(Color.Red, 2f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        using var mb = new SolidBrush(Color.FromArgb(100, Color.Red));
        foreach (var v in _violations)
        {
            var r = LayoutToScreenRect(v.Region); r.Inflate(3, 3);
            g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
            var loc = LayoutToScreen(v.Location);
            float sz = 6;
            g.DrawLine(Pens.Red, loc.X - sz, loc.Y - sz, loc.X + sz, loc.Y + sz);
            g.DrawLine(Pens.Red, loc.X - sz, loc.Y + sz, loc.X + sz, loc.Y - sz);
            g.FillEllipse(mb, loc.X - sz, loc.Y - sz, sz * 2, sz * 2);
        }
    }

    private void DrawCurrentDrawing(Graphics g)
    {
        if (!_isDrawing) return;
        var layer = _layers.FirstOrDefault(l => l.Name.Equals(_activeLayerName, StringComparison.OrdinalIgnoreCase));
        var c = layer?.Color ?? Color.White;
        var rect = NormalizeRect(_drawStart, _drawCurrent);
        var sr = LayoutToScreenRect(rect);
        using var brush = new SolidBrush(Color.FromArgb(30, c));
        using var pen = new Pen(c, 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
        g.FillRectangle(brush, sr);
        g.DrawRectangle(pen, sr.X, sr.Y, sr.Width, sr.Height);
        using var font = new Font("Consolas", 8f);
        g.DrawString($"{rect.Width:F2} x {rect.Height:F2}", font, Brushes.White, sr.X, sr.Y - 14);
    }

    private void DrawHud(Graphics g)
    {
        using var font = new Font("Consolas", 9f);
        using var brush = new SolidBrush(Color.FromArgb(180, 255, 255, 255));
        g.DrawString($"Zoom: {_zoom:F1}x | Mode: {_toolMode} | Layer: {_activeLayerName}", font, brush, 5, 5);
        if (_violations.Count > 0)
        {
            using var eb = new SolidBrush(Color.FromArgb(200, Color.Red));
            g.DrawString($"Violations: {_violations.Count}", font, eb, 5, 20);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button is MouseButtons.Right or MouseButtons.Middle)
        {
            _isPanning = true; _panMouseStart = e.Location; _panOriginal = _pan;
            Cursor = Cursors.Hand; return;
        }
        if (e.Button == MouseButtons.Left)
        {
            var lp = ScreenToLayout(e.Location);
            if (_toolMode == ToolMode.Draw)
            {
                _isDrawing = true; _drawStart = lp; _drawCurrent = lp;
            }
            else
            {
                if (_selectedShape != null) { _selectedShape.IsSelected = false; _selectedShape = null; }
                foreach (var layer in _layers.AsEnumerable().Reverse())
                {
                    if (!layer.Visible) continue;
                    foreach (var shape in layer.Shapes.AsEnumerable().Reverse())
                        if (shape.HitTest(lp))
                        {
                            _selectedShape = shape; shape.IsSelected = true;
                            _isDragging = true; _dragStartLayout = lp; _dragOriginalBounds = shape.Bounds;
                            break;
                        }
                    if (_selectedShape != null) break;
                }
                SelectionChanged?.Invoke(this, _selectedShape);
                Invalidate();
            }
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_isPanning)
        {
            _pan = new PointF(_panOriginal.X + (e.X - _panMouseStart.X), _panOriginal.Y + (e.Y - _panMouseStart.Y));
            Invalidate(); return;
        }
        if (_isDrawing) { _drawCurrent = ScreenToLayout(e.Location); Invalidate(); return; }
        if (_isDragging && _selectedShape != null)
        {
            var lp = ScreenToLayout(e.Location);
            _selectedShape.Bounds = new RectangleF(
                _dragOriginalBounds.X + lp.X - _dragStartLayout.X,
                _dragOriginalBounds.Y + lp.Y - _dragStartLayout.Y,
                _dragOriginalBounds.Width, _dragOriginalBounds.Height);
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isPanning) { _isPanning = false; Cursor = Cursors.Default; return; }
        if (_isDrawing)
        {
            _isDrawing = false;
            var rect = NormalizeRect(_drawStart, _drawCurrent);
            if (rect.Width > 0.01f && rect.Height > 0.01f && !string.IsNullOrEmpty(_activeLayerName))
            {
                var layer = _layers.FirstOrDefault(l => l.Name.Equals(_activeLayerName, StringComparison.OrdinalIgnoreCase));
                if (layer != null) { layer.Shapes.Add(new Shape(_activeLayerName, rect)); LayoutChanged?.Invoke(this, EventArgs.Empty); }
            }
            Invalidate(); return;
        }
        if (_isDragging) { _isDragging = false; LayoutChanged?.Invoke(this, EventArgs.Empty); }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        var lp = ScreenToLayout(e.Location);
        _zoom *= e.Delta > 0 ? 1.2f : 1f / 1.2f;
        _zoom = Math.Clamp(_zoom, 1f, 10000f);
        _pan = new PointF(e.X - lp.X * _zoom, e.Y - lp.Y * _zoom);
        Invalidate();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Delete && _selectedShape != null)
        {
            _layers.FirstOrDefault(l => l.Name.Equals(_selectedShape.LayerName, StringComparison.OrdinalIgnoreCase))?.Shapes.Remove(_selectedShape);
            _selectedShape = null; SelectionChanged?.Invoke(this, null);
            LayoutChanged?.Invoke(this, EventArgs.Empty); Invalidate();
        }
        else if (e.KeyCode == Keys.F) FitAll();
        else if (e.KeyCode == Keys.Escape && _selectedShape != null)
        {
            _selectedShape.IsSelected = false; _selectedShape = null;
            SelectionChanged?.Invoke(this, null); Invalidate();
        }
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }

    private static RectangleF NormalizeRect(PointF p1, PointF p2) =>
        new(Math.Min(p1.X, p2.X), Math.Min(p1.Y, p2.Y), Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));
}
