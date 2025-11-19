using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Temperature;

/// <summary>
/// M109 - Set Hotend Temperature and Wait
/// Sets the target temperature for the specified extruder/hotend and waits until reached.
/// Execution is blocked until the hotend reaches the target temperature (within tolerance).
/// </summary>
/// <remarks>
/// Examples:
/// - M109 S200 (set hotend 0 to 200°C and wait)
/// - M109 S200 T1 (set hotend 1 to 200°C and wait)
/// - M109 S0 (turn off hotend heating and wait to cool)
/// </remarks>
[GCodeCommand("M109", "Set Hotend Temp and Wait",
    "Sets the hotend temperature and waits until reached",
    FirmwareSupport.All,
    CommandCategory.Temperature)]
public class SetHotendTempAndWaitCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Target temperature in degrees Celsius.
    /// </summary>
    public decimal? S { get; private set; }

    /// <summary>
    /// Tool/extruder number (0-indexed). Defaults to 0 if not specified.
    /// </summary>
    public int? T { get; private set; }

    /// <summary>
    /// Constructs a SetHotendTempAndWaitCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M109 command to parse.</param>
    public SetHotendTempAndWaitCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);
            var paramValue = param[1..];

            switch (axis)
            {
                case 'S':
                    if (decimal.TryParse(paramValue, out var tempValue))
                        S = tempValue;
                    break;
                case 'T':
                    if (int.TryParse(paramValue, out var toolValue))
                        T = toolValue;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"Set Hotend{(T.HasValue ? $" T{T}" : "")} to {S}°C and Wait";
}
