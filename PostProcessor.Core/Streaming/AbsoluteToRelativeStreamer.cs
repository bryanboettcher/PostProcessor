using System.Collections.Generic;
using System.Globalization;
using System.Text;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Converts absolute-coordinate GCode commands (G90/M82) to relative-coordinate mode (G91/M83).
/// This is the inverse operation of RelativeToAbsoluteStreamer.
///
/// Tracks the current absolute position of all axes (X, Y, Z, E) and converts each move
/// into relative deltas from the previous position.
///
/// First command in stream: Emits G91 (relative motion) and M83 (relative extruder) commands.
/// Move commands: Converts absolute coordinates to relative deltas.
/// Arc commands: Converts endpoint from absolute to relative (I, J, K, R unchanged).
/// G92 commands: Updates position tracking but passes through unchanged.
/// Other commands: Passed through unchanged.
/// </summary>
public class AbsoluteToRelativeStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    // Track last known absolute position for all 4 axes
    private decimal _lastX = 0;
    private decimal _lastY = 0;
    private decimal _lastZ = 0;
    private decimal _lastE = 0;

    // Track if we've emitted mode commands
    private bool _hasEmittedModeCommands = false;

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Emit G91 and M83 at the very first command
        if (!_hasEmittedModeCommands)
        {
            _hasEmittedModeCommands = true;
            return EmitModeCommandsThenHandle(cmd);
        }

        // Handle different command types
        if (cmd is RapidMoveCommand rapidMove)
            return ConvertRapidMoveToRelative(rapidMove);

        if (cmd is InterpolatedMoveCommand interpolatedMove)
            return ConvertInterpolatedMoveToRelative(interpolatedMove);

        if (cmd is ClockwiseArcCommand clockwiseArc)
            return ConvertClockwiseArcToRelative(clockwiseArc);

        if (cmd is CounterClockwiseArcCommand counterClockwiseArc)
            return ConvertCounterClockwiseArcToRelative(counterClockwiseArc);

        if (cmd is SetPositionCommand setPos)
            return HandleSetPosition(setPos);

        // Pass through everything else unchanged
        return null;
    }

    /// <summary>
    /// Emits G91 and M83 commands at the start, then handles the first command.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> EmitModeCommandsThenHandle(GenericGCodeStatement cmd)
    {
        // Emit G91 (relative motion mode)
        yield return new SetRelativeMotionCommand(new StandardCommandGCode("G91"));

        // Emit M83 (relative extruder mode)
        yield return new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83"));

        // Now handle the actual first command
        var handled = Handle(cmd);
        if (handled != null)
        {
            foreach (var statement in handled)
                yield return statement;
        }
        else
        {
            yield return cmd;
        }
    }

    /// <summary>
    /// Converts a RapidMoveCommand from absolute to relative coordinates.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertRapidMoveToRelative(RapidMoveCommand move)
    {
        // Calculate deltas
        var deltaX = move.X.HasValue ? move.X.Value - _lastX : (decimal?)null;
        var deltaY = move.Y.HasValue ? move.Y.Value - _lastY : (decimal?)null;
        var deltaZ = move.Z.HasValue ? move.Z.Value - _lastZ : (decimal?)null;

        // Update position tracking
        if (move.X.HasValue) _lastX = move.X.Value;
        if (move.Y.HasValue) _lastY = move.Y.Value;
        if (move.Z.HasValue) _lastZ = move.Z.Value;

        // Build relative command string
        var sb = new StringBuilder("G0");

        if (deltaX.HasValue)
            sb.Append($" X{deltaX.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaY.HasValue)
            sb.Append($" Y{deltaY.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaZ.HasValue)
            sb.Append($" Z{deltaZ.Value.ToString(CultureInfo.InvariantCulture)}");
        if (move.Velocity.HasValue)
            sb.Append($" F{move.Velocity.Value.ToString(CultureInfo.InvariantCulture)}");

        yield return new RapidMoveCommand(new StandardCommandGCode(sb.ToString()));
    }

    /// <summary>
    /// Converts an InterpolatedMoveCommand from absolute to relative coordinates.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertInterpolatedMoveToRelative(InterpolatedMoveCommand move)
    {
        // Calculate deltas from last position
        var deltaX = move.X.HasValue ? move.X.Value - _lastX : (decimal?)null;
        var deltaY = move.Y.HasValue ? move.Y.Value - _lastY : (decimal?)null;
        var deltaZ = move.Z.HasValue ? move.Z.Value - _lastZ : (decimal?)null;
        var deltaE = move.E.HasValue ? move.E.Value - _lastE : (decimal?)null;

        // Update position tracking
        if (move.X.HasValue) _lastX = move.X.Value;
        if (move.Y.HasValue) _lastY = move.Y.Value;
        if (move.Z.HasValue) _lastZ = move.Z.Value;
        if (move.E.HasValue) _lastE = move.E.Value;

        // Build relative command string - only include axes that were in original command
        var sb = new StringBuilder("G1");

        if (deltaX.HasValue)
            sb.Append($" X{deltaX.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaY.HasValue)
            sb.Append($" Y{deltaY.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaZ.HasValue)
            sb.Append($" Z{deltaZ.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaE.HasValue)
            sb.Append($" E{deltaE.Value.ToString(CultureInfo.InvariantCulture)}");
        if (move.Velocity.HasValue)
            sb.Append($" F{move.Velocity.Value.ToString(CultureInfo.InvariantCulture)}");

        yield return new InterpolatedMoveCommand(new StandardCommandGCode(sb.ToString()));
    }

    /// <summary>
    /// Converts a ClockwiseArcCommand from absolute to relative endpoint coordinates.
    /// I, J, K parameters are always relative to start point, so they remain unchanged.
    /// R parameter (radius) is always absolute, so it remains unchanged.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertClockwiseArcToRelative(ClockwiseArcCommand arc)
    {
        // Calculate deltas for endpoint (X, Y, Z, E)
        var deltaX = arc.X.HasValue ? arc.X.Value - _lastX : (decimal?)null;
        var deltaY = arc.Y.HasValue ? arc.Y.Value - _lastY : (decimal?)null;
        var deltaZ = arc.Z.HasValue ? arc.Z.Value - _lastZ : (decimal?)null;
        var deltaE = arc.E.HasValue ? arc.E.Value - _lastE : (decimal?)null;

        // Update position tracking
        if (arc.X.HasValue) _lastX = arc.X.Value;
        if (arc.Y.HasValue) _lastY = arc.Y.Value;
        if (arc.Z.HasValue) _lastZ = arc.Z.Value;
        if (arc.E.HasValue) _lastE = arc.E.Value;

        // Build relative arc command
        var sb = new StringBuilder("G2");

        // Endpoint deltas (relative)
        if (deltaX.HasValue)
            sb.Append($" X{deltaX.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaY.HasValue)
            sb.Append($" Y{deltaY.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaZ.HasValue)
            sb.Append($" Z{deltaZ.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaE.HasValue)
            sb.Append($" E{deltaE.Value.ToString(CultureInfo.InvariantCulture)}");

        // Arc definition parameters - DON'T modify these
        // I, J, K are always relative to start point
        if (arc.I.HasValue)
            sb.Append($" I{arc.I.Value.ToString(CultureInfo.InvariantCulture)}");
        if (arc.J.HasValue)
            sb.Append($" J{arc.J.Value.ToString(CultureInfo.InvariantCulture)}");
        if (arc.K.HasValue)
            sb.Append($" K{arc.K.Value.ToString(CultureInfo.InvariantCulture)}");

        // R is always absolute radius
        if (arc.R.HasValue)
            sb.Append($" R{arc.R.Value.ToString(CultureInfo.InvariantCulture)}");

        // Feedrate
        if (arc.Velocity.HasValue)
            sb.Append($" F{arc.Velocity.Value.ToString(CultureInfo.InvariantCulture)}");

        yield return new ClockwiseArcCommand(new StandardCommandGCode(sb.ToString()));
    }

    /// <summary>
    /// Converts a CounterClockwiseArcCommand from absolute to relative endpoint coordinates.
    /// I, J, K parameters are always relative to start point, so they remain unchanged.
    /// R parameter (radius) is always absolute, so it remains unchanged.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertCounterClockwiseArcToRelative(CounterClockwiseArcCommand arc)
    {
        // Calculate deltas for endpoint (X, Y, Z, E)
        var deltaX = arc.X.HasValue ? arc.X.Value - _lastX : (decimal?)null;
        var deltaY = arc.Y.HasValue ? arc.Y.Value - _lastY : (decimal?)null;
        var deltaZ = arc.Z.HasValue ? arc.Z.Value - _lastZ : (decimal?)null;
        var deltaE = arc.E.HasValue ? arc.E.Value - _lastE : (decimal?)null;

        // Update position tracking
        if (arc.X.HasValue) _lastX = arc.X.Value;
        if (arc.Y.HasValue) _lastY = arc.Y.Value;
        if (arc.Z.HasValue) _lastZ = arc.Z.Value;
        if (arc.E.HasValue) _lastE = arc.E.Value;

        // Build relative arc command
        var sb = new StringBuilder("G3");

        // Endpoint deltas (relative)
        if (deltaX.HasValue)
            sb.Append($" X{deltaX.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaY.HasValue)
            sb.Append($" Y{deltaY.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaZ.HasValue)
            sb.Append($" Z{deltaZ.Value.ToString(CultureInfo.InvariantCulture)}");
        if (deltaE.HasValue)
            sb.Append($" E{deltaE.Value.ToString(CultureInfo.InvariantCulture)}");

        // Arc definition parameters - DON'T modify these
        // I, J, K are always relative to start point
        if (arc.I.HasValue)
            sb.Append($" I{arc.I.Value.ToString(CultureInfo.InvariantCulture)}");
        if (arc.J.HasValue)
            sb.Append($" J{arc.J.Value.ToString(CultureInfo.InvariantCulture)}");
        if (arc.K.HasValue)
            sb.Append($" K{arc.K.Value.ToString(CultureInfo.InvariantCulture)}");

        // R is always absolute radius
        if (arc.R.HasValue)
            sb.Append($" R{arc.R.Value.ToString(CultureInfo.InvariantCulture)}");

        // Feedrate
        if (arc.Velocity.HasValue)
            sb.Append($" F{arc.Velocity.Value.ToString(CultureInfo.InvariantCulture)}");

        yield return new CounterClockwiseArcCommand(new StandardCommandGCode(sb.ToString()));
    }

    /// <summary>
    /// Handles G92 (Set Position) commands.
    /// Updates position tracking to the new values, but passes the command through unchanged.
    /// G92 stays in absolute form even in relative mode.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> HandleSetPosition(SetPositionCommand cmd)
    {
        // Update our position tracking to the new absolute values
        if (cmd.X.HasValue) _lastX = cmd.X.Value;
        if (cmd.Y.HasValue) _lastY = cmd.Y.Value;
        if (cmd.Z.HasValue) _lastZ = cmd.Z.Value;
        if (cmd.E.HasValue) _lastE = cmd.E.Value;

        // Pass through unchanged - G92 stays in absolute form
        yield return cmd;
    }
}
