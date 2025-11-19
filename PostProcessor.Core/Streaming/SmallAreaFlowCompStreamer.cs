// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

using System;
using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.FlowCompensation;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Applies Small Area Flow Compensation to extrusion moves.
/// Adjusts extrusion amount based on segment length to prevent over-extrusion
/// in small solid infill areas.
///
/// Must run after:
/// - ConfigurationAwareGCodeStreamer (to track G90/G91, M82/M83)
/// - MotionAwareGCodeStreamer (to get typed InterpolatedMoveCommand)
/// </summary>
public class SmallAreaFlowCompStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    private readonly FlowCompensationConfig _config;

    // Position tracking state
    private decimal _currentX = 0;
    private decimal _currentY = 0;
    private decimal _currentZ = 0;
    private decimal _currentE = 0;

    // Mode tracking state
    private bool _isAbsoluteMotionMode = true;  // G90 vs G91
    private bool _isAbsoluteExtruderMode = true; // M82 vs M83
    private bool _isMillimeters = true;          // G21 vs G20

    // Layer tracking
    private int _currentLayer = 0;
    private bool _isFirstLayer = true;

    public SmallAreaFlowCompStreamer(FlowCompensationConfig config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Track configuration changes
        UpdateStateFromConfigCommands(cmd);

        // Track layer changes (from comments or Z movements)
        UpdateLayerState(cmd);

        // Track position from all move commands
        if (cmd is GenericMoveCommand move)
            UpdatePosition(move);

        // Apply compensation to interpolated moves with extrusion
        if (cmd is InterpolatedMoveCommand interpolatedMove &&
            interpolatedMove.E.HasValue &&
            ShouldApplyCompensation())
        {
            return ApplyFlowCompensation(interpolatedMove);
        }

        return null; // Forward all other commands unchanged
    }

    /// <summary>
    /// Apply flow compensation to an interpolated move command.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ApplyFlowCompensation(
        InterpolatedMoveCommand move)
    {
        // Calculate segment length
        var segmentLength = SegmentLengthCalculator.CalculateSegmentLength(
            _currentX, _currentY, _currentZ,
            move.X, move.Y, move.Z,
            _isAbsoluteMotionMode);

        // Skip if outside effective range
        if (segmentLength < _config.MinLength || segmentLength > _config.MaxLength)
        {
            yield return move;
            yield break;
        }

        // Get compensation factor from curve
        var compensationFactor = _config.Curve.GetCompensationFactor(segmentLength);

        // Apply strength scaling
        var effectiveFactor = 1.0m - (1.0m - compensationFactor) * _config.Strength;

        // Calculate new extrusion value
        var originalE = move.E!.Value;
        var newE = originalE * effectiveFactor;

        // Reconstruct command with modified E
        var modifiedCommand = BuildModifiedMove(move, newE);

        yield return modifiedCommand;
    }

    /// <summary>
    /// Build a new InterpolatedMoveCommand with modified E value.
    /// </summary>
    private InterpolatedMoveCommand BuildModifiedMove(
        InterpolatedMoveCommand original, decimal newE)
    {
        // Build GCode string
        var parts = new List<string> { "G1" };
        if (original.X.HasValue) parts.Add($"X{original.X.Value:F3}");
        if (original.Y.HasValue) parts.Add($"Y{original.Y.Value:F3}");
        if (original.Z.HasValue) parts.Add($"Z{original.Z.Value:F3}");
        parts.Add($"E{newE:F5}");
        if (original.Velocity.HasValue) parts.Add($"F{original.Velocity.Value:F0}");

        var gcodeString = string.Join(" ", parts);

        // Parse back into typed command (reuses existing parsing logic)
        return new(new(gcodeString));
    }

    /// <summary>
    /// Determine if compensation should be applied based on current state.
    /// </summary>
    private bool ShouldApplyCompensation()
    {
        // Skip first layer if configured
        if (_isFirstLayer && !_config.ApplyToFirstLayer)
            return false;

        // Only apply in millimeter mode (formula assumes mm)
        if (!_isMillimeters)
            return false;

        return true;
    }

    /// <summary>
    /// Update internal position state from move commands.
    /// </summary>
    private void UpdatePosition(GenericMoveCommand move)
    {
        // Only InterpolatedMoveCommand has X, Y, Z, E properties
        if (move is InterpolatedMoveCommand interpolated)
        {
            if (interpolated.X.HasValue)
                _currentX = _isAbsoluteMotionMode ? interpolated.X.Value : _currentX + interpolated.X.Value;
            if (interpolated.Y.HasValue)
                _currentY = _isAbsoluteMotionMode ? interpolated.Y.Value : _currentY + interpolated.Y.Value;
            if (interpolated.Z.HasValue)
                _currentZ = _isAbsoluteMotionMode ? interpolated.Z.Value : _currentZ + interpolated.Z.Value;
            if (interpolated.E.HasValue)
                _currentE = _isAbsoluteExtruderMode ? interpolated.E.Value : _currentE + interpolated.E.Value;
        }
    }

    /// <summary>
    /// Track configuration state changes (G90/G91, M82/M83, G20/G21).
    /// </summary>
    private void UpdateStateFromConfigCommands(GenericGCodeStatement cmd)
    {
        // Track from typed commands
        if (cmd is SetAbsoluteMotionCommand)
            _isAbsoluteMotionMode = true;
        else if (cmd is SetRelativeMotionCommand)
            _isAbsoluteMotionMode = false;

        if (cmd is SetAbsoluteExtruderCommand)
            _isAbsoluteExtruderMode = true;
        else if (cmd is SetRelativeExtruderCommand)
            _isAbsoluteExtruderMode = false;

        if (cmd is SetMillimeterUnitsCommand)
            _isMillimeters = true;
        else if (cmd is SetInchUnitsCommand)
            _isMillimeters = false;
    }

    /// <summary>
    /// Track layer changes to detect first layer.
    /// </summary>
    private void UpdateLayerState(GenericGCodeStatement cmd)
    {
        // Detect layer change from slicer comments
        if (cmd is GCodeComment comment)
        {
            var text = comment.OriginalStatement.ToLower();
            if (text.Contains("layer"))
            {
                _currentLayer++;
                _isFirstLayer = _currentLayer <= 1;
            }
        }
    }
}
