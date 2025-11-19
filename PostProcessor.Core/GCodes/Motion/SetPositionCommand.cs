using System;
using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Represents a G92 set position command.
/// Sets the current position to the specified coordinates without moving.
/// Used to define the coordinate system origin or reset position counters.
///
/// Examples:
/// - G92 X0 Y0 Z0 E0 (set all axes to zero at current position)
/// - G92 E0 (reset extruder position to zero)
/// - G92 X10 (set current X position to 10mm)
/// </summary>
[GCodeCommand("G92", "Set Position",
    "Sets the current position to specified coordinates without moving",
    FirmwareSupport.All,
    CommandCategory.Motion)]
public class SetPositionCommand : GenericMoveCommand
{
    /// <summary>
    /// The X position to set (in mm).
    /// Null if X not specified.
    /// </summary>
    public decimal? X
    {
        get => Positions[(int)UnderstoodAxes.X];
        set => Positions[(int)UnderstoodAxes.X] = value;
    }

    /// <summary>
    /// The Y position to set (in mm).
    /// Null if Y not specified.
    /// </summary>
    public decimal? Y
    {
        get => Positions[(int)UnderstoodAxes.Y];
        set => Positions[(int)UnderstoodAxes.Y] = value;
    }

    /// <summary>
    /// The Z position to set (in mm).
    /// Null if Z not specified.
    /// </summary>
    public decimal? Z
    {
        get => Positions[(int)UnderstoodAxes.Z];
        set => Positions[(int)UnderstoodAxes.Z] = value;
    }

    /// <summary>
    /// The E (extruder) position to set (in mm).
    /// Null if E not specified.
    /// </summary>
    public decimal? E
    {
        get => Positions[(int)UnderstoodAxes.E];
        set => Positions[(int)UnderstoodAxes.E] = value;
    }

    /// <summary>
    /// Returns true if at least one axis is being set.
    /// </summary>
    public bool HasAnyAxis => X.HasValue || Y.HasValue || Z.HasValue || E.HasValue;

    /// <summary>
    /// Returns true if all four axes are being set to zero (common reset operation).
    /// </summary>
    public bool IsFullReset => X == 0 && Y == 0 && Z == 0 && E == 0;

    /// <summary>
    /// Constructs a SetPositionCommand from a parsed StandardCommandGCode.
    /// </summary>
    /// <param name="cmd">The G92 command to parse.</param>
    public SetPositionCommand(StandardCommandGCode cmd) : base(cmd)
    {
        // Base class GenericMoveCommand already parses X, Y, Z, E
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (!HasAnyAxis)
            return "Set Position (no axes specified)";

        if (IsFullReset)
            return "Reset All Positions to Zero";

        var parts = new List<string>();
        if (X.HasValue) parts.Add($"X={X}");
        if (Y.HasValue) parts.Add($"Y={Y}");
        if (Z.HasValue) parts.Add($"Z={Z}");
        if (E.HasValue) parts.Add($"E={E}");

        return $"Set Position {string.Join(", ", parts)}";
    }
}
