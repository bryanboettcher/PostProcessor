using System.Collections.Generic;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Configuration;

/// <summary>
/// M420 - Bed Leveling State
/// Controls the bed leveling system, enabling/disabling it and optionally setting Z fade height.
/// </summary>
/// <remarks>
/// Examples:
/// - M420 S1 (enable bed leveling)
/// - M420 S0 (disable bed leveling)
/// - M420 S1 Z10 (enable with Z fade height of 10mm)
/// </remarks>
public class BedLevelingStateCommand : ExtendedCommandGCode
{
    /// <summary>
    /// Enable (true) or disable (false) bed leveling.
    /// </summary>
    public bool? S { get; private set; }

    /// <summary>
    /// Z fade height in millimeters. When set, bed leveling compensation gradually fades out
    /// from Z=0 to the specified height.
    /// </summary>
    public decimal? Z { get; private set; }

    /// <summary>
    /// Constructs a BedLevelingStateCommand from a parsed ExtendedCommandGCode.
    /// </summary>
    /// <param name="cmd">The M420 command to parse.</param>
    public BedLevelingStateCommand(ExtendedCommandGCode cmd) : base(cmd.OriginalStatement)
    {
        foreach (var param in Parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);
            switch (axis)
            {
                case 'S':
                    if (int.TryParse(param[1..], out var sValue))
                        S = sValue != 0;
                    break;
                case 'Z':
                    if (decimal.TryParse(param[1..], out var zValue))
                        Z = zValue;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var parts = new List<string>();

        if (S.HasValue)
            parts.Add($"Bed Leveling: {(S.Value ? "Enabled" : "Disabled")}");

        if (Z.HasValue)
            parts.Add($"Z Fade: {Z}mm");

        return parts.Count > 0
            ? $"(config) {string.Join(", ", parts)}"
            : "(config) Bed Leveling State";
    }
}
