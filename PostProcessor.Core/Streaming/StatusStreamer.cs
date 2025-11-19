using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Status;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that transforms status query M-codes into typed command objects.
/// </summary>
public class StatusStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Match M114 (get position)
        if (cmd is ExtendedCommandGCode { CommandNumber: 114 } position)
            return BuildGetPositionCommand(position);

        // Match M115 (get firmware info)
        if (cmd is ExtendedCommandGCode { CommandNumber: 115 } firmware)
            return BuildGetFirmwareInfoCommand(firmware);

        // Match M119 (get endstop status)
        if (cmd is ExtendedCommandGCode { CommandNumber: 119 } endstop)
            return BuildGetEndstopStatusCommand(endstop);

        return null; // Forward all other commands unchanged
    }

    private static IEnumerable<GenericGCodeStatement> BuildGetPositionCommand(ExtendedCommandGCode cmd)
    {
        yield return new GetPositionCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildGetFirmwareInfoCommand(ExtendedCommandGCode cmd)
    {
        yield return new GetFirmwareInfoCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildGetEndstopStatusCommand(ExtendedCommandGCode cmd)
    {
        yield return new GetEndstopStatusCommand(cmd);
    }
}
