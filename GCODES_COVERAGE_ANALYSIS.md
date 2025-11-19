# GCodes Namespace Coverage Analysis - Easy Win Report

## Executive Summary

The GCodes namespace currently has **87% coverage** with clear opportunities to push toward **95%+** through low-effort testing. I've identified **12 files with 0% coverage** (mostly simple configuration commands) and **4 files with partial coverage** that need completion.

**Estimated Impact**: Adding ~40-50 simple tests could increase coverage by 8-10 percentage points.

---

## Coverage Gaps by File

### 🔴 ZERO Coverage (0%) - Highest Priority

1. **DwellCommand.cs** (0% coverage)
   - Constructor uncovered
   - ParseCommand method uncovered (handles P/S parameters)
   - No ToHumanReadableString override

2. **GCodeBlankLine.cs** (0% coverage)
   - Constructor uncovered
   - ToHumanReadableString uncovered

3. **GCodeComment.cs** (0% coverage)
   - Constructor uncovered
   - ToHumanReadableString uncovered

4. **UnknownGCodeStatement.cs** (0% coverage)
   - Constructor uncovered
   - ToHumanReadableString uncovered

5. **GCodeToolCommand.cs** (0% coverage)
   - Constructor uncovered
   - ToolNumber property uncovered
   - ToHumanReadableString uncovered

6. **SetAbsoluteExtruderCommand.cs** (0% coverage)
   - Constructor only (3 lines)

7. **SetAbsoluteMotionCommand.cs** (0% coverage)
   - Constructor only (3 lines)

8. **SetInchUnitsCommand.cs** (0% coverage)
   - Constructor only (3 lines)

9. **SetMillimeterUnitsCommand.cs** (0% coverage)
   - Constructor only (3 lines)

10. **SetRelativeExtruderCommand.cs** (0% coverage)
    - Constructor only (3 lines)

11. **SetRelativeMotionCommand.cs** (0% coverage)
    - Constructor only (3 lines)

12. **SetFirmwareCommandBase.cs** (0% coverage)
    - Protected constructor only (3 lines)

13. **SetMarlinFirmwareCommand.cs** (0% coverage)
    - Constructor only (3 lines)

### 🟡 PARTIAL Coverage - Needs Completion

14. **StandardCommandGCode.cs** (75% coverage)
    - **MISSING**: ToHumanReadableString method (line 16)
    - Constructor is 100% covered (311 hits)

15. **ExtendedCommandGCode.cs** (75% coverage)
    - **MISSING**: ToHumanReadableString method (line 17)
    - Constructor is 100% covered

16. **RapidMoveCommand.cs** (66.7% coverage)
    - **MISSING**: Property setters for X, Y, Z (lines 18, 29, 40)
    - Constructor and getters are 100% covered

17. **InterpolatedMoveCommand.cs** (63.6% coverage)
    - **MISSING**: Property setters for X, Y, Z, E
    - Constructor and getters are covered

18. **GenericGCodeStatement.cs** (50% coverage)
    - **MISSING**: Base ToHumanReadableString implementation (line 22)

---

## Summary Metrics

| Phase | Files | Tests | Time Est | Coverage Gain |
|-------|-------|-------|----------|---------------|
| Phase 1 | 10 | 26 | 1-2 hrs | +5-6% |
| Phase 2 | 3 | 3 | 30 min | +1-2% |
| Phase 3 | 2 | 7 | 30 min | +1-2% |
| Phase 4 | 1 | 8 | 45 min | +1% |
| **TOTAL** | **16** | **44** | **3-4 hrs** | **+8-11%** |

**Expected Final Coverage**: 95-98% for GCodes namespace
