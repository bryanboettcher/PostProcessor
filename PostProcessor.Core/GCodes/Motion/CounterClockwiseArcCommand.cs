using System;
using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Represents a G3 counter-clockwise arc move command.
/// Arcs are defined using either:
/// 1. Center-offset method: I/J/K parameters specify offset from start point to arc center
/// 2. Radius method: R parameter specifies arc radius
///
/// Examples:
/// - G3 X10 Y10 I5 J0 F1000 (center-offset: arc center at start + (5,0))
/// - G3 X10 Y10 R7.071 F1000 (radius: arc with 7.071mm radius)
/// </summary>
[GCodeCommand("G3", "Counter-Clockwise Arc Move",
    "Moves in a counter-clockwise arc to the specified endpoint",
    FirmwareSupport.All,
    CommandCategory.Motion)]
public class CounterClockwiseArcCommand : GenericMoveCommand
{
    #region Arc-Specific Properties

    /// <summary>
    /// X-axis offset from start point to arc center (center-offset method).
    /// Mutually exclusive with R parameter.
    /// </summary>
    public decimal? I { get; private set; }

    /// <summary>
    /// Y-axis offset from start point to arc center (center-offset method).
    /// Mutually exclusive with R parameter.
    /// </summary>
    public decimal? J { get; private set; }

    /// <summary>
    /// Z-axis offset from start point to arc center (center-offset method).
    /// Used for helical arcs. Mutually exclusive with R parameter.
    /// </summary>
    public decimal? K { get; private set; }

    /// <summary>
    /// Arc radius (radius method).
    /// Mutually exclusive with I/J/K parameters.
    /// Positive value = minor arc (&lt;180°), negative value = major arc (&gt;180°).
    /// </summary>
    public decimal? R { get; private set; }

    /// <summary>
    /// Indicates which method was used to define the arc.
    /// </summary>
    public ArcDefinitionMethod Method { get; private set; }

    #endregion

    #region Endpoint Properties (inherited from GenericMoveCommand via Positions array)

    /// <summary>
    /// The X endpoint of the arc.
    /// Inherited from GenericMoveCommand but exposed for clarity.
    /// </summary>
    public decimal? X
    {
        get => Positions[(int)UnderstoodAxes.X];
        set => Positions[(int)UnderstoodAxes.X] = value;
    }

    /// <summary>
    /// The Y endpoint of the arc.
    /// </summary>
    public decimal? Y
    {
        get => Positions[(int)UnderstoodAxes.Y];
        set => Positions[(int)UnderstoodAxes.Y] = value;
    }

    /// <summary>
    /// The Z endpoint of the arc (or Z height for planar arcs).
    /// </summary>
    public decimal? Z
    {
        get => Positions[(int)UnderstoodAxes.Z];
        set => Positions[(int)UnderstoodAxes.Z] = value;
    }

    /// <summary>
    /// Extrusion amount during the arc move.
    /// </summary>
    public decimal? E
    {
        get => Positions[(int)UnderstoodAxes.E];
        set => Positions[(int)UnderstoodAxes.E] = value;
    }

    // Velocity (F parameter) is inherited from GenericMoveCommand

    #endregion

    /// <summary>
    /// Constructs a CounterClockwiseArcCommand from a parsed StandardCommandGCode.
    /// </summary>
    /// <param name="cmd">The G3 command to parse.</param>
    /// <exception cref="ArgumentException">Thrown if arc parameters are invalid.</exception>
    public CounterClockwiseArcCommand(StandardCommandGCode cmd) : base(cmd)
    {
        // Base constructor (GenericMoveCommand) already parsed X, Y, Z, E, F
        // Now we need to parse arc-specific parameters: I, J, K, R

        ParseArcParameters();
        ValidateArcDefinition();
    }

    #region Parameter Parsing

    /// <summary>
    /// Parses arc-specific parameters (I, J, K, R) from the Parameters list.
    /// </summary>
    private void ParseArcParameters()
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);

            // Skip if this is a standard move parameter (already parsed by base)
            if ("XYZEF".Contains(axis)) continue;

            // Parse arc-specific parameters
            if (decimal.TryParse(param[1..], out var value))
            {
                switch (axis)
                {
                    case 'I':
                        I = value;
                        break;
                    case 'J':
                        J = value;
                        break;
                    case 'K':
                        K = value;
                        break;
                    case 'R':
                        R = value;
                        break;
                }
            }
        }

        // Determine which method was used
        if (R.HasValue)
            Method = ArcDefinitionMethod.Radius;
        else if (I.HasValue || J.HasValue || K.HasValue)
            Method = ArcDefinitionMethod.CenterOffset;
        else
            Method = ArcDefinitionMethod.None;
    }

    #endregion

    #region Validation

    /// <summary>
    /// Validates that the arc is properly defined according to GCode standards.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown if validation fails.</exception>
    private void ValidateArcDefinition()
    {
        // Validation Rule 1: Must use exactly one method (not both, not neither)
        if (R.HasValue && (I.HasValue || J.HasValue || K.HasValue))
        {
            throw new ArgumentException(
                $"Arc command cannot use both radius (R) and center-offset (I/J/K) methods. " +
                $"Command: {OriginalStatement}");
        }

        if (Method == ArcDefinitionMethod.None)
        {
            throw new ArgumentException(
                $"Arc command must specify either R (radius) or I/J/K (center offset). " +
                $"Command: {OriginalStatement}");
        }

        // Validation Rule 2: Radius cannot be zero
        if (R.HasValue && R.Value == 0)
        {
            throw new ArgumentException(
                $"Arc radius cannot be zero. Command: {OriginalStatement}");
        }

        // Note: Some firmwares allow full-circle arcs with no endpoint change,
        // but this is rare. We allow it here but could add warnings in the future.
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Returns true if this arc uses extrusion (has E parameter).
    /// </summary>
    public bool IsExtrudingArc => E.HasValue && E.Value != 0;

    /// <summary>
    /// Returns true if this is a helical arc (arc in XY plane with Z movement).
    /// Requires context of current plane selection (G17/G18/G19) to fully determine.
    /// </summary>
    public bool HasHelicalComponent => Z.HasValue && (X.HasValue || Y.HasValue);

    #endregion

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var method = Method switch
        {
            ArcDefinitionMethod.CenterOffset => $"center-offset (I:{I}, J:{J}, K:{K})",
            ArcDefinitionMethod.Radius => $"radius (R:{R})",
            _ => "INVALID"
        };

        var endpoint = $"to ({X}, {Y}, {Z})";
        var extrusion = E.HasValue ? $" with E:{E}" : "";
        var feedrate = Velocity.HasValue ? $" at F:{Velocity}" : "";

        return $"Counter-Clockwise Arc {method} {endpoint}{extrusion}{feedrate}";
    }
}
