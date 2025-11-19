# GCode Command Catalog for 3D Printer Firmwares

Comprehensive catalog of GCode commands supported by Klipper, Marlin, and RepRap firmwares.

**Last Updated:** 2025-11-04

---

## Table of Contents

1. [Command Overview](#command-overview)
2. [G-Codes (Motion & Geometry)](#g-codes-motion--geometry)
3. [M-Codes (Machine Control)](#m-codes-machine-control)
4. [T-Codes (Tool Selection)](#t-codes-tool-selection)
5. [Firmware-Specific Notes](#firmware-specific-notes)
6. [Parameter Reference](#parameter-reference)

---

## Command Overview

This catalog focuses on **standard GCode commands** commonly used in 3D printing workflows. Commands are organized by type:

- **G-codes**: Geometry and motion commands (positioning, movement, calibration)
- **M-codes**: Machine control commands (temperature, fans, motors, settings)
- **T-codes**: Tool selection commands (extruder/hotend switching)

### Firmware Coverage

- **Klipper**: Standard GCodes only (excludes Klipper-specific extended commands like `QUERY_ENDSTOPS`)
- **Marlin**: Full feature set including Marlin-specific extensions
- **RepRap**: Standard RepRap GCode specification

### Legend

| Symbol | Meaning |
|--------|---------|
| ✓ | Supported |
| ✓* | Supported with conditions/configuration |
| — | Not supported or not applicable |
| ? | Support unclear/varies by version |

---

## G-Codes (Motion & Geometry)

### Movement Commands

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G0** | Rapid Move | X Y Z E F | ✓ | ✓ | ✓ | Non-printing rapid positioning move. Alias for G1 in most firmwares. |
| **G1** | Linear Move | X Y Z E F | ✓ | ✓ | ✓ | Controlled linear move with optional extrusion. Primary printing command. |
| **G2** | Clockwise Arc | X Y Z E F I J K R | ✓* | ✓* | ✓ | Clockwise arc/circle movement. Requires arc support enabled. |
| **G3** | Counter-Clockwise Arc | X Y Z E F I J K R | ✓* | ✓* | ✓ | Counter-clockwise arc movement. Requires arc support enabled. |
| **G4** | Dwell/Pause | P S | ✓ | ✓ | ✓ | Pause execution for specified duration (P=milliseconds, S=seconds). |

**Notes:**
- **G0 vs G1**: By convention, G0 is used for non-extrusion moves (travel), G1 for moves with extrusion. In Cartesian/Delta printers, G0 is typically an alias for G1.
- **G2/G3**: Requires `ARC_SUPPORT` in Marlin, `gcode_arcs` config in Klipper.

### Homing & Calibration

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G28** | Auto Home | X Y Z | ✓ | ✓ | ✓ | Home one or more axes to their origin positions. No parameters = home all. |
| **G29** | Bed Leveling | Various | ✓ | ✓ | ✓ | Execute automatic bed leveling/probing. Multiple implementations exist. |

**Notes:**
- **G29 Variants**: 3-Point, Linear, Bilinear, Unified Bed Leveling (UBL), Manual. Behavior varies significantly by firmware and configuration.
- **G28 Must Precede G29**: Always home before bed leveling.

### Firmware Retraction

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G10** | Retract | — | ✓* | ✓* | ✓* | Retract filament using firmware-defined settings (M207). |
| **G11** | Unretract | — | ✓* | ✓* | ✓* | Recover/unretract filament using firmware settings (M208). |

**Notes:**
- Requires `firmware_retraction` config in Klipper, enabled in Marlin/RepRap.
- Settings configured via M207/M208 commands.

### Arc Plane Selection

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G17** | XY Plane | — | ✓* | ✓* | ✓ | Select XY plane for arc commands (default). |
| **G18** | XZ Plane | — | ✓* | ✓* | ✓ | Select XZ plane for arc commands. |
| **G19** | YZ Plane | — | ✓* | ✓* | ✓ | Select YZ plane for arc commands. |

### Units & Positioning Modes

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G20** | Inches | — | ✓ | ✓ | ✓ | Set units to inches for G0-G3, G10, G92. |
| **G21** | Millimeters | — | ✓ | ✓ | ✓ | Set units to millimeters (default). |
| **G90** | Absolute Positioning | — | ✓ | ✓ | ✓ | All coordinates are absolute (default). |
| **G91** | Relative Positioning | — | ✓ | ✓ | ✓ | All coordinates are relative to current position. |

### Position Override

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G92** | Set Position | X Y Z E | ✓ | ✓ | ✓ | Set current position to specified coordinates without moving. |

**Warning:** G92 does not move the toolhead. It redefines the coordinate system.

### Other Movement Commands

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **G12** | Nozzle Cleaning | P S T | — | ✓ | ✓ | Execute nozzle cleaning pattern. |

---

## M-Codes (Machine Control)

### Temperature Control - Hotend

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M104** | Set Hotend Temp | T S | ✓ | ✓ | ✓ | Set extruder target temperature without waiting. |
| **M109** | Set Hotend & Wait | T S | ✓ | ✓ | ✓ | Set extruder temperature and wait until reached. |
| **M105** | Report Temperatures | — | ✓ | ✓ | ✓ | Query current hotend and bed temperatures. |

**Parameters:**
- `T<index>`: Tool/extruder number (T0, T1, etc.)
- `S<temp>`: Target temperature in Celsius

### Temperature Control - Heated Bed

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M140** | Set Bed Temp | S | ✓ | ✓ | ✓ | Set heated bed target temperature without waiting. |
| **M190** | Set Bed & Wait | S | ✓ | ✓ | ✓ | Set bed temperature and wait until reached. |

### PID Temperature Tuning

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M301** | Set Hotend PID | P I D | — | ✓ | ✓ | Manually set PID values for hotend temperature control. |
| **M303** | PID Autotune | E S C | — | ✓ | ✓ | Run PID autotune to find optimal temperature control values. |
| **M304** | Set Bed PID | P I D | — | ✓ | ✓ | Manually set PID values for heated bed temperature control. |

**M303 Parameters:**
- `E<index>`: Heater index (-1=bed, 0=hotend0, 1=hotend1, etc.)
- `S<temp>`: Target temperature for tuning
- `C<cycles>`: Number of cycles (default 5)

### Fan Control

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M106** | Set Fan Speed | S P | ✓ | ✓ | ✓ | Turn on cooling fan at specified speed (0-255). |
| **M107** | Fan Off | — | ✓ | ✓ | ✓ | Turn off cooling fan. |

**Parameters:**
- `S<speed>`: Speed value 0-255 (0=off, 255=full)
- `P<index>`: Fan index (if multiple fans)

### Stepper Motor Control

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M17** | Enable Motors | X Y Z E | — | ✓ | ✓ | Enable/power on stepper motors. |
| **M18** | Disable Motors | X Y Z E S | ✓ | ✓ | ✓ | Disable stepper motors (or set timeout). |
| **M84** | Disable Motors | X Y Z E S | ✓ | ✓ | ✓ | Same as M18. Disable motors or set inactivity timeout. |

**Parameters:**
- `S<seconds>`: Inactivity timeout before auto-disable

### Extrusion Mode

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M82** | Absolute Extrusion | — | ✓ | ✓ | ✓ | E values are absolute positions (default). |
| **M83** | Relative Extrusion | — | ✓ | ✓ | ✓ | E values are relative to last position. |

### Motion Settings

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M92** | Steps per Unit | X Y Z E | — | ✓ | ✓ | Set axis steps per mm/unit for motion calibration. |
| **M201** | Max Acceleration | X Y Z E | — | ✓ | ✓ | Set maximum acceleration limits (mm/s²). |
| **M203** | Max Feedrate | X Y Z E | — | ✓ | ✓ | Set maximum feedrate/speed limits (mm/min or mm/s). |
| **M204** | Starting Acceleration | P R S T | ✓ | ✓ | ✓ | Set default acceleration for print/retract/travel moves. |
| **M205** | Advanced Settings | Various | — | ✓ | ✓ | Set jerk, junction deviation, and other advanced settings. |
| **M206** | Home Offset | X Y Z | ✓ | ✓ | ✓ | Set additional offset from endstop position. |

**M204 Parameters:**
- `S<accel>`: Set all accelerations
- `P<accel>`: Print acceleration
- `T<accel>`: Travel acceleration
- `R<accel>`: Retract acceleration

**Note:** Klipper supports M204 but discourages M206 (use `SET_GCODE_OFFSET` instead).

### Firmware Retraction Settings

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M207** | Set Retract | S F Z | — | ✓ | ✓ | Configure firmware retraction length, speed, z-lift. |
| **M208** | Set Recover | S F | — | ✓ | ✓ | Configure firmware unretract length and speed. |

**M207 Parameters:**
- `S<length>`: Retraction length (mm)
- `F<feedrate>`: Retraction speed (mm/min)
- `Z<lift>`: Z-hop/lift height (mm)

**M208 Parameters:**
- `S<length>`: Recovery extra length (mm)
- `F<feedrate>`: Recovery speed (mm/min)

### Override Factors

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M220** | Speed Factor | S | ✓ | ✓ | ✓ | Set speed override percentage (100=normal, 50=half speed). |
| **M221** | Flow Rate | S T | ✓ | ✓ | ✓ | Set extrusion flow rate percentage (100=normal). |

### Status & Information

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M114** | Get Position | — | ✓ | ✓ | ✓ | Report current toolhead position to serial/terminal. |
| **M115** | Firmware Info | — | ✓ | ✓ | ✓ | Report firmware version and capabilities. |
| **M119** | Endstop Status | — | ✓ | ✓ | ✓ | Report endstop trigger status (open/triggered). |

**Note:** Klipper discourages M119 (use `QUERY_ENDSTOPS` extended command instead).

### SD Card Operations

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M20** | List SD Card | — | ✓* | ✓ | ✓ | List files on SD card. |
| **M21** | Init SD Card | — | ✓* | ✓ | ✓ | Initialize SD card. |
| **M22** | Release SD Card | — | ✓* | ✓ | ✓ | Release/unmount SD card. |
| **M23** | Select File | filename | ✓* | ✓ | ✓ | Select SD file for printing. |
| **M24** | Start/Resume Print | — | ✓* | ✓ | ✓ | Start or resume SD print. |
| **M25** | Pause Print | — | ✓* | ✓ | ✓ | Pause SD print. |
| **M26** | Set SD Position | S | ✓* | ✓ | ✓ | Set SD file read position. |
| **M27** | Report SD Status | — | ✓* | ✓ | ✓ | Report SD print progress. |

**Note:** Klipper requires `virtual_sdcard` config section enabled.

### EEPROM/Settings Management

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M500** | Save Settings | — | — | ✓ | ✓ | Save current settings to EEPROM/non-volatile memory. |
| **M501** | Load Settings | — | — | ✓ | ✓ | Load settings from EEPROM. |
| **M502** | Factory Reset | — | — | ✓ | ✓ | Reset all settings to firmware defaults. |
| **M503** | Report Settings | — | — | ✓ | ✓ | Report all current settings to serial/terminal. |

**Note:** Klipper uses `SAVE_CONFIG` extended command instead of M500-M503.

### Power & Safety

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M0** | Unconditional Stop | — | — | ✓ | ✓ | Stop and wait for user to resume. |
| **M1** | Conditional Stop | — | — | ✓ | ✓ | Same as M0 (conditional stop). |
| **M80** | Power On | — | — | ✓ | ✓ | Turn on ATX power supply. |
| **M81** | Power Off | — | — | ✓ | ✓ | Turn off ATX power supply. |
| **M112** | Emergency Stop | — | ✓ | ✓ | ✓ | Immediately halt all operations. |
| **M400** | Finish Moves | — | ✓ | ✓ | ✓ | Wait for all buffered moves to complete before proceeding. |

### Display & UI

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M117** | Set LCD Message | message | ✓* | ✓ | ✓ | Display message on LCD screen. |
| **M73** | Set Build Progress | P | ✓* | ✓ | ✓ | Set print progress percentage for display. |
| **M300** | Play Tone | S P | — | ✓ | ✓ | Play beep/tone (S=frequency Hz, P=duration ms). |

**Note:** Klipper requires `display` config section for M117/M73.

### Filament Management

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M200** | Filament Diameter | D T | — | ✓ | ✓ | Set filament diameter for volumetric extrusion. |
| **M600** | Filament Change | X Y Z E | — | ✓ | ✓ | Pause print and prompt for filament change. |

### Probe & Bed Leveling

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M851** | Z-Probe Offset | Z | — | ✓ | ✓ | Set Z-probe offset from nozzle tip. |

### Delta Printer Configuration

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M665** | Delta Configuration | Various | — | ✓ | ✓ | Set delta printer geometry parameters. |
| **M666** | Endstop Adjustment | X Y Z | — | ✓ | ✓ | Set delta endstop adjustment offsets. |

### Advanced Commands

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **M108** | Break & Continue | — | — | ✓ | — | Cancel wait operations (temperature, M1, etc.). |
| **M120** | Enable Endstops | — | — | ✓ | ✓ | Enable endstops globally. |
| **M121** | Disable Endstops | — | — | ✓ | ✓ | Disable endstops globally. |

---

## T-Codes (Tool Selection)

| Code | Name | Parameters | Klipper | Marlin | RepRap | Description |
|------|------|------------|---------|--------|--------|-------------|
| **T0** | Select Tool 0 | — | ✓ | ✓ | ✓ | Switch to first tool/extruder. |
| **T1** | Select Tool 1 | — | ✓ | ✓ | ✓ | Switch to second tool/extruder. |
| **T2** | Select Tool 2 | — | ✓ | ✓ | ✓ | Switch to third tool/extruder. |
| **Tn** | Select Tool n | — | ✓ | ✓ | ✓ | Switch to tool number n. |

**Notes:**
- Number of available tools depends on printer configuration
- Tool switching may include automatic position changes and offsets
- Some printers use "virtual tools" for multi-material single extruder setups

---

## Firmware-Specific Notes

### Klipper

**Philosophy:** Klipper supports standard GCode commands from common slicers but prefers "extended commands" (human-readable command names) for configuration and advanced features.

**Standard GCode Support:**
- Primary goal: Support GCode from OctoPrint, Cura, PrusaSlicer, etc. in default configurations
- Not a goal: Support every obscure GCode variant
- Many standard commands require specific config sections enabled (`gcode_arcs`, `virtual_sdcard`, `display`, `firmware_retraction`)

**Extended Commands (Not Listed Here):**
- Format: `COMMAND_NAME PARAMETER=value`
- Examples: `QUERY_ENDSTOPS`, `SET_GCODE_OFFSET`, `SAVE_CONFIG`, `RESTART`, `FIRMWARE_RESTART`
- These are Klipper-specific and excluded from this standard GCode catalog

**Discouraged Commands:**
- M119 (use `QUERY_ENDSTOPS`)
- M206 (use `SET_GCODE_OFFSET`)
- EEPROM commands M500-M503 (use `SAVE_CONFIG`)

**Configuration Requirements:**
Many commands require config file sections:
```ini
[gcode_arcs]           # Enables G2/G3
[virtual_sdcard]       # Enables M20-M27
[display]              # Enables M117/M73
[firmware_retraction]  # Enables G10/G11
```

### Marlin

**Philosophy:** Comprehensive feature-rich firmware with extensive GCode support including many Marlin-specific extensions.

**Feature Flags:**
Most commands require specific features enabled at compile time:
- `ARC_SUPPORT` for G2/G3
- `PIDTEMP` / `PIDTEMPBED` for PID commands
- `EEPROM_SETTINGS` for M500-M503
- `SDSUPPORT` for SD card commands
- `ADVANCED_PAUSE_FEATURE` for M600

**Version Differences:**
- Many features are version-specific (Marlin 1.x vs 2.x)
- Check your firmware version with M115
- Refer to marlinfw.org documentation for version-specific details

**Best Practices:**
- Use M503 to verify available settings
- Save important settings with M500 after tuning
- Use M301/M303/M304 for PID tuning instead of manual configuration

### RepRap

**Philosophy:** Original open-source firmware specification. Most modern firmwares (including Marlin) are based on or compatible with RepRap GCode.

**Standard vs Extensions:**
- Core commands based on NIST RS274NGC standard
- Extended for 3D printing (extruder control, bed leveling, etc.)
- Most RepRap commands are universally supported across firmwares

**Implementation Variations:**
- Specific behavior may vary between firmware implementations
- Parameters and exact functionality should be verified for your specific firmware
- RepRap wiki (reprap.org) is the authoritative reference

**Compatibility:**
- RepRap GCode is the "lingua franca" of 3D printing
- Slicers generate RepRap-compatible GCode by default
- Most commands work identically across Marlin, Klipper, RepRapFirmware, etc.

---

## Parameter Reference

### Common Parameters

| Parameter | Type | Description | Typical Range | Units |
|-----------|------|-------------|---------------|-------|
| **X** | Float | X-axis coordinate or offset | Varies by printer | mm (default) or inches |
| **Y** | Float | Y-axis coordinate or offset | Varies by printer | mm (default) or inches |
| **Z** | Float | Z-axis coordinate or offset | Varies by printer | mm (default) or inches |
| **E** | Float | Extruder position or extrusion amount | 0 to several thousand | mm of filament |
| **F** | Float | Feedrate (speed) | 100-30000 | mm/min |
| **S** | Float/Int | Speed, temperature, or parameter value | Varies by command | Context-dependent |
| **P** | Float/Int | Parameter, duration, or index | Varies by command | Context-dependent |
| **T** | Integer | Tool/extruder index | 0-15 typical | Tool number |
| **I** | Float | X offset for arc center | Varies | mm |
| **J** | Float | Y offset for arc center | Varies | mm |
| **K** | Float | Z offset for arc center | Varies | mm |
| **R** | Float | Arc radius | 0+ | mm |
| **N** | Integer | Line number | 0-99999+ | Line number |
| **D** | Float | Diameter or distance | Context-dependent | mm |
| **H** | Integer | Heater or tool index | 0-15 typical | Index number |
| **C** | Integer | Count or cycles | 1-100 typical | Count |

### Position Parameters (X, Y, Z, E)

**Absolute Mode (G90/M82 - Default):**
- Values represent absolute positions in the coordinate system
- Example: `G1 X100 Y50` moves to position X=100, Y=50

**Relative Mode (G91/M83):**
- Values represent offsets from current position
- Example: `G1 X10 Y5` moves 10mm right, 5mm forward from current position

**Coordinate System:**
- Origin (0,0,0) is typically the front-left corner with bed at lowest Z
- Coordinates can be negative (before origin) on some printers
- G92 can redefine the coordinate system without moving

### Feedrate (F) Parameter

**Units:** mm/min (millimeters per minute) - some firmwares also accept mm/s

**Typical Values:**
- **Travel moves (G0):** 6000-12000 mm/min (100-200 mm/s)
- **Printing moves (G1):** 1200-4800 mm/min (20-80 mm/s)
- **First layer:** 600-1200 mm/min (10-20 mm/s)
- **Retraction:** 1800-3600 mm/min (30-60 mm/s)

**Behavior:**
- F parameter is "modal" - remains active until changed
- Affects all subsequent moves until new F is specified
- Maximum feedrate capped by M203 settings

### Temperature Parameters

**S Parameter:**
- Target temperature in degrees Celsius
- Typical hotend: 180-280°C (PLA: 190-220, ABS: 230-260, PETG: 220-250)
- Typical bed: 0-120°C (PLA: 50-60, ABS: 90-110, PETG: 70-80)
- S0 typically means "turn off heater"

**T Parameter:**
- Tool/extruder index (T0, T1, etc.)
- Only needed for multi-extruder printers
- If omitted, command applies to currently active tool

**Waiting Behavior:**
- M104/M140: Set temperature and continue immediately
- M109/M190: Set temperature and wait until reached (within tolerance)

### Arc Parameters (G2/G3)

**Center Offset Method (I, J, K):**
- I: X offset from current position to arc center
- J: Y offset from current position to arc center
- K: Z offset from current position to arc center (rarely used)
- Offsets are in the selected plane (G17/G18/G19)

**Radius Method (R):**
- R: Arc radius in mm
- Simpler but ambiguous for arcs >180° (two possible paths)
- Center offset method is more explicit

**Example:**
```gcode
G17           ; Select XY plane
G2 X20 Y20 I10 J0 F3000  ; Arc from current pos to (20,20) with center 10mm in +X
```

### Speed & Extrusion Override (M220/M221)

**S Parameter:**
- Percentage value (100 = 100% = normal)
- Range: typically 10-200% (firmware may limit)
- Examples:
  - `M220 S50` = half speed
  - `M220 S150` = 1.5x speed
  - `M221 S120` = 20% more extrusion (over-extrusion)

**Affects:**
- M220: All feedrates (F values)
- M221: All extrusion amounts (E values)

---

## Usage Guidelines

### Command Priority & Safety

**Emergency Commands:**
These bypass the command queue and execute immediately:
- M112: Emergency stop
- M108: Break waiting operations (Marlin)

**Queue Management:**
Most commands are queued and execute in order:
- Use M400 to wait for all queued moves to finish
- Important before time-sensitive operations (temperature changes, tool changes)

### Common Command Sequences

**Print Start:**
```gcode
M140 S60        ; Set bed temp (no wait)
M104 S200       ; Set hotend temp (no wait)
G28             ; Home all axes
M190 S60        ; Wait for bed temp
M109 S200       ; Wait for hotend temp
G29             ; Bed leveling (optional)
G92 E0          ; Reset extruder position
```

**Print End:**
```gcode
M104 S0         ; Turn off hotend
M140 S0         ; Turn off bed
M106 S0         ; Turn off fan
G91             ; Relative positioning
G1 Z10 F600     ; Raise Z by 10mm
G90             ; Absolute positioning
G28 X Y         ; Home X and Y
M84             ; Disable motors
```

**Tool Change (Multi-Extruder):**
```gcode
M400            ; Wait for moves to finish
T1              ; Select tool 1
G92 E0          ; Reset extruder position
```

**Filament Change:**
```gcode
M600            ; Automated filament change (if supported)
; Or manually:
M400            ; Wait for moves
G91             ; Relative mode
G1 E-5 F300     ; Retract 5mm
G1 Z10 F600     ; Raise Z
G90             ; Absolute mode
G1 X0 Y0 F6000  ; Move to front-left for access
; User changes filament
G92 E0          ; Reset extruder
G1 E50 F100     ; Purge 50mm of new filament
```

### Troubleshooting Commands

**Check Temperature:**
```gcode
M105            ; Report current temps
```

**Check Position:**
```gcode
M114            ; Report current position
```

**Check Endstops:**
```gcode
M119            ; Report endstop status (Marlin/RepRap)
QUERY_ENDSTOPS  ; Klipper extended command
```

**Test Movement:**
```gcode
G91             ; Relative mode
G1 Z1 F300      ; Slowly raise Z by 1mm
G90             ; Back to absolute mode
```

**Reset Extruder:**
```gcode
G92 E0          ; Set current E position to 0
```

---

## Additional Resources

### Official Documentation

**Klipper:**
- Official docs: https://www.klipper3d.org/G-Codes.html
- GitHub: https://github.com/Klipper3d/klipper

**Marlin:**
- Official docs: https://marlinfw.org/meta/gcode/
- GitHub: https://github.com/MarlinFirmware/Marlin

**RepRap:**
- Wiki: https://reprap.org/wiki/G-code
- RepRapFirmware docs: https://docs.duet3d.com/User_manual/Reference/Gcodes

### Implementation Notes

**This catalog prioritizes:**
1. Commands commonly used in 3D printing workflows
2. Commands supported across multiple firmwares
3. Standard GCode over firmware-specific extensions

**Not included:**
- Klipper extended commands (COMMAND_NAME format)
- Obscure/rarely-used commands
- Experimental or deprecated commands
- CNC-specific commands not relevant to 3D printing

### Contributing

This catalog focuses on the three major firmwares. If you find errors or omissions for commonly-used commands, please verify against official documentation before updating.

**Verification checklist:**
- [ ] Command is standard GCode (not firmware-specific extended syntax)
- [ ] Command is commonly used in 3D printing workflows
- [ ] Support status verified in official firmware documentation
- [ ] Parameters are accurate and complete
- [ ] Description is clear and concise

---

**End of Catalog**
