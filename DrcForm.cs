using DRC.Engine;
using DRC.Models;
using DRC.Parser;
using System.Text.Json;

namespace CarolKids
{
    public partial class DrcForm : System.Windows.Forms.Form
    {
        private readonly DrcEngine engine = new();
        private readonly SvrfParser parser = new();
        private readonly List<Layer> layers = [];
        private List<DrcRule> rules = [];
        private List<DrcViolation> violations = [];

        private bool isDrawing;
        private PointF drawStart;
        private PointF drawCurrent;

        private float scale = 8f;
        private const int RulerSize = 24;
        private PointF panOffset = new(RulerSize + 10, RulerSize + 10);

        // ── Right-click: pan & zoom-box ──
        private bool isPanning;
        private PointF panStart;
        private PointF panOffsetStart;
        private bool isZoomBoxing;
        private PointF zoomBoxStart;
        private PointF zoomBoxCurrent;

        // ── Undo / Redo ──
        private readonly Stack<UndoAction> undoStack = new();
        private readonly Stack<UndoAction> redoStack = new();

        // ── Measure ──
        private bool isMeasuring;
        private PointF? measurePt1;
        private PointF? measurePt2;
        private PointF measureCurrent;

        // ── Cursor position (for crosshair) ──
        private PointF cursorScreen;

        private static readonly Color[] LayerColors =
        [
            Color.FromArgb(244, 67, 54),
            Color.FromArgb(33, 150, 243),
            Color.FromArgb(76, 175, 80),
            Color.FromArgb(255, 152, 0),
            Color.FromArgb(156, 39, 176),
            Color.FromArgb(0, 188, 212),
            Color.FromArgb(255, 235, 59),
            Color.FromArgb(121, 85, 72),
        ];
        private int colorIndex;

        public DrcForm()
        {
            InitializeComponent();
            AddDefaultLayers();
            this.KeyPreview = true;
            this.KeyDown += DrcForm_KeyDown;
        }

        private void BtnBack_Click(object? sender, EventArgs e) => Close();

        // ═══════════════════════════════════════════
        //  LAYER MANAGEMENT
        // ═══════════════════════════════════════════

        private void AddDefaultLayers()
        {
            AddLayer("M1");
            AddLayer("M2");
            if (cboLayer.Items.Count > 0)
                cboLayer.SelectedIndex = 0;
        }

        private void AddLayer(string name)
        {
            var color = LayerColors[colorIndex % LayerColors.Length];
            colorIndex++;
            var layer = new Layer(name, color);
            layers.Add(layer);
            cboLayer.Items.Add(name);
        }

        private void BtnAddLayer_Click(object? sender, EventArgs e)
        {
            string name = txtLayerName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("\u8ACB\u8F38\u5165\u5716\u5C64\u540D\u7A31\uFF01", "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (layers.Any(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"\u5716\u5C64 '{name}' \u5DF2\u5B58\u5728\uFF01", "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddLayer(name);
            txtLayerName.Text = "";
            cboLayer.SelectedIndex = cboLayer.Items.Count - 1;
        }

        private Layer? GetActiveLayer()
        {
            int idx = cboLayer.SelectedIndex;
            return idx >= 0 && idx < layers.Count ? layers[idx] : null;
        }

        // ═══════════════════════════════════════════
        //  CANVAS PAINTING
        // ═══════════════════════════════════════════

        private void Canvas_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(20, 20, 30));

            // Clip the main drawing area (below and right of rulers)
            var drawArea = new Rectangle(RulerSize, RulerSize, canvas.Width - RulerSize, canvas.Height - RulerSize);
            g.SetClip(drawArea);

            DrawGrid(g);

            foreach (var layer in layers)
            {
                if (!layer.Visible) continue;
                using var brush = new SolidBrush(Color.FromArgb(80, layer.Color));
                using var pen = new Pen(layer.Color, 2f);
                foreach (var shape in layer.Shapes)
                {
                    var r = ToScreen(shape.Bounds);
                    g.FillRectangle(brush, r);
                    g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
                }
            }

            if (violations.Count > 0)
            {
                using var vPen = new Pen(Color.Red, 2f)
                    { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                using var vBrush = new SolidBrush(Color.FromArgb(60, 255, 0, 0));
                foreach (var v in violations)
                {
                    var r = ToScreen(v.Region);
                    g.FillRectangle(vBrush, r);
                    g.DrawRectangle(vPen, r.X, r.Y, r.Width, r.Height);
                    var c = ToScreenPt(v.Location);
                    float m = 6;
                    g.DrawLine(vPen, c.X - m, c.Y - m, c.X + m, c.Y + m);
                    g.DrawLine(vPen, c.X + m, c.Y - m, c.X - m, c.Y + m);
                }
            }

            if (isDrawing)
            {
                using var pen = new Pen(Color.White, 1f)
                    { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
                float x = Math.Min(drawStart.X, drawCurrent.X);
                float y = Math.Min(drawStart.Y, drawCurrent.Y);
                float w = Math.Abs(drawCurrent.X - drawStart.X);
                float h = Math.Abs(drawCurrent.Y - drawStart.Y);
                g.DrawRectangle(pen, x, y, w, h);
            }

            // Measure overlay
            DrawMeasure(g);

            // Zoom-box overlay
            if (isZoomBoxing)
            {
                using var zPen = new Pen(Color.FromArgb(200, 0, 255, 200), 2f)
                    { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                using var zBrush = new SolidBrush(Color.FromArgb(30, 0, 255, 200));
                float zx = Math.Min(zoomBoxStart.X, zoomBoxCurrent.X);
                float zy = Math.Min(zoomBoxStart.Y, zoomBoxCurrent.Y);
                float zw = Math.Abs(zoomBoxCurrent.X - zoomBoxStart.X);
                float zh = Math.Abs(zoomBoxCurrent.Y - zoomBoxStart.Y);
                g.FillRectangle(zBrush, zx, zy, zw, zh);
                g.DrawRectangle(zPen, zx, zy, zw, zh);
            }

            // Crosshair at cursor
            DrawCrosshair(g);

            // Reset clip and draw rulers on top
            g.ResetClip();
            DrawRulers(g);
        }

        private void DrawGrid(Graphics g)
        {
            using var gridPen = new Pen(Color.FromArgb(40, 100, 100, 120), 1f);
            float step = scale;
            if (step < 5) step *= (float)Math.Ceiling(5.0 / step);

            float w = canvas.Width;
            float h = canvas.Height;
            float ox = panOffset.X % step;
            float oy = panOffset.Y % step;

            for (float x = ox; x < w; x += step)
                g.DrawLine(gridPen, x, RulerSize, x, h);
            for (float y = oy; y < h; y += step)
                g.DrawLine(gridPen, RulerSize, y, w, y);

            using var axisPen = new Pen(Color.FromArgb(80, 180, 180, 200), 1f);
            if (panOffset.X >= RulerSize && panOffset.X <= w)
                g.DrawLine(axisPen, panOffset.X, RulerSize, panOffset.X, h);
            if (panOffset.Y >= RulerSize && panOffset.Y <= h)
                g.DrawLine(axisPen, RulerSize, panOffset.Y, w, panOffset.Y);
        }

        private void DrawRulers(Graphics g)
        {
            var rulerBg = Color.FromArgb(38, 38, 52);
            var tickColor = Color.FromArgb(160, 180, 200);
            var textColor = Color.FromArgb(180, 200, 220);
            var borderColor = Color.FromArgb(60, 80, 100);

            // Ruler backgrounds
            using var bgBrush = new SolidBrush(rulerBg);
            g.FillRectangle(bgBrush, 0, 0, canvas.Width, RulerSize);    // horizontal
            g.FillRectangle(bgBrush, 0, 0, RulerSize, canvas.Height);   // vertical

            // Border lines
            using var borderPen = new Pen(borderColor, 1f);
            g.DrawLine(borderPen, RulerSize, RulerSize, canvas.Width, RulerSize);
            g.DrawLine(borderPen, RulerSize, RulerSize, RulerSize, canvas.Height);

            // Determine tick interval in world units — choose a "nice" interval
            float pixelsPerUnit = scale;
            float minPixelGap = 50f;
            float rawInterval = minPixelGap / pixelsPerUnit;
            float interval = NiceInterval(rawInterval);
            float pixelStep = interval * pixelsPerUnit;

            using var tickPen = new Pen(tickColor, 1f);
            using var font = new Font("Consolas", 7.5F);
            using var textBrush = new SolidBrush(textColor);
            using var sf = new StringFormat();

            // ── Horizontal ruler (top) ──
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Far;

            float worldStartH = (RulerSize - panOffset.X) / pixelsPerUnit;
            float firstTickH = (float)(Math.Ceiling(worldStartH / interval) * interval);
            var clipH = new Rectangle(RulerSize, 0, canvas.Width - RulerSize, RulerSize);
            g.SetClip(clipH);

            for (float wv = firstTickH; ; wv += interval)
            {
                float sx = wv * pixelsPerUnit + panOffset.X;
                if (sx > canvas.Width) break;
                if (sx < RulerSize) continue;

                g.DrawLine(tickPen, sx, RulerSize - 6, sx, RulerSize);
                string label = FormatRulerValue(wv);
                g.DrawString(label, font, textBrush, sx, RulerSize - 7, sf);
            }

            // ── Vertical ruler (left) ──
            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            sf.FormatFlags = StringFormatFlags.DirectionVertical;

            float worldStartV = (RulerSize - panOffset.Y) / pixelsPerUnit;
            float firstTickV = (float)(Math.Ceiling(worldStartV / interval) * interval);
            var clipV = new Rectangle(0, RulerSize, RulerSize, canvas.Height - RulerSize);
            g.SetClip(clipV);

            for (float wv = firstTickV; ; wv += interval)
            {
                float sy = wv * pixelsPerUnit + panOffset.Y;
                if (sy > canvas.Height) break;
                if (sy < RulerSize) continue;

                g.DrawLine(tickPen, RulerSize - 6, sy, RulerSize, sy);
                string label = FormatRulerValue(wv);
                g.DrawString(label, font, textBrush, 1, sy, sf);
            }

            g.ResetClip();

            // Corner box
            g.FillRectangle(bgBrush, 0, 0, RulerSize, RulerSize);
            g.DrawLine(borderPen, RulerSize, 0, RulerSize, RulerSize);
            g.DrawLine(borderPen, 0, RulerSize, RulerSize, RulerSize);
        }

        private static float NiceInterval(float raw)
        {
            float magnitude = (float)Math.Pow(10, Math.Floor(Math.Log10(raw)));
            float residual = raw / magnitude;
            float nice = residual switch
            {
                <= 1f => 1f,
                <= 2f => 2f,
                <= 5f => 5f,
                _ => 10f
            };
            return nice * magnitude;
        }

        private static string FormatRulerValue(float v)
        {
            if (v == 0) return "0";
            float abs = Math.Abs(v);
            if (abs >= 100) return v.ToString("F0");
            if (abs >= 1) return v.ToString("G4");
            return v.ToString("G3");
        }

        private RectangleF ToScreen(RectangleF world) =>
            new(world.X * scale + panOffset.X,
                world.Y * scale + panOffset.Y,
                world.Width * scale,
                world.Height * scale);

        private PointF ToScreenPt(PointF world) =>
            new(world.X * scale + panOffset.X,
                world.Y * scale + panOffset.Y);

        private PointF ToWorld(PointF screen) =>
            new((screen.X - panOffset.X) / scale,
                (screen.Y - panOffset.Y) / scale);

        // ═══════════════════════════════════════════
        //  MOUSE INTERACTION
        // ═══════════════════════════════════════════

        private void Canvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (isMeasuring)
                {
                    if (measurePt1 == null)
                    {
                        measurePt1 = ToWorld(e.Location);
                        canvas.Invalidate();
                    }
                    else
                    {
                        measurePt2 = ToWorld(e.Location);
                        canvas.Invalidate();
                    }
                    return;
                }
                if (GetActiveLayer() != null)
                {
                    isDrawing = true;
                    drawStart = e.Location;
                    drawCurrent = e.Location;
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (Control.ModifierKeys.HasFlag(Keys.Shift))
                {
                    isZoomBoxing = true;
                    zoomBoxStart = e.Location;
                    zoomBoxCurrent = e.Location;
                }
                else
                {
                    isPanning = true;
                    panStart = e.Location;
                    panOffsetStart = panOffset;
                    canvas.Cursor = Cursors.SizeAll;
                }
            }
        }

        private void Canvas_MouseMove(object? sender, MouseEventArgs e)
        {
            cursorScreen = e.Location;

            if (isDrawing)
            {
                drawCurrent = e.Location;
                canvas.Invalidate();
            }
            else if (isPanning)
            {
                panOffset = new PointF(
                    panOffsetStart.X + (e.X - panStart.X),
                    panOffsetStart.Y + (e.Y - panStart.Y));
                canvas.Invalidate();
            }
            else if (isZoomBoxing)
            {
                zoomBoxCurrent = e.Location;
                canvas.Invalidate();
            }
            else if (isMeasuring && measurePt1 != null && measurePt2 == null)
            {
                measureCurrent = e.Location;
                canvas.Invalidate();
            }
            else
            {
                canvas.Invalidate();
            }

            var world = ToWorld(e.Location);
            lblCoords.Text = $"({world.X:F1}, {world.Y:F1})";
        }

        private void Canvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isDrawing)
            {
                isDrawing = false;
                var layer = GetActiveLayer();
                if (layer != null)
                {
                    var p1 = ToWorld(drawStart);
                    var p2 = ToWorld(new PointF(e.X, e.Y));
                    float x = Math.Min(p1.X, p2.X);
                    float y = Math.Min(p1.Y, p2.Y);
                    float w = Math.Abs(p2.X - p1.X);
                    float h = Math.Abs(p2.Y - p1.Y);
                    if (w > 0.2f && h > 0.2f)
                    {
                        var shape = new Shape(layer.Name, new RectangleF(x, y, w, h));
                        layer.Shapes.Add(shape);
                        undoStack.Push(new UndoAction(UndoType.AddShape, layer.Name, shape));
                        redoStack.Clear();
                        UpdateShapeCount();
                    }
                }
                canvas.Invalidate();
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (isZoomBoxing)
                {
                    isZoomBoxing = false;
                    ZoomToBox(zoomBoxStart, e.Location);
                }
                else if (isPanning)
                {
                    isPanning = false;
                    canvas.Cursor = Cursors.Cross;
                }
                canvas.Invalidate();
            }
        }

        private void Canvas_MouseWheel(object? sender, MouseEventArgs e)
        {
            float oldScale = scale;
            scale = e.Delta > 0
                ? Math.Min(scale * 1.2f, 100f)
                : Math.Max(scale / 1.2f, 0.5f);
            float ratio = scale / oldScale;
            panOffset = new PointF(
                e.X - (e.X - panOffset.X) * ratio,
                e.Y - (e.Y - panOffset.Y) * ratio);
            canvas.Invalidate();
        }

        private void ZoomToBox(PointF screenP1, PointF screenP2)
        {
            float sx = Math.Min(screenP1.X, screenP2.X);
            float sy = Math.Min(screenP1.Y, screenP2.Y);
            float sw = Math.Abs(screenP2.X - screenP1.X);
            float sh = Math.Abs(screenP2.Y - screenP1.Y);
            if (sw < 5 || sh < 5) return;

            var w1 = ToWorld(new PointF(sx, sy));
            var w2 = ToWorld(new PointF(sx + sw, sy + sh));
            float worldW = Math.Abs(w2.X - w1.X);
            float worldH = Math.Abs(w2.Y - w1.Y);
            if (worldW < 0.01f || worldH < 0.01f) return;

            float canvasW = canvas.Width - RulerSize - 20f;
            float canvasH = canvas.Height - RulerSize - 20f;
            scale = Math.Min(canvasW / worldW, canvasH / worldH);
            scale = Math.Max(0.5f, Math.Min(scale, 100f));

            float cx = (w1.X + w2.X) / 2f;
            float cy = (w1.Y + w2.Y) / 2f;
            panOffset = new PointF(
                (canvas.Width + RulerSize) / 2f - cx * scale,
                (canvas.Height + RulerSize) / 2f - cy * scale);
            canvas.Invalidate();
        }

        // ═══════════════════════════════════════════
        //  ZOOM BUTTONS
        // ═══════════════════════════════════════════

        private void BtnZoomIn_Click(object? sender, EventArgs e)
        {
            float cx = canvas.Width / 2f;
            float cy = canvas.Height / 2f;
            float oldScale = scale;
            scale = Math.Min(scale * 1.5f, 100f);
            float ratio = scale / oldScale;
            panOffset = new PointF(
                cx - (cx - panOffset.X) * ratio,
                cy - (cy - panOffset.Y) * ratio);
            canvas.Invalidate();
        }

        private void BtnZoomOut_Click(object? sender, EventArgs e)
        {
            float cx = canvas.Width / 2f;
            float cy = canvas.Height / 2f;
            float oldScale = scale;
            scale = Math.Max(scale / 1.5f, 0.5f);
            float ratio = scale / oldScale;
            panOffset = new PointF(
                cx - (cx - panOffset.X) * ratio,
                cy - (cy - panOffset.Y) * ratio);
            canvas.Invalidate();
        }

        private void BtnZoomAll_Click(object? sender, EventArgs e)
        {
            // Compute bounding box of all shapes across all layers
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            int count = 0;
            foreach (var layer in layers)
            {
                foreach (var shape in layer.Shapes)
                {
                    minX = Math.Min(minX, shape.Bounds.Left);
                    minY = Math.Min(minY, shape.Bounds.Top);
                    maxX = Math.Max(maxX, shape.Bounds.Right);
                    maxY = Math.Max(maxY, shape.Bounds.Bottom);
                    count++;
                }
            }

            if (count == 0)
            {
                scale = 8f;
                panOffset = new PointF(RulerSize + 10, RulerSize + 10);
                canvas.Invalidate();
                return;
            }

            float worldW = maxX - minX;
            float worldH = maxY - minY;
            if (worldW < 0.1f) worldW = 1f;
            if (worldH < 0.1f) worldH = 1f;

            float canvasW = canvas.Width - RulerSize - 20f;
            float canvasH = canvas.Height - RulerSize - 20f;

            scale = Math.Min(canvasW / worldW, canvasH / worldH);
            scale = Math.Max(0.5f, Math.Min(scale, 100f));

            float cx = (minX + maxX) / 2f;
            float cy = (minY + maxY) / 2f;
            panOffset = new PointF(
                (canvas.Width + RulerSize) / 2f - cx * scale,
                (canvas.Height + RulerSize) / 2f - cy * scale);
            canvas.Invalidate();
        }

        // ═══════════════════════════════════════════
        //  KEYBOARD SHORTCUTS
        // ═══════════════════════════════════════════

        private void DrcForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z) { Undo(); e.Handled = true; e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.Y) { Redo(); e.Handled = true; e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.S) { SaveLayout(); e.Handled = true; e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.M) { ToggleMeasure(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape) { CancelMeasure(); e.Handled = true; }
        }

        // ═══════════════════════════════════════════
        //  UNDO / REDO
        // ═══════════════════════════════════════════

        private enum UndoType { AddShape, RemoveShape }
        private record UndoAction(UndoType Type, string LayerName, Shape Shape);

        private void Undo()
        {
            if (undoStack.Count == 0) return;
            var action = undoStack.Pop();
            var layer = layers.FirstOrDefault(l => l.Name == action.LayerName);
            if (layer == null) return;

            if (action.Type == UndoType.AddShape)
            {
                layer.Shapes.Remove(action.Shape);
                redoStack.Push(action);
            }
            else
            {
                layer.Shapes.Add(action.Shape);
                redoStack.Push(action);
            }
            UpdateShapeCount();
            canvas.Invalidate();
        }

        private void Redo()
        {
            if (redoStack.Count == 0) return;
            var action = redoStack.Pop();
            var layer = layers.FirstOrDefault(l => l.Name == action.LayerName);
            if (layer == null) return;

            if (action.Type == UndoType.AddShape)
            {
                layer.Shapes.Add(action.Shape);
                undoStack.Push(action);
            }
            else
            {
                layer.Shapes.Remove(action.Shape);
                undoStack.Push(action);
            }
            UpdateShapeCount();
            canvas.Invalidate();
        }

        // ═══════════════════════════════════════════
        //  SAVE LAYOUT (Ctrl+S)
        // ═══════════════════════════════════════════

        private void SaveLayout()
        {
            using var dlg = new SaveFileDialog
            {
                Title = "\u5132\u5B58\u4F48\u5C40",
                Filter = "JSON \u6A94\u6848 (*.json)|*.json|All files (*.*)|*.*",
                FileName = "layout.json"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var data = layers.Select(l => new
            {
                l.Name,
                Color = $"#{l.Color.R:X2}{l.Color.G:X2}{l.Color.B:X2}",
                Shapes = l.Shapes.Select(s => new
                {
                    s.Bounds.X, s.Bounds.Y,
                    W = s.Bounds.Width, H = s.Bounds.Height
                }).ToArray()
            }).ToArray();

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dlg.FileName, json);
            MessageBox.Show($"\u5DF2\u5132\u5B58\u81F3\n{dlg.FileName}",
                "\u5132\u5B58\u6210\u529F", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ═══════════════════════════════════════════
        //  MEASURE MODE
        // ═══════════════════════════════════════════

        private void ToggleMeasure()
        {
            isMeasuring = !isMeasuring;
            measurePt1 = null;
            measurePt2 = null;
            canvas.Cursor = isMeasuring ? Cursors.Cross : Cursors.Default;
            canvas.Invalidate();
        }

        private void CancelMeasure()
        {
            if (isMeasuring)
            {
                isMeasuring = false;
                measurePt1 = null;
                measurePt2 = null;
                canvas.Cursor = Cursors.Default;
                canvas.Invalidate();
            }
        }

        private void DrawMeasure(Graphics g)
        {
            if (!isMeasuring) return;

            using var mPen = new Pen(Color.FromArgb(220, 0, 255, 255), 2f)
                { DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot };
            using var font = new Font("Consolas", 10F, FontStyle.Bold);
            using var bgBrush = new SolidBrush(Color.FromArgb(200, 20, 20, 30));
            using var textBrush = new SolidBrush(Color.FromArgb(0, 255, 255));

            if (measurePt1 != null && measurePt2 == null)
            {
                var s1 = ToScreenPt(measurePt1.Value);
                g.DrawLine(mPen, s1, measureCurrent);
                DrawDot(g, s1, Color.Cyan);

                var wCur = ToWorld(measureCurrent);
                float dx = wCur.X - measurePt1.Value.X;
                float dy = wCur.Y - measurePt1.Value.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                string text = $"d={dist:F2}  \u0394x={dx:F2}  \u0394y={dy:F2}";
                DrawMeasureLabel(g, text, font, bgBrush, textBrush,
                    (s1.X + measureCurrent.X) / 2, (s1.Y + measureCurrent.Y) / 2 - 18);
            }
            else if (measurePt1 != null && measurePt2 != null)
            {
                var s1 = ToScreenPt(measurePt1.Value);
                var s2 = ToScreenPt(measurePt2.Value);
                g.DrawLine(mPen, s1, s2);
                DrawDot(g, s1, Color.Cyan);
                DrawDot(g, s2, Color.Cyan);

                float dx = measurePt2.Value.X - measurePt1.Value.X;
                float dy = measurePt2.Value.Y - measurePt1.Value.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                string text = $"d={dist:F2}  \u0394x={Math.Abs(dx):F2}  \u0394y={Math.Abs(dy):F2}";
                DrawMeasureLabel(g, text, font, bgBrush, textBrush,
                    (s1.X + s2.X) / 2, (s1.Y + s2.Y) / 2 - 18);
            }
        }

        private static void DrawDot(Graphics g, PointF p, Color c)
        {
            using var brush = new SolidBrush(c);
            g.FillEllipse(brush, p.X - 4, p.Y - 4, 8, 8);
        }

        private static void DrawMeasureLabel(Graphics g, string text, Font font,
            Brush bgBrush, Brush textBrush, float x, float y)
        {
            var size = g.MeasureString(text, font);
            float px = x - size.Width / 2, py = y - size.Height / 2;
            g.FillRectangle(bgBrush, px - 4, py - 2, size.Width + 8, size.Height + 4);
            g.DrawString(text, font, textBrush, px, py);
        }

        // ═══════════════════════════════════════════
        //  CROSSHAIR
        // ═══════════════════════════════════════════

        private void DrawCrosshair(Graphics g)
        {
            float cx = cursorScreen.X, cy = cursorScreen.Y;
            if (cx < RulerSize || cy < RulerSize) return;

            using var pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f)
                { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
            g.DrawLine(pen, cx, RulerSize, cx, canvas.Height);
            g.DrawLine(pen, RulerSize, cy, canvas.Width, cy);
        }

        private void UpdateShapeCount()
        {
            int total = layers.Sum(l => l.Shapes.Count);
            lblShapeCount.Text = $"\u5716\u5F62: {total}";
        }

        // ═══════════════════════════════════════════
        //  PARSE RULES
        // ═══════════════════════════════════════════

        private void BtnParse_Click(object? sender, EventArgs e)
        {
            var (parsed, errors) = parser.Parse(txtRules.Text);
            rules = parsed;
            if (errors.Count > 0)
            {
                lblRuleStatus.Text = $"\u26A0 {errors.Count} \u500B\u932F\u8AA4";
                lblRuleStatus.ForeColor = Color.FromArgb(229, 57, 53);
                MessageBox.Show(string.Join("\n", errors), "\u898F\u5247\u89E3\u6790\u932F\u8AA4",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int checkCount = rules.Count(r => r.Command is not (DrcCommandType.And or DrcCommandType.Or or DrcCommandType.Not));
                int boolCount = rules.Count - checkCount;
                string detail = checkCount > 0 && boolCount > 0
                    ? $"\u2714 \u5DF2\u8F09\u5165 {rules.Count} \u689D\u898F\u5247 ({checkCount} \u6AA2\u67E5 + {boolCount} \u5E03\u6797)"
                    : $"\u2714 \u5DF2\u8F09\u5165 {rules.Count} \u689D\u898F\u5247";
                lblRuleStatus.Text = detail;
                lblRuleStatus.ForeColor = Color.FromArgb(46, 125, 50);
            }
        }

        // ═══════════════════════════════════════════
        //  START VERIFICATION (one-click)
        // ═══════════════════════════════════════════

        private void BtnStartVerify_Click(object? sender, EventArgs e)
        {
            // Step 1: Parse
            BtnParse_Click(sender, e);
            if (rules.Count == 0)
            {
                MessageBox.Show(
                    "\u7121\u6CD5\u9A57\u8B49\uFF1A\u8ACB\u5148\u8F38\u5165\u4E26\u89E3\u6790 SVRF \u898F\u5247\u3002",
                    "\u63D0\u793A", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Step 2: Check shapes exist
            int totalShapes = layers.Sum(l => l.Shapes.Count);
            if (totalShapes == 0)
            {
                MessageBox.Show(
                    "\u7121\u6CD5\u9A57\u8B49\uFF1A\u756B\u5E03\u4E0A\u6C92\u6709\u5716\u5F62\u3002\u8ACB\u5148\u5728\u5716\u5C64\u4E0A\u7E6A\u88FD\u77E9\u5F62\u3002",
                    "\u63D0\u793A", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Step 3: Run DRC
            violations = engine.Check(layers, rules);
            SyncLayerComboBox();
            RefreshViolations();
            canvas.Invalidate();

            // Step 4: Show result summary
            if (violations.Count == 0)
            {
                MessageBox.Show(
                    $"\u2705 \u9A57\u8B49\u5B8C\u6210\uFF01\n\n" +
                    $"\u898F\u5247\u6578: {rules.Count}\n" +
                    $"\u5716\u5F62\u6578: {totalShapes}\n" +
                    $"\u9055\u898F\u6578: 0\n\n" +
                    $"\u6240\u6709\u898F\u5247\u6AA2\u67E5\u901A\u904E\u3002",
                    "DRC \u9A57\u8B49\u7D50\u679C", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"\u26A0 \u9A57\u8B49\u5B8C\u6210\uFF01\n\n" +
                    $"\u898F\u5247\u6578: {rules.Count}\n" +
                    $"\u5716\u5F62\u6578: {totalShapes}\n" +
                    $"\u9055\u898F\u6578: {violations.Count}\n\n" +
                    $"\u8ACB\u67E5\u770B\u4E0B\u65B9\u9055\u898F\u7D50\u679C\u8868\u683C\u3002",
                    "DRC \u9A57\u8B49\u7D50\u679C", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ═══════════════════════════════════════════
        //  RUN DRC
        // ═══════════════════════════════════════════

        private void BtnRunDrc_Click(object? sender, EventArgs e)
        {
            if (rules.Count == 0)
            {
                MessageBox.Show("\u8ACB\u5148\u89E3\u6790\u898F\u5247\uFF01", "\u63D0\u793A",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            violations = engine.Check(layers, rules);
            SyncLayerComboBox();
            RefreshViolations();
            canvas.Invalidate();
            if (violations.Count == 0)
                MessageBox.Show("\u2705 \u672A\u767C\u73FE\u9055\u898F\uFF01\u6240\u6709\u898F\u5247\u6AA2\u67E5\u901A\u904E\u3002",
                    "DRC \u5B8C\u6210", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SyncLayerComboBox()
        {
            int sel = cboLayer.SelectedIndex;
            var existing = new HashSet<string>();
            for (int i = 0; i < cboLayer.Items.Count; i++)
                existing.Add(cboLayer.Items[i]?.ToString() ?? "");
            foreach (var layer in layers)
            {
                if (!existing.Contains(layer.Name))
                    cboLayer.Items.Add(layer.Name);
            }
            if (sel >= 0 && sel < cboLayer.Items.Count)
                cboLayer.SelectedIndex = sel;
            UpdateShapeCount();
        }

        private void RefreshViolations()
        {
            dgvViolations.Rows.Clear();
            foreach (var v in violations)
                dgvViolations.Rows.Add(
                    v.Rule.Command.ToString(),
                    v.Rule.OriginalText,
                    $"({v.Location.X:F1}, {v.Location.Y:F1})",
                    v.Description);
            lblViolationCount.Text = $"\u5171 {violations.Count} \u500B\u9055\u898F";
            lblViolationCount.ForeColor = violations.Count > 0
                ? Color.FromArgb(229, 57, 53) : Color.FromArgb(46, 125, 50);
        }

        // ═══════════════════════════════════════════
        //  CLEAR
        // ═══════════════════════════════════════════

        private void BtnClearShapes_Click(object? sender, EventArgs e)
        {
            foreach (var layer in layers)
            {
                foreach (var shape in layer.Shapes)
                    undoStack.Push(new UndoAction(UndoType.RemoveShape, layer.Name, shape));
                layer.Shapes.Clear();
            }
            redoStack.Clear();
            violations.Clear();
            dgvViolations.Rows.Clear();
            UpdateShapeCount();
            lblViolationCount.Text = "";
            canvas.Invalidate();
        }

        private void BtnClearAll_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "\u78BA\u5B9A\u8981\u6E05\u9664\u6240\u6709\u8CC7\u6599\uFF08\u542B\u898F\u5247\u3001\u5716\u5C64\u3001\u5716\u5F62\uFF09\u55CE\uFF1F",
                "\u78BA\u8A8D\u6E05\u9664",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                layers.Clear();
                rules.Clear();
                violations.Clear();
                undoStack.Clear();
                redoStack.Clear();
                cboLayer.Items.Clear();
                dgvViolations.Rows.Clear();
                txtRules.Text = "";
                colorIndex = 0;
                lblRuleStatus.Text = "";
                lblViolationCount.Text = "";
                UpdateShapeCount();
                AddDefaultLayers();
                canvas.Invalidate();
            }
        }

        private void BtnSample_Click(object? sender, EventArgs e)
        {
            txtRules.Text =
                "// Sample SVRF Rules\r\n" +
                "WIDTH M1 < 2\r\n" +
                "SPACE M1 < 1.5\r\n" +
                "SPACE M1 M2 < 1\r\n" +
                "WIDTH M2 < 1.5\r\n" +
                "EXT M1 M2 < 1 REGION\r\n" +
                "AREA M1 < 1\r\n" +
                "\r\n" +
                "// Boolean Operations\r\n" +
                "AND M1 M2 -> M1_AND_M2\r\n" +
                "OR M1 M2 -> M1_OR_M2\r\n" +
                "NOT M1 -> NOT_M1";
            BtnParse_Click(sender, e);
        }
    }
}
