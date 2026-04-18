namespace DRC.Models;

public class DrcViolation
{
    public DrcRule Rule { get; set; } = null!;
    public PointF Location { get; set; }
    public RectangleF Region { get; set; }
    public string Description { get; set; } = string.Empty;
    public Shape? Shape1 { get; set; }
    public Shape? Shape2 { get; set; }
}
