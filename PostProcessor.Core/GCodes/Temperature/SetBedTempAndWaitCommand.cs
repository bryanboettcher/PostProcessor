using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Temperature;

/// <summary>
/// M190 - Set Bed Temperature and Wait
/// Sets the target temperature for the heated bed and waits until reached.
/// Execution is blocked until the bed reaches the target temperature (within tolerance).
/// </summary>
/// <remarks>
/// Examples:
/// - M190 S60 (set bed to 60°C and wait)
/// - M190 S0 (turn off bed heating and wait to cool)
/// </remarks>
[GCodeCommand("M190", "Set Bed Temp and Wait",
    "Sets the bed temperature and waits until reached",
    FirmwareSupport.All,
    CommandCategory.Temperature)]
public class SetBedTempAndWaitCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Target temperature in degrees Celsius.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Constructs a SetBedTempAndWaitCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M190 command to parse.</param>
    public SetBedTempAndWaitCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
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
        => $"Set Bed to {S}°C and Wait";
}
