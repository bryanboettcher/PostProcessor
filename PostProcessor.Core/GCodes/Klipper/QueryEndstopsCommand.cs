namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// QUERY_ENDSTOPS - Query Endstop Status (Klipper)
/// Queries the current state of all configured endstops.
/// The firmware responds with the status of each endstop.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Example: "QUERY_ENDSTOPS"
/// </remarks>
public class QueryEndstopsCommand : BaseKlipperCommand
{
    /// <summary>
    /// Constructs a QueryEndstopsCommand from a parsed BaseKlipperCommand.
    /// </summary>
    /// <param name="cmd">The QUERY_ENDSTOPS command to parse.</param>
    public QueryEndstopsCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
        // QUERY_ENDSTOPS has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Query Endstop Status (Klipper)";
}
