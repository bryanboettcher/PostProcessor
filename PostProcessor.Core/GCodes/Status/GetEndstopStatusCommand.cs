using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Status;

/// <summary>
/// M119 - Get Endstop Status
/// Queries and reports the status of all endstops (min/max stops) on the printer.
/// The firmware responds with the state of each endstop.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Typical response format: "x_min: open x_max: open y_min: open y_max: open z_min: TRIGGERED z_max: open"
/// Note: Klipper discourages this command and prefers the QUERY_ENDSTOPS native command instead.
/// </remarks>
[GCodeCommand("M119", "Get Endstop Status",
    "Reports endstop states",
    FirmwareSupport.Marlin | FirmwareSupport.RepRap,
    CommandCategory.Status)]
public class GetEndstopStatusCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Constructs a GetEndstopStatusCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M119 command to parse.</param>
    public GetEndstopStatusCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        // M119 has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Get Endstop Status";
}
