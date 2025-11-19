# Phase 1.5 & 2: Coverage Improvements and Command Expansion Plan

**PostProcessor GCode Post-Processing System**
**Analysis Date:** 2025-11-04
**Current Status:** Phase 1 Complete - 508/508 tests passing

---

## Executive Summary

**Current Coverage:**
- **Line Coverage:** 70.7% (564/797 lines)
- **Branch Coverage:** 68.9% (313/454 branches)
- **Test Suite:** 508 tests passing (100% pass rate)

**Implemented Features:**
- 13 typed GCode commands (G0, G1, G2, G3, G28, G92, M104, M109, M105, M140, M190)
- 3 streamers (MotionAwareGCodeStreamer, TemperatureStreamer, SmallAreaFlowCompStreamer)
- Full SAFC (Small Area Flow Compensation) infrastructure
- Robust parameter parsing with comprehensive tests

**Strategy:**
- **Phase 1.5:** Increase coverage to 85%+ by testing existing untested infrastructure
- **Phase 2:** Implement next tier of G/M commands in parallel batches

---

## Part 1: Coverage Analysis

### 1.1 High-Priority Uncovered Components (0% Coverage)

#### Critical Infrastructure - Blocks New Features

**PerAxisParameters** (0% - 57/57 lines uncovered)
- **Location:** `PostProcessor.Core/Parameters/PerAxisParameters.cs`
- **Purpose:** Utility class for parsing X/Y/Z/E parameters used by many M-codes
- **Impact:** HIGH - Required for M92, M201, M203, M204, M206 implementation
- **Complexity:** Medium
- **Missing Coverage:**
  - Property accessors (X, Y, Z, E)
  - `HasAnyAxis`, `HasAllAxes`, `AxisCount` computed properties
  - `Parse()` method - parses parameter strings like ["X100", "Y200"]
  - `ParseWithDefaults()` method
  - `ToString()` debugging method
  - `Create()` factory method

**ConfigurationAwareGCodeStreamer** (0% - 27/27 lines uncovered)
- **Location:** `PostProcessor.Core/Streaming/ConfigurationAwareGCodeStreamer.cs`
- **Purpose:** Converts G20/G21, G90/G91, M82/M83 into typed configuration commands
- **Impact:** HIGH - State tracking for absolute/relative positioning and units
- **Complexity:** Simple
- **Missing Coverage:**
  - Handle() dispatcher (lines 14-24)
  - BuildSetUnitsCommand() - G20 (inches), G21 (mm)
  - BuildPositionMoveTypeCommand() - G90 (absolute), G91 (relative)
  - BuildExtruderMoveTypeCommand() - M82 (absolute E), M83 (relative E)

**OtherRandomCodesGCodeStreamer** (0% - 8/8 lines uncovered)
- **Location:** `PostProcessor.Core/Streaming/OtherRandomCodesGCodeStreamer.cs`
- **Purpose:** Handles miscellaneous commands like G4 (dwell/pause)
- **Impact:** MEDIUM - G4 is common in print start sequences
- **Complexity:** Simple
- **Missing Coverage:**
  - Handle() dispatcher for G4
  - BuildDwellCommand() builder

#### Configuration Commands (0% coverage each - 3 lines per command)

All configuration commands have 0% coverage but are implemented:

**Motion Configuration:**
- `SetAbsoluteMotionCommand` (G90)
- `SetRelativeMotionCommand` (G91)
- `SetAbsoluteExtruderCommand` (M82)
- `SetRelativeExtruderCommand` (M83)

**Unit Configuration:**
- `SetInchUnitsCommand` (G20)
- `SetMillimeterUnitsCommand` (G21)

**Impact:** MEDIUM - Used by ConfigurationAwareGCodeStreamer, needed for state tracking

#### Basic Statement Types (0% coverage each)

**GCodeComment** (0% - 3/3 lines)
- **Location:** `PostProcessor.Core/GCodes/GCodeComment.cs`
- **Purpose:** Represents comments (lines starting with `;`)
- **Impact:** LOW - Non-functional but common in GCode files

**GCodeBlankLine** (0% - 4/4 lines)
- **Location:** `PostProcessor.Core/GCodes/GCodeBlankLine.cs`
- **Purpose:** Represents empty lines
- **Impact:** LOW - Formatting only

**UnknownGCodeStatement** (0% - 4/4 lines)
- **Location:** `PostProcessor.Core/GCodes/Core/UnknownGCodeStatement.cs`
- **Purpose:** Fallback for unrecognized commands
- **Impact:** LOW - Error handling

**DwellCommand** (0% - 11/11 lines)
- **Location:** `PostProcessor.Core/GCodes/DwellCommand.cs`
- **Purpose:** G4 command - pause for specified duration
- **Impact:** MEDIUM - Common in print sequences

#### Marlin-Specific Infrastructure (0% coverage)

**MarlinSpecificGCodeStreamer** (0% - 7/7 lines)
- **Location:** `PostProcessor.Core/Streaming/MarlinSpecificGCodeStreamer.cs`
- **Purpose:** Handles Marlin firmware-specific commands
- **Impact:** LOW - No Marlin commands implemented yet

**SetMarlinFirmwareCommand** (0% - 3/3 lines)
**SetFirmwareCommandBase** (0% - 3/3 lines)
- **Impact:** LOW - Future firmware-specific features

### 1.2 Partially Covered Components

**SmallAreaFlowCompStreamer** (80.2% line, 66.1% branch)
- **Missing Coverage:**
  - UpdateLayerState() - 27.3% coverage (layer detection logic)
  - UpdateStateFromConfigCommands() - 57.1% coverage (state tracking branches)
  - Edge cases in ShouldApplyCompensation()

**MotionAwareGCodeStreamer** (82.7% line, 82.1% branch)
- **Missing Coverage:**
  - BuildMotionMove(), BuildArcMove() - 83.3% coverage each
  - Error/edge case branches

**TemperatureStreamer** (87.5% line, 89.2% branch)
- **Missing Coverage:**
  - BuildHotendTempCommand(), BuildBedTempCommand() - 83.3% coverage each
  - Tool index edge cases

**InterpolatedMoveCommand** (63.6% - 7/11 lines)
- **Missing:** Property setters, some edge cases

**RapidMoveCommand** (66.6% - 6/9 lines)
- **Missing:** Property setters

**SetPositionCommand** (84% - 21/25 lines)
- **Missing:** 4 lines of edge case logic

**Arc Commands** (93.2% each - ClockwiseArcCommand, CounterClockwiseArcCommand)
- **Missing:** 5 lines each in ParseArcParameters()
- **Note:** Complex arc parsing logic, high branch coverage (94.2%)

**Temperature Commands** (88.8% - SetBedTempCommand, SetBedTempAndWaitCommand)
- **Missing:** 2 lines each, edge cases with tool parameters

**FlowCompensationConfig** (60% - 6/10 lines)
- **Missing:** 4 lines of validation logic

**UserDefinedCurve** (92.1% line, 66.6% branch)
- **Missing:** 3 lines, interpolation edge cases

### 1.3 Fully Covered Components (100% Coverage)

Excellent coverage on core infrastructure:
- BaseGCodeCommand (54/54 lines, 14/14 branches)
- GenericMoveCommand (26/26 lines, 6/6 branches)
- HomeCommand (32/32 lines, 24/24 branches)
- SetHotendTempCommand, SetHotendTempAndWaitCommand (20/20 lines, 14/14 branches each)
- ReportTemperaturesCommand (4/4 lines)
- BaseGCodeStreamer (5/5 lines, 2/2 branches)
- FormulaBasedCurve (11/11 lines)
- SegmentLengthCalculator (16/16 lines, 4/4 branches)

---

## Part 2: Phase 1.5 - Coverage Improvement Plan

**Goal:** Increase from 70.7% to 85%+ by adding tests for existing code

### Priority 1: Critical Infrastructure (Blocks Phase 2)

#### Task 1.5.1: PerAxisParameters Tests
**Estimated Lines to Cover:** 57
**Complexity:** Medium
**Test File:** `PostProcessor.Tests/Parameters/PerAxisParameters_Tests.cs` (NEW)

**Test Scenarios:**
1. **Parsing Tests:**
   - Parse empty parameter list → all null
   - Parse single axis: "X100" → X=100, others null
   - Parse all axes: "X1 Y2 Z3 E4" → all populated
   - Parse with decimals: "X1.5 Y2.75"
   - Parse compact format: "X100Y200Z50"
   - Parse with comment: "X10 Y20 ; move here"
   - Invalid format throws FormatException

2. **Property Tests:**
   - HasAnyAxis: true when any axis set, false when none
   - HasAllAxes: true only when all four set
   - AxisCount: 0, 1, 2, 3, 4 scenarios

3. **ParseWithDefaults Tests:**
   - Empty list with default 10 → all axes = 10
   - Partial list with defaults → specified override, others default

4. **Factory/ToString Tests:**
   - Create() factory method
   - ToString() formatting

**Expected Coverage Gain:** +7.2% (57 lines)

#### Task 1.5.2: ConfigurationAwareGCodeStreamer Tests
**Estimated Lines to Cover:** 27
**Complexity:** Simple
**Test File:** `PostProcessor.Tests/Streaming/ConfigurationAwareGCodeStreamer_Tests.cs` (NEW)

**Test Scenarios:**
1. **Unit Commands:**
   - G20 → SetInchUnitsCommand
   - G21 → SetMillimeterUnitsCommand

2. **Position Mode Commands:**
   - G90 → SetAbsoluteMotionCommand
   - G91 → SetRelativeMotionCommand

3. **Extruder Mode Commands:**
   - M82 → SetAbsoluteExtruderCommand
   - M83 → SetRelativeExtruderCommand

4. **Pass-through:**
   - Non-configuration command passes through unchanged

**Expected Coverage Gain:** +3.4% (27 lines)

#### Task 1.5.3: OtherRandomCodesGCodeStreamer Tests
**Estimated Lines to Cover:** 8
**Complexity:** Simple
**Test File:** `PostProcessor.Tests/Streaming/OtherRandomCodesGCodeStreamer_Tests.cs` (NEW)

**Test Scenarios:**
1. **Dwell Command:**
   - G4 P500 → DwellCommand with 500ms
   - G4 S2 → DwellCommand with 2000ms
   - Non-dwell command passes through

**Expected Coverage Gain:** +1.0% (8 lines)

#### Task 1.5.4: DwellCommand Tests
**Estimated Lines to Cover:** 11
**Complexity:** Simple
**Test File:** `PostProcessor.Tests/Commands/DwellCommand_Tests.cs` (NEW)

**Test Scenarios:**
1. Parse G4 P100 → 100ms delay
2. Parse G4 S2 → 2000ms delay
3. Parse G4 with no parameters → 0ms
4. Verify command properties

**Expected Coverage Gain:** +1.4% (11 lines)

### Priority 2: Configuration Commands

#### Task 1.5.5: Configuration Command Tests
**Estimated Lines to Cover:** 18 (6 commands × 3 lines)
**Complexity:** Simple
**Test File:** `PostProcessor.Tests/Commands/Configuration/ConfigurationCommands_Tests.cs` (NEW)

**Test Scenarios (one class per command):**
1. SetAbsoluteMotionCommand (G90) - instantiation, ToHumanReadableString
2. SetRelativeMotionCommand (G91)
3. SetAbsoluteExtruderCommand (M82)
4. SetRelativeExtruderCommand (M83)
5. SetInchUnitsCommand (G20)
6. SetMillimeterUnitsCommand (G21)

**Expected Coverage Gain:** +2.3% (18 lines)

### Priority 3: Basic Statement Types

#### Task 1.5.6: Basic Statement Tests
**Estimated Lines to Cover:** 11
**Complexity:** Trivial
**Test File:** `PostProcessor.Tests/Commands/BasicStatements_Tests.cs` (NEW)

**Test Scenarios:**
1. GCodeComment - parse "; comment text", verify ToHumanReadableString
2. GCodeBlankLine - instantiate, verify ToHumanReadableString
3. UnknownGCodeStatement - parse unknown command, verify handling

**Expected Coverage Gain:** +1.4% (11 lines)

### Priority 4: Edge Cases in Existing Commands

#### Task 1.5.7: Property Setter Tests
**Estimated Lines to Cover:** ~15
**Complexity:** Trivial
**Existing Test Files:** Add to ClockwiseArcCommand_Tests, RapidMoveCommand tests, etc.

**Test Scenarios:**
- Test property setters for move commands (X, Y, Z setters)
- Test edge cases in arc parsing
- Test tool index edge cases in temperature commands

**Expected Coverage Gain:** +1.9% (15 lines)

#### Task 1.5.8: Flow Compensation Edge Cases
**Estimated Lines to Cover:** ~25
**Complexity:** Medium
**Existing Test File:** Add to SmallAreaFlowCompStreamer_Tests.cs

**Test Scenarios:**
- Layer detection logic (UpdateLayerState)
- State tracking from config commands
- Edge cases in compensation decision logic

**Expected Coverage Gain:** +3.1% (25 lines)

### Phase 1.5 Summary

**Total New Test Files:** 6
**Total Test Scenarios:** ~50-60
**Expected Coverage Improvement:** 70.7% → 85-87%
**Estimated Complexity:** Medium (mostly simple test writing)
**Estimated Time:** 1-2 agent-days for parallel implementation

**Coverage Breakdown:**
- PerAxisParameters: 7.2%
- ConfigurationAwareGCodeStreamer: 3.4%
- Configuration Commands: 2.3%
- OtherRandomCodesGCodeStreamer + DwellCommand: 2.4%
- Basic Statements: 1.4%
- Edge Cases: 5.0%
- **Total Gain: ~21.7% → Target 85-87% coverage**

---

## Part 3: Phase 2 - Next Command Batch

### 3.1 Command Tier System (from GCode_Firmware_Catalog.md)

Commands organized by implementation priority and complexity:

**Tier 1 (Essential - High Priority):**
- Fan control: M106, M107
- Motor control: M18/M84, M17
- Status queries: M114, M115, M119
- Movement: G4 (dwell) ✅ IMPLEMENTED

**Tier 2 (Common - Medium Priority):**
- Firmware retraction: G10, G11
- Override factors: M220 (speed), M221 (flow rate)
- Print control: M400 (finish moves)

**Tier 3 (Advanced - Lower Priority):**
- Motion settings: M201, M203, M204, M205, M206
- PID tuning: M301, M303, M304
- Bed leveling: G29

**Tier 4 (Specialized - Optional):**
- SD card: M20-M27
- EEPROM: M500-M503
- Firmware retraction config: M207, M208

### 3.2 Phase 2 Recommended Implementation (Tier 1)

#### Batch 2.1: Fan Control Commands
**Parallel Agent Complexity:** Simple
**Files:** 2 commands + 1 test file

**Commands:**
1. **M106** - Set Fan Speed
   - Parameters: S (speed 0-255), P (fan index)
   - Location: `PostProcessor.Core/GCodes/FanControl/SetFanSpeedCommand.cs`

2. **M107** - Fan Off
   - No parameters (equivalent to M106 S0)
   - Location: `PostProcessor.Core/GCodes/FanControl/FanOffCommand.cs`

**Streamer:**
- `FanControlStreamer` - converts M106/M107 to typed commands
- Location: `PostProcessor.Core/Streaming/FanControlStreamer.cs`

**Tests:**
- `PostProcessor.Tests/Streaming/FanControlStreamer_Tests.cs`
- Scenarios: M106 S255, M106 S128, M106 S0, M107, pass-through

**Estimated Effort:** 2-3 hours per agent

---

#### Batch 2.2: Motor Control Commands
**Parallel Agent Complexity:** Simple
**Files:** 3 commands + 1 test file

**Commands:**
1. **M18** - Disable Motors
   - Parameters: X, Y, Z, E (specific axes), S (timeout)
   - Location: `PostProcessor.Core/GCodes/MotorControl/DisableMotorsCommand.cs`

2. **M84** - Disable Motors (alias for M18)
   - Same parameters as M18
   - Location: `PostProcessor.Core/GCodes/MotorControl/DisableMotorsAltCommand.cs`

3. **M17** - Enable Motors
   - Parameters: X, Y, Z, E (specific axes)
   - Location: `PostProcessor.Core/GCodes/MotorControl/EnableMotorsCommand.cs`
   - **Note:** Not supported by Klipper

**Streamer:**
- `MotorControlStreamer` - converts M17/M18/M84 to typed commands
- Location: `PostProcessor.Core/Streaming/MotorControlStreamer.cs`
- Uses PerAxisParameters for axis parsing

**Tests:**
- `PostProcessor.Tests/Streaming/MotorControlStreamer_Tests.cs`
- Scenarios: M18 (all axes), M18 X Y (specific), M18 S600 (timeout), M84, M17

**Estimated Effort:** 3-4 hours per agent (uses PerAxisParameters)

---

#### Batch 2.3: Status Query Commands
**Parallel Agent Complexity:** Simple
**Files:** 3 commands + 1 test file

**Commands:**
1. **M114** - Get Current Position
   - No parameters
   - Location: `PostProcessor.Core/GCodes/Status/GetPositionCommand.cs`

2. **M115** - Get Firmware Info
   - No parameters
   - Location: `PostProcessor.Core/GCodes/Status/GetFirmwareInfoCommand.cs`

3. **M119** - Get Endstop Status
   - No parameters
   - Location: `PostProcessor.Core/GCodes/Status/GetEndstopStatusCommand.cs`
   - **Note:** Klipper discourages (prefers QUERY_ENDSTOPS)

**Streamer:**
- `StatusStreamer` - converts M114/M115/M119 to typed commands
- Location: `PostProcessor.Core/Streaming/StatusStreamer.cs`

**Tests:**
- `PostProcessor.Tests/Streaming/StatusStreamer_Tests.cs`
- Scenarios: M114, M115, M119, pass-through

**Estimated Effort:** 2-3 hours per agent

---

### 3.3 Phase 2 Alternative (Tier 2 - Override Factors)

If prioritizing print-time control over hardware control:

#### Batch 2.4: Override Factor Commands
**Parallel Agent Complexity:** Simple
**Files:** 2 commands + 1 test file

**Commands:**
1. **M220** - Set Speed Factor Override
   - Parameters: S (percentage, 100=normal)
   - Location: `PostProcessor.Core/GCodes/Override/SetSpeedFactorCommand.cs`

2. **M221** - Set Flow Rate Override
   - Parameters: S (percentage, 100=normal), T (tool index)
   - Location: `PostProcessor.Core/GCodes/Override/SetFlowRateCommand.cs`

**Streamer:**
- `OverrideStreamer` - converts M220/M221 to typed commands
- Location: `PostProcessor.Core/Streaming/OverrideStreamer.cs`

**Tests:**
- `PostProcessor.Tests/Streaming/OverrideStreamer_Tests.cs`
- Scenarios: M220 S100, M220 S50, M220 S150, M221 S100, M221 S120 T1

**Estimated Effort:** 2-3 hours per agent

---

### 3.4 Phase 2 Execution Strategy

**Parallel Agent Organization:**
- **Agent A:** Fan Control (Batch 2.1)
- **Agent B:** Motor Control (Batch 2.2) - depends on PerAxisParameters tests
- **Agent C:** Status Queries (Batch 2.3)

**Execution Order:**
1. Complete Phase 1.5 (PerAxisParameters tests) first
2. Launch agents A, B, C in parallel for Batch 2.1, 2.2, 2.3
3. Each agent creates command classes, streamer, and comprehensive tests
4. Integration testing with existing infrastructure

**Expected Phase 2 Results:**
- Add 9 new GCode commands (M17, M18, M84, M106, M107, M114, M115, M119)
- Add 3 new streamers
- Maintain 85%+ coverage with comprehensive test suites
- Total commands: 13 → 22 (69% increase)

---

## Part 4: Priority Ordering & Rationale

### Phase 1.5 Priority Rationale

**Why PerAxisParameters First?**
- Required by multiple M-code commands (M92, M201, M203, M204, M206)
- Blocks Batch 2.2 (Motor Control) implementation
- Utility class with complex parsing logic needs solid test foundation

**Why ConfigurationAwareGCodeStreamer Second?**
- Critical for state tracking (absolute/relative mode, units)
- Already implemented but 0% tested - high risk
- Required for accurate motion interpretation

**Why Basic Statements Last?**
- Low functional impact (comments, blank lines)
- Easy to test, low complexity
- Nice-to-have for completeness but not blocking

### Phase 2 Priority Rationale

**Tier 1 Commands First (Fan, Motor, Status):**
- **Fan Control (M106/M107):** Extremely common in all prints (layer cooling)
- **Motor Control (M18/M84):** End-of-print motor disable is universal
- **Status Queries (M114/M115/M119):** Diagnostic commands for tooling/debugging

**Why Not Tier 2/3 First?**
- **Motion Settings (M201-M206):** More complex, require PerAxisParameters + validation
- **Override Factors (M220/M221):** Less common than fan/motor control
- **PID/Bed Leveling:** Advanced features, lower usage frequency

**Parallel Execution Benefits:**
- Batch 2.1, 2.2, 2.3 are independent (no shared dependencies except base classes)
- Each batch is simple enough for single-agent completion
- Can complete in parallel timeframe vs. sequential

---

## Part 5: Complexity Estimates

### Phase 1.5 Task Complexity

| Task | Complexity | Lines | Test Scenarios | Agent Hours |
|------|-----------|-------|----------------|-------------|
| 1.5.1 PerAxisParameters | Medium | 57 | 15-20 | 2-3 |
| 1.5.2 ConfigurationAwareGCodeStreamer | Simple | 27 | 7-8 | 1-2 |
| 1.5.3 OtherRandomCodesGCodeStreamer | Simple | 8 | 3-4 | 1 |
| 1.5.4 DwellCommand | Simple | 11 | 4-5 | 1 |
| 1.5.5 Configuration Commands | Simple | 18 | 6-7 | 1 |
| 1.5.6 Basic Statements | Trivial | 11 | 3-4 | 1 |
| 1.5.7 Property Setters | Trivial | 15 | 10-12 | 1 |
| 1.5.8 Flow Comp Edge Cases | Medium | 25 | 8-10 | 2 |
| **Total Phase 1.5** | **Medium** | **172** | **56-70** | **10-13** |

### Phase 2 Batch Complexity

| Batch | Complexity | Commands | Streamer | Test Scenarios | Agent Hours |
|-------|-----------|----------|----------|----------------|-------------|
| 2.1 Fan Control | Simple | 2 | Yes | 5-7 | 2-3 |
| 2.2 Motor Control | Simple | 3 | Yes | 8-10 | 3-4 |
| 2.3 Status Queries | Simple | 3 | Yes | 4-5 | 2-3 |
| **Total Phase 2 (Parallel)** | **Simple** | **8** | **3** | **17-22** | **3-4*** |

*Parallel execution time (longest agent wins)

---

## Part 6: Implementation Notes

### Test File Structure

Follow existing pattern:
```csharp
[TestFixture]
public class FanControlStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;
    protected FanControlStreamer Subject;

    public FanControlStreamer_Tests() => Subject = new();

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    public class When_processing_M106_command : FanControlStreamer_Tests
    {
        public When_processing_M106_command()
            => Input = new ExtendedCommandGCode("M106 S255");

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));
    }
}
```

### Directory Structure

Maintain existing organization:
```
PostProcessor.Core/
├── GCodes/
│   ├── FanControl/
│   │   ├── SetFanSpeedCommand.cs
│   │   └── FanOffCommand.cs
│   ├── MotorControl/
│   ├── Status/
│   └── Override/
├── Streaming/
│   ├── FanControlStreamer.cs
│   ├── MotorControlStreamer.cs
│   └── StatusStreamer.cs
└── Parameters/
    └── PerAxisParameters.cs (existing)

PostProcessor.Tests/
├── Streaming/
│   ├── FanControlStreamer_Tests.cs
│   ├── MotorControlStreamer_Tests.cs
│   └── StatusStreamer_Tests.cs
├── Commands/
│   ├── FanControl/
│   ├── MotorControl/
│   └── Status/
└── Parameters/
    └── PerAxisParameters_Tests.cs (new)
```

### Command Implementation Pattern

```csharp
public class SetFanSpeedCommand : ExtendedCommandGCode
{
    public int S { get; }  // Speed 0-255
    public int? P { get; }  // Fan index (optional)

    public SetFanSpeedCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        S = ParseIntParameter('S') ?? 255;  // Default full speed
        P = ParseIntParameter('P');
    }

    public override string ToHumanReadableString()
        => P.HasValue
            ? $"Set Fan P{P} Speed: {S}"
            : $"Set Fan Speed: {S}";
}
```

---

## Part 7: Success Criteria

### Phase 1.5 Completion Criteria
- [ ] Coverage reaches 85%+ (line and branch)
- [ ] All 508 existing tests still pass
- [ ] New test files follow established patterns
- [ ] PerAxisParameters has comprehensive test suite
- [ ] All streamers have >85% coverage
- [ ] No regressions in existing functionality

### Phase 2 Completion Criteria
- [ ] 8-9 new commands implemented with full test coverage
- [ ] 3 new streamers with >85% coverage
- [ ] All tests pass (expected: 600+ tests)
- [ ] Commands follow catalog specifications
- [ ] Documentation updated with new commands
- [ ] Integration tests verify streamer pipeline

---

## Appendix: Quick Reference

### Files Needing Tests (Phase 1.5)

**0% Coverage - Critical:**
1. PerAxisParameters.cs (57 lines)
2. ConfigurationAwareGCodeStreamer.cs (27 lines)
3. OtherRandomCodesGCodeStreamer.cs (8 lines)
4. DwellCommand.cs (11 lines)
5. Configuration command classes (18 lines total)
6. GCodeComment.cs (3 lines)
7. GCodeBlankLine.cs (4 lines)
8. UnknownGCodeStatement.cs (4 lines)

**Partial Coverage - Improve:**
9. SmallAreaFlowCompStreamer.cs (edge cases)
10. Move command property setters

### Commands Available for Phase 2 (from Catalog)

**Tier 1 (Essential):**
- M106, M107 (fan)
- M17, M18, M84 (motors)
- M114, M115, M119 (status)

**Tier 2 (Common):**
- G10, G11 (retraction)
- M220, M221 (overrides)
- M400 (finish moves)

**Tier 3 (Advanced):**
- M92, M201, M203, M204, M205, M206 (motion settings)
- M301, M303, M304 (PID)
- G29 (bed leveling)

---

**End of Report**
