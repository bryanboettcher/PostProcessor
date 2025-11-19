# Klipper Extended GCode Support - Architecture Design Report

## Executive Summary

This document analyzes the requirements for adding Klipper extended GCode command support to the PostProcessor project. Klipper uses a distinctive extended command format (`COMMAND_NAME PARAMETER=value`) that differs fundamentally from traditional GCode (`M104 S200`). This report examines the architectural implications, proposes design approaches, and provides an implementation roadmap.

**Key Finding**: The existing architecture can accommodate Klipper extended commands with targeted extensions rather than a complete redesign. A parallel command hierarchy and dual-format parser will enable bidirectional transformations.

---

## 1. Format Comparison

### Traditional GCode Format
```gcode
M104 S200 T1      ; Set hotend 1 to 200°C
G1 X10 Y20 F3000  ; Move to X10 Y20 at 3000mm/min
```

**Characteristics**:
- Command identifier: `[Letter][Digits]` (M104, G1)
- Parameters: Single-letter keys with numeric values (S200, T1)
- Parameter format: `[Letter][Number]` (no separator)

### Klipper Extended Format
```gcode
SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200
TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210
```

**Characteristics**:
- Command identifier: Word-based, uppercase, underscores
- Parameters: Key=value pairs with word-based keys
- Parameter format: `[KEY]=[VALUE]` (equals separator)
- Values: Can be strings, numbers, or mixed

---

## 2. Architectural Approach: Parallel Command Hierarchy

**Rationale**: Create separate command hierarchies for traditional and Klipper formats, connected via common interfaces and bidirectional streamers.

```
GenericGCodeStatement (base for all)
├── GCodeComment
├── GCodeBlankLine
├── BaseGCodeCommand (traditional format)
│   ├── StandardCommandGCode (G-codes)
│   ├── ExtendedCommandGCode (M-codes)
│   └── Specialized commands (SetHotendTempCommand, etc.)
└── BaseKlipperCommand (NEW - Klipper format)
    ├── KlipperTemperatureCommand (NEW)
    ├── KlipperMotionCommand (NEW)
    └── Specialized Klipper commands (NEW)
```

**Advantages**:
- Zero risk to existing traditional GCode parsing
- Clear separation of concerns
- Easy to test in isolation
- Familiar pattern

---

## 3. Implementation Roadmap

### Phase 1: Core Parsing Infrastructure (2-3 days)

**Goal**: Parse Klipper extended commands into generic objects

**Tasks**:
1. Create `BaseKlipperCommand` class with command name and parameter parsing
2. Add Klipper predicate to `SimpleGCodeParser`
3. Write comprehensive tests for parameter parsing
4. Test edge cases (no parameters, string values, numeric values, comments)

**Success Criteria**:
- All Klipper extended commands parse into `BaseKlipperCommand`
- Parameter dictionary correctly populated
- Test coverage >90%

---

### Phase 2: Specialized Command Classes (3-5 days)

**Goal**: Create typed command classes for common Klipper commands

**Priority 1 - Direct Equivalents**:
- `SetHeaterTemperatureCommand` (M104/M140 equivalent)
- `TemperatureWaitCommand` (M109/M190 equivalent)
- `SetFanSpeedCommand` (M106/M107 equivalent)
- `QueryEndstopsCommand` (M119 equivalent)
- `GetPositionCommand` (M114 equivalent)
- `SaveConfigCommand` (M500 equivalent)
- `ActivateExtruderCommand` (Tn equivalent)

**Priority 2 - Klipper-Enhanced**:
- `SetGcodeOffsetCommand` (M206 enhanced)
- `SetVelocityLimitCommand` (M220/M92/M201/M203 unified)
- `BedMeshCalibrateCommand` (G29 enhanced)

**Priority 3 - Klipper-Only**:
- Motion state (SAVE_GCODE_STATE, RESTORE_GCODE_STATE)
- Calibration (PROBE, QUAD_GANTRY_LEVEL)
- Advanced features (SET_PRESSURE_ADVANCE, SET_INPUT_SHAPER)
- Print control (PAUSE, RESUME, CANCEL_PRINT)

---

### Phase 3: KlipperAwareStreamer (1-2 days)

**Goal**: Transform generic `BaseKlipperCommand` into specialized types

Similar to how `MotionAwareGCodeStreamer` handles G0/G1/G2/G3.

---

### Phase 4: Bidirectional Transformation (3-4 days)

**Goal**: Convert between traditional GCode and Klipper formats

**Streamers**:
- `TraditionalToKlipperStreamer`: M104 → SET_HEATER_TEMPERATURE
- `KlipperToTraditionalStreamer`: SET_HEATER_TEMPERATURE → M104

**Configuration Options**:
- Conversion direction
- Handling of unmappable commands (drop, comment, pass through, error)
- Heater name mapping

---

### Phase 5: Extended Features (5-7 days)

**Goal**: Implement Klipper-specific commands with no traditional equivalents

**Priority Order**:
1. Motion State Management
2. Calibration commands
3. Advanced Extrusion
4. Input Shaping
5. Print Control
6. System commands

---

### Phase 6: Testing & Integration (2-3 days)

**Goal**: Validate end-to-end workflows

**Tasks**:
- Integration tests with real Klipper GCode files
- Performance testing (large files)
- Documentation updates
- Example usage in ProcessorApp

---

## 4. Key Design Decisions

### Decision 1: Parallel Hierarchy vs Unified Base Class
**Chosen**: Parallel hierarchy (`BaseKlipperCommand`)
**Rationale**: Zero risk to existing code, clear separation, extensible

### Decision 2: Parameter Storage
**Chosen**: Dictionary storage + typed access helpers
**Rationale**: Flexible, forward compatible, debuggable

### Decision 3: Bidirectional Transformation
**Chosen**: Explicit streamers for each direction
**Rationale**: Clear intention, controllable, configurable

---

## 5. Example Implementation

### BaseKlipperCommand Class
```csharp
public class BaseKlipperCommand : GenericGCodeStatement
{
    public string CommandName { get; }
    public IReadOnlyDictionary<string, string> Parameters { get; }

    protected BaseKlipperCommand(string originalStatement) : base(originalStatement)
    {
        CommandName = ParseCommandName(originalStatement);
        Parameters = ParseParameters(originalStatement);
    }

    protected T? GetParameter<T>(string key) where T : struct
    {
        if (!Parameters.TryGetValue(key, out var value))
            return null;
        return (T)Convert.ChangeType(value, typeof(T));
    }

    protected string? GetStringParameter(string key)
    {
        return Parameters.TryGetValue(key, out var value) ? value : null;
    }
}
```

### Specialized Klipper Command
```csharp
[GCodeCommand("SET_HEATER_TEMPERATURE", "Set Heater Temperature",
    "Sets heater temperature without waiting",
    FirmwareSupport.Klipper,
    CommandCategory.Temperature)]
public class SetHeaterTemperatureCommand : BaseKlipperCommand
{
    public string? Heater { get; private set; }
    public decimal? Target { get; private set; }

    public SetHeaterTemperatureCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
        Heater = GetStringParameter("HEATER");
        Target = GetParameter<decimal>("TARGET");
    }

    public override string ToHumanReadableString()
        => $"Set {Heater ?? "Unknown Heater"} to {Target}°C (Klipper)";
}
```

### Parser Extension
```csharp
// In SimpleGCodeParser, add before UnknownGCodeStatement:
(input => IsKlipperExtendedCommand(input), input => new BaseKlipperCommand(input)),

private static bool IsKlipperExtendedCommand(string input)
{
    if (input.Length == 0 || !char.IsUpper(input[0]))
        return false;

    // Cannot start with G/M/T followed by digit
    if ((input[0] is 'G' or 'M' or 'T') && input.Length > 1 && char.IsDigit(input[1]))
        return false;

    // Must contain only uppercase letters, digits, underscores
    var firstWordEnd = input.IndexOf(' ');
    var commandName = firstWordEnd == -1 ? input : input[..firstWordEnd];

    return commandName.All(c => char.IsUpper(c) || char.IsDigit(c) || c == '_');
}
```

---

## 6. Klipper Command Categories

### Direct Equivalents (Traditional → Klipper)
| Traditional | Klipper | Parameters |
|-------------|---------|------------|
| M104 | SET_HEATER_TEMPERATURE | HEATER=extruder TARGET=200 |
| M109 | TEMPERATURE_WAIT | SENSOR=extruder MINIMUM=190 |
| M140 | SET_HEATER_TEMPERATURE | HEATER=heater_bed TARGET=60 |
| M190 | TEMPERATURE_WAIT | SENSOR=heater_bed MINIMUM=60 |
| M106 | SET_FAN_SPEED | FAN=fan SPEED=0.5 |
| M107 | SET_FAN_SPEED | FAN=fan SPEED=0 |
| M114 | GET_POSITION | - |
| M119 | QUERY_ENDSTOPS | - |
| M500 | SAVE_CONFIG | - |
| Tn | ACTIVATE_EXTRUDER | EXTRUDER=extruder1 |

### Klipper-Only Commands
- SAVE_GCODE_STATE / RESTORE_GCODE_STATE
- PROBE / PROBE_ACCURACY
- QUAD_GANTRY_LEVEL
- SET_PRESSURE_ADVANCE
- SET_INPUT_SHAPER / TEST_RESONANCES
- BED_MESH_CALIBRATE / BED_MESH_PROFILE
- PAUSE / RESUME / CANCEL_PRINT
- SET_LED / SET_PIN
- PID_CALIBRATE
- FIRMWARE_RESTART

---

## 7. Complexity Estimate

| Phase | Complexity | Days | Risk |
|-------|-----------|------|------|
| Phase 1: Core Parsing | MEDIUM | 2-3 | LOW |
| Phase 2: Specialized Commands | MEDIUM | 3-5 | LOW |
| Phase 3: KlipperAwareStreamer | LOW | 1-2 | LOW |
| Phase 4: Bidirectional Transform | MEDIUM-HIGH | 3-4 | MEDIUM |
| Phase 5: Extended Features | MEDIUM | 5-7 | LOW-MEDIUM |
| Phase 6: Testing & Integration | MEDIUM | 2-3 | LOW |
| **Total** | **MEDIUM** | **16-24 days** | **LOW-MEDIUM** |

**Risk Mitigation**:
- Parallel hierarchy avoids touching existing code
- Incremental development (each phase independently valuable)
- Comprehensive test coverage (>90% target)
- Follow existing architectural patterns

---

## 8. Next Steps

**Immediate Actions**:
1. Review design document with stakeholders
2. Decide on implementation priority
3. Begin Phase 1: Create `BaseKlipperCommand` class

**Success Metrics**:
- Parse 100% of Klipper extended commands
- Typed commands for top 20 most common Klipper commands
- Bidirectional transformation for direct equivalents
- Test coverage >90%
- Documentation complete

---

**Document Version**: 1.0
**Date**: 2025-11-04
