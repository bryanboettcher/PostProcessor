using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that understands the setup or configuration commands.
/// </summary>
public class ConfigurationAwareGCodeStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is StandardCommandGCode { CommandNumber: 20 or 21 } units)
            return BuildSetUnitsCommand(units);

        if (cmd is StandardCommandGCode { CommandNumber: 90 or 91 } pos)
            return BuildPositionMoveTypeCommand(pos);

        if (cmd is ExtendedCommandGCode { CommandNumber: 82 or 83 } extPos)
            return BuildExtruderMoveTypeCommand(extPos);

        if (cmd is ExtendedCommandGCode { CommandNumber: 201 } m201)
            return new[] { new SetMaxAccelerationCommand(m201) };

        if (cmd is ExtendedCommandGCode { CommandNumber: 203 } m203)
            return new[] { new SetMaxFeedrateCommand(m203) };

        if (cmd is ExtendedCommandGCode { CommandNumber: 205 } m205)
            return new[] { new AdvancedSettingsCommand(m205) };

        if (cmd is ExtendedCommandGCode { CommandNumber: 420 } m420)
            return new[] { new BedLevelingStateCommand(m420) };

        return null;
    }

    private static IEnumerable<GenericGCodeStatement> BuildExtruderMoveTypeCommand(ExtendedCommandGCode cmd)
    {
        if (cmd.CommandNumber == 82)
            yield return new SetAbsoluteExtruderCommand(cmd);

        if (cmd.CommandNumber == 83)
            yield return new SetRelativeExtruderCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildPositionMoveTypeCommand(StandardCommandGCode cmd)
    {
        if (cmd.CommandNumber == 90)
            yield return new SetAbsoluteMotionCommand(cmd);

        if (cmd.CommandNumber == 91)
            yield return new SetRelativeMotionCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildSetUnitsCommand(StandardCommandGCode cmd)
    {
        if (cmd.CommandNumber == 20)
            yield return new SetInchUnitsCommand(cmd);

        if (cmd.CommandNumber == 21)
            yield return new SetMillimeterUnitsCommand(cmd);

    }
}