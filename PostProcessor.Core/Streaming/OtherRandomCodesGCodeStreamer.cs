using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Catch-all streamer to get infrequently used GCodes that may still be important.
/// Note: G4 (Dwell) command is now handled by MotionAwareGCodeStreamer.
/// </summary>
public class OtherRandomCodesGCodeStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // No commands currently handled here
        // G4 (Dwell) moved to MotionAwareGCodeStreamer
        return null;
    }
}