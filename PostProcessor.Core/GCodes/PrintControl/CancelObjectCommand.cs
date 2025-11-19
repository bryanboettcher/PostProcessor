using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.PrintControl;

/// <summary>
/// M486 - Cancel Current Object
/// Controls object cancellation in multi-part prints. Marlin equivalent of Klipper's EXCLUDE_OBJECT.
/// </summary>
/// <remarks>
/// Examples:
/// - M486 T5 (5 total objects)
/// - M486 S0 (start printing object 0)
/// - M486 P2 (cancel object 2)
/// - M486 U1 (un-cancel/restore object 1)
/// - M486 C3 (mark current object as 3)
/// </remarks>
[GCodeCommand("M486", "Cancel Current Object",
    "Controls object cancellation in multi-part prints",
    FirmwareSupport.Marlin,
    CommandCategory.Other)]
public class CancelObjectCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Total number of objects in the print. Set at the start.
    /// </summary>
    public int? T { get; private set; }

    /// <summary>
    /// Object index to start/resume printing. 0-based indexing.
    /// </summary>
    public int? S { get; private set; }

    /// <summary>
    /// Object index to cancel. -1 cancels the current object, or specify an index.
    /// </summary>
    public int? P { get; private set; }

    /// <summary>
    /// Object index to un-cancel/restore. 0-based indexing.
    /// </summary>
    public int? U { get; private set; }

    /// <summary>
    /// Current object being printed. 0-based indexing.
    /// </summary>
    public int? C { get; private set; }

    /// <summary>
    /// Constructs a CancelObjectCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M486 command to parse.</param>
    public CancelObjectCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);
            if (int.TryParse(param[1..], out var value))
            {
                switch (axis)
                {
                    case 'T':
                        T = value;
                        break;
                    case 'S':
                        S = value;
                        break;
                    case 'P':
                        P = value;
                        break;
                    case 'U':
                        U = value;
                        break;
                    case 'C':
                        C = value;
                        break;
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (T.HasValue)
            return $"(print) Cancel Object: Total={T}";
        if (S.HasValue)
            return $"(print) Cancel Object: Start={S}";
        if (P.HasValue)
            return $"(print) Cancel Object: Cancel={P}";
        if (U.HasValue)
            return $"(print) Cancel Object: Restore={U}";
        if (C.HasValue)
            return $"(print) Cancel Object: Current={C}";

        return "(print) Cancel Object: (query status)";
    }
}
