using System;
using System.Collections.Generic;
using System.Linq;
using PostProcessor.Core.Attributes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.MotorControl;

/// <summary>
/// Represents an M84 disable motors command (alias for M18).
/// Disables stepper motors on specified axes or all axes if none are specified.
///
/// Examples:
/// - M84 (disable all motors)
/// - M84 X Y (disable X and Y motors only)
/// - M84 Z S600 (disable Z motor after 10 minutes of timeout)
/// </summary>
[GCodeCommand("M84", "Disable Motors (Alt)",
    "Disables stepper motors (alias for M18)",
    FirmwareSupport.All,
    CommandCategory.Motors)]
public class DisableMotorsAltCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Whether to disable the X axis motor. True if X parameter present (value is ignored).
    /// </summary>
    public bool X { get; private set; }

    /// <summary>
    /// Whether to disable the Y axis motor. True if Y parameter present (value is ignored).
    /// </summary>
    public bool Y { get; private set; }

    /// <summary>
    /// Whether to disable the Z axis motor. True if Z parameter present (value is ignored).
    /// </summary>
    public bool Z { get; private set; }

    /// <summary>
    /// Whether to disable the E (extruder) axis motor. True if E parameter present (value is ignored).
    /// </summary>
    public bool E { get; private set; }

    /// <summary>
    /// Timeout in seconds before motors are disabled. Null if not specified.
    /// </summary>
    public int? S { get; private set; }

    /// <summary>
    /// Whether to disable all motors (no axes parameters specified).
    /// </summary>
    public bool DisableAll => !X && !Y && !Z && !E;

    public DisableMotorsAltCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        ParseMotorParameters();
    }

    private void ParseMotorParameters()
    {
        foreach (var param in Parameters)
        {
            if (string.IsNullOrWhiteSpace(param)) continue;
            if (param[0] == ';') break; // Stop at comment

            var upperParam = param.ToUpper();
            var firstChar = upperParam[0];

            // Check for S parameter (timeout)
            if (firstChar == 'S' && upperParam.Length > 1 && char.IsDigit(upperParam[1]))
            {
                if (int.TryParse(upperParam[1..], out var timeout))
                    S = timeout;
                continue;
            }

            // Check each character in the parameter for axis flags
            // (handles cases like "XYZ", "yz", or "X0" where multiple axes or values are present)
            foreach (var ch in upperParam)
            {
                switch (ch)
                {
                    case 'X':
                        X = true;
                        break;
                    case 'Y':
                        Y = true;
                        break;
                    case 'Z':
                        Z = true;
                        break;
                    case 'E':
                        E = true;
                        break;
                }
            }
        }
    }

    public override string ToHumanReadableString()
    {
        if (DisableAll)
            return $"Disable All Motors{(S.HasValue ? $" (timeout: {S}s)" : "")}";

        var axes = new List<string>();
        if (X) axes.Add("X");
        if (Y) axes.Add("Y");
        if (Z) axes.Add("Z");
        if (E) axes.Add("E");

        var result = $"Disable Motors {string.Join(", ", axes)}";
        if (S.HasValue)
            result += $" (timeout: {S}s)";

        return result;
    }
}
