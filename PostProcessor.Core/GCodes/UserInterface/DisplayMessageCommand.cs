using System;
using System.Text.RegularExpressions;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.UserInterface;

/// <summary>
/// M117 displays a message on the printer's LCD screen.
/// Unlike most GCode commands, M117 takes free-form text as its parameter,
/// not structured key=value pairs.
///
/// Examples:
/// - "M117 Printing layer 50" → Message = "Printing layer 50"
/// - "M117 Starting print..." → Message = "Starting print..."
/// - "M117 Hello World ; comment" → Message = "Hello World"
/// </summary>
public class DisplayMessageCommand : ExtendedCommandGCode
{
    /// <summary>
    /// The display message (everything after "M117 ").
    /// Trailing comments (starting with ;) are excluded from the message.
    /// </summary>
    public string Message { get; }

    /// <inheritdoc />
    public DisplayMessageCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        Message = ParseMessage(OriginalStatement);
    }

    /// <summary>
    /// Parses the message from the M117 command string.
    /// Extracts everything after "M117 " and removes trailing comments.
    /// </summary>
    private static string ParseMessage(string originalStatement)
    {
        // Match M117 followed by optional spaces, then capture everything up to optional comment
        var match = Regex.Match(originalStatement, @"^M117\s+(.+?)(?:\s*;.*)?$", RegexOptions.IgnoreCase);

        if (!match.Success)
            return string.Empty;

        return match.Groups[1].Value.Trim();
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
        => $"(ui) Display Message: \"{Message}\"";
}
