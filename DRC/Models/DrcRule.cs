namespace DRC.Models;

public class DrcRule
{
    public DrcCommandType Command { get; set; }
    public string Layer1 { get; set; } = string.Empty;
    public string? Layer2 { get; set; }
    public string Operator { get; set; } = "<";
    public float Value { get; set; }
    public bool IsRegion { get; set; }
    public string? OutputLayer { get; set; }
    public string OriginalText { get; set; } = string.Empty;
    public int LineNumber { get; set; }

    public override string ToString() => OriginalText;
}
