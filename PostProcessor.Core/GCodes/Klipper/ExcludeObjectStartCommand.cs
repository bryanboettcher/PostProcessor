namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper EXCLUDE_OBJECT_START command.
/// Format: EXCLUDE_OBJECT_START NAME=object_id
///
/// This command marks the beginning of an object in the GCode stream.
/// Used with EXCLUDE_OBJECT_END to define object boundaries.
/// </summary>
public class ExcludeObjectStartCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the object name/identifier to mark as starting.
    /// Returns the NAME parameter value, or null if not specified.
    /// </summary>
    public string? Name => GetStringParameter("NAME");

    /// <summary>
    /// Creates an ExcludeObjectStartCommand from a BaseKlipperCommand.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public ExcludeObjectStartCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates an ExcludeObjectStartCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public ExcludeObjectStartCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Name == null)
            return "(klipper) Exclude Object Start - INVALID: missing NAME parameter";

        return $"(klipper) Exclude Object Start: {Name}";
    }
}
