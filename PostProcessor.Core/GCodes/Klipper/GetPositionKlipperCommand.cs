namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// GET_POSITION - Get Position (Klipper)
/// Queries and reports the current position of all axes.
/// The firmware responds with position data for all configured axes.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Example: "GET_POSITION"
/// Note: This is distinct from Marlin's GetPositionCommand (M114).
/// </remarks>
public class GetPositionKlipperCommand : BaseKlipperCommand
{
    /// <summary>
    /// Constructs a GetPositionKlipperCommand from a parsed BaseKlipperCommand.
    /// </summary>
    /// <param name="cmd">The GET_POSITION command to parse.</param>
    public GetPositionKlipperCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
        // GET_POSITION has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Get Position (Klipper)";
}
