namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper EXCLUDE_OBJECT_END command.
/// Format: EXCLUDE_OBJECT_END NAME=object_id
///
/// This command marks the end of an object in the GCode stream.
/// Used with EXCLUDE_OBJECT_START to define object boundaries.
/// </summary>
public class ExcludeObjectEndCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the object name/identifier to mark as ending.
    /// Returns the NAME parameter value, or null if not specified.
    /// </summary>
    public string? Name => GetStringParameter("NAME");

    /// <summary>
    /// Creates an ExcludeObjectEndCommand from a BaseKlipperCommand.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public ExcludeObjectEndCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates an ExcludeObjectEndCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public ExcludeObjectEndCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Name == null)
            return "(klipper) Exclude Object End - INVALID: missing NAME parameter";

        return $"(klipper) Exclude Object End: {Name}";
    }
}
