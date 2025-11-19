using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.FanControl;

/// <summary>
/// M107 - Fan Off
/// Turns off the specified fan without waiting.
/// Equivalent to M106 S0 (setting fan speed to 0).
/// </summary>
/// <remarks>
/// Examples:
/// - M107 (turn off fan 0)
/// - M107 P1 (turn off fan 1)
/// </remarks>
[GCodeCommand("M107", "Fan Off",
    "Turns fan off",
    FirmwareSupport.All,
    CommandCategory.Fans)]
public class FanOffCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Fan index/number (0-indexed). Defaults to 0 if not specified.
    /// </summary>
    public int? P { get; private set; }

    /// <summary>
    /// Constructs a FanOffCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M107 command to parse.</param>
    public FanOffCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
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
                    case 'P':
                        P = value;
                        break;
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"Fan{(P.HasValue ? $" P{P}" : "")} Off";
}
