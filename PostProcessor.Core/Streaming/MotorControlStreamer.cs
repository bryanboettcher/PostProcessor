using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.MotorControl;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that transforms motor control M-codes into typed command objects.
/// </summary>
public class MotorControlStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Match M17 (enable motors)
        if (cmd is ExtendedCommandGCode { CommandNumber: 17 } enable)
            return BuildEnableMotorsCommand(enable);

        // Match M18 (disable motors)
        if (cmd is ExtendedCommandGCode { CommandNumber: 18 } disable)
            return BuildDisableMotorsCommand(disable);

        // Match M84 (disable motors - alias for M18)
        if (cmd is ExtendedCommandGCode { CommandNumber: 84 } disableAlt)
            return BuildDisableMotorsAltCommand(disableAlt);

        return null; // Forward all other commands unchanged
    }

    private static IEnumerable<GenericGCodeStatement> BuildEnableMotorsCommand(ExtendedCommandGCode cmd)
    {
        yield return new EnableMotorsCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildDisableMotorsCommand(ExtendedCommandGCode cmd)
    {
        yield return new DisableMotorsCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildDisableMotorsAltCommand(ExtendedCommandGCode cmd)
    {
        yield return new DisableMotorsAltCommand(cmd);
    }
}
