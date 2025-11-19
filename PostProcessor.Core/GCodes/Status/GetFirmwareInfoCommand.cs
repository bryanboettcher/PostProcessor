using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Status;

/// <summary>
/// M115 - Get Firmware Info
/// Queries and reports the firmware version and capabilities of the printer.
/// The firmware responds with version information and feature list.
/// </summary>
/// <remarks>
/// This is a query command with no parameters.
/// Typical response format: "FIRMWARE_NAME:Marlin 1.1.9 SOURCE_CODE_URL:github.com/MarlinFirmware/Marlin PROTOCOL_VERSION:1.0"
/// </remarks>
[GCodeCommand("M115", "Get Firmware Info",
    "Reports firmware version and capabilities",
    FirmwareSupport.All,
    CommandCategory.Status)]
public class GetFirmwareInfoCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Constructs a GetFirmwareInfoCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M115 command to parse.</param>
    public GetFirmwareInfoCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        // M115 has no parameters - it's a simple query command
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => "Get Firmware Info";
}
