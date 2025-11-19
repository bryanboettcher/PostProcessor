using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.FanControl;

/// <summary>
/// M106 - Set Fan Speed
/// Sets the speed of the specified fan from 0-255 without waiting.
/// Execution continues immediately while the fan speed adjusts.
/// </summary>
/// <remarks>
/// Examples:
/// - M106 S255 (set fan 0 to maximum speed)
/// - M106 S128 (set fan 0 to 50% speed)
/// - M106 S0 (turn off fan 0)
/// - M106 P1 S200 (set fan 1 to 78% speed)
/// </remarks>
[GCodeCommand("M106", "Set Fan Speed",
    "Sets fan speed from 0-255",
    FirmwareSupport.All,
    CommandCategory.Fans)]
public class SetFanSpeedCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Fan speed from 0 (off) to 255 (full speed). Defaults to 255 if not specified.
    /// </summary>
    public int S { get; private set; } = 255;

    /// <summary>
    /// Fan index/number (0-indexed). Defaults to 0 if not specified.
    /// </summary>
    public int? P { get; private set; }

    /// <summary>
    /// Constructs a SetFanSpeedCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M106 command to parse.</param>
    public SetFanSpeedCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);
            if (int.TryParse(param[1..], out var value))
            {
                switch (axis)
                {
                    case 'S':
                        S = value;
                        break;
                    case 'P':
                        P = value;
                        break;
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"Set Fan{(P.HasValue ? $" P{P}" : "")} to {S}/255";
}
