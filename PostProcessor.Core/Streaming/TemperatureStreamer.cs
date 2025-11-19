using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Temperature;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that transforms temperature-related M-codes into typed command objects.
/// </summary>
public class TemperatureStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Match M104 or M109 (hotend temperature)
        if (cmd is ExtendedCommandGCode { CommandNumber: 104 or 109 } hotend)
            return BuildHotendTempCommand(hotend);

        // Match M140 or M190 (bed temperature)
        if (cmd is ExtendedCommandGCode { CommandNumber: 140 or 190 } bed)
            return BuildBedTempCommand(bed);

        // Match M105 (report temperatures)
        if (cmd is ExtendedCommandGCode { CommandNumber: 105 } report)
            return BuildReportTempCommand(report);

        return null; // Forward all other commands unchanged
    }

    private static IEnumerable<GenericGCodeStatement> BuildHotendTempCommand(ExtendedCommandGCode cmd)
    {
        if (cmd.CommandNumber == 104)
            yield return new SetHotendTempCommand(cmd);
        else if (cmd.CommandNumber == 109)
            yield return new SetHotendTempAndWaitCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildBedTempCommand(ExtendedCommandGCode cmd)
    {
        if (cmd.CommandNumber == 140)
            yield return new SetBedTempCommand(cmd);
        else if (cmd.CommandNumber == 190)
            yield return new SetBedTempAndWaitCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildReportTempCommand(ExtendedCommandGCode cmd)
    {
        yield return new ReportTemperaturesCommand(cmd);
    }
}
