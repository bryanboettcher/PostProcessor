namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper SET_FAN_SPEED command.
/// Format: SET_FAN_SPEED FAN=fan SPEED=0.5
///
/// The SPEED parameter uses a 0.0 to 1.0 scale (unlike Marlin's 0-255).
/// The FAN parameter specifies which fan to control (defaults to "fan" but can be "fan0", "fan1", etc.)
/// </summary>
public class SetFanSpeedKlipperCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the fan name (e.g., "fan", "fan0", "fan1").
    /// Returns the FAN parameter value, or null if not specified.
    /// </summary>
    public string? Fan => GetStringParameter("FAN");

    /// <summary>
    /// Gets the fan speed as a decimal from 0.0 to 1.0.
    /// Returns null if the SPEED parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? Speed => GetParameter<decimal>("SPEED");

    /// <summary>
    /// Creates a SetFanSpeedKlipperCommand from a BaseKlipperCommand.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public SetFanSpeedKlipperCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates a SetFanSpeedKlipperCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public SetFanSpeedKlipperCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Speed == null)
            return "Set fan speed (Klipper) - INVALID: missing SPEED parameter";

        var speedPercent = (Speed.Value * 100).ToString("F0");
        var fanName = Fan ?? "fan";

        return $"Set {fanName} speed to {speedPercent}% (Klipper)";
    }
}
