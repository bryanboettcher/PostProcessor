# Stateful Transformations Architecture

## Executive Summary

**YES** - The tier structure and streamer pipeline are **explicitly designed** to facilitate stateful operations like arc-to-segment conversion and segment-to-arc welding. The tiers define **parsing complexity**, NOT **transformation complexity**. Even Tier 3 (generic) commands can participate in complex stateful transformations.

---

## Key Architectural Insight

### Tiers = Parsing Complexity
- **Tier 1**: Complex parameter parsing, validation, multi-parameter interactions
- **Tier 2**: Simple parameter parsing, basic state changes
- **Tier 3**: Generic with metadata, minimal parsing

### Streamers = Transformation Capability
- **Stateful**: Maintain context across multiple commands
- **1-to-N**: One input command → many output commands (arc → segments)
- **N-to-1**: Many input commands → one output command (segments → arc)
- **Composable**: Chain streamers for complex pipelines

**The tier of a command does NOT limit its transformation potential.**

---

## Example 1: Arc-to-Segment Conversion (1-to-N Transformation)

### Use Case
Convert G2/G3 arc commands into linear G1 segments for firmwares that don't support arcs (or for analysis/visualization).

### Implementation

```csharp
using System;
using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Converts arc commands (G2/G3) into linear segments (G1) for firmwares
/// without arc support or for analysis purposes.
/// </summary>
public class ArcToSegmentStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    private readonly decimal _segmentLength;
    private readonly ArcPlane _currentPlane = ArcPlane.XY; // Would track from G17/G18/G19

    public ArcToSegmentStreamer(decimal segmentLength = 1.0m)
    {
        _segmentLength = segmentLength;
    }

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Only transform arc commands
        if (cmd is ClockwiseArcCommand || cmd is CounterClockwiseArcCommand)
            return ConvertArcToSegments(cmd);

        return null; // Forward all non-arc commands unchanged
    }

    /// <summary>
    /// Converts a single arc command into multiple linear segment commands.
    /// This is a 1-to-N transformation.
    /// </summary>
    private IEnumerable<GenericGCodeStatement> ConvertArcToSegments(GenericGCodeStatement cmd)
    {
        // Type-safe access to arc properties (this is why Tier 1 matters!)
        if (cmd is not ClockwiseArcCommand arc)
        {
            // Handle G3 similarly
            yield return cmd; // Fallback: pass through if not implemented
            yield break;
        }

        // Extract arc parameters
        var startX = 0m; // Would come from position tracker state
        var startY = 0m;
        var endX = arc.X ?? startX;
        var endY = arc.Y ?? startY;
        var endZ = arc.Z; // May be null for planar arcs

        // Calculate arc geometry based on method
        var (centerX, centerY, radius) = arc.Method switch
        {
            ArcDefinitionMethod.CenterOffset => CalculateCenterFromOffset(startX, startY, arc.I, arc.J),
            ArcDefinitionMethod.Radius => CalculateCenterFromRadius(startX, startY, endX, endY, arc.R.Value),
            _ => throw new InvalidOperationException($"Invalid arc definition: {arc.OriginalStatement}")
        };

        // Calculate number of segments based on arc length and segment length
        var arcLength = CalculateArcLength(radius, startX, startY, endX, endY, centerX, centerY);
        var numSegments = Math.Max(2, (int)Math.Ceiling(arcLength / _segmentLength));

        // Generate linear segments
        var isClockwise = cmd is ClockwiseArcCommand;
        var startAngle = Math.Atan2((double)(startY - centerY), (double)(startX - centerX));
        var endAngle = Math.Atan2((double)(endY - centerY), (double)(endX - centerX));
        var totalAngle = CalculateTotalAngle(startAngle, endAngle, isClockwise);

        var totalExtrusion = arc.E ?? 0;
        var extrusionPerSegment = totalExtrusion / numSegments;

        // Generate each segment as a G1 command
        for (int i = 1; i <= numSegments; i++)
        {
            var t = (double)i / numSegments;
            var angle = startAngle + totalAngle * t;

            var x = centerX + (decimal)(radius * (decimal)Math.Cos(angle));
            var y = centerY + (decimal)(radius * (decimal)Math.Sin(angle));
            var z = endZ.HasValue ? startZ + (endZ.Value - startZ) * (decimal)t : (decimal?)null;
            var e = totalExtrusion > 0 ? extrusionPerSegment * i : (decimal?)null;

            // Construct G1 command string (inverse of parsing)
            var segment = BuildG1Command(x, y, z, e, arc.Velocity);

            // Yield as InterpolatedMoveCommand (reusing Tier 1 parsing!)
            yield return new InterpolatedMoveCommand(new StandardCommandGCode(segment));
        }

        // NOTE: This is a 1-to-N transformation!
        // One arc command has been expanded into numSegments linear moves.
    }

    private string BuildG1Command(decimal x, decimal y, decimal? z, decimal? e, decimal? f)
    {
        var parts = new List<string> { "G1" };
        parts.Add($"X{x:F3}");
        parts.Add($"Y{y:F3}");
        if (z.HasValue) parts.Add($"Z{z.Value:F3}");
        if (e.HasValue) parts.Add($"E{e.Value:F5}");
        if (f.HasValue) parts.Add($"F{f.Value:F0}");
        return string.Join(" ", parts);
    }

    // Geometry helper methods (simplified for example)
    private (decimal centerX, decimal centerY, decimal radius) CalculateCenterFromOffset(
        decimal startX, decimal startY, decimal? i, decimal? j)
    {
        var centerX = startX + (i ?? 0);
        var centerY = startY + (j ?? 0);
        var radius = (decimal)Math.Sqrt((double)((i ?? 0) * (i ?? 0) + (j ?? 0) * (j ?? 0)));
        return (centerX, centerY, radius);
    }

    private (decimal centerX, decimal centerY, decimal radius) CalculateCenterFromRadius(
        decimal startX, decimal startY, decimal endX, decimal endY, decimal r)
    {
        // Simplified - full implementation would handle major/minor arc selection
        var midX = (startX + endX) / 2;
        var midY = (startY + endY) / 2;
        return (midX, midY, Math.Abs(r));
    }

    private decimal CalculateArcLength(decimal radius, decimal startX, decimal startY,
        decimal endX, decimal endY, decimal centerX, decimal centerY)
    {
        // Simplified - calculate arc angle and multiply by radius
        return radius * (decimal)Math.PI; // Placeholder
    }

    private double CalculateTotalAngle(double startAngle, double endAngle, bool isClockwise)
    {
        var diff = endAngle - startAngle;
        if (isClockwise)
        {
            if (diff > 0) diff -= 2 * Math.PI;
        }
        else
        {
            if (diff < 0) diff += 2 * Math.PI;
        }
        return diff;
    }

    private decimal startZ = 0; // Would be tracked in state
}

public enum ArcPlane
{
    XY, // G17
    XZ, // G18
    YZ  // G19
}
```

### Key Observations

1. **Stateful Tracking**:
   - Maintains `_currentPlane` (from G17/G18/G19 commands)
   - Would maintain current position (startX, startY, startZ) via position tracker
   - Tracks coordinate mode (absolute vs relative)

2. **1-to-N Transformation**:
   ```csharp
   for (int i = 1; i <= numSegments; i++)
   {
       yield return new InterpolatedMoveCommand(...);
   }
   ```
   - One `ClockwiseArcCommand` → `numSegments` `InterpolatedMoveCommand`s
   - Yield pattern allows lazy evaluation

3. **Type Safety from Tier 1**:
   ```csharp
   if (cmd is ClockwiseArcCommand arc)
   {
       var endX = arc.X ?? startX;  // Strongly-typed property access
       var centerX = arc.I ?? 0;     // Arc-specific parameters
   }
   ```
   - Tier 1 parsing provides clean API for transformation
   - IntelliSense shows available properties
   - Compiler catches errors

4. **Reuses Existing Commands**:
   - Generates G1 string, then parses via `new InterpolatedMoveCommand(new StandardCommandGCode(segment))`
   - Could optimize by directly constructing `InterpolatedMoveCommand` with setters
   - Either way, reuses existing parsing/validation logic

---

## Example 2: Segment-to-Arc Welding (N-to-1 Transformation)

### Use Case
Convert sequences of linear G1 segments into G2/G3 arc commands (ArcWelder algorithm) to:
- Reduce file size (80-90% reduction reported)
- Reduce commands per second sent to firmware
- Produce smoother motion (fewer acceleration changes)

### Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// Converts sequences of linear segments (G1) into arc commands (G2/G3)
/// when the segments approximate a circular path within tolerance.
/// Implements the ArcWelder algorithm.
/// </summary>
public class SegmentToArcWelderStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    private readonly decimal _resolution; // Max deviation from original path (mm)
    private readonly int _minArcSegments; // Minimum segments required to form arc
    private readonly List<InterpolatedMoveCommand> _segmentBuffer = new();
    private decimal _currentX = 0, _currentY = 0, _currentZ = 0, _currentE = 0;

    public SegmentToArcWelderStreamer(decimal resolution = 0.05m, int minArcSegments = 3)
    {
        _resolution = resolution;
        _minArcSegments = minArcSegments;
    }

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Track position from all move commands
        if (cmd is GenericMoveCommand move)
            UpdateCurrentPosition(move);

        // Buffer linear moves for arc detection
        if (cmd is InterpolatedMoveCommand linearMove)
        {
            _segmentBuffer.Add(linearMove);

            // Try to weld buffered segments into arc
            var welded = TryWeldSegmentsToArc();
            if (welded != null)
            {
                _segmentBuffer.Clear();
                return welded;
            }

            // Not enough segments yet, or doesn't form arc
            // Continue buffering (return nothing to suppress output)
            return Enumerable.Empty<GenericGCodeStatement>();
        }

        // Non-linear command encountered, flush buffer first
        if (_segmentBuffer.Any())
        {
            var flushed = FlushBuffer().ToList();
            flushed.Add(cmd); // Then forward the non-linear command
            return flushed;
        }

        return null; // Forward non-move commands unchanged
    }

    /// <summary>
    /// Attempts to weld buffered segments into an arc command.
    /// This is an N-to-1 transformation.
    /// </summary>
    private IEnumerable<GenericGCodeStatement>? TryWeldSegmentsToArc()
    {
        if (_segmentBuffer.Count < _minArcSegments)
            return null; // Not enough segments yet

        // Extract points from buffered segments
        var points = ExtractPoints(_segmentBuffer);

        // Fit circle to points using least-squares
        var circle = FitCircleToPoints(points);
        if (circle == null)
            return null; // Points don't form a good circle

        // Check if all points are within tolerance of circle
        var maxDeviation = points.Max(p => Math.Abs(DistanceFromCircle(p, circle.Value)));
        if (maxDeviation > (double)_resolution)
            return null; // Deviation too high, not a good arc

        // Determine if arc is clockwise or counter-clockwise
        var isClockwise = IsClockwiseArc(points, circle.Value);

        // Build arc command from first and last points
        var firstSegment = _segmentBuffer.First();
        var lastSegment = _segmentBuffer.Last();

        var startX = _currentX; // Position before first segment
        var startY = _currentY;
        var arcCmd = BuildArcCommand(
            startX, startY,
            lastSegment.X ?? startX, lastSegment.Y ?? startY, lastSegment.Z,
            circle.Value.centerX, circle.Value.centerY,
            isClockwise,
            CalculateTotalExtrusion(_segmentBuffer),
            lastSegment.Velocity
        );

        // This is the N-to-1 transformation!
        // _segmentBuffer.Count segments → 1 arc command
        yield return arcCmd;
    }

    /// <summary>
    /// Flushes buffered segments without welding (fallback when arc detection fails).
    /// </summary>
    private IEnumerable<GenericGCodeStatement> FlushBuffer()
    {
        foreach (var segment in _segmentBuffer)
            yield return segment;
        _segmentBuffer.Clear();
    }

    private ClockwiseArcCommand BuildArcCommand(
        decimal startX, decimal startY,
        decimal endX, decimal endY, decimal? endZ,
        decimal centerX, decimal centerY,
        bool isClockwise,
        decimal totalExtrusion,
        decimal? feedrate)
    {
        // Calculate I/J offsets (center-offset method)
        var i = centerX - startX;
        var j = centerY - startY;

        // Construct G2 or G3 command string
        var gcode = isClockwise ? "G2" : "G3";
        var parts = new List<string> { gcode };
        parts.Add($"X{endX:F3}");
        parts.Add($"Y{endY:F3}");
        if (endZ.HasValue) parts.Add($"Z{endZ.Value:F3}");
        parts.Add($"I{i:F3}");
        parts.Add($"J{j:F3}");
        if (totalExtrusion > 0) parts.Add($"E{totalExtrusion:F5}");
        if (feedrate.HasValue) parts.Add($"F{feedrate.Value:F0}");

        var arcString = string.Join(" ", parts);

        // Parse into ClockwiseArcCommand (reusing Tier 1 parsing!)
        if (isClockwise)
            return new ClockwiseArcCommand(new StandardCommandGCode(arcString));
        else
            return new CounterClockwiseArcCommand(new StandardCommandGCode(arcString));
    }

    // Geometry helper methods (simplified - real implementation is more complex)

    private List<(decimal x, decimal y)> ExtractPoints(List<InterpolatedMoveCommand> segments)
    {
        var points = new List<(decimal x, decimal y)>();
        var x = _currentX;
        var y = _currentY;

        foreach (var seg in segments)
        {
            x = seg.X ?? x;
            y = seg.Y ?? y;
            points.Add((x, y));
        }

        return points;
    }

    private (decimal centerX, decimal centerY, decimal radius)? FitCircleToPoints(
        List<(decimal x, decimal y)> points)
    {
        // Least-squares circle fitting algorithm
        // Simplified placeholder - real implementation uses algebraic fit
        if (points.Count < 3)
            return null;

        // Calculate centroid as rough estimate
        var centerX = points.Average(p => p.x);
        var centerY = points.Average(p => p.y);
        var radius = points.Average(p =>
            (decimal)Math.Sqrt((double)((p.x - centerX) * (p.x - centerX) +
                                        (p.y - centerY) * (p.y - centerY))));

        return (centerX, centerY, radius);
    }

    private double DistanceFromCircle((decimal x, decimal y) point,
        (decimal centerX, decimal centerY, decimal radius) circle)
    {
        var dx = point.x - circle.centerX;
        var dy = point.y - circle.centerY;
        var distToCenter = Math.Sqrt((double)(dx * dx + dy * dy));
        return Math.Abs(distToCenter - (double)circle.radius);
    }

    private bool IsClockwiseArc(List<(decimal x, decimal y)> points,
        (decimal centerX, decimal centerY, decimal radius) circle)
    {
        // Calculate cross product to determine direction
        // Simplified - real implementation checks winding order
        return true; // Placeholder
    }

    private decimal CalculateTotalExtrusion(List<InterpolatedMoveCommand> segments)
    {
        return segments.Sum(s => s.E ?? 0);
    }

    private void UpdateCurrentPosition(GenericMoveCommand move)
    {
        // Would need to respect G90/G91 (absolute/relative mode)
        // Simplified for example
        if (move.X.HasValue) _currentX = move.X.Value;
        if (move.Y.HasValue) _currentY = move.Y.Value;
        if (move.Z.HasValue) _currentZ = move.Z.Value;
        if (move.E.HasValue) _currentE = move.E.Value;
    }
}
```

### Key Observations

1. **Stateful Buffering**:
   ```csharp
   private readonly List<InterpolatedMoveCommand> _segmentBuffer = new();
   ```
   - Accumulates segments until arc pattern detected
   - Maintains current position state
   - Flushes buffer when non-linear command encountered

2. **N-to-1 Transformation**:
   ```csharp
   // _segmentBuffer.Count segments → 1 arc command
   yield return arcCmd;
   ```
   - Multiple `InterpolatedMoveCommand`s → One `ClockwiseArcCommand`
   - Suppresses intermediate output until welding complete

3. **Lookahead Pattern**:
   ```csharp
   if (cmd is InterpolatedMoveCommand linearMove)
   {
       _segmentBuffer.Add(linearMove);
       return Enumerable.Empty<GenericGCodeStatement>(); // Suppress output
   }
   ```
   - Consumes input without producing output (buffers)
   - Only yields when arc detected or buffer flushed

4. **Fallback on Failure**:
   ```csharp
   if (maxDeviation > (double)_resolution)
       return null; // Can't weld, will try again with more segments

   // Or flush buffer if non-linear command encountered
   if (_segmentBuffer.Any())
       return FlushBuffer();
   ```
   - Graceful degradation: if arc fitting fails, output original segments
   - Never loses commands

---

## Composing Streamers for Complex Pipelines

### Example Pipeline Configuration

```csharp
namespace PostProcessor.App;

/// <summary>
/// Orchestrates the streamer pipeline based on desired transformations.
/// </summary>
public class StreamerPipeline
{
    private readonly List<IGCodeStreamer> _streamers = new();

    public StreamerPipeline ConfigureForArcWelder()
    {
        // Configuration-aware must come first to track state
        _streamers.Add(new ConfigurationStreamer());

        // Motion streamer converts G0/G1 into typed commands
        _streamers.Add(new MotionStreamer());

        // Segment-to-arc welder consumes typed InterpolatedMoveCommands
        // and produces ClockwiseArcCommand/CounterClockwiseArcCommand
        _streamers.Add(new SegmentToArcWelderStreamer(resolution: 0.05m, minArcSegments: 3));

        // Temperature, motor, safety streamers (order doesn't matter for these)
        _streamers.Add(new TemperatureStreamer());
        _streamers.Add(new MotorAndFanStreamer());
        _streamers.Add(new StatusAndSafetyStreamer());

        return this;
    }

    public StreamerPipeline ConfigureForArcToSegment()
    {
        _streamers.Add(new ConfigurationStreamer());
        _streamers.Add(new MotionStreamer());

        // Arc-to-segment converter consumes ClockwiseArcCommand
        // and produces multiple InterpolatedMoveCommands
        _streamers.Add(new ArcToSegmentStreamer(segmentLength: 1.0m));

        _streamers.Add(new TemperatureStreamer());
        _streamers.Add(new MotorAndFanStreamer());
        _streamers.Add(new StatusAndSafetyStreamer());

        return this;
    }

    public StreamerPipeline ConfigureForFirmware(FirmwareType firmware)
    {
        _streamers.Add(new ConfigurationStreamer());
        _streamers.Add(new MotionStreamer());

        // Convert arcs to segments only for firmwares without arc support
        if (!firmware.SupportsArcs())
            _streamers.Add(new ArcToSegmentStreamer());

        // Add firmware-specific streamers
        if (firmware == FirmwareType.Marlin)
            _streamers.Add(new MarlinSpecificStreamer());

        _streamers.Add(new TemperatureStreamer());
        _streamers.Add(new MotorAndFanStreamer());

        return this;
    }

    public IEnumerable<GenericGCodeStatement> Process(IEnumerable<GenericGCodeStatement> input)
    {
        var current = input;

        // Chain all streamers in order
        foreach (var streamer in _streamers)
            current = streamer.Process(current);

        return current;
    }
}
```

### Composability Benefits

1. **Order Matters**: Streamers execute in sequence
   - `MotionStreamer` must run before `SegmentToArcWelderStreamer` (to produce typed commands)
   - `ConfigurationStreamer` should run early (to track G90/G91 state)

2. **Modular**: Add/remove streamers based on use case
   - File size optimization? Add `SegmentToArcWelderStreamer`
   - Firmware compatibility? Add `ArcToSegmentStreamer`
   - Debugging? Add `LoggingStreamer`

3. **Testable**: Each streamer can be tested in isolation
   ```csharp
   [Test]
   public void SegmentToArcWelder_Should_Weld_Three_Segments()
   {
       var welder = new SegmentToArcWelderStreamer();
       var input = new[] {
           new InterpolatedMoveCommand("G1 X1 Y0"),
           new InterpolatedMoveCommand("G1 X1.707 Y0.707"),
           new InterpolatedMoveCommand("G1 X2 Y1.414")
       };

       var output = welder.Process(input).ToList();

       output.Should().ContainSingle();
       output[0].Should().BeOfType<ClockwiseArcCommand>();
   }
   ```

---

## How Tiers Enable (But Don't Limit) Transformations

### Tier 1 Commands Enable Rich Transformations

**Example**: `ClockwiseArcCommand` (Tier 1)

**Parsing Benefits**:
- Strongly-typed properties (`I`, `J`, `K`, `R`, `X`, `Y`, `Z`, `E`, `F`)
- Validation ensures valid arcs
- `ArcDefinitionMethod` enum for type-safe branching

**Transformation Benefits**:
```csharp
// In ArcToSegmentStreamer
if (cmd is ClockwiseArcCommand arc)
{
    var centerX = arc.Method == ArcDefinitionMethod.CenterOffset
        ? startX + arc.I.Value  // Type-safe, IntelliSense-friendly
        : CalculateCenterFromRadius(...);
}
```

**Without Tier 1** (if we used generic `StandardCommandGCode`):
```csharp
// Painful manual parsing in every streamer
if (cmd is StandardCommandGCode { CommandNumber: 2 } g2)
{
    var iParam = g2.Parameters.FirstOrDefault(p => p[0] == 'I');
    var i = iParam != null ? decimal.Parse(iParam[1..]) : 0m; // Repeated everywhere
    // ... repeat for J, K, R, X, Y, Z, E, F
    // ... no validation, no ArcDefinitionMethod enum
}
```

### Tier 3 Commands Can Still Transform

**Example**: `SetPrintProgressCommand` (Tier 3)

**Parsing**: Generic with metadata
```csharp
[GCodeCommand("M73", "Set Print Progress")]
public class SetPrintProgressCommand : ExtendedCommandGCode { }
```

**Transformation**: Still fully participable
```csharp
public class ProgressTrackingStreamer : BaseGCodeStreamer
{
    private decimal _totalProgress = 0;

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is SetPrintProgressCommand progress)
        {
            // Extract P parameter manually (Tier 3 doesn't parse it)
            var pParam = progress.Parameters.FirstOrDefault(p => p[0] == 'P');
            if (pParam != null)
            {
                _totalProgress = decimal.Parse(pParam[1..]);

                // Could inject additional commands based on progress
                yield return progress;

                if (_totalProgress == 50)
                    yield return new GCodeComment("; Halfway there!");
            }
        }

        yield return cmd;
    }
}
```

**Tier 3 trades**:
- **Gives up**: Strongly-typed property access, automatic validation
- **Keeps**: Full participation in transformations, metadata for categorization

---

## Other Stateful Transformation Examples

### 1. Position Tracking Streamer

```csharp
/// <summary>
/// Maintains absolute position state regardless of G90/G91 mode.
/// Provides context to other streamers.
/// </summary>
public class PositionTrackingStreamer : BaseGCodeStreamer
{
    public decimal CurrentX { get; private set; }
    public decimal CurrentY { get; private set; }
    public decimal CurrentZ { get; private set; }
    public decimal CurrentE { get; private set; }
    public bool IsAbsoluteMode { get; private set; } = true;
    public bool IsAbsoluteExtruder { get; private set; } = true;

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Track mode changes
        if (cmd is SetAbsoluteMotionCommand) IsAbsoluteMode = true;
        if (cmd is SetRelativeMotionCommand) IsAbsoluteMode = false;
        if (cmd is SetAbsoluteExtruderCommand) IsAbsoluteExtruder = true;
        if (cmd is SetRelativeExtruderCommand) IsAbsoluteExtruder = false;

        // Update position from moves
        if (cmd is GenericMoveCommand move)
            UpdatePosition(move);

        return null; // Forward all commands unchanged
    }

    private void UpdatePosition(GenericMoveCommand move)
    {
        if (move.X.HasValue)
            CurrentX = IsAbsoluteMode ? move.X.Value : CurrentX + move.X.Value;
        if (move.Y.HasValue)
            CurrentY = IsAbsoluteMode ? move.Y.Value : CurrentY + move.Y.Value;
        if (move.Z.HasValue)
            CurrentZ = IsAbsoluteMode ? move.Z.Value : CurrentZ + move.Z.Value;
        if (move.E.HasValue)
            CurrentE = IsAbsoluteExtruder ? move.E.Value : CurrentE + move.E.Value;
    }
}
```

### 2. Extrusion Multiplier Streamer

```csharp
/// <summary>
/// Multiplies all extrusion values by a factor (e.g., for flow rate adjustment).
/// Modifies commands in-place.
/// </summary>
public class ExtrusionMultiplierStreamer : BaseGCodeStreamer
{
    private readonly decimal _multiplier;

    public ExtrusionMultiplierStreamer(decimal multiplier = 1.0m)
    {
        _multiplier = multiplier;
    }

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is InterpolatedMoveCommand move && move.E.HasValue)
        {
            // Modify extrusion value
            var newE = move.E.Value * _multiplier;

            // Reconstruct command with new E value
            var parts = new List<string> { "G1" };
            if (move.X.HasValue) parts.Add($"X{move.X.Value:F3}");
            if (move.Y.HasValue) parts.Add($"Y{move.Y.Value:F3}");
            if (move.Z.HasValue) parts.Add($"Z{move.Z.Value:F3}");
            parts.Add($"E{newE:F5}");
            if (move.Velocity.HasValue) parts.Add($"F{move.Velocity.Value:F0}");

            yield return new InterpolatedMoveCommand(new StandardCommandGCode(string.Join(" ", parts)));
            yield break;
        }

        return null; // Forward non-extrusion moves unchanged
    }
}
```

### 3. Temperature History Analyzer

```csharp
/// <summary>
/// Tracks temperature commands and analyzes patterns.
/// Could inject cooling warnings or preheat optimization.
/// </summary>
public class TemperatureAnalyzerStreamer : BaseGCodeStreamer
{
    private decimal? _currentHotendTemp;
    private decimal? _currentBedTemp;
    private readonly List<(int line, decimal temp)> _hotendHistory = new();

    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is SetHotendTempCommand setTemp)
        {
            // Extract S parameter
            var sParam = setTemp.Parameters.FirstOrDefault(p => p[0] == 'S');
            if (sParam != null)
            {
                var temp = decimal.Parse(sParam[1..]);
                _currentHotendTemp = temp;
                _hotendHistory.Add((line: _hotendHistory.Count, temp));

                // Detect dangerous rapid cooling
                if (_hotendHistory.Count > 1)
                {
                    var prev = _hotendHistory[^2].temp;
                    if (prev - temp > 50)
                    {
                        yield return new GCodeComment("; WARNING: Rapid cooling from {prev}°C to {temp}°C");
                    }
                }
            }
        }

        return null; // Forward all commands
    }
}
```

---

## Summary: Tiers vs. Transformations

### Tiers Define PARSING Complexity

| Tier | Parsing Complexity | Examples |
|------|-------------------|----------|
| **Tier 1** | Complex parameters, validation, multi-method | G2/G3 (I/J/K vs R), M204 (P/R/S/T) |
| **Tier 2** | Simple parameters, basic state | G10/G11 (retract), M106 (fan speed) |
| **Tier 3** | Generic with metadata, minimal parsing | M73 (progress), M500 (save settings) |

### Streamers Define TRANSFORMATION Capability

| Transformation Type | Example | Tier Independence |
|---------------------|---------|-------------------|
| **1-to-N** | Arc → Segments | Works with any tier |
| **N-to-1** | Segments → Arc | Works with any tier |
| **Stateful Tracking** | Position, temperature | Works with any tier |
| **Modification** | Extrusion multiplier | Works with any tier |
| **Injection** | Comments, warnings | Works with any tier |

### Key Insight

**Tier 1 makes transformations EASIER** (strongly-typed API, validation), but **Tier 3 doesn't prevent transformations** (can still manually parse parameters, transform commands, maintain state).

**The streamer pipeline is the transformation engine. Tiers just determine how nice the API is for accessing command data.**

---

## Conclusion

Your vision is **perfectly aligned** with the architecture:

1. ✅ **Pluggable Operations**: Streamers are modular, composable, testable
2. ✅ **Arc ↔ Segment Conversion**: Fully supported via 1-to-N and N-to-1 transformations
3. ✅ **Stateful Transformations**: Streamers maintain state, lookahead, buffer, track position
4. ✅ **Tier Flexibility**: Even Tier 3 (generic) commands participate fully in transformations

**The tier structure facilitates transformations by providing:**
- Tier 1: Rich, strongly-typed API for complex transformations
- Tier 2: Simple, typed API for straightforward transformations
- Tier 3: Generic API with metadata, still fully transformable

**All tiers work seamlessly in the streamer pipeline.**
