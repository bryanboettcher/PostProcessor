using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Processes extrusion-related G-codes and converts them to specialized command types.
///
/// Currently handles:
/// - G10: Firmware retract
/// - G11: Firmware unretract
/// </summary>
public class ExtrusionStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        return cmd switch
        {
            StandardCommandGCode { CommandNumber: 10 } g10
                => new[] { new FirmwareRetractCommand(g10) },

            StandardCommandGCode { CommandNumber: 11 } g11
                => new[] { new FirmwareUnretractCommand(g11) },

            _ => null
        };
    }
}
