namespace DRC.Models;

public class Layer
{
    public Layer(string name, Color color)
    {
        Name = name;
        Color = color;
    }

    public string Name { get; set; }
    public Color Color { get; set; }
    public List<Shape> Shapes { get; } = [];
    public bool Visible { get; set; } = true;

    public override string ToString() => Name;
}
