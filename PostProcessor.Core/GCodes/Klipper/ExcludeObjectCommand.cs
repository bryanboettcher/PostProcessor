using System.Collections.Generic;

namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper EXCLUDE_OBJECT command.
/// Format: EXCLUDE_OBJECT [NAME=object_id] [RESET=0|1] [CURRENT=0|1]
///
/// This is a runtime command to cancel or manage object exclusions.
/// All parameters are optional - the command can be issued with no parameters.
///
/// Usage:
/// - EXCLUDE_OBJECT NAME=object_0 - Cancel/exclude object_0
/// - EXCLUDE_OBJECT RESET=1 - Reset all exclusions
/// - EXCLUDE_OBJECT CURRENT=1 - Set current object tracking
/// </summary>
public class ExcludeObjectCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the object name to cancel or exclude.
    /// Returns the NAME parameter value, or null if not specified.
    /// </summary>
    public string? Name => GetStringParameter("NAME");

    /// <summary>
    /// Gets the reset flag value (1 to reset all exclusions, 0 or omit for no reset).
    /// Returns the RESET parameter value as int, or null if not specified.
    /// </summary>
    public int? Reset => GetParameter<int>("RESET");

    /// <summary>
    /// Gets the current object flag value (1 to set current tracking, 0 to disable).
    /// Returns the CURRENT parameter value as int, or null if not specified.
    /// </summary>
    public int? Current => GetParameter<int>("CURRENT");

    /// <summary>
    /// Creates an ExcludeObjectCommand from a BaseKlipperCommand.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public ExcludeObjectCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates an ExcludeObjectCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public ExcludeObjectCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        // Handle case where all parameters are omitted (valid command)
        if (Name == null && Reset == null && Current == null)
            return "(klipper) Exclude Object";

        // Build description from available parameters
        var parts = new List<string> { "(klipper) Exclude Object" };

        if (Name != null)
            parts.Add($"NAME={Name}");

        if (Reset != null)
            parts.Add(Reset == 1 ? "RESET" : "RESET=0");

        if (Current != null)
            parts.Add(Current == 1 ? "CURRENT" : "CURRENT=0");

        return string.Join(" ", parts);
    }
}
