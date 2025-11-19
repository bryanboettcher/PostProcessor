using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Status;

/// <summary>
/// M114 - Get Position
/// Queries and reports the current position of the print head in X, Y, Z coordinates.
/// The firmware responds with position data for all axes.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Typical response format: "X:10.00 Y:20.00 Z:5.00"
/// </remarks>
[GCodeCommand("M114", "Get Position",
    "Reports current position of the print head",
    FirmwareSupport.All,
    CommandCategory.Status)]
public class GetPositionCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Constructs a GetPositionCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M114 command to parse.</param>
    public GetPositionCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        // M114 has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Get Position";
}
