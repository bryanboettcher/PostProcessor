using System.Collections.Generic;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Configuration;

/// <summary>
/// Represents an M205 advanced settings command.
/// Sets jerk values and other motion planning parameters.
///
/// Examples:
/// - M205 X10 Y10 Z0.4 E5 (set jerk for each axis)
/// - M205 S0 B30000 T30000 (set min segment time and feedrates)
/// - M205 J0.013 (set junction deviation for Marlin 2.x)
/// </summary>
[GCodeCommand("M205", "Advanced Settings",
    "Sets jerk values and advanced motion planning parameters",
    FirmwareSupport.Marlin,
    CommandCategory.Configuration)]
public class AdvancedSettingsCommand : ExtendedCommandGCode
{
    /// <summary>
    /// X axis jerk in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? X { get; private set; }

    /// <summary>
    /// Y axis jerk in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? Y { get; private set; }

    /// <summary>
    /// Z axis jerk in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? Z { get; private set; }

    /// <summary>
    /// E axis jerk in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? E { get; private set; }

    /// <summary>
    /// Minimum segment time in microseconds.
    /// Null if not specified.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Minimum feedrate for print moves in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? B { get; private set; }

    /// <summary>
    /// Minimum feedrate for travel moves in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? T { get; private set; }

    /// <summary>
    /// Junction deviation in mm (Marlin 2.x with junction deviation enabled).
    /// Null if not specified.
    /// </summary>
    public decimal? J { get; private set; }

    /// <summary>
    /// Constructs an AdvancedSettingsCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M205 command to parse.</param>
    public AdvancedSettingsCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        ParseParameters();
    }

    private void ParseParameters()
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var key = char.ToUpper(param[0]);

            if (!decimal.TryParse(param[1..], out var value))
                continue;

            switch (key)
            {
                case 'X':
                    X = value;
                    break;
                case 'Y':
                    Y = value;
                    break;
                case 'Z':
                    Z = value;
                    break;
                case 'E':
                    E = value;
                    break;
                case 'S':
                    S = value;
                    break;
                case 'B':
                    B = value;
                    break;
                case 'T':
                    T = value;
                    break;
                case 'J':
                    J = value;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var parts = new List<string>();

        if (X.HasValue) parts.Add($"X={X}");
        if (Y.HasValue) parts.Add($"Y={Y}");
        if (Z.HasValue) parts.Add($"Z={Z}");
        if (E.HasValue) parts.Add($"E={E}");
        if (S.HasValue) parts.Add($"S={S}");
        if (B.HasValue) parts.Add($"B={B}");
        if (T.HasValue) parts.Add($"T={T}");
        if (J.HasValue) parts.Add($"J={J}");

        if (parts.Count == 0)
            return "(config) Advanced Settings (no parameters)";

        return $"(config) Advanced Settings [{string.Join("] [", parts)}]";
    }
}
