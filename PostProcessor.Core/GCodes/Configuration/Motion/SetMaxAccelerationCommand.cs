using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Configuration.Motion;

/// <summary>
/// Represents an M201 set print max acceleration command.
/// Sets maximum acceleration limits for each axis.
///
/// Examples:
/// - M201 X1000 Y1000 Z100 E5000 (all axes)
/// - M201 X500 Y500 (just X and Y axes)
/// - M201 E10000 (just extruder)
/// </summary>
public class SetMaxAccelerationCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Maximum acceleration for X axis in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? X { get; private set; }

    /// <summary>
    /// Maximum acceleration for Y axis in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? Y { get; private set; }

    /// <summary>
    /// Maximum acceleration for Z axis in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? Z { get; private set; }

    /// <summary>
    /// Maximum acceleration for E (extruder) axis in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? E { get; private set; }

    /// <summary>
    /// Constructs a SetMaxAccelerationCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M201 command to parse.</param>
    public SetMaxAccelerationCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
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
            return "(config) Set Max Acceleration (no parameters)";

        return $"(config) Set Max Acceleration [{string.Join("] [", parts)}]";
    }
}
