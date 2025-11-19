using System.Text;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.UserInterface;

/// <summary>
/// M73 - Set Print Progress
/// Reports print progress to the display and optionally provides time estimates.
/// M73 sends completion percentage to the display and can include time estimates for remaining print time,
/// time until next layer change, or time until filament change.
///
/// Examples:
/// - "M73 P45" → 45% complete
/// - "M73 P45 R25" → 45% complete, 25 minutes remaining
/// - "M73 P50 R20 Q15 S10" → 50% complete, 20 min remaining, 15 min to next layer, 10 min to filament change
/// </summary>
public class SetPrintProgressCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Print completion percentage (0-100).
    /// Most common parameter, often the only one sent.
    /// </summary>
    public int? P { get; }

    /// <summary>
    /// Time remaining in minutes (optional).
    /// Provides estimate of how long the print will take.
    /// </summary>
    public int? R { get; }

    /// <summary>
    /// Time until next layer change in minutes (optional).
    /// Used for layer-by-layer progress tracking.
    /// </summary>
    public int? Q { get; }

    /// <summary>
    /// Time until filament change in minutes (optional).
    /// Alerts user when filament needs to be changed during print.
    /// </summary>
    public int? S { get; }

    /// <inheritdoc />
    public SetPrintProgressCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        P = null;
        R = null;
        Q = null;
        S = null;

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
                case 'P':
                    P = value;
                    break;
                case 'R':
                    R = value;
                    break;
                case 'Q':
                    Q = value;
                    break;
                case 'S':
                    S = value;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var sb = new StringBuilder("(ui) Print Progress: ");

        if (P.HasValue)
        {
            sb.Append($"{P}%");
        }
        else
        {
            sb.Append("(no progress)");
        }

        var extras = new StringBuilder();

        if (R.HasValue)
            extras.Append($" [R={R}min]");

        if (Q.HasValue)
            extras.Append($" [Q={Q}min]");

        if (S.HasValue)
            extras.Append($" [S={S}min]");

        if (extras.Length > 0)
            sb.Append(extras);

        return sb.ToString();
    }
}
