using System;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Represents a G4 dwell/pause command.
/// Pauses command execution for a specified duration using either:
/// - P parameter: dwell time in milliseconds
/// - S parameter: dwell time in seconds
///
/// Examples:
/// - G4 P500 (pause for 500 milliseconds)
/// - G4 S2 (pause for 2 seconds)
/// </summary>
[GCodeCommand("G4", "Dwell/Pause",
    "Pauses command execution for a specified duration",
    FirmwareSupport.All,
    CommandCategory.Motion)]
public class DwellCommand : StandardCommandGCode
{
    /// <summary>
    /// Dwell time in milliseconds.
    /// </summary>
    public decimal? P { get; private set; }

    /// <summary>
    /// Dwell time in seconds.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Constructs a DwellCommand from a parsed StandardCommandGCode.
    /// </summary>
    /// <param name="cmd">The G4 command to parse.</param>
    public DwellCommand(StandardCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        ParseDwellParameters();
    }

    /// <summary>
    /// Parses dwell parameters (P, S) from the Parameters list.
    /// </summary>
    private void ParseDwellParameters()
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var key = char.ToUpper(param[0]);

            // Parse dwell-specific parameters
            if (decimal.TryParse(param[1..], out var value))
            {
                switch (key)
                {
                    case 'P':
                        P = value;
                        break;
                    case 'S':
                        S = value;
                        break;
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (P.HasValue && S.HasValue)
            return $"(motion) Dwell P={P}ms S={S}s";

        if (P.HasValue)
            return $"(motion) Dwell P={P}ms";

        if (S.HasValue)
            return $"(motion) Dwell S={S}s";

        return "(motion) Dwell (no duration specified)";
    }
}
