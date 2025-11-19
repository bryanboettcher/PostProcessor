using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Temperature;

/// <summary>
/// M140 - Set Bed Temperature
/// Sets the target temperature for the heated bed without waiting.
/// Execution continues immediately while the bed heats in the background.
/// </summary>
/// <remarks>
/// Examples:
/// - M140 S60 (set bed to 60°C)
/// - M140 S0 (turn off bed heating)
/// </remarks>
[GCodeCommand("M140", "Set Bed Temperature",
    "Sets the bed temperature without waiting",
    FirmwareSupport.All,
    CommandCategory.Temperature)]
public class SetBedTempCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Target temperature in degrees Celsius.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Constructs a SetBedTempCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M140 command to parse.</param>
    public SetBedTempCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);
            if (decimal.TryParse(param[1..], out var value))
            {
                if (axis == 'S')
                {
                    S = value;
                    break;
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"Set Bed to {S}°C";
}
