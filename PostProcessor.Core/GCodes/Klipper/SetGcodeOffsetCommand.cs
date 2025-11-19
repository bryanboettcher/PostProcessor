namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Klipper command to set GCode offset for toolhead position.
/// Format: SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1 MOVE=1 MOVE_SPEED=100
///
/// Parameters:
/// - X: X axis offset (optional, decimal)
/// - Y: Y axis offset (optional, decimal)
/// - Z: Z axis offset (optional, decimal)
/// - MOVE: Whether to move toolhead immediately (optional, 0 or 1)
/// - MOVE_SPEED: Speed for the move if MOVE=1 (optional, decimal)
///
/// All parameters are optional. Negative offsets are supported.
/// The MOVE parameter enables immediate application of offset.
/// MOVE_SPEED only applies if MOVE=1.
/// </summary>
public class SetGcodeOffsetCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the X axis offset.
    /// Returns null if the X parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? X => GetParameter<decimal>("X");

    /// <summary>
    /// Gets the Y axis offset.
    /// Returns null if the Y parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? Y => GetParameter<decimal>("Y");

    /// <summary>
    /// Gets the Z axis offset.
    /// Returns null if the Z parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? Z => GetParameter<decimal>("Z");

    /// <summary>
    /// Gets whether to move the toolhead immediately to apply the offset.
    /// Returns null if the MOVE parameter is not present or cannot be parsed as an integer.
    /// Valid values are typically 0 (do not move) or 1 (move immediately).
    /// </summary>
    public int? Move => GetParameter<int>("MOVE");

    /// <summary>
    /// Gets the speed for the toolhead move if MOVE=1.
    /// Returns null if the MOVE_SPEED parameter is not present or cannot be parsed as a decimal.
    /// Only applies if MOVE is set to 1.
    /// </summary>
    public decimal? MoveSpeed => GetParameter<decimal>("MOVE_SPEED");

    /// <summary>
    /// Creates a SetGcodeOffsetCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="cmd">The base Klipper command to extract parameters from</param>
    public SetGcodeOffsetCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates a SetGcodeOffsetCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public SetGcodeOffsetCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        // Build a descriptive string showing which offsets are set
        var parts = new System.Collections.Generic.List<string>();

        if (X.HasValue)
            parts.Add($"X={X:F3}");

        if (Y.HasValue)
            parts.Add($"Y={Y:F3}");

        if (Z.HasValue)
            parts.Add($"Z={Z:F3}");

        // If no offset parameters, show minimal info
        if (parts.Count == 0)
            return "(klipper) SET_GCODE_OFFSET";

        var offsetInfo = string.Join(" ", parts);

        // Add move information if present
        if (Move.HasValue)
        {
            var moveAction = Move == 1 ? "and move" : "without move";
            if (MoveSpeed.HasValue && Move == 1)
                return $"(klipper) Set GCode Offset: {offsetInfo} {moveAction} at {MoveSpeed}mm/min";
            return $"(klipper) Set GCode Offset: {offsetInfo} {moveAction}";
        }

        return $"(klipper) Set GCode Offset: {offsetInfo}";
    }
}
