using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A stateful streamer that normalizes all coordinates to absolute mode (G90 + M82).
/// This makes downstream transforms stateless by converting relative moves to absolute.
///
/// This streamer:
/// - Emits G90 (absolute motion) and M82 (absolute extrusion) at the start
/// - Tracks current position for all 4 axes (X, Y, Z, E)
/// - Tracks motion mode (G90/G91) and extrusion mode (M82/M83)
/// - Converts relative coordinates to absolute
/// - Handles G92 position resets
/// - Preserves arc I, J, K parameters (always relative to start point)
/// - Preserves arc R parameters (always absolute radius)
/// </summary>
public class RelativeToAbsoluteStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    // State tracking for motion and extrusion modes
    private bool _isAbsoluteMotion = true;      // G90 default (absolute motion)
    private bool _isAbsoluteExtrusion = false;  // M83 default (relative extrusion)

    // Current position tracking for all 4 axes
    private decimal _currentX = 0;
    private decimal _currentY = 0;
    private decimal _currentZ = 0;
    private decimal _currentE = 0;

    // Track if we've emitted initial mode commands
    private bool _hasEmittedModeCommands = false;

    /// <inheritdoc />
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Emit G90 M82 commands at start (only once), but don't return yet
        if (!_hasEmittedModeCommands)
        {
            _hasEmittedModeCommands = true;
            _isAbsoluteMotion = true;
            _isAbsoluteExtrusion = true;
            yield return new SetAbsoluteMotionCommand(new StandardCommandGCode("G90"));
            yield return new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82"));
            // Fall through to process the current command
        }

        // Track and pass through motion mode changes
        if (cmd is SetAbsoluteMotionCommand)
        {
            _isAbsoluteMotion = true;
            yield return cmd;
            yield break;
        }

        if (cmd is SetRelativeMotionCommand)
        {
            _isAbsoluteMotion = false;
            yield return cmd;
            yield break;
        }

        // Track and pass through extrusion mode changes
        if (cmd is SetAbsoluteExtruderCommand)
        {
            _isAbsoluteExtrusion = true;
            yield return cmd;
            yield break;
        }

        if (cmd is SetRelativeExtruderCommand)
        {
            _isAbsoluteExtrusion = false;
            yield return cmd;
            yield break;
        }

        // Handle G92 position resets
        if (cmd is SetPositionCommand setPos)
        {
            // Update position tracking for specified axes
            if (setPos.X.HasValue) _currentX = setPos.X.Value;
            if (setPos.Y.HasValue) _currentY = setPos.Y.Value;
            if (setPos.Z.HasValue) _currentZ = setPos.Z.Value;
            if (setPos.E.HasValue) _currentE = setPos.E.Value;

            // Pass through unchanged (G92 is always absolute)
            yield return cmd;
            yield break;
        }

        // Convert rapid moves (G0)
        if (cmd is RapidMoveCommand rapid)
        {
            foreach (var converted in ConvertRapidMove(rapid))
                yield return converted;
            yield break;
        }

        // Convert interpolated moves (G1)
        if (cmd is InterpolatedMoveCommand move)
        {
            foreach (var converted in ConvertInterpolatedMove(move))
                yield return converted;
            yield break;
        }

        // Convert clockwise arc moves (G2)
        if (cmd is ClockwiseArcCommand cwArc)
        {
            foreach (var converted in ConvertClockwiseArc(cwArc))
                yield return converted;
            yield break;
        }

        // Convert counter-clockwise arc moves (G3)
        if (cmd is CounterClockwiseArcCommand ccwArc)
        {
            foreach (var converted in ConvertCounterClockwiseArc(ccwArc))
                yield return converted;
            yield break;
        }

        // Pass through all other commands unchanged (including raw StandardCommandGCode)
        yield return cmd;
    }

    /// <summary>
    /// Converts a rapid move (G0) to absolute coordinates if needed.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertRapidMove(RapidMoveCommand move)
    {
        // If already in absolute motion mode, just update tracking and pass through
        if (_isAbsoluteMotion)
        {
            if (move.X.HasValue) _currentX = move.X.Value;
            if (move.Y.HasValue) _currentY = move.Y.Value;
            if (move.Z.HasValue) _currentZ = move.Z.Value;

            yield return move;
            yield break;
        }

        // Convert from relative to absolute
        decimal? absX = null, absY = null, absZ = null;

        if (move.X.HasValue)
        {
            absX = _currentX + move.X.Value;
            _currentX = absX.Value;
        }

        if (move.Y.HasValue)
        {
            absY = _currentY + move.Y.Value;
            _currentY = absY.Value;
        }

        if (move.Z.HasValue)
        {
            absZ = _currentZ + move.Z.Value;
            _currentZ = absZ.Value;
        }

        // Build new command string with absolute coordinates
        var cmdStr = BuildMoveCommand("G0", absX, absY, absZ, null, move.Velocity, move.OriginalStatement);
        yield return new RapidMoveCommand(new StandardCommandGCode(cmdStr));
    }

    /// <summary>
    /// Converts an interpolated move (G1) to absolute coordinates if needed.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertInterpolatedMove(InterpolatedMoveCommand move)
    {
        // Check if we need to convert
        bool needsConversion = !_isAbsoluteMotion || !_isAbsoluteExtrusion;

        if (!needsConversion)
        {
            // Already in absolute mode for both motion and extrusion, just update tracking
            if (move.X.HasValue) _currentX = move.X.Value;
            if (move.Y.HasValue) _currentY = move.Y.Value;
            if (move.Z.HasValue) _currentZ = move.Z.Value;
            if (move.E.HasValue) _currentE = move.E.Value;

            yield return move;
            yield break;
        }

        // Convert X, Y, Z based on motion mode
        decimal? absX = null, absY = null, absZ = null;

        if (_isAbsoluteMotion)
        {
            // Already absolute, just use values and update tracking
            if (move.X.HasValue)
            {
                absX = move.X.Value;
                _currentX = absX.Value;
            }
            if (move.Y.HasValue)
            {
                absY = move.Y.Value;
                _currentY = absY.Value;
            }
            if (move.Z.HasValue)
            {
                absZ = move.Z.Value;
                _currentZ = absZ.Value;
            }
        }
        else
        {
            // Convert from relative to absolute
            if (move.X.HasValue)
            {
                absX = _currentX + move.X.Value;
                _currentX = absX.Value;
            }
            if (move.Y.HasValue)
            {
                absY = _currentY + move.Y.Value;
                _currentY = absY.Value;
            }
            if (move.Z.HasValue)
            {
                absZ = _currentZ + move.Z.Value;
                _currentZ = absZ.Value;
            }
        }

        // Convert E based on extrusion mode
        decimal? absE = null;

        if (_isAbsoluteExtrusion)
        {
            // Already absolute
            if (move.E.HasValue)
            {
                absE = move.E.Value;
                _currentE = absE.Value;
            }
        }
        else
        {
            // Convert from relative to absolute
            if (move.E.HasValue)
            {
                absE = _currentE + move.E.Value;
                _currentE = absE.Value;
            }
        }

        // Build new command string with absolute coordinates
        var cmdStr = BuildMoveCommand("G1", absX, absY, absZ, absE, move.Velocity, move.OriginalStatement);
        yield return new InterpolatedMoveCommand(new StandardCommandGCode(cmdStr));
    }

    /// <summary>
    /// Converts a clockwise arc (G2) to absolute coordinates if needed.
    /// IMPORTANT: I, J, K parameters are NOT modified (always relative to start).
    /// R parameter is NOT modified (always absolute radius).
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertClockwiseArc(ClockwiseArcCommand arc)
    {
        // Check if we need to convert endpoint coordinates
        bool needsConversion = !_isAbsoluteMotion || !_isAbsoluteExtrusion;

        if (!needsConversion)
        {
            // Already absolute, just update tracking
            if (arc.X.HasValue) _currentX = arc.X.Value;
            if (arc.Y.HasValue) _currentY = arc.Y.Value;
            if (arc.Z.HasValue) _currentZ = arc.Z.Value;
            if (arc.E.HasValue) _currentE = arc.E.Value;

            yield return arc;
            yield break;
        }

        // Convert endpoint coordinates (X, Y, Z, E) but NOT arc parameters (I, J, K, R)
        decimal? absX = null, absY = null, absZ = null, absE = null;

        // Convert X, Y, Z based on motion mode
        if (_isAbsoluteMotion)
        {
            if (arc.X.HasValue)
            {
                absX = arc.X.Value;
                _currentX = absX.Value;
            }
            if (arc.Y.HasValue)
            {
                absY = arc.Y.Value;
                _currentY = absY.Value;
            }
            if (arc.Z.HasValue)
            {
                absZ = arc.Z.Value;
                _currentZ = absZ.Value;
            }
        }
        else
        {
            if (arc.X.HasValue)
            {
                absX = _currentX + arc.X.Value;
                _currentX = absX.Value;
            }
            if (arc.Y.HasValue)
            {
                absY = _currentY + arc.Y.Value;
                _currentY = absY.Value;
            }
            if (arc.Z.HasValue)
            {
                absZ = _currentZ + arc.Z.Value;
                _currentZ = absZ.Value;
            }
        }

        // Convert E based on extrusion mode
        if (_isAbsoluteExtrusion)
        {
            if (arc.E.HasValue)
            {
                absE = arc.E.Value;
                _currentE = absE.Value;
            }
        }
        else
        {
            if (arc.E.HasValue)
            {
                absE = _currentE + arc.E.Value;
                _currentE = absE.Value;
            }
        }

        // Build new arc command preserving I, J, K, R parameters
        var cmdStr = BuildArcCommand("G2", absX, absY, absZ, absE,
            arc.I, arc.J, arc.K, arc.R, arc.Velocity, arc.OriginalStatement);
        yield return new ClockwiseArcCommand(new StandardCommandGCode(cmdStr));
    }

    /// <summary>
    /// Converts a counter-clockwise arc (G3) to absolute coordinates if needed.
    /// IMPORTANT: I, J, K parameters are NOT modified (always relative to start).
    /// R parameter is NOT modified (always absolute radius).
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertCounterClockwiseArc(CounterClockwiseArcCommand arc)
    {
        // Check if we need to convert endpoint coordinates
        bool needsConversion = !_isAbsoluteMotion || !_isAbsoluteExtrusion;

        if (!needsConversion)
        {
            // Already absolute, just update tracking
            if (arc.X.HasValue) _currentX = arc.X.Value;
            if (arc.Y.HasValue) _currentY = arc.Y.Value;
            if (arc.Z.HasValue) _currentZ = arc.Z.Value;
            if (arc.E.HasValue) _currentE = arc.E.Value;

            yield return arc;
            yield break;
        }

        // Convert endpoint coordinates (X, Y, Z, E) but NOT arc parameters (I, J, K, R)
        decimal? absX = null, absY = null, absZ = null, absE = null;

        // Convert X, Y, Z based on motion mode
        if (_isAbsoluteMotion)
        {
            if (arc.X.HasValue)
            {
                absX = arc.X.Value;
                _currentX = absX.Value;
            }
            if (arc.Y.HasValue)
            {
                absY = arc.Y.Value;
                _currentY = absY.Value;
            }
            if (arc.Z.HasValue)
            {
                absZ = arc.Z.Value;
                _currentZ = absZ.Value;
            }
        }
        else
        {
            if (arc.X.HasValue)
            {
                absX = _currentX + arc.X.Value;
                _currentX = absX.Value;
            }
            if (arc.Y.HasValue)
            {
                absY = _currentY + arc.Y.Value;
                _currentY = absY.Value;
            }
            if (arc.Z.HasValue)
            {
                absZ = _currentZ + arc.Z.Value;
                _currentZ = absZ.Value;
            }
        }

        // Convert E based on extrusion mode
        if (_isAbsoluteExtrusion)
        {
            if (arc.E.HasValue)
            {
                absE = arc.E.Value;
                _currentE = absE.Value;
            }
        }
        else
        {
            if (arc.E.HasValue)
            {
                absE = _currentE + arc.E.Value;
                _currentE = absE.Value;
            }
        }

        // Build new arc command preserving I, J, K, R parameters
        var cmdStr = BuildArcCommand("G3", absX, absY, absZ, absE,
            arc.I, arc.J, arc.K, arc.R, arc.Velocity, arc.OriginalStatement);
        yield return new CounterClockwiseArcCommand(new StandardCommandGCode(cmdStr));
    }

    /// <summary>
    /// Builds a move command string (G0/G1) with only the axes that were specified.
    /// </summary>
    private string BuildMoveCommand(string gcode, decimal? x, decimal? y, decimal? z, decimal? e,
        decimal? velocity, string originalStatement)
    {
        var sb = new StringBuilder(gcode);

        if (x.HasValue)
            sb.Append(" X").Append(x.Value.ToString(CultureInfo.InvariantCulture));

        if (y.HasValue)
            sb.Append(" Y").Append(y.Value.ToString(CultureInfo.InvariantCulture));

        if (z.HasValue)
            sb.Append(" Z").Append(z.Value.ToString(CultureInfo.InvariantCulture));

        if (e.HasValue)
            sb.Append(" E").Append(e.Value.ToString(CultureInfo.InvariantCulture));

        if (velocity.HasValue)
            sb.Append(" F").Append(velocity.Value.ToString(CultureInfo.InvariantCulture));

        // Preserve trailing comment if present
        var commentIndex = originalStatement.IndexOf(';');
        if (commentIndex >= 0)
        {
            sb.Append(" ").Append(originalStatement.Substring(commentIndex));
        }

        return sb.ToString();
    }

    /// <summary>
    /// Builds an arc command string (G2/G3) with endpoint and arc parameters.
    /// Arc parameters (I, J, K, R) are preserved exactly as provided.
    /// </summary>
    private string BuildArcCommand(string gcode, decimal? x, decimal? y, decimal? z, decimal? e,
        decimal? i, decimal? j, decimal? k, decimal? r, decimal? velocity, string originalStatement)
    {
        var sb = new StringBuilder(gcode);

        // Endpoint coordinates (converted to absolute)
        if (x.HasValue)
            sb.Append(" X").Append(x.Value.ToString(CultureInfo.InvariantCulture));

        if (y.HasValue)
            sb.Append(" Y").Append(y.Value.ToString(CultureInfo.InvariantCulture));

        if (z.HasValue)
            sb.Append(" Z").Append(z.Value.ToString(CultureInfo.InvariantCulture));

        // Arc parameters (preserved exactly - NOT converted)
        if (i.HasValue)
            sb.Append(" I").Append(i.Value.ToString(CultureInfo.InvariantCulture));

        if (j.HasValue)
            sb.Append(" J").Append(j.Value.ToString(CultureInfo.InvariantCulture));

        if (k.HasValue)
            sb.Append(" K").Append(k.Value.ToString(CultureInfo.InvariantCulture));

        if (r.HasValue)
            sb.Append(" R").Append(r.Value.ToString(CultureInfo.InvariantCulture));

        // Extrusion
        if (e.HasValue)
            sb.Append(" E").Append(e.Value.ToString(CultureInfo.InvariantCulture));

        // Velocity
        if (velocity.HasValue)
            sb.Append(" F").Append(velocity.Value.ToString(CultureInfo.InvariantCulture));

        // Preserve trailing comment if present
        var commentIndex = originalStatement.IndexOf(';');
        if (commentIndex >= 0)
        {
            sb.Append(" ").Append(originalStatement.Substring(commentIndex));
        }

        return sb.ToString();
    }
}
