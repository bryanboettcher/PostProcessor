using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Stage 2: Applies X, Y, Z coordinate offsets to absolute coordinates.
/// This streamer is stateless and assumes all input is in absolute mode (G90 + M82).
///
/// Key behaviors:
/// - Linear moves (G0, G1): Adds offsets to X, Y, Z coordinates
/// - Arc moves (G2, G3): Adds offsets to X, Y, Z endpoints (I, J, R stay unchanged)
/// - G92 Position Reset: Adds offsets to set coordinates to maintain consistent space
/// - E axis: Never modified (extrusion stays the same)
/// - All other commands: Pass through unchanged
/// </summary>
public class CoordinateOffsetStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    private readonly decimal _xOffset;
    private readonly decimal _yOffset;
    private readonly decimal _zOffset;

    /// <summary>
    /// Creates a new coordinate offset streamer.
    /// </summary>
    /// <param name="xOffset">Offset to add to all X coordinates (default: 0)</param>
    /// <param name="yOffset">Offset to add to all Y coordinates (default: 0)</param>
    /// <param name="zOffset">Offset to add to all Z coordinates (default: 0)</param>
    public CoordinateOffsetStreamer(
        decimal xOffset = 0m,
        decimal yOffset = 0m,
        decimal zOffset = 0m)
    {
        _xOffset = xOffset;
        _yOffset = yOffset;
        _zOffset = zOffset;
    }

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        return cmd switch
        {
            // Rapid moves (G0)
            RapidMoveCommand rapid => ApplyOffsetToRapidMove(rapid),

            // Interpolated moves (G1)
            InterpolatedMoveCommand interpolated => ApplyOffsetToInterpolatedMove(interpolated),

            // Clockwise arc moves (G2)
            ClockwiseArcCommand cwArc => ApplyOffsetToClockwiseArc(cwArc),

            // Counter-clockwise arc moves (G3)
            CounterClockwiseArcCommand ccwArc => ApplyOffsetToCounterClockwiseArc(ccwArc),

            // G92 Position Reset
            SetPositionCommand setPos => ApplyOffsetToSetPosition(setPos),

            // Everything else passes through unchanged
            _ => null
        };
    }

    /// <summary>
    /// Applies offsets to a rapid move command (G0).
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyOffsetToRapidMove(RapidMoveCommand move)
    {
        // If all offsets are zero, pass through unchanged
        if (_xOffset == 0 && _yOffset == 0 && _zOffset == 0)
        {
            yield return move;
            yield break;
        }

        var newX = move.X.HasValue ? move.X.Value + _xOffset : (decimal?)null;
        var newY = move.Y.HasValue ? move.Y.Value + _yOffset : (decimal?)null;
        var newZ = move.Z.HasValue ? move.Z.Value + _zOffset : (decimal?)null;

        var comment = ExtractTrailingComment(move.Parameters);
        var gcode = BuildLinearMoveCommand("G0", newX, newY, newZ, null, move.Velocity, comment);
        yield return new StandardCommandGCode(gcode);
    }

    /// <summary>
    /// Applies offsets to an interpolated move command (G1).
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyOffsetToInterpolatedMove(InterpolatedMoveCommand move)
    {
        // If all offsets are zero, pass through unchanged
        if (_xOffset == 0 && _yOffset == 0 && _zOffset == 0)
        {
            yield return move;
            yield break;
        }

        var newX = move.X.HasValue ? move.X.Value + _xOffset : (decimal?)null;
        var newY = move.Y.HasValue ? move.Y.Value + _yOffset : (decimal?)null;
        var newZ = move.Z.HasValue ? move.Z.Value + _zOffset : (decimal?)null;
        // E axis is never modified
        var e = move.E;

        var comment = ExtractTrailingComment(move.Parameters);
        var gcode = BuildLinearMoveCommand("G1", newX, newY, newZ, e, move.Velocity, comment);
        yield return new StandardCommandGCode(gcode);
    }

    /// <summary>
    /// Applies offsets to a clockwise arc command (G2).
    /// Note: I, J, K, R parameters are NOT modified as they define the arc geometry relative to start.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyOffsetToClockwiseArc(ClockwiseArcCommand arc)
    {
        // If all offsets are zero, pass through unchanged
        if (_xOffset == 0 && _yOffset == 0 && _zOffset == 0)
        {
            yield return arc;
            yield break;
        }

        var newX = arc.X.HasValue ? arc.X.Value + _xOffset : (decimal?)null;
        var newY = arc.Y.HasValue ? arc.Y.Value + _yOffset : (decimal?)null;
        var newZ = arc.Z.HasValue ? arc.Z.Value + _zOffset : (decimal?)null;
        // E axis is never modified
        var e = arc.E;

        var comment = ExtractTrailingComment(arc.Parameters);
        var gcode = BuildArcCommand("G2", newX, newY, newZ, e, arc.I, arc.J, arc.K, arc.R, arc.Velocity, comment);
        yield return new StandardCommandGCode(gcode);
    }

    /// <summary>
    /// Applies offsets to a counter-clockwise arc command (G3).
    /// Note: I, J, K, R parameters are NOT modified as they define the arc geometry relative to start.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyOffsetToCounterClockwiseArc(CounterClockwiseArcCommand arc)
    {
        // If all offsets are zero, pass through unchanged
        if (_xOffset == 0 && _yOffset == 0 && _zOffset == 0)
        {
            yield return arc;
            yield break;
        }

        var newX = arc.X.HasValue ? arc.X.Value + _xOffset : (decimal?)null;
        var newY = arc.Y.HasValue ? arc.Y.Value + _yOffset : (decimal?)null;
        var newZ = arc.Z.HasValue ? arc.Z.Value + _zOffset : (decimal?)null;
        // E axis is never modified
        var e = arc.E;

        var comment = ExtractTrailingComment(arc.Parameters);
        var gcode = BuildArcCommand("G3", newX, newY, newZ, e, arc.I, arc.J, arc.K, arc.R, arc.Velocity, comment);
        yield return new StandardCommandGCode(gcode);
    }

    /// <summary>
    /// Applies offsets to a G92 set position command.
    /// This maintains consistent coordinate space by offsetting the set position.
    /// Example: G92 X0 Y0 with offset (+50, +30) becomes G92 X50 Y30
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyOffsetToSetPosition(SetPositionCommand setPos)
    {
        // If all offsets are zero, pass through unchanged
        if (_xOffset == 0 && _yOffset == 0 && _zOffset == 0)
        {
            yield return setPos;
            yield break;
        }

        var newX = setPos.X.HasValue ? setPos.X.Value + _xOffset : (decimal?)null;
        var newY = setPos.Y.HasValue ? setPos.Y.Value + _yOffset : (decimal?)null;
        var newZ = setPos.Z.HasValue ? setPos.Z.Value + _zOffset : (decimal?)null;
        // E axis is never modified
        var e = setPos.E;

        var comment = ExtractTrailingComment(setPos.Parameters);
        var gcode = BuildLinearMoveCommand("G92", newX, newY, newZ, e, null, comment);
        yield return new StandardCommandGCode(gcode);
    }

    /// <summary>
    /// Extracts the trailing comment from a parameters list.
    /// Comments start with ';' and are always the last item.
    /// </summary>
    private string? ExtractTrailingComment(IReadOnlyList<string> parameters)
    {
        if (parameters.Count == 0)
            return null;

        var lastParam = parameters[^1];
        return lastParam.StartsWith(";") ? lastParam : null;
    }

    /// <summary>
    /// Builds a GCode command string for linear moves (G0, G1) or G92.
    /// Only includes axes that have values.
    /// </summary>
    private string BuildLinearMoveCommand(
        string commandCode,
        decimal? x,
        decimal? y,
        decimal? z,
        decimal? e,
        decimal? feedrate,
        string? comment)
    {
        var sb = new StringBuilder(commandCode);

        if (x.HasValue)
            sb.Append($" X{x.Value.ToString(CultureInfo.InvariantCulture)}");

        if (y.HasValue)
            sb.Append($" Y{y.Value.ToString(CultureInfo.InvariantCulture)}");

        if (z.HasValue)
            sb.Append($" Z{z.Value.ToString(CultureInfo.InvariantCulture)}");

        if (e.HasValue)
            sb.Append($" E{e.Value.ToString(CultureInfo.InvariantCulture)}");

        if (feedrate.HasValue)
            sb.Append($" F{feedrate.Value.ToString(CultureInfo.InvariantCulture)}");

        if (!string.IsNullOrWhiteSpace(comment))
            sb.Append($" {comment}");

        return sb.ToString();
    }

    /// <summary>
    /// Builds a GCode command string for arc moves (G2, G3).
    /// Only includes axes and arc parameters that have values.
    /// </summary>
    private string BuildArcCommand(
        string commandCode,
        decimal? x,
        decimal? y,
        decimal? z,
        decimal? e,
        decimal? i,
        decimal? j,
        decimal? k,
        decimal? r,
        decimal? feedrate,
        string? comment)
    {
        var sb = new StringBuilder(commandCode);

        // Endpoint coordinates (offsetted)
        if (x.HasValue)
            sb.Append($" X{x.Value.ToString(CultureInfo.InvariantCulture)}");

        if (y.HasValue)
            sb.Append($" Y{y.Value.ToString(CultureInfo.InvariantCulture)}");

        if (z.HasValue)
            sb.Append($" Z{z.Value.ToString(CultureInfo.InvariantCulture)}");

        // Arc definition parameters (NOT offsetted - relative to start)
        if (i.HasValue)
            sb.Append($" I{i.Value.ToString(CultureInfo.InvariantCulture)}");

        if (j.HasValue)
            sb.Append($" J{j.Value.ToString(CultureInfo.InvariantCulture)}");

        if (k.HasValue)
            sb.Append($" K{k.Value.ToString(CultureInfo.InvariantCulture)}");

        if (r.HasValue)
            sb.Append($" R{r.Value.ToString(CultureInfo.InvariantCulture)}");

        // Extrusion (NOT offsetted)
        if (e.HasValue)
            sb.Append($" E{e.Value.ToString(CultureInfo.InvariantCulture)}");

        // Feedrate
        if (feedrate.HasValue)
            sb.Append($" F{feedrate.Value.ToString(CultureInfo.InvariantCulture)}");

        if (!string.IsNullOrWhiteSpace(comment))
            sb.Append($" {comment}");

        return sb.ToString();
    }
}
