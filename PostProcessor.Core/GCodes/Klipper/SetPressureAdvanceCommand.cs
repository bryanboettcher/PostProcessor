using System.Collections.Generic;

namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper SET_PRESSURE_ADVANCE command.
/// Format: SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 EXTRUDER=extruder
///
/// This command sets pressure advance parameters for a specific extruder.
/// Pressure advance compensates for filament compression in Bowden systems.
///
/// Parameters:
/// - ADVANCE: Pressure advance value in seconds (optional)
/// - SMOOTH_TIME: Pressure advance smoothing time window in seconds (optional)
/// - EXTRUDER: Extruder name (optional, defaults to active extruder if not specified)
/// </summary>
public class SetPressureAdvanceCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the pressure advance value in seconds.
    /// This is the amount of extra extrusion to apply, in seconds of flow.
    /// Returns null if the ADVANCE parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? Advance => GetParameter<decimal>("ADVANCE");

    /// <summary>
    /// Gets the pressure advance smoothing time window in seconds.
    /// This reduces oscillation in pressure advance response.
    /// Returns null if the SMOOTH_TIME parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? SmoothTime => GetParameter<decimal>("SMOOTH_TIME");

    /// <summary>
    /// Gets the extruder name to apply pressure advance to.
    /// Returns null if the EXTRUDER parameter is not specified (uses active extruder).
    /// </summary>
    public string? Extruder => GetStringParameter("EXTRUDER");

    /// <summary>
    /// Creates a SetPressureAdvanceCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public SetPressureAdvanceCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates a SetPressureAdvanceCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public SetPressureAdvanceCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        // If no parameters are set, return generic command name
        if (!HasParameter("ADVANCE") && !HasParameter("SMOOTH_TIME") && !HasParameter("EXTRUDER"))
            return "(klipper) SET_PRESSURE_ADVANCE";

        // Build description with set parameters
        var parts = new List<string>();

        if (Advance != null)
            parts.Add($"Advance={Advance}");

        if (SmoothTime != null)
            parts.Add($"SmoothTime={SmoothTime}");

        if (Extruder != null)
            parts.Add($"Extruder={Extruder}");

        var paramString = string.Join(" ", parts);
        return $"(klipper) Set Pressure {paramString}";
    }
}
