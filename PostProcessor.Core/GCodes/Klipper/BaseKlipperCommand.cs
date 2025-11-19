using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Base class for Klipper extended commands in format:
/// COMMAND_NAME PARAMETER=value PARAMETER2=value2
///
/// Examples:
/// - SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200
/// - TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210
/// - PROBE PROBE_SPEED=5 SAMPLES=3
/// - SAVE_CONFIG
/// </summary>
public class BaseKlipperCommand : GenericGCodeStatement
{
    /// <summary>
    /// Command name (e.g., "SET_HEATER_TEMPERATURE", "TEMPERATURE_WAIT", "PROBE")
    /// </summary>
    public string CommandName { get; }

    /// <summary>
    /// Parsed parameters as key-value pairs.
    /// Example: "HEATER=extruder TARGET=200" → { {"HEATER", "extruder"}, {"TARGET", "200"} }
    /// </summary>
    public IReadOnlyDictionary<string, string> Parameters { get; }

    /// <summary>
    /// Determines if the input string matches the Klipper extended command format.
    /// Klipper commands are word-based with underscores (SET_HEATER_TEMPERATURE, PROBE, etc.)
    /// and cannot start with G/M/T followed by a digit (those are traditional GCode).
    /// </summary>
    /// <param name="input">The input string to check</param>
    /// <returns>True if the input matches Klipper extended command format</returns>
    public static bool CanParse(string input)
    {
        // Must have at least one character and start with uppercase letter
        if (input.Length == 0 || !char.IsUpper(input[0]))
            return false;

        // Cannot start with G/M/T followed by digit (those are traditional GCode)
        if ((input[0] is 'G' or 'M' or 'T') && input.Length > 1 && char.IsDigit(input[1]))
            return false;

        // Extract command name (first word before space or entire string)
        var firstWordEnd = input.IndexOf(' ');
        var commandName = firstWordEnd == -1 ? input : input[..firstWordEnd];

        // Command name must contain only uppercase letters, digits, and underscores
        return commandName.All(c => char.IsUpper(c) || char.IsDigit(c) || c == '_');
    }

    /// <summary>
    /// Creates a Klipper command by parsing the original statement.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public BaseKlipperCommand(string originalStatement) : base(originalStatement)
    {
        CommandName = ParseCommandName(originalStatement);
        Parameters = ParseParameters(originalStatement);
    }

    /// <summary>
    /// Extracts the command name (first word before first space).
    /// </summary>
    private static string ParseCommandName(string input)
    {
        var span = input.AsSpan().Trim();
        var spaceIndex = span.IndexOf(' ');
        return spaceIndex == -1
            ? span.ToString()
            : span[..spaceIndex].ToString();
    }

    /// <summary>
    /// Parses key=value parameters from the command string.
    /// Handles:
    /// - Multiple parameters: "HEATER=extruder TARGET=200"
    /// - String values: "HEATER=extruder"
    /// - Numeric values: "TARGET=200"
    /// - Decimal values: "SPEED=0.5"
    /// - Trailing comments: "HEATER=extruder TARGET=200 ; heating"
    /// </summary>
    private static IReadOnlyDictionary<string, string> ParseParameters(string input)
    {
        var span = input.AsSpan().Trim();
        var spaceIndex = span.IndexOf(' ');

        // No parameters case (command name only)
        if (spaceIndex == -1)
            return new Dictionary<string, string>();

        var paramsSpan = span[(spaceIndex + 1)..];
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var sb = new StringBuilder();
        string? currentKey = null;

        for (var i = 0; i < paramsSpan.Length; i++)
        {
            var c = paramsSpan[i];

            // Comment starts - stop processing
            if (c == ';')
                break;

            // Skip whitespace between parameters
            if (char.IsWhiteSpace(c))
            {
                // Save completed key=value pair
                if (currentKey != null && sb.Length > 0)
                {
                    result[currentKey] = sb.ToString();
                    sb.Clear();
                    currentKey = null;
                }
                continue;
            }

            // Equals sign - transition from key to value
            if (c == '=')
            {
                currentKey = sb.ToString();
                sb.Clear();
                continue;
            }

            sb.Append(c);
        }

        // Save final key=value pair
        if (currentKey != null && sb.Length > 0)
            result[currentKey] = sb.ToString();

        return result;
    }

    /// <summary>
    /// Helper to get parameter value with type conversion.
    /// Returns null if parameter doesn't exist or conversion fails.
    /// </summary>
    /// <typeparam name="T">Target type (int, decimal, double, etc.)</typeparam>
    /// <param name="key">Parameter key (case-insensitive)</param>
    protected T? GetParameter<T>(string key) where T : struct
    {
        if (!Parameters.TryGetValue(key, out var value))
            return null;

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Helper to get string parameter value.
    /// Returns null if parameter doesn't exist.
    /// </summary>
    /// <param name="key">Parameter key (case-insensitive)</param>
    protected string? GetStringParameter(string key)
    {
        return Parameters.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>
    /// Checks if a parameter exists (regardless of value).
    /// </summary>
    /// <param name="key">Parameter key (case-insensitive)</param>
    protected bool HasParameter(string key)
    {
        return Parameters.ContainsKey(key);
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        if (Parameters.Count == 0)
            return $"(klipper) {CommandName}";

        var paramString = string.Join(" ", Parameters.Select(kvp => $"{kvp.Key}={kvp.Value}"));
        return $"(klipper) {CommandName} {paramString}";
    }
}
