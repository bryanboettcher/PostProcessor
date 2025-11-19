using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;
using PostProcessor.Core.GCodes.MotionControl;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that understands a variety of G & M codes to translate
/// incoming commands into more specific commands for later processing.
/// Supports linear motion (G0, G1), arc motion (G2, G3), dwell (G4), auto-home (G28),
/// set position (G92), and set acceleration (M204).
/// </summary>
public class MotionAwareGCodeStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is StandardCommandGCode { CommandNumber: 0 or 1 } motion)
            return BuildMotionMove(motion);

        if (cmd is StandardCommandGCode { CommandNumber: 2 or 3 } arc)
            return BuildArcMove(arc);

        if (cmd is StandardCommandGCode { CommandNumber: 4 } dwell)
            return BuildDwellCommand(dwell);

        if (cmd is StandardCommandGCode { CommandNumber: 28 } home)
            return BuildHomeCommand(home);

        if (cmd is StandardCommandGCode { CommandNumber: 92 } setPos)
            return BuildSetPositionCommand(setPos);

        if (cmd is ExtendedCommandGCode { CommandNumber: 204 } accel)
            return BuildSetAccelerationCommand(accel);

        return null;
    }

    private static IEnumerable<GenericGCodeStatement> BuildMotionMove(StandardCommandGCode cmd)
    {
        if (cmd.CommandNumber == 0)
            yield return new RapidMoveCommand(cmd);

        else if (cmd.CommandNumber == 1)
            yield return new InterpolatedMoveCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildArcMove(StandardCommandGCode cmd)
    {
        if (cmd.CommandNumber == 2)
            yield return new ClockwiseArcCommand(cmd);

        else if (cmd.CommandNumber == 3)
            yield return new CounterClockwiseArcCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildDwellCommand(StandardCommandGCode cmd)
    {
        yield return new GCodes.Motion.DwellCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildHomeCommand(StandardCommandGCode cmd)
    {
        yield return new HomeCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildSetPositionCommand(StandardCommandGCode cmd)
    {
        yield return new SetPositionCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildSetAccelerationCommand(ExtendedCommandGCode cmd)
    {
        yield return new SetAccelerationCommand(cmd);
    }
}