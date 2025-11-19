using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.FanControl;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that transforms fan control M-codes into typed command objects.
/// </summary>
public class FanControlStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Match M106 (set fan speed)
        if (cmd is ExtendedCommandGCode { CommandNumber: 106 } setSpeed)
            return BuildSetFanSpeedCommand(setSpeed);

        // Match M107 (fan off)
        if (cmd is ExtendedCommandGCode { CommandNumber: 107 } fanOff)
            return BuildFanOffCommand(fanOff);

        return null; // Forward all other commands unchanged
    }

    private static IEnumerable<GenericGCodeStatement> BuildSetFanSpeedCommand(ExtendedCommandGCode cmd)
    {
        yield return new SetFanSpeedCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildFanOffCommand(ExtendedCommandGCode cmd)
    {
        yield return new FanOffCommand(cmd);
    }
}
