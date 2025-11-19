using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.MotionControl;

/// <summary>
/// Represents an M204 set acceleration command.
/// Sets acceleration values for print moves, retract moves, and travel moves.
///
/// Examples:
/// - M204 P1000 R1500 T1200 (modern format with separate acceleration values)
/// - M204 S800 (legacy format, sets both P and R to 800)
/// - M204 P1000 T2000 (just print and travel acceleration)
/// </summary>
[GCodeCommand("M204", "Set Acceleration",
    "Sets acceleration for print, retract, and travel moves",
    FirmwareSupport.All,
    CommandCategory.Motion)]
public class SetAccelerationCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Print acceleration in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? P { get; private set; }

    /// <summary>
    /// Retract acceleration in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? R { get; private set; }

    /// <summary>
    /// Travel acceleration in mm/s².
    /// Null if not specified.
    /// </summary>
    public decimal? T { get; private set; }

    /// <summary>
    /// Legacy parameter that sets both P and R.
    /// Null if not specified.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Indicates whether the S parameter was used (legacy format).
    /// </summary>
    public bool UsesLegacyFormat { get; private set; }

    /// <summary>
    /// Constructs a SetAccelerationCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M204 command to parse.</param>
    public SetAccelerationCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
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
                case 'P':
                    P = value;
                    break;
                case 'R':
                    R = value;
                    break;
                case 'T':
                    T = value;
                    break;
                case 'S':
                    S = value;
                    UsesLegacyFormat = true;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var parts = new List<string>();

        if (P.HasValue) parts.Add($"P={P}");
        if (R.HasValue) parts.Add($"R={R}");
        if (T.HasValue) parts.Add($"T={T}");
        if (S.HasValue) parts.Add($"S={S}");

        if (parts.Count == 0)
            return "(motion) Set Acceleration (no parameters)";

        return $"(motion) Set Acceleration [{string.Join("] [", parts)}]";
    }
}
