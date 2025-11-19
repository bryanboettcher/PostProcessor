using System.Collections.Generic;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Configuration.Motion;

/// <summary>
/// Represents an M203 set max feedrate command.
/// Sets maximum feedrate values for X, Y, Z, and E axes.
///
/// Examples:
/// - M203 X500 Y500 Z10 E50 (set all axes)
/// - M203 X300 (set only X axis)
/// - M203 Z5 E45 (set Z and E axes)
/// </summary>
public class SetMaxFeedrateCommand : ExtendedCommandGCode
{
    /// <summary>
    /// X axis max feedrate in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? X { get; private set; }

    /// <summary>
    /// Y axis max feedrate in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? Y { get; private set; }

    /// <summary>
    /// Z axis max feedrate in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? Z { get; private set; }

    /// <summary>
    /// E axis max feedrate in mm/s.
    /// Null if not specified.
    /// </summary>
    public decimal? E { get; private set; }

    /// <summary>
    /// Constructs a SetMaxFeedrateCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M203 command to parse.</param>
    public SetMaxFeedrateCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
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

        if (parts.Count == 0)
            return "(config) Set Max Feedrate (no parameters)";

        return $"(config) Set Max Feedrate [{string.Join("] [", parts)}]";
    }
}
