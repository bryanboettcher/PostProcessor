using System;
using System.Collections.Generic;
using System.Linq;

namespace PostProcessor.Core.Parameters;

/// <summary>
/// Reusable helper class for parsing per-axis parameters from GCode commands.
/// Many GCode commands accept X, Y, Z, E parameters (e.g., M92, M201, M203, M206).
/// This class provides a consistent way to parse and access these values.
/// </summary>
public class PerAxisParameters
{
    /// <summary>
    /// X-axis value, if specified.
    /// </summary>
    public decimal? X { get; set; }

    /// <summary>
    /// Y-axis value, if specified.
    /// </summary>
    public decimal? Y { get; set; }

    /// <summary>
    /// Z-axis value, if specified.
    /// </summary>
    public decimal? Z { get; set; }

    /// <summary>
    /// E-axis (extruder) value, if specified.
    /// </summary>
    public decimal? E { get; set; }

    /// <summary>
    /// Returns true if at least one axis value is specified.
    /// </summary>
    public bool HasAnyAxis => X.HasValue || Y.HasValue || Z.HasValue || E.HasValue;

    /// <summary>
    /// Returns true if all four axis values are specified.
    /// </summary>
    public bool HasAllAxes => X.HasValue && Y.HasValue && Z.HasValue && E.HasValue;

    /// <summary>
    /// Returns the number of axes specified.
    /// </summary>
    public int AxisCount =>
        (X.HasValue ? 1 : 0) +
        (Y.HasValue ? 1 : 0) +
        (Z.HasValue ? 1 : 0) +
        (E.HasValue ? 1 : 0);

    /// <summary>
    /// Parses per-axis parameters from a list of GCode parameters.
    /// Recognizes X, Y, Z, E parameters and extracts their decimal values.
    /// </summary>
    /// <param name="parameters">The parameter list from a GCode command (e.g., ["X100", "Y200", "Z0.2"]).</param>
    /// <returns>A PerAxisParameters instance with parsed values.</returns>
    /// <exception cref="FormatException">Thrown if a parameter value cannot be parsed as a decimal.</exception>
    public static PerAxisParameters Parse(IReadOnlyList<string> parameters)
    {
        var result = new PerAxisParameters();

        foreach (var param in parameters)
        {
            if (param.Length < 2) continue;
            if (param[0] == ';') break; // Stop at comment

            var axis = char.ToUpper(param[0]);

            // Only parse recognized axes
            if (!"XYZE".Contains(axis)) continue;

            // Parse the numeric value
            if (!decimal.TryParse(param[1..], out var value))
                throw new FormatException($"Invalid axis value: {param}");

            // Assign to appropriate property
            switch (axis)
            {
                case 'X':
                    result.X = value;
                    break;
                case 'Y':
                    result.Y = value;
                    break;
                case 'Z':
                    result.Z = value;
                    break;
                case 'E':
                    result.E = value;
                    break;
            }
        }

        return result;
    }

    /// <summary>
    /// Parses per-axis parameters with a default value for unspecified axes.
    /// </summary>
    /// <param name="parameters">The parameter list from a GCode command.</param>
    /// <param name="defaultValue">Value to use for axes that aren't specified.</param>
    /// <returns>A PerAxisParameters instance with parsed or default values.</returns>
    public static PerAxisParameters ParseWithDefaults(IReadOnlyList<string> parameters, decimal defaultValue)
    {
        var result = Parse(parameters);

        result.X ??= defaultValue;
        result.Y ??= defaultValue;
        result.Z ??= defaultValue;
        result.E ??= defaultValue;

        return result;
    }

    /// <summary>
    /// Returns a string representation of the axis values for debugging.
    /// </summary>
    public override string ToString()
    {
        var parts = new List<string>();
        if (X.HasValue) parts.Add($"X:{X.Value}");
        if (Y.HasValue) parts.Add($"Y:{Y.Value}");
        if (Z.HasValue) parts.Add($"Z:{Z.Value}");
        if (E.HasValue) parts.Add($"E:{E.Value}");

        return parts.Any() ? string.Join(", ", parts) : "(no axes)";
    }

    /// <summary>
    /// Creates a PerAxisParameters instance with specific values.
    /// </summary>
    public static PerAxisParameters Create(decimal? x = null, decimal? y = null, decimal? z = null, decimal? e = null)
    {
        return new()
        {
            X = x,
            Y = y,
            Z = z,
            E = e
        };
    }
}
