using DRC.Models;

namespace DRC.Parser;

public class SvrfParser
{
    private static readonly HashSet<string> Operators = ["<", "<=", ">", ">=", "=="];

    public (List<DrcRule> Rules, List<string> Errors) Parse(string text)
    {
        var rules = new List<DrcRule>();
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(text))
            return (rules, errors);

        var lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//"))
                continue;

            try
            {
                var rule = ParseLine(line, i + 1);
                if (rule != null)
                    rules.Add(rule);
            }
            catch (Exception ex)
            {
                errors.Add($"Line {i + 1}: {ex.Message}");
            }
        }

        return (rules, errors);
    }

    private DrcRule? ParseLine(string line, int lineNumber)
    {
        var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 2)
            throw new FormatException("Insufficient tokens in rule");

        var command = ParseCommand(tokens[0]);
        var rule = new DrcRule
        {
            Command = command,
            OriginalText = line,
            LineNumber = lineNumber
        };

        int idx = 1;

        // ── Boolean commands: AND / OR / NOT ──
        if (command is DrcCommandType.And or DrcCommandType.Or)
        {
            if (idx >= tokens.Length) throw new FormatException("Missing first layer");
            rule.Layer1 = tokens[idx++];
            if (idx >= tokens.Length) throw new FormatException("Missing second layer");
            rule.Layer2 = tokens[idx++];
            ParseOutputLayer(tokens, ref idx, rule,
                $"{rule.Layer1}_{command.ToString().ToUpper()}_{rule.Layer2}");
            return rule;
        }

        if (command is DrcCommandType.Not)
        {
            if (idx >= tokens.Length) throw new FormatException("Missing layer");
            rule.Layer1 = tokens[idx++];
            ParseOutputLayer(tokens, ref idx, rule, $"NOT_{rule.Layer1}");
            return rule;
        }

        // ── DRC check commands ──

        // First layer (required)
        if (idx >= tokens.Length)
            throw new FormatException("Missing layer name");
        rule.Layer1 = tokens[idx++];

        // Second layer (for two-layer commands: SPACE, EXT, INT, ENC, OVERLAP)
        if (command is DrcCommandType.Space or DrcCommandType.Ext or DrcCommandType.Int
            or DrcCommandType.Enc or DrcCommandType.Overlap)
        {
            if (idx < tokens.Length && !Operators.Contains(tokens[idx])
                && !IsReserved(tokens[idx]))
            {
                rule.Layer2 = tokens[idx++];
            }
        }

        // Operator and value
        if (idx < tokens.Length && Operators.Contains(tokens[idx]))
        {
            rule.Operator = tokens[idx++];
            if (idx < tokens.Length && float.TryParse(tokens[idx],
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out float value))
            {
                rule.Value = value;
                idx++;
            }
        }

        // Trailing keywords: REGION, -> OutputLayer
        while (idx < tokens.Length)
        {
            if (tokens[idx].Equals("REGION", StringComparison.OrdinalIgnoreCase))
            {
                rule.IsRegion = true;
                idx++;
            }
            else if (tokens[idx] == "->")
            {
                idx++;
                if (idx < tokens.Length)
                    rule.OutputLayer = tokens[idx++];
            }
            else
            {
                idx++;
            }
        }

        return rule;
    }

    private static void ParseOutputLayer(string[] tokens, ref int idx, DrcRule rule, string defaultName)
    {
        while (idx < tokens.Length)
        {
            if (tokens[idx].Equals("REGION", StringComparison.OrdinalIgnoreCase))
            {
                rule.IsRegion = true;
                idx++;
            }
            else if (tokens[idx] == "->")
            {
                idx++;
                if (idx < tokens.Length)
                    rule.OutputLayer = tokens[idx++];
            }
            else
            {
                idx++;
            }
        }
        rule.OutputLayer ??= defaultName;
    }

    private static DrcCommandType ParseCommand(string token) =>
        token.ToUpperInvariant() switch
        {
            "WIDTH" or "W" => DrcCommandType.Width,
            "SPACE" or "SPACING" or "S" => DrcCommandType.Space,
            "EXT" or "EXTERNAL" => DrcCommandType.Ext,
            "INT" or "INTERNAL" or "NOTCH" => DrcCommandType.Int,
            "ENC" or "ENCLOSURE" => DrcCommandType.Enc,
            "OVERLAP" => DrcCommandType.Overlap,
            "AREA" => DrcCommandType.Area,
            "DENSITY" => DrcCommandType.Density,
            "AND" => DrcCommandType.And,
            "OR" => DrcCommandType.Or,
            "NOT" => DrcCommandType.Not,
            _ => throw new FormatException($"Unknown command: '{token}'")
        };

    private static bool IsReserved(string token) =>
        token.Equals("REGION", StringComparison.OrdinalIgnoreCase) || token == "->";
}
