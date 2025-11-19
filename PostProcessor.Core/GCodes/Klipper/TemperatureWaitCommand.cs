namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Klipper command to wait for a sensor to reach a target temperature range.
/// Format: TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210
///
/// Parameters:
/// - SENSOR: Name of the sensor (e.g., "extruder", "heater_bed")
/// - MINIMUM: Minimum temperature to wait for (required)
/// - MAXIMUM: Maximum temperature (optional, if omitted waits until sensor reaches at least MINIMUM)
/// </summary>
public class TemperatureWaitCommand : BaseKlipperCommand
{
    /// <summary>
    /// The name of the sensor being monitored (e.g., "extruder", "heater_bed").
    /// Returns null if the SENSOR parameter is not present.
    /// </summary>
    public string? Sensor => GetStringParameter("SENSOR");

    /// <summary>
    /// The minimum temperature to wait for in Celsius.
    /// Returns null if the MINIMUM parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? Minimum => GetParameter<decimal>("MINIMUM");

    /// <summary>
    /// The maximum temperature in Celsius (optional).
    /// Returns null if the MAXIMUM parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? Maximum => GetParameter<decimal>("MAXIMUM");

    /// <summary>
    /// Creates a TemperatureWaitCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="cmd">The base Klipper command to extract parameters from</param>
    public TemperatureWaitCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Sensor == null && Minimum == null && Maximum == null)
            return "(klipper) TEMPERATURE_WAIT";

        if (Sensor == null)
        {
            if (Maximum == null)
                return $"(klipper) Wait for temperature to reach {Minimum}°C";
            return $"(klipper) Wait for temperature between {Minimum}°C and {Maximum}°C";
        }

        if (Minimum == null)
            return $"(klipper) Wait for {Sensor}";

        if (Maximum == null)
            return $"(klipper) Wait for {Sensor} to reach {Minimum}°C";

        return $"(klipper) Wait for {Sensor} to reach {Minimum}°C to {Maximum}°C";
    }
}
