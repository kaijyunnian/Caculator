using DRC.Controls;
using DRC.Engine;
using DRC.Models;
using DRC.Parser;

namespace DRC.Forms;

public partial class MainForm : Form
{
    private static readonly Color[] LayerColors =
    [
        Color.CornflowerBlue, Color.Coral, Color.MediumSeaGreen, Color.Gold,
        Color.MediumOrchid, Color.Turquoise, Color.OrangeRed, Color.DeepPink,
        Color.LimeGreen, Color.DodgerBlue
    ];

    private readonly SvrfParser _parser = new();
    private readonly DrcEngine _engine = new();
    private int _colorIndex;

    public MainForm()
    {
        InitializeComponent();
        InitializeDefaultLayers();
        InitializeDefaultRules();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        layoutPanel.FitAll();
    }

    private void InitializeDefaultLayers()
    {
        AddLayer("Metal1");
        AddLayer("Metal2");
        AddLayer("Poly");
        if (activeLayerCombo.Items.Count > 0)
            activeLayerCombo.SelectedIndex = 0;
    }

    private void InitializeDefaultRules()
    {
        rulesTextBox.Text =
@"// DRC Rules (SVRF Format)
// Syntax: COMMAND Layer [Layer2] <op> <value> [REGION]
//
// Commands: WIDTH, SPACE, EXT, INT, ENC, OVERLAP, AREA, DENSITY
// Aliases:  W, S, SPACING, EXTERNAL, INTERNAL, NOTCH, ENCLOSURE

WIDTH Metal1 < 0.5
SPACE Metal1 < 0.3
EXT Metal1 Metal2 < 0.2
ENC Metal1 Metal2 < 0.1
AREA Metal1 < 0.25";
    }

    private void AddLayer(string name)
    {
        if (layoutPanel.Layers.Any(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return;
        var color = LayerColors[_colorIndex++ % LayerColors.Length];
        var layer = new Layer(name, color);
        layoutPanel.Layers.Add(layer);
        layerListBox.Items.Add(layer);
        activeLayerCombo.Items.Add(name);
    }

    private void AddLayerButton_Click(object? sender, EventArgs e)
    {
        var name = layerNameTextBox.Text.Trim();
        if (string.IsNullOrEmpty(name)) return;
        AddLayer(name);
        layerNameTextBox.Clear();
    }

    private void RemoveLayerButton_Click(object? sender, EventArgs e)
    {
        if (layerListBox.SelectedItem is not Layer layer) return;
        layoutPanel.Layers.Remove(layer);
        layerListBox.Items.Remove(layer);
        activeLayerCombo.Items.Remove(layer.Name);
        layoutPanel.Invalidate();
        RunDrc();
    }

    private void DrawButton_Click(object? sender, EventArgs e)
    {
        drawButton.Checked = true; selectButton.Checked = false;
        layoutPanel.ToolMode = ToolMode.Draw;
    }

    private void SelectButton_Click(object? sender, EventArgs e)
    {
        selectButton.Checked = true; drawButton.Checked = false;
        layoutPanel.ToolMode = ToolMode.Select;
    }

    private void ActiveLayerCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (activeLayerCombo.SelectedItem is string name)
            layoutPanel.ActiveLayerName = name;
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        foreach (var layer in layoutPanel.Layers) layer.Shapes.Clear();
        layoutPanel.Invalidate();
        RunDrc();
    }

    private void NewMenuItem_Click(object? sender, EventArgs e) => ClearButton_Click(sender, e);

    private void LayerListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        e.DrawBackground();
        var layer = (Layer)layerListBox.Items[e.Index];
        var cr = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 3, 16, e.Bounds.Height - 6);
        using var b = new SolidBrush(layer.Color);
        e.Graphics.FillRectangle(b, cr);
        e.Graphics.DrawRectangle(Pens.Gray, cr);
        var tc = (e.State & DrawItemState.Selected) != 0 ? Color.White : e.ForeColor;
        using var tb = new SolidBrush(tc);
        e.Graphics.DrawString($"{layer.Name} ({layer.Shapes.Count})", e.Font!, tb,
            new Rectangle(cr.Right + 6, e.Bounds.Y, e.Bounds.Width - cr.Right - 10, e.Bounds.Height),
            new StringFormat { LineAlignment = StringAlignment.Center });
        e.DrawFocusRectangle();
    }

    private void LayoutPanel_LayoutChanged(object? sender, EventArgs e)
    {
        layerListBox.Invalidate();
        drcTimer.Stop();
        drcTimer.Start();
    }

    private void LayoutPanel_SelectionChanged(object? sender, Shape? shape)
    {
        statusLabel.Text = shape != null
            ? $"Selected: {shape.LayerName} [{shape.Bounds.X:F2}, {shape.Bounds.Y:F2}, {shape.ShapeWidth:F2} x {shape.ShapeHeight:F2}]"
            : "Ready";
    }

    private void RulesTextBox_TextChanged(object? sender, EventArgs e)
    {
        drcTimer.Stop();
        drcTimer.Start();
    }

    private void RunDrcButton_Click(object? sender, EventArgs e) => RunDrc();
    private void DrcTimer_Tick(object? sender, EventArgs e) { drcTimer.Stop(); RunDrc(); }

    private void RunDrc()
    {
        var (rules, errors) = _parser.Parse(rulesTextBox.Text);
        var violations = _engine.Check(layoutPanel.Layers, rules);

        violationsGrid.Rows.Clear();
        foreach (var err in errors)
            violationsGrid.Rows.Add("Parse Error", err, "");
        foreach (var v in violations)
            violationsGrid.Rows.Add(v.Rule.Command.ToString(), v.Description, $"({v.Location.X:F2}, {v.Location.Y:F2})");

        layoutPanel.SetViolations(violations);
        statusLabel.Text = violations.Count > 0
            ? $"DRC: {violations.Count} violation(s)"
            : errors.Count > 0 ? $"DRC: {errors.Count} parse error(s)" : "DRC: Clean ✓";
    }
}
