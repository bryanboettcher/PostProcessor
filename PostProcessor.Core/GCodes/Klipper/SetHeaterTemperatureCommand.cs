namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Klipper command to set a heater to a target temperature.
/// Format: SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200
///
/// Parameters:
/// - HEATER: Name of the heater (e.g., "extruder", "heater_bed")
/// - TARGET: Target temperature in Celsius
/// </summary>
public class SetHeaterTemperatureCommand : BaseKlipperCommand
{
    /// <summary>
    /// The name of the heater (e.g., "extruder", "heater_bed").
    /// Returns null if the HEATER parameter is not present.
    /// </summary>
    public string? Heater => GetStringParameter("HEATER");

    /// <summary>
    /// The target temperature in Celsius.
    /// Returns null if the TARGET parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? Target => GetParameter<decimal>("TARGET");

    /// <summary>
    /// Creates a SetHeaterTemperatureCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="cmd">The base Klipper command to extract parameters from</param>
    public SetHeaterTemperatureCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Heater == null && Target == null)
            return "(klipper) SET_HEATER_TEMPERATURE";

        if (Heater == null)
            return $"(klipper) Set heater to {Target}°C";

        if (Target == null)
            return $"(klipper) Set {Heater} to target temperature";

        return $"(klipper) Set {Heater} to {Target}°C";
    }
}
