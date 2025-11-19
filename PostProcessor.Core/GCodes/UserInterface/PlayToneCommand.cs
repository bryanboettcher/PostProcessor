using System.Text;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.UserInterface;

/// <summary>
/// M300 - Play Tone/Beep
/// Plays a tone at the specified frequency and duration on the printer's buzzer.
/// Used for audio notifications during printing (e.g., completion beeps, alerts, error notifications).
///
/// Examples:
/// - "M300" → Play default beep
/// - "M300 S440" → Play 440Hz tone (A note) with default duration
/// - "M300 P200" → Play default frequency for 200ms
/// - "M300 S1000 P500" → Play 1000Hz tone for 500ms
/// </summary>
public class PlayToneCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Frequency in Hertz (Hz).
    /// Typical range: 20Hz-20000Hz (human hearing range).
    /// Common values: 440Hz (A note), 1000Hz (standard beep).
    /// </summary>
    public int? S { get; }

    /// <summary>
    /// Duration in milliseconds (ms).
    /// How long to play the tone.
    /// Typical range: 50ms (brief beep) to several seconds.
    /// </summary>
    public int? P { get; }

    /// <inheritdoc />
    public PlayToneCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        S = null;
        P = null;

        foreach (var param in Parameters)
        {
            if (param.Length < 2)
                continue;

            if (param[0] == ';')
                break; // Stop at comment

            var paramKey = char.ToUpper(param[0]);
            var paramValue = param[1..];

            if (!int.TryParse(paramValue, out var value))
                continue;

            switch (paramKey)
            {
                case 'S':
                    S = value;
                    break;
                case 'P':
                    P = value;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var sb = new StringBuilder("(ui) Play Tone: ");

        if (S.HasValue && P.HasValue)
        {
            sb.Append($"{S}Hz for {P}ms");
        }
        else if (S.HasValue)
        {
            sb.Append($"{S}Hz");
        }
        else if (P.HasValue)
        {
            sb.Append($"{P}ms");
        }
        else
        {
            sb.Append("default beep");
        }

        return sb.ToString();
    }
}
