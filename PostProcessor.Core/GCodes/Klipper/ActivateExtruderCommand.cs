namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// ACTIVATE_EXTRUDER - Activate Extruder (Klipper)
/// Switches the active extruder to the specified extruder.
/// </summary>
/// <remarks>
/// Format: ACTIVATE_EXTRUDER EXTRUDER=extruder_name
/// Example: "ACTIVATE_EXTRUDER EXTRUDER=extruder1"
/// The extruder name corresponds to a configured extruder in the Klipper config.
/// </remarks>
public class ActivateExtruderCommand : BaseKlipperCommand
{
    /// <summary>
    /// Constructs an ActivateExtruderCommand from a parsed BaseKlipperCommand.
    /// </summary>
    /// <param name="cmd">The ACTIVATE_EXTRUDER command to parse.</param>
    public ActivateExtruderCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
    }

    /// <summary>
    /// Gets the extruder name to activate.
    /// Example values: "extruder", "extruder1", "extruder2", etc.
    /// Returns null if the EXTRUDER parameter is not present.
    /// </summary>
    public string? Extruder => GetStringParameter("EXTRUDER");

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"Activate {Extruder} (Klipper)";
}
