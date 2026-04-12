namespace DRC.Models;

public class Shape
{
    public Shape(string layerName, RectangleF bounds)
    {
        LayerName = layerName;
        Bounds = NormalizeBounds(bounds);
    }

    public string LayerName { get; set; }
    public RectangleF Bounds { get; set; }
    public bool IsSelected { get; set; }

    public float ShapeWidth => Bounds.Width;
    public float ShapeHeight => Bounds.Height;
    public float Area => Bounds.Width * Bounds.Height;
    public float MinDimension => Math.Min(Bounds.Width, Bounds.Height);
    public PointF Center => new(Bounds.X + Bounds.Width / 2f, Bounds.Y + Bounds.Height / 2f);

    public float DistanceTo(Shape other)
    {
        float dx = Math.Max(0, Math.Max(Bounds.Left - other.Bounds.Right, other.Bounds.Left - Bounds.Right));
        float dy = Math.Max(0, Math.Max(Bounds.Top - other.Bounds.Bottom, other.Bounds.Top - Bounds.Bottom));
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }

    public bool Contains(Shape inner) => Bounds.Contains(inner.Bounds);
    public bool Overlaps(Shape other) => Bounds.IntersectsWith(other.Bounds);

    public float EnclosureIn(Shape outer)
    {
        if (!outer.Bounds.Contains(Bounds)) return -1f;
        float left = Bounds.Left - outer.Bounds.Left;
        float right = outer.Bounds.Right - Bounds.Right;
        float top = Bounds.Top - outer.Bounds.Top;
        float bottom = outer.Bounds.Bottom - Bounds.Bottom;
        return Math.Min(Math.Min(left, right), Math.Min(top, bottom));
    }

    public bool HitTest(PointF point) => Bounds.Contains(point);

    public void Offset(float dx, float dy)
    {
        var b = Bounds;
        b.Offset(dx, dy);
        Bounds = b;
    }

    private static RectangleF NormalizeBounds(RectangleF rect)
    {
        float x = rect.Width < 0 ? rect.X + rect.Width : rect.X;
        float y = rect.Height < 0 ? rect.Y + rect.Height : rect.Y;
        return new RectangleF(x, y, Math.Abs(rect.Width), Math.Abs(rect.Height));
    }
}
