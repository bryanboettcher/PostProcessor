using System;
using System.Collections.Generic;
using System.Globalization;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Enumeration for retraction conversion direction.
/// </summary>
public enum RetractConversionMode
{
    /// <summary>
    /// Convert G1 E-moves (non-firmware retractions) to G10/G11 (firmware retractions).
    /// </summary>
    ToFirmware,

    /// <summary>
    /// Convert G10/G11 (firmware retractions) to G1 E-moves (non-firmware retractions).
    /// </summary>
    FromFirmware
}

/// <summary>
/// A stateful streamer that converts between firmware retractions (G10/G11) and
/// non-firmware retractions (G1 E-moves).
///
/// This streamer maintains state across commands:
/// - Tracks extrusion mode (absolute M82 vs relative M83)
/// - Tracks current E position (for absolute mode)
/// - Converts retractions in either direction based on configuration
///
/// Example usage (convert to firmware):
/// var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware,
///     retractionDistance: 5.0m, retractionSpeed: 3000m);
/// var converted = streamer.Process(commands);
/// </summary>
public class RetractConversionStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    // Configuration (constants for this instance)
    private readonly RetractConversionMode _mode;
    private readonly decimal _retractionDistance;
    private readonly decimal _retractionSpeed;
    private readonly decimal _unretractionDistance;
    private readonly decimal _unretractionSpeed;
    private readonly decimal _retractionThreshold;

    // State tracking (mutable, updated as commands are processed)
    private bool _isRelativeExtrusion = true; // M83 is the default (relative mode)
    private decimal _currentEPosition = 0;    // Only used in absolute mode (M82)
    private bool _isRetracted = false;        // Track whether we're currently in retracted state

    /// <summary>
    /// Initializes a new instance of the RetractConversionStreamer.
    /// </summary>
    /// <param name="mode">The conversion direction (ToFirmware or FromFirmware).</param>
    /// <param name="retractionDistance">Distance to retract in mm (default 5.0).</param>
    /// <param name="retractionSpeed">Speed for retraction in mm/min (default 3000).</param>
    /// <param name="unretractionDistance">Distance to unretract in mm (default 5.0).</param>
    /// <param name="unretractionSpeed">Speed for unretraction in mm/min (default 3000).</param>
    /// <param name="retractionThreshold">Minimum E movement to consider as retraction in mm (default 0.5).</param>
    public RetractConversionStreamer(
        RetractConversionMode mode,
        decimal retractionDistance = 5.0m,
        decimal retractionSpeed = 3000m,
        decimal unretractionDistance = 5.0m,
        decimal unretractionSpeed = 3000m,
        decimal retractionThreshold = 0.5m)
    {
        _mode = mode;
        _retractionDistance = retractionDistance;
        _retractionSpeed = retractionSpeed;
        _unretractionDistance = unretractionDistance;
        _unretractionSpeed = unretractionSpeed;
        _retractionThreshold = retractionThreshold;
    }

    /// <inheritdoc />
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Track extrusion mode changes (M82 = absolute, M83 = relative)
        if (cmd is SetAbsoluteExtruderCommand)
        {
            _isRelativeExtrusion = false;
            return null; // Pass through unchanged
        }

        if (cmd is SetRelativeExtruderCommand)
        {
            _isRelativeExtrusion = true;
            return null; // Pass through unchanged
        }

        // Track E position resets from G92 commands
        if (cmd is SetPositionCommand setPos && setPos.E.HasValue)
        {
            _currentEPosition = setPos.E.Value;
            _isRetracted = false; // Position reset means we're not retracted
            return null; // Pass through unchanged
        }

        // Handle conversion based on mode
        return _mode switch
        {
            RetractConversionMode.ToFirmware => ConvertToFirmware(cmd),
            RetractConversionMode.FromFirmware => ConvertFromFirmware(cmd),
            _ => null
        };
    }

    /// <summary>
    /// Converts non-firmware retractions (G1 E-moves) to firmware retractions (G10/G11).
    /// </summary>
    private IEnumerable<GenericGCodeStatement>? ConvertToFirmware(GenericGCodeStatement cmd)
    {
        // Only interested in interpolated moves (G1)
        if (cmd is not InterpolatedMoveCommand move)
            return null;

        // Only process if there's an E parameter
        if (!move.E.HasValue)
            return null;

        // Don't convert moves that also have X, Y, or Z changes
        // (these are extrusion moves, not pure retractions)
        if (move.X.HasValue || move.Y.HasValue || move.Z.HasValue)
            return null;

        return ConvertToFirmwareCore(move);
    }

    private IEnumerable<GenericGCodeStatement> ConvertToFirmwareCore(InterpolatedMoveCommand move)
    {
        // Calculate E change
        decimal eChange;

        if (_isRelativeExtrusion)
        {
            // In relative mode, E value IS the change
            eChange = move.E!.Value;
        }
        else
        {
            // In absolute mode, calculate change from current position
            eChange = move.E!.Value - _currentEPosition;
            _currentEPosition = move.E.Value;
        }

        // Detect retraction (negative E movement beyond threshold)
        if (eChange <= -_retractionThreshold)
        {
            _isRetracted = true; // Mark that we're now in retracted state
            yield return new FirmwareRetractCommand(
                new StandardCommandGCode($"G10 ; converted from {move.OriginalStatement}"));
        }
        // Detect unretraction (positive E movement beyond threshold, AND we're currently retracted)
        else if (eChange >= _retractionThreshold && _isRetracted)
        {
            _isRetracted = false; // No longer retracted after unretract
            yield return new FirmwareUnretractCommand(
                new StandardCommandGCode($"G11 ; converted from {move.OriginalStatement}"));
        }
        // Too small to be a retraction, or positive E movement while not retracted (normal extrusion)
        else
        {
            // Still need to track position in absolute mode
            if (!_isRelativeExtrusion)
            {
                _currentEPosition = move.E!.Value;
            }
            yield return move;
        }
    }

    /// <summary>
    /// Converts firmware retractions (G10/G11) to non-firmware retractions (G1 E-moves).
    /// Assumes the printer is in relative extrusion mode (M83).
    /// </summary>
    private IEnumerable<GenericGCodeStatement>? ConvertFromFirmware(GenericGCodeStatement cmd)
    {
        if (cmd is FirmwareRetractCommand retract)
        {
            return ConvertFirmwareRetract(retract);
        }

        if (cmd is FirmwareUnretractCommand unretract)
        {
            return ConvertFirmwareUnretract(unretract);
        }

        return null;
    }

    private IEnumerable<GenericGCodeStatement> ConvertFirmwareRetract(FirmwareRetractCommand retract)
    {
        // Generate retraction move with negative E in relative mode
        var eValue = -_retractionDistance;
        var gcodeStr = $"G1 E{eValue.ToString(CultureInfo.InvariantCulture)} F{_retractionSpeed.ToString(CultureInfo.InvariantCulture)}";
        yield return new InterpolatedMoveCommand(new StandardCommandGCode(gcodeStr));
    }

    private IEnumerable<GenericGCodeStatement> ConvertFirmwareUnretract(FirmwareUnretractCommand unretract)
    {
        // Generate unretraction move with positive E in relative mode
        var eValue = _unretractionDistance;
        var gcodeStr = $"G1 E{eValue.ToString(CultureInfo.InvariantCulture)} F{_unretractionSpeed.ToString(CultureInfo.InvariantCulture)}";
        yield return new InterpolatedMoveCommand(new StandardCommandGCode(gcodeStr));
    }
}
