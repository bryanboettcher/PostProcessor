using System;
using System.Collections.Generic;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Represents a G28 auto-home command.
/// Homes one or more axes to their endstops. If no axes specified, homes all axes.
///
/// Examples:
/// - G28 (home all axes)
/// - G28 X Y (home X and Y only)
/// - G28 Z (home Z only)
/// </summary>
[GCodeCommand("G28", "Auto Home",
    "Homes specified axes to their endstops",
    FirmwareSupport.All,
    CommandCategory.Motion)]
public class HomeCommand : StandardCommandGCode
{
    /// <summary>
    /// Whether to home the X axis. True if X parameter present (value is ignored).
    /// </summary>
    public bool HomeX { get; private set; }

    /// <summary>
    /// Whether to home the Y axis. True if Y parameter present (value is ignored).
    /// </summary>
    public bool HomeY { get; private set; }

    /// <summary>
    /// Whether to home the Z axis. True if Z parameter present (value is ignored).
    /// </summary>
    public bool HomeZ { get; private set; }

    /// <summary>
    /// Whether to home all axes (no parameters specified).
    /// </summary>
    public bool HomeAll => !HomeX && !HomeY && !HomeZ;

    public HomeCommand(StandardCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        ParseHomeParameters();
    }

    private void ParseHomeParameters()
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 1) continue;
            if (param[0] == ';') break;

            // Parse each character in the parameter (in case multiple axis flags are merged, e.g., "YZ")
            foreach (var c in param)
            {
                var axis = char.ToUpper(c);
                switch (axis)
                {
                    case 'X': HomeX = true; break;
                    case 'Y': HomeY = true; break;
                    case 'Z': HomeZ = true; break;
                }
            }
        }
    }

    public override string ToHumanReadableString()
    {
        if (HomeAll)
            return "Auto Home All Axes";

        var axes = new List<string>();
        if (HomeX) axes.Add("X");
        if (HomeY) axes.Add("Y");
        if (HomeZ) axes.Add("Z");

        return $"Auto Home {string.Join(", ", axes)}";
    }
}
