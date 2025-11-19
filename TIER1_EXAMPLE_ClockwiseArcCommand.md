# Tier 1 Implementation Example: G2 Clockwise Arc Command

## Overview

This document demonstrates a complete Tier 1 implementation for the G2 (Clockwise Arc Move) command, showing the reasoning behind each architectural decision.

---

## Why G2/G3 Qualifies as Tier 1

Arc commands are **complex enough to warrant fully-typed classes** because:

1. **Multiple Parameter Parsing Methods**:
   - Center-offset method: `I`, `J`, `K` parameters define arc center relative to start point
   - Radius method: `R` parameter defines arc radius
   - Mutual exclusivity rules between methods

2. **Validation Requirements**:
   - Must have endpoint (X/Y/Z) coordinates
   - Must have either I/J/K OR R (not both, not neither)
   - R method requires exactly 2 endpoints for unique arc determination

3. **Future Transformation Needs**:
   - Arc-to-line segment conversion for firmwares without arc support
   - Arc plane selection awareness (G17/G18/G19 context)
   - Extrusion calculation along arc path

4. **Inheritance Benefits**:
   - Shares X/Y/Z/E/F parsing with other move commands via `GenericMoveCommand`
   - Type-safe differentiation from linear moves (G0/G1)

---

## Implementation

### File: `PostProcessor.Core/GCodes/Motion/ClockwiseArcCommand.cs`

```csharp
using System;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Represents a G2 clockwise arc move command.
/// Arcs are defined using either:
/// 1. Center-offset method: I/J/K parameters specify offset from start point to arc center
/// 2. Radius method: R parameter specifies arc radius
///
/// Examples:
/// - G2 X10 Y10 I5 J0 F1000 (center-offset: arc center at start + (5,0))
/// - G2 X10 Y10 R7.071 F1000 (radius: arc with 7.071mm radius)
/// </summary>
public class ClockwiseArcCommand : GenericMoveCommand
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
    /// Constructs a ClockwiseArcCommand from a parsed StandardCommandGCode.
    /// </summary>
    /// <param name="cmd">The G2 command to parse.</param>
    /// <exception cref="ArgumentException">Thrown if arc parameters are invalid.</exception>
    public ClockwiseArcCommand(StandardCommandGCode cmd) : base(cmd)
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

        // Validation Rule 2: Should have at least one endpoint coordinate
        // (Note: Some firmwares allow full-circle arcs with no endpoint change,
        // but this is rare. We'll warn but not fail.)
        if (!X.HasValue && !Y.HasValue && !Z.HasValue)
        {
            // Could log a warning here in a real implementation
            // For now, we'll allow it (might be a full-circle arc)
        }

        // Validation Rule 3: Radius method requires unique arc determination
        // (This is complex to validate without knowing start point, so we defer
        // to firmware. We just ensure R is reasonable.)
        if (R.HasValue && R.Value == 0)
        {
            throw new ArgumentException(
                $"Arc radius cannot be zero. Command: {OriginalStatement}");
        }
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

        return $"Clockwise Arc {method} {endpoint}{extrusion}{feedrate}";
    }
}

/// <summary>
/// Defines the method used to specify the arc geometry.
/// </summary>
public enum ArcDefinitionMethod
{
    /// <summary>
    /// No arc definition provided (invalid).
    /// </summary>
    None,

    /// <summary>
    /// Arc defined by center offset (I, J, K parameters).
    /// Most common method. Center = Start + (I, J, K).
    /// </summary>
    CenterOffset,

    /// <summary>
    /// Arc defined by radius (R parameter).
    /// Positive R = minor arc (&lt;180°), negative R = major arc (&gt;180°).
    /// </summary>
    Radius
}
```

---

## Architectural Decisions & Reasoning

### Decision 1: Inherit from `GenericMoveCommand`

**Choice**: `ClockwiseArcCommand : GenericMoveCommand`

**Reasoning**:
- **DRY Principle**: Reuses existing X/Y/Z/E/F parsing logic (60+ lines of code)
- **Type Hierarchy**: Arcs ARE moves, semantically fits the inheritance model
- **Consistency**: Same property access patterns as `InterpolatedMoveCommand` and `RapidMoveCommand`
- **Future-Proofing**: Any enhancements to move parsing (e.g., multi-axis A/B/C support) automatically apply

**Alternative Considered**: Inherit directly from `StandardCommandGCode`
- **Rejected**: Would duplicate all the position/velocity parsing logic

---

### Decision 2: Expose X/Y/Z/E Properties (Even Though Inherited)

**Choice**: Explicitly declare X/Y/Z/E properties as getters/setters into `Positions` array

**Reasoning**:
- **Discoverability**: IntelliSense shows arc-specific API (users don't need to know about `Positions` array)
- **Documentation**: Can add arc-specific XML comments (e.g., "X endpoint of the arc")
- **Consistency**: Matches existing `InterpolatedMoveCommand` pattern (see lines 13-50 of InterpolatedMoveCommand.cs)
- **Type Safety**: Prevents direct array manipulation

**Alternative Considered**: Rely on inherited `Positions` array access
- **Rejected**: Poor developer experience, requires knowledge of `UnderstoodAxes` enum indices

---

### Decision 3: Parse Arc Parameters in Separate Method

**Choice**: `ParseArcParameters()` called from constructor

**Reasoning**:
- **Separation of Concerns**: Base class handles move params, derived class handles arc params
- **Readability**: Constructor stays clean, logic is compartmentalized
- **Testability**: Could be made `protected` and tested independently if needed
- **Extension Point**: Future arc types (G3) can override if needed

**Alternative Considered**: Inline parsing in constructor
- **Rejected**: Constructor would be 30+ lines, mixing concerns

---

### Decision 4: Validate Parameters with Exceptions

**Choice**: `ValidateArcDefinition()` throws `ArgumentException` on invalid arcs

**Reasoning**:
- **Fail-Fast Principle**: Invalid GCode should be caught at parse time, not later in pipeline
- **Clear Error Messages**: User gets actionable feedback (e.g., "cannot use both R and I/J/K")
- **Prevents Silent Errors**: Better than creating invalid arc objects that fail later
- **Follows .NET Conventions**: Constructor validation is idiomatic C#

**Alternative Considered**: Use nullable `IsValid` property
- **Rejected**: Allows invalid objects to propagate through system, harder to debug

**Alternative Considered**: Validate in streamer instead
- **Rejected**: Separates validation from parsing, error is far from source

---

### Decision 5: Introduce `ArcDefinitionMethod` Enum

**Choice**: Public enum with `None`, `CenterOffset`, `Radius`

**Reasoning**:
- **Self-Documenting**: Code reads naturally: `if (arc.Method == ArcDefinitionMethod.Radius)`
- **Type Safety**: Better than string or magic numbers
- **Extensibility**: Could add `FullCircle` or `Spline` methods in future
- **Streamer Use**: Streamers can switch on method for different transformations

**Alternative Considered**: Boolean flags (`IsRadiusMethod`, `IsCenterOffsetMethod`)
- **Rejected**: Doesn't scale to more than 2 methods, harder to read

---

### Decision 6: Make Arc Properties `private set`

**Choice**: `public decimal? I { get; private set; }`

**Reasoning**:
- **Immutability**: Arc definition shouldn't change after parsing (value object pattern)
- **Single Source of Truth**: Only constructor can set values, prevents inconsistent state
- **Thread Safety**: Immutable objects are inherently thread-safe
- **Matches Existing Pattern**: `BaseGCodeCommand.OriginalStatement` is also get-only

**Alternative Considered**: Public setters
- **Rejected**: Allows mutation after validation, can create invalid arcs

---

### Decision 7: Add Helper Properties (`IsExtrudingArc`, `HasHelicalComponent`)

**Choice**: Computed properties that answer common questions

**Reasoning**:
- **API Design**: Clients can ask domain questions, not just access raw data
- **Readability**: `if (arc.IsExtrudingArc)` vs `if (arc.E.HasValue && arc.E.Value != 0)`
- **Encapsulation**: Implementation can change without breaking clients
- **Documentation Point**: XML comments explain helical arcs, arc planes, etc.

**Alternative Considered**: Make clients do the logic
- **Rejected**: Duplicates logic across codebase, harder to maintain

---

### Decision 8: Override `ToHumanReadableString()`

**Choice**: Provide arc-specific diagnostic output

**Example Output**:
```
Clockwise Arc center-offset (I:5, J:0, K:) to (10, 10, 0.2) with E:0.5 at F:1000
```

**Reasoning**:
- **Debugging**: Logging/diagnostics show parsed values, not just raw string
- **Testing**: Assert messages show what was actually parsed
- **Matches Pattern**: All command types override this (see `StandardCommandGCode.cs:15-16`)

---

## How It Fits Into the Streamer Pipeline

### File: `PostProcessor.Core/Streaming/MotionStreamer.cs` (expanded from `MotionAwareGCodeStreamer`)

```csharp
using System.Collections.Generic;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Core.Streaming;

public class MotionStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        // Existing G0/G1 handling
        if (cmd is StandardCommandGCode { CommandNumber: 0 or 1 } motion)
            return BuildLinearMove(motion);

        // NEW: G2/G3 arc handling
        if (cmd is StandardCommandGCode { CommandNumber: 2 or 3 } arc)
            return BuildArcMove(arc);

        return null; // Not a motion command, forward unchanged
    }

    private static IEnumerable<GenericGCodeStatement> BuildLinearMove(StandardCommandGCode cmd)
    {
        if (cmd.CommandNumber == 0)
            yield return new RapidMoveCommand(cmd);
        else if (cmd.CommandNumber == 1)
            yield return new InterpolatedMoveCommand(cmd);
    }

    private static IEnumerable<GenericGCodeStatement> BuildArcMove(StandardCommandGCode cmd)
    {
        // Transform generic StandardCommandGCode into typed arc command
        if (cmd.CommandNumber == 2)
            yield return new ClockwiseArcCommand(cmd);
        else if (cmd.CommandNumber == 3)
            yield return new CounterClockwiseArcCommand(cmd); // Similar to ClockwiseArcCommand

        // NOTE: Validation happens in constructor, exceptions bubble up here
    }
}
```

**Streamer Reasoning**:
- **Transformation Point**: Converts generic `StandardCommandGCode` into strongly-typed `ClockwiseArcCommand`
- **Error Handling**: Constructor exceptions can be caught here and logged/transformed into error comments
- **Pattern Matching**: Uses C# pattern matching for clean, readable code
- **Extension Point**: Future streamers could further transform arcs (e.g., arc-to-line conversion)

---

## Testing Strategy

### File: `PostProcessor.Tests/Commands/Motion/ClockwiseArcCommand_Tests.cs`

```csharp
using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Tests.Commands.Motion;

[TestFixture]
public class ClockwiseArcCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<ClockwiseArcCommand> _sut;
    protected ClockwiseArcCommand Subject => _sut.Value;

    public ClockwiseArcCommand_Tests()
        => _sut = new(() => new ClockwiseArcCommand(new StandardCommandGCode(Input)));

    // Test Category 1: Center-Offset Method
    public class When_parsing_center_offset_arc : ClockwiseArcCommand_Tests
    {
        public When_parsing_center_offset_arc() => Input = "G2 X10 Y10 I5 J0 F1000";

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);

        [Test]
        public void It_should_parse_I_parameter() => Subject.I.Should().Be(5);

        [Test]
        public void It_should_parse_J_parameter() => Subject.J.Should().Be(0);

        [Test]
        public void It_should_parse_X_endpoint() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_endpoint() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_feedrate() => Subject.Velocity.Should().Be(1000);
    }

    // Test Category 2: Radius Method
    public class When_parsing_radius_arc : ClockwiseArcCommand_Tests
    {
        public When_parsing_radius_arc() => Input = "G2 X10 Y10 R7.071 F1000";

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(7.071m);

        [Test]
        public void It_should_not_have_I_parameter() => Subject.I.Should().BeNull();
    }

    // Test Category 3: Validation - Conflicting Methods
    public class When_parsing_arc_with_both_methods : ClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_both_methods() => Input = "G2 X10 Y10 I5 J0 R7";

        [Test]
        public void It_should_throw_validation_exception()
        {
            Action act = () => { var _ = Subject; };
            act.Should().Throw<ArgumentException>()
                .WithMessage("*cannot use both radius*center-offset*");
        }
    }

    // Test Category 4: Validation - No Method
    public class When_parsing_arc_with_no_method : ClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_no_method() => Input = "G2 X10 Y10 F1000";

        [Test]
        public void It_should_throw_validation_exception()
        {
            Action act = () => { var _ = Subject; };
            act.Should().Throw<ArgumentException>()
                .WithMessage("*must specify either R*or I/J/K*");
        }
    }

    // Test Category 5: Helical Arcs
    public class When_parsing_helical_arc : ClockwiseArcCommand_Tests
    {
        public When_parsing_helical_arc() => Input = "G2 X10 Y10 Z0.2 I5 J0 F1000";

        [Test]
        public void It_should_have_helical_component()
            => Subject.HasHelicalComponent.Should().BeTrue();

        [Test]
        public void It_should_parse_Z_endpoint() => Subject.Z.Should().Be(0.2m);
    }

    // Test Category 6: Extruding Arcs
    public class When_parsing_extruding_arc : ClockwiseArcCommand_Tests
    {
        public When_parsing_extruding_arc() => Input = "G2 X10 Y10 I5 J0 E0.5 F1000";

        [Test]
        public void It_should_be_extruding() => Subject.IsExtrudingArc.Should().BeTrue();

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(0.5m);
    }

    // Test Category 7: Compact Format (no spaces)
    public class When_parsing_compact_arc : ClockwiseArcCommand_Tests
    {
        public When_parsing_compact_arc() => Input = "G2X10Y10I5J0F1000";

        [Test]
        public void It_should_parse_all_parameters()
        {
            Subject.X.Should().Be(10);
            Subject.Y.Should().Be(10);
            Subject.I.Should().Be(5);
            Subject.J.Should().Be(0);
            Subject.Velocity.Should().Be(1000);
        }
    }

    // Test Category 8: Negative Values (major arc with R method)
    public class When_parsing_major_arc_with_negative_radius : ClockwiseArcCommand_Tests
    {
        public When_parsing_major_arc_with_negative_radius() => Input = "G2 X10 Y10 R-7.071";

        [Test]
        public void It_should_parse_negative_radius() => Subject.R.Should().Be(-7.071m);

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);
    }
}
```

**Testing Reasoning**:
- **Nested Class Pattern**: Matches existing test style (see `GCodeParameterParser_Tests.cs`)
- **Comprehensive Coverage**: Tests happy paths, edge cases, validation failures
- **Readable Names**: `When_parsing_center_offset_arc` clearly describes scenario
- **FluentAssertions**: Readable, expressive assertions
- **Lazy Evaluation**: `_sut` only constructed when accessed, allows exception testing

---

## Why This is Tier 1 (vs Tier 2 or 3)

### Tier 1 Characteristics Present:
✅ **Complex Parameter Parsing**: Two mutually exclusive methods (I/J/K vs R)
✅ **Validation Logic**: Must validate method conflicts and completeness
✅ **Multi-Parameter Interactions**: Endpoint + arc definition + extrusion + feedrate
✅ **Future Transformation Needs**: Arc-to-line conversion, plane awareness, extrusion calc
✅ **Type Safety Benefits**: Streamers can treat arcs differently than linear moves

### Contrast with Tier 2 Example (G10 - Firmware Retract):
```csharp
// Tier 2: Simple, single purpose, no complex validation
public class RetractCommand : StandardCommandGCode
{
    public RetractCommand(StandardCommandGCode cmd) : base(cmd.OriginalStatement) { }

    // No parameters, just a state change signal
}
```

### Contrast with Tier 3 Example (M73 - Set Print Progress):
```csharp
// Tier 3: Generic with metadata, pass-through to firmware
[GCodeCommand("M73", "Set Print Progress",
    FirmwareSupport.Marlin | FirmwareSupport.Klipper,
    CommandCategory.Display)]
public class SetPrintProgressCommand : ExtendedCommandGCode
{
    // Could parse P (percent) parameter if needed, but typically just passed through
    public SetPrintProgressCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement) { }
}
```

---

## Summary

This Tier 1 implementation demonstrates:

1. **Inherits Wisely**: Reuses `GenericMoveCommand` to avoid duplication
2. **Validates Early**: Constructor throws on invalid arcs, fails fast
3. **Self-Documenting**: `ArcDefinitionMethod` enum, helper properties, clear naming
4. **Extensible**: Easy to add arc-to-line conversion, plane validation, etc.
5. **Well-Tested**: Comprehensive test coverage with readable nested classes
6. **Follows Patterns**: Matches existing command style (properties, validation, diagnostics)

**Investment Justified**: The ~150 lines of code (class + tests) provide:
- Type-safe arc handling throughout the pipeline
- Early error detection with clear messages
- Foundation for future arc transformations
- IntelliSense-discoverable API for arc properties

This level of investment makes sense for commands that are **complex, commonly used, and likely to be transformed**. Simpler commands (Tier 2/3) don't need this depth.
