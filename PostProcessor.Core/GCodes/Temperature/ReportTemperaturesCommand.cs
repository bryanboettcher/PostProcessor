using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Temperature;

/// <summary>
/// M105 - Report Temperatures
/// Queries and reports the current temperatures of all hotends and the heated bed.
/// The firmware responds with temperature data including current and target temperatures.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Typical response format: "ok T:200.0 /200.0 B:60.0 /60.0"
/// where T: = current hotend temp / target temp, B: = current bed temp / target temp
/// </remarks>
[GCodeCommand("M105", "Report Temperatures",
    "Queries and reports current hotend and bed temperatures",
    FirmwareSupport.All,
    CommandCategory.Temperature)]
public class ReportTemperaturesCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Constructs a ReportTemperaturesCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M105 command to parse.</param>
    public ReportTemperaturesCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        // M105 has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Report Temperatures";
}
