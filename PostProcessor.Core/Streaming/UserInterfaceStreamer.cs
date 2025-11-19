using System.Collections.Generic;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.UserInterface;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Streamer that converts M117 (Display Message), M73 (Set Print Progress), and M300 (Play Tone)
/// extended commands into strongly-typed command objects.
///
/// M117 displays a message on the printer's LCD screen. The entire text
/// after "M117 " is treated as the message content.
///
/// M73 reports print progress to the display and optionally provides time estimates
/// for remaining print time, time until next layer, or time until filament change.
///
/// M300 plays a tone/beep at the specified frequency (S) and duration (P) on the printer's buzzer.
/// </summary>
public class UserInterfaceStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    /// <summary>
    /// Processes GCode statements and converts M117, M73, and M300 commands to strongly-typed commands.
    /// </summary>
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        return cmd switch
        {
            ExtendedCommandGCode { CommandNumber: 117 } m117
                => new[] { new DisplayMessageCommand(m117) },

            ExtendedCommandGCode { CommandNumber: 73 } m73
                => new[] { new SetPrintProgressCommand(m73) },

            ExtendedCommandGCode { CommandNumber: 300 } m300
                => new[] { new PlayToneCommand(m300) },

            _ => null
        };
    }
}
