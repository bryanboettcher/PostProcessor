using System;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Extrusion;

/// <summary>
/// Represents a G10 firmware retract command.
/// Triggers firmware-controlled retraction (pulling filament back).
///
/// Example: G10
/// </summary>
public class FirmwareRetractCommand : StandardCommandGCode
{
    /// <inheritdoc />
    public FirmwareRetractCommand(StandardCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        if (CommandNumber != 10)
            throw new ArgumentException($"Invalid command number {CommandNumber} for FirmwareRetractCommand. Expected 10.");
    }

    /// <inheritdoc />
    public override string ToHumanReadableString() => "(extrusion) Firmware Retract";
}
