using System;
using System.Collections.Generic;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Core.Streaming;

/// <summary>
/// A GCode streamer that understands Klipper extended commands and transforms
/// generic BaseKlipperCommand instances into specialized typed commands.
///
/// Supports:
/// - SET_HEATER_TEMPERATURE -> SetHeaterTemperatureCommand
/// - TEMPERATURE_WAIT -> TemperatureWaitCommand
/// - SET_FAN_SPEED -> SetFanSpeedKlipperCommand
/// - QUERY_ENDSTOPS -> QueryEndstopsCommand
/// - GET_POSITION -> GetPositionKlipperCommand
/// - SAVE_CONFIG -> SaveConfigCommand
/// - ACTIVATE_EXTRUDER -> ActivateExtruderCommand
/// - SET_VELOCITY_LIMIT -> SetVelocityLimitCommand
/// - SET_GCODE_OFFSET -> SetGcodeOffsetCommand
/// - BED_MESH_CALIBRATE -> BedMeshCalibrateCommand
/// - SET_PRESSURE_ADVANCE -> SetPressureAdvanceCommand
/// - EXCLUDE_OBJECT_START -> ExcludeObjectStartCommand
/// - EXCLUDE_OBJECT_END -> ExcludeObjectEndCommand
/// - EXCLUDE_OBJECT_DEFINE -> ExcludeObjectDefineCommand
/// - EXCLUDE_OBJECT -> ExcludeObjectCommand
/// </summary>
public class KlipperAwareStreamer : BaseGCodeStreamer, IGCodeStreamer
{
    protected override IEnumerable<GenericGCodeStatement>? Handle(GenericGCodeStatement cmd)
    {
        if (cmd is not BaseKlipperCommand klipperCmd)
            return null;

        return klipperCmd.CommandName switch
        {
            var name when name.Equals("SET_HEATER_TEMPERATURE", StringComparison.OrdinalIgnoreCase)
                => new[] { new SetHeaterTemperatureCommand(klipperCmd) },

            var name when name.Equals("TEMPERATURE_WAIT", StringComparison.OrdinalIgnoreCase)
                => new[] { new TemperatureWaitCommand(klipperCmd) },

            var name when name.Equals("SET_FAN_SPEED", StringComparison.OrdinalIgnoreCase)
                => new[] { new SetFanSpeedKlipperCommand(klipperCmd) },

            var name when name.Equals("QUERY_ENDSTOPS", StringComparison.OrdinalIgnoreCase)
                => new[] { new QueryEndstopsCommand(klipperCmd) },

            var name when name.Equals("GET_POSITION", StringComparison.OrdinalIgnoreCase)
                => new[] { new GetPositionKlipperCommand(klipperCmd) },

            var name when name.Equals("SAVE_CONFIG", StringComparison.OrdinalIgnoreCase)
                => new[] { new SaveConfigCommand(klipperCmd) },

            var name when name.Equals("ACTIVATE_EXTRUDER", StringComparison.OrdinalIgnoreCase)
                => new[] { new ActivateExtruderCommand(klipperCmd) },

            var name when name.Equals("SET_VELOCITY_LIMIT", StringComparison.OrdinalIgnoreCase)
                => new[] { new SetVelocityLimitCommand(klipperCmd) },

            var name when name.Equals("SET_GCODE_OFFSET", StringComparison.OrdinalIgnoreCase)
                => new[] { new SetGcodeOffsetCommand(klipperCmd) },

            var name when name.Equals("BED_MESH_CALIBRATE", StringComparison.OrdinalIgnoreCase)
                => new[] { new BedMeshCalibrateCommand(klipperCmd) },

            var name when name.Equals("SET_PRESSURE_ADVANCE", StringComparison.OrdinalIgnoreCase)
                => new[] { new SetPressureAdvanceCommand(klipperCmd) },

            var name when name.Equals("EXCLUDE_OBJECT_START", StringComparison.OrdinalIgnoreCase)
                => new[] { new ExcludeObjectStartCommand(klipperCmd) },

            var name when name.Equals("EXCLUDE_OBJECT_END", StringComparison.OrdinalIgnoreCase)
                => new[] { new ExcludeObjectEndCommand(klipperCmd) },

            var name when name.Equals("EXCLUDE_OBJECT_DEFINE", StringComparison.OrdinalIgnoreCase)
                => new[] { new ExcludeObjectDefineCommand(klipperCmd) },

            var name when name.Equals("EXCLUDE_OBJECT", StringComparison.OrdinalIgnoreCase)
                => new[] { new ExcludeObjectCommand(klipperCmd) },

            // For unknown Klipper commands, return the base command unchanged
            _ => null
        };
    }
}
