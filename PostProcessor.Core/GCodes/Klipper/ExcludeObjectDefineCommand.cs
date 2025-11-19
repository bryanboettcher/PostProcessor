namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper EXCLUDE_OBJECT_DEFINE command.
/// Format: EXCLUDE_OBJECT_DEFINE NAME=object_id [CENTER=x,y] [POLYGON=[[x1,y1],[x2,y2],...]]
///
/// This command defines metadata about an object, including its center coordinates
/// and polygon boundary points. Used to define object boundaries for exclusion.
/// </summary>
public class ExcludeObjectDefineCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the object name/identifier being defined.
    /// Returns the NAME parameter value, or null if not specified.
    /// </summary>
    public string? Name => GetStringParameter("NAME");

    /// <summary>
    /// Gets the center coordinates in "X,Y" format.
    /// Returns the CENTER parameter value, or null if not specified.
    /// Example: "125.0,119.0"
    /// </summary>
    public string? Center => GetStringParameter("CENTER");

    /// <summary>
    /// Gets the polygon boundary points as a raw string.
    /// Returns the POLYGON parameter value, or null if not specified.
    /// Format: [[x1,y1],[x2,y2],...] - stored as-is without parsing.
    /// Note: This can be very long (hundreds of coordinate pairs).
    /// </summary>
    public string? Polygon => GetStringParameter("POLYGON");

    /// <summary>
    /// Creates an ExcludeObjectDefineCommand from a BaseKlipperCommand.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public ExcludeObjectDefineCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates an ExcludeObjectDefineCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public ExcludeObjectDefineCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Name == null)
            return "(klipper) Define Exclude Object - INVALID: missing NAME parameter";

        if (Center != null)
            return $"(klipper) Define Exclude Object: {Name} Center={Center}";

        return $"(klipper) Define Exclude Object: {Name}";
    }
}
