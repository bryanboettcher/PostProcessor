namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// SAVE_CONFIG - Save Configuration (Klipper)
/// Saves the current printer configuration to the config file.
/// This command persists any changes made during the current session.
/// </summary>
/// <remarks>
/// This is a command with no parameters.
/// Example: "SAVE_CONFIG"
/// </remarks>
public class SaveConfigCommand : BaseKlipperCommand
{
    /// <summary>
    /// Constructs a SaveConfigCommand from a parsed BaseKlipperCommand.
    /// </summary>
    /// <param name="cmd">The SAVE_CONFIG command to parse.</param>
    public SaveConfigCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
        // SAVE_CONFIG has no parameters
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Save Configuration (Klipper)";
}
