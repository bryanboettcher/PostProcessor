using System.Collections.Generic;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.PrintControl;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Streamer for print control commands (M486 Cancel Current Object, etc.)
/// Transforms raw extended GCode commands into strongly-typed print control objects.
/// </summary>
public class PrintControlStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        return cmd switch
        {
            ExtendedCommandGCode { CommandNumber: 486 } m486
                => new[] { new CancelObjectCommand(m486) },

            _ => null
        };
    }
}
