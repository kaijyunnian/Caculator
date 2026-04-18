using DRC.Models;

namespace DRC.Engine;

public class DrcEngine
{
    public List<DrcViolation> Check(List<Layer> layers, List<DrcRule> rules)
    {
        var violations = new List<DrcViolation>();
        var layerMap = new Dictionary<string, Layer>(StringComparer.OrdinalIgnoreCase);
        foreach (var layer in layers)
            layerMap[layer.Name] = layer;

        foreach (var rule in rules)
        {
            switch (rule.Command)
            {
                case DrcCommandType.And:
                    ExecuteAnd(layerMap, rule, layers);
                    break;
                case DrcCommandType.Or:
                    ExecuteOr(layerMap, rule, layers);
                    break;
                case DrcCommandType.Not:
                    ExecuteNot(layerMap, rule, layers);
                    break;
                default:
                    violations.AddRange(rule.Command switch
                    {
                        DrcCommandType.Width => CheckWidth(layerMap, rule),
                        DrcCommandType.Space => CheckSpace(layerMap, rule),
                        DrcCommandType.Ext => CheckExt(layerMap, rule),
                        DrcCommandType.Int => CheckInt(layerMap, rule),
                        DrcCommandType.Enc => CheckEnc(layerMap, rule),
                        DrcCommandType.Overlap => CheckOverlap(layerMap, rule),
                        DrcCommandType.Area => CheckArea(layerMap, rule),
                        DrcCommandType.Density => CheckDensity(layerMap, rule),
                        _ => []
                    });
                    break;
            }
        }

        return violations;
    }

    // ═══════════════════════════════════════════
    //  BOOLEAN OPERATIONS
    // ═══════════════════════════════════════════

    private static void ExecuteAnd(Dictionary<string, Layer> layerMap, DrcRule rule, List<Layer> layers)
    {
        if (!layerMap.TryGetValue(rule.Layer1, out var layer1)) return;
        if (rule.Layer2 == null || !layerMap.TryGetValue(rule.Layer2, out var layer2)) return;
        string outName = rule.OutputLayer ?? $"{rule.Layer1}_AND_{rule.Layer2}";

        var outLayer = GetOrCreateLayer(layerMap, layers, outName, Color.FromArgb(255, 215, 0));
        outLayer.Shapes.Clear();

        foreach (var s1 in layer1.Shapes)
        {
            foreach (var s2 in layer2.Shapes)
            {
                if (s1.Overlaps(s2))
                {
                    var inter = RectangleF.Intersect(s1.Bounds, s2.Bounds);
                    if (inter.Width > 0 && inter.Height > 0)
                        outLayer.Shapes.Add(new Shape(outName, inter));
                }
            }
        }
    }

    private static void ExecuteOr(Dictionary<string, Layer> layerMap, DrcRule rule, List<Layer> layers)
    {
        if (!layerMap.TryGetValue(rule.Layer1, out var layer1)) return;
        if (rule.Layer2 == null || !layerMap.TryGetValue(rule.Layer2, out var layer2)) return;
        string outName = rule.OutputLayer ?? $"{rule.Layer1}_OR_{rule.Layer2}";

        var outLayer = GetOrCreateLayer(layerMap, layers, outName, Color.FromArgb(0, 255, 127));
        outLayer.Shapes.Clear();

        foreach (var s in layer1.Shapes)
            outLayer.Shapes.Add(new Shape(outName, s.Bounds));
        foreach (var s in layer2.Shapes)
            outLayer.Shapes.Add(new Shape(outName, s.Bounds));
    }

    private static void ExecuteNot(Dictionary<string, Layer> layerMap, DrcRule rule, List<Layer> layers)
    {
        if (!layerMap.TryGetValue(rule.Layer1, out var layer)) return;
        string outName = rule.OutputLayer ?? $"NOT_{rule.Layer1}";

        var outLayer = GetOrCreateLayer(layerMap, layers, outName, Color.FromArgb(255, 105, 180));
        outLayer.Shapes.Clear();

        // Compute bounding box of all shapes in the layer
        if (layer.Shapes.Count == 0) return;

        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        foreach (var s in layer.Shapes)
        {
            minX = Math.Min(minX, s.Bounds.Left);
            minY = Math.Min(minY, s.Bounds.Top);
            maxX = Math.Max(maxX, s.Bounds.Right);
            maxY = Math.Max(maxY, s.Bounds.Bottom);
        }

        // Expand bounding box by 20% margin
        float mx = (maxX - minX) * 0.2f;
        float my = (maxY - minY) * 0.2f;
        var bbox = new RectangleF(minX - mx, minY - my, (maxX - minX) + 2 * mx, (maxY - minY) + 2 * my);

        // Subtract each shape from the bounding box using scanline decomposition
        var regions = new List<RectangleF> { bbox };
        foreach (var s in layer.Shapes)
            regions = SubtractRect(regions, s.Bounds);

        foreach (var r in regions)
        {
            if (r.Width > 0.001f && r.Height > 0.001f)
                outLayer.Shapes.Add(new Shape(outName, r));
        }
    }

    private static List<RectangleF> SubtractRect(List<RectangleF> regions, RectangleF cut)
    {
        var result = new List<RectangleF>();
        foreach (var r in regions)
        {
            if (!r.IntersectsWith(cut))
            {
                result.Add(r);
                continue;
            }
            // Top strip
            if (cut.Top > r.Top)
                result.Add(new RectangleF(r.Left, r.Top, r.Width, cut.Top - r.Top));
            // Bottom strip
            if (cut.Bottom < r.Bottom)
                result.Add(new RectangleF(r.Left, cut.Bottom, r.Width, r.Bottom - cut.Bottom));
            // Left strip (between top/bottom cuts)
            float midTop = Math.Max(r.Top, cut.Top);
            float midBot = Math.Min(r.Bottom, cut.Bottom);
            if (midBot > midTop)
            {
                if (cut.Left > r.Left)
                    result.Add(new RectangleF(r.Left, midTop, cut.Left - r.Left, midBot - midTop));
                if (cut.Right < r.Right)
                    result.Add(new RectangleF(cut.Right, midTop, r.Right - cut.Right, midBot - midTop));
            }
        }
        return result;
    }

    private static Layer GetOrCreateLayer(Dictionary<string, Layer> layerMap, List<Layer> layers, string name, Color color)
    {
        if (layerMap.TryGetValue(name, out var existing))
            return existing;
        var layer = new Layer(name, color);
        layers.Add(layer);
        layerMap[name] = layer;
        return layer;
    }

    private static List<DrcViolation> CheckWidth(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer)) return violations;

        foreach (var shape in layer.Shapes)
        {
            if (Violates(shape.MinDimension, rule.Operator, rule.Value))
            {
                violations.Add(new DrcViolation
                {
                    Rule = rule,
                    Location = shape.Center,
                    Region = shape.Bounds,
                    Shape1 = shape,
                    Description = $"WIDTH violation on {rule.Layer1}: min dimension {shape.MinDimension:F3} {rule.Operator} {rule.Value}"
                });
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckSpace(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer)) return violations;

        var shapes = layer.Shapes;
        for (int i = 0; i < shapes.Count; i++)
        {
            for (int j = i + 1; j < shapes.Count; j++)
            {
                if (shapes[i].Overlaps(shapes[j])) continue;
                float dist = shapes[i].DistanceTo(shapes[j]);
                if (Violates(dist, rule.Operator, rule.Value))
                {
                    violations.Add(new DrcViolation
                    {
                        Rule = rule,
                        Location = Midpoint(shapes[i].Center, shapes[j].Center),
                        Region = RectangleF.Union(shapes[i].Bounds, shapes[j].Bounds),
                        Shape1 = shapes[i],
                        Shape2 = shapes[j],
                        Description = $"SPACE violation on {rule.Layer1}: distance {dist:F3} {rule.Operator} {rule.Value}"
                    });
                }
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckExt(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer1)) return violations;
        if (rule.Layer2 == null || !layers.TryGetValue(rule.Layer2, out var layer2)) return violations;

        foreach (var s1 in layer1.Shapes)
        {
            foreach (var s2 in layer2.Shapes)
            {
                if (s1.Overlaps(s2)) continue;
                float dist = s1.DistanceTo(s2);
                if (Violates(dist, rule.Operator, rule.Value))
                {
                    violations.Add(new DrcViolation
                    {
                        Rule = rule,
                        Location = Midpoint(s1.Center, s2.Center),
                        Region = RectangleF.Union(s1.Bounds, s2.Bounds),
                        Shape1 = s1,
                        Shape2 = s2,
                        Description = $"EXT violation: {rule.Layer1}-{rule.Layer2} distance {dist:F3} {rule.Operator} {rule.Value}"
                    });
                }
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckInt(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer)) return violations;

        var shapes = layer.Shapes;
        for (int i = 0; i < shapes.Count; i++)
        {
            for (int j = i + 1; j < shapes.Count; j++)
            {
                if (shapes[i].Overlaps(shapes[j])) continue;
                float dist = shapes[i].DistanceTo(shapes[j]);
                if (Violates(dist, rule.Operator, rule.Value))
                {
                    violations.Add(new DrcViolation
                    {
                        Rule = rule,
                        Location = Midpoint(shapes[i].Center, shapes[j].Center),
                        Region = RectangleF.Union(shapes[i].Bounds, shapes[j].Bounds),
                        Shape1 = shapes[i],
                        Shape2 = shapes[j],
                        Description = $"INT violation on {rule.Layer1}: internal distance {dist:F3} {rule.Operator} {rule.Value}"
                    });
                }
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckEnc(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var outerLayer)) return violations;
        if (rule.Layer2 == null || !layers.TryGetValue(rule.Layer2, out var innerLayer)) return violations;

        foreach (var inner in innerLayer.Shapes)
        {
            float bestEnc = -1f;
            Shape? bestOuter = null;

            foreach (var outer in outerLayer.Shapes)
            {
                float enc = inner.EnclosureIn(outer);
                if (enc > bestEnc)
                {
                    bestEnc = enc;
                    bestOuter = outer;
                }
            }

            if (bestEnc < 0)
            {
                violations.Add(new DrcViolation
                {
                    Rule = rule,
                    Location = inner.Center,
                    Region = inner.Bounds,
                    Shape2 = inner,
                    Description = $"ENC violation: {rule.Layer2} not enclosed by any {rule.Layer1}"
                });
            }
            else if (Violates(bestEnc, rule.Operator, rule.Value))
            {
                violations.Add(new DrcViolation
                {
                    Rule = rule,
                    Location = inner.Center,
                    Region = inner.Bounds,
                    Shape1 = bestOuter,
                    Shape2 = inner,
                    Description = $"ENC violation: {rule.Layer2} in {rule.Layer1} enclosure {bestEnc:F3} {rule.Operator} {rule.Value}"
                });
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckOverlap(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer1)) return violations;
        if (rule.Layer2 == null || !layers.TryGetValue(rule.Layer2, out var layer2)) return violations;

        foreach (var s1 in layer1.Shapes)
        {
            foreach (var s2 in layer2.Shapes)
            {
                if (s1.Overlaps(s2))
                {
                    var overlap = RectangleF.Intersect(s1.Bounds, s2.Bounds);
                    violations.Add(new DrcViolation
                    {
                        Rule = rule,
                        Location = new PointF(overlap.X + overlap.Width / 2, overlap.Y + overlap.Height / 2),
                        Region = overlap,
                        Shape1 = s1,
                        Shape2 = s2,
                        Description = $"OVERLAP violation: {rule.Layer1} and {rule.Layer2} overlap"
                    });
                }
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckArea(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer)) return violations;

        foreach (var shape in layer.Shapes)
        {
            if (Violates(shape.Area, rule.Operator, rule.Value))
            {
                violations.Add(new DrcViolation
                {
                    Rule = rule,
                    Location = shape.Center,
                    Region = shape.Bounds,
                    Shape1 = shape,
                    Description = $"AREA violation on {rule.Layer1}: area {shape.Area:F3} {rule.Operator} {rule.Value}"
                });
            }
        }
        return violations;
    }

    private static List<DrcViolation> CheckDensity(Dictionary<string, Layer> layers, DrcRule rule)
    {
        var violations = new List<DrcViolation>();
        if (!layers.TryGetValue(rule.Layer1, out var layer)) return violations;
        if (layer.Shapes.Count == 0) return violations;

        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        float totalShapeArea = 0;

        foreach (var shape in layer.Shapes)
        {
            minX = Math.Min(minX, shape.Bounds.Left);
            minY = Math.Min(minY, shape.Bounds.Top);
            maxX = Math.Max(maxX, shape.Bounds.Right);
            maxY = Math.Max(maxY, shape.Bounds.Bottom);
            totalShapeArea += shape.Area;
        }

        float boundingArea = (maxX - minX) * (maxY - minY);
        if (boundingArea <= 0) return violations;

        float density = totalShapeArea / boundingArea;
        if (Violates(density, rule.Operator, rule.Value))
        {
            violations.Add(new DrcViolation
            {
                Rule = rule,
                Location = new PointF((minX + maxX) / 2, (minY + maxY) / 2),
                Region = new RectangleF(minX, minY, maxX - minX, maxY - minY),
                Description = $"DENSITY violation on {rule.Layer1}: density {density:P1} {rule.Operator} {rule.Value}"
            });
        }
        return violations;
    }

    private static bool Violates(float actual, string op, float threshold) =>
        op switch
        {
            "<" => actual < threshold,
            "<=" => actual <= threshold,
            ">" => actual > threshold,
            ">=" => actual >= threshold,
            "==" => Math.Abs(actual - threshold) < 0.0001f,
            _ => false
        };

    private static PointF Midpoint(PointF a, PointF b) =>
        new((a.X + b.X) / 2f, (a.Y + b.Y) / 2f);
}
