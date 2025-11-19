using System;

namespace PostProcessor.Core.Attributes;

/// <summary>
/// Metadata attribute for GCode command classes, providing information about
/// firmware support, categorization, and command identification.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class GCodeCommandAttribute : Attribute
{
    /// <summary>
    /// The GCode command identifier (e.g., "G2", "M104", "T0").
    /// </summary>
    public string CommandCode { get; }

    /// <summary>
    /// Human-readable name of the command (e.g., "Clockwise Arc", "Set Hotend Temperature").
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Brief description of what the command does.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Which firmware(s) support this command.
    /// </summary>
    public FirmwareSupport SupportedFirmwares { get; }

    /// <summary>
    /// Categorization for organizing and filtering commands.
    /// </summary>
    public CommandCategory Category { get; }

    /// <summary>
    /// Initializes a new instance of the GCodeCommandAttribute.
    /// </summary>
    /// <param name="commandCode">The GCode command identifier (e.g., "G2", "M104").</param>
    /// <param name="name">Human-readable name of the command.</param>
    /// <param name="description">Brief description of the command's purpose.</param>
    /// <param name="supportedFirmwares">Which firmware(s) support this command. Defaults to all firmwares.</param>
    /// <param name="category">Command category for organization. Defaults to Other.</param>
    public GCodeCommandAttribute(
        string commandCode,
        string name,
        string description = "",
        FirmwareSupport supportedFirmwares = FirmwareSupport.All,
        CommandCategory category = CommandCategory.Other)
    {
        CommandCode = commandCode;
        Name = name;
        Description = description;
        SupportedFirmwares = supportedFirmwares;
        Category = category;
    }
}

/// <summary>
/// Flags enum defining which 3D printer firmwares support a given GCode command.
/// </summary>
[Flags]
public enum FirmwareSupport
{
    /// <summary>
    /// No firmware support (invalid/unknown command).
    /// </summary>
    None = 0,

    /// <summary>
    /// Marlin firmware support.
    /// </summary>
    Marlin = 1,

    /// <summary>
    /// Klipper firmware support (standard GCodes only, not Klipper extended commands).
    /// </summary>
    Klipper = 2,

    /// <summary>
    /// RepRap firmware support.
    /// </summary>
    RepRap = 4,

    /// <summary>
    /// Supported by all major firmwares (Marlin, Klipper, RepRap).
    /// </summary>
    All = Marlin | Klipper | RepRap
}

/// <summary>
/// Categorizes GCode commands by their primary function.
/// </summary>
public enum CommandCategory
{
    /// <summary>
    /// Motion and geometry commands (G0, G1, G2, G3, G28, G29, G92, etc.).
    /// </summary>
    Motion,

    /// <summary>
    /// Temperature control commands (M104, M109, M140, M190, M105, PID tuning, etc.).
    /// </summary>
    Temperature,

    /// <summary>
    /// Configuration and setup commands (G20, G21, G90, G91, M82, M83, M92, etc.).
    /// </summary>
    Configuration,

    /// <summary>
    /// Calibration and leveling commands (G29, M665, M666, M851, etc.).
    /// </summary>
    Calibration,

    /// <summary>
    /// Safety and emergency commands (M0, M1, M112, M400, etc.).
    /// </summary>
    Safety,

    /// <summary>
    /// Display, UI, and user feedback commands (M73, M117, M300, etc.).
    /// </summary>
    Display,

    /// <summary>
    /// Storage operations (SD card, EEPROM: M20-M27, M500-M503, etc.).
    /// </summary>
    Storage,

    /// <summary>
    /// Fan and cooling commands (M106, M107, etc.).
    /// </summary>
    Fans,

    /// <summary>
    /// Motor and stepper control commands (M17, M18, M84, etc.).
    /// </summary>
    Motors,

    /// <summary>
    /// Filament and extrusion commands (M200, M600, etc.).
    /// </summary>
    Filament,

    /// <summary>
    /// Status and information query commands (M114, M115, M119, etc.).
    /// </summary>
    Status,

    /// <summary>
    /// Override and tuning commands (M220, M221, motion settings, etc.).
    /// </summary>
    Overrides,

    /// <summary>
    /// Tool selection and management (T0, T1, etc.).
    /// </summary>
    Tools,

    /// <summary>
    /// Other commands that don't fit standard categories.
    /// </summary>
    Other
}
