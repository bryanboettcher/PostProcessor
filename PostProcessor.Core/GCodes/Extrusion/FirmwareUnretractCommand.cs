using System;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Extrusion;

/// <summary>
/// Represents a G11 firmware unretract command.
/// Triggers firmware-controlled unretraction (pushing filament forward).
///
/// Example: G11
/// </summary>
public class FirmwareUnretractCommand : StandardCommandGCode
{
    /// <inheritdoc />
    public FirmwareUnretractCommand(StandardCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        if (CommandNumber != 11)
            throw new ArgumentException($"Invalid command number {CommandNumber} for FirmwareUnretractCommand. Expected 11.");
    }

    /// <inheritdoc />
    public override string ToHumanReadableString() => "(extrusion) Firmware Unretract";
}
