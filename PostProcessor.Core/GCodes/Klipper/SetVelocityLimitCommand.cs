using System.Collections.Generic;
using System.Linq;

namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Represents a Klipper SET_VELOCITY_LIMIT command.
/// Format: SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 ACCEL_TO_DECEL=1500 SQUARE_CORNER_VELOCITY=5
///
/// This command sets motion limits for the printer. All parameters are optional and independent.
/// Each parameter can be set individually or in combination with others.
///
/// Parameters:
/// - VELOCITY: Maximum velocity in mm/s (optional)
/// - ACCEL: Maximum acceleration in mm/s² (optional)
/// - ACCEL_TO_DECEL: Acceleration to deceleration ratio (optional)
/// - SQUARE_CORNER_VELOCITY: Maximum velocity for 90° corners in mm/s (optional)
/// </summary>
public class SetVelocityLimitCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets the maximum velocity in mm/s.
    /// Returns null if the VELOCITY parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? Velocity => GetParameter<decimal>("VELOCITY");

    /// <summary>
    /// Gets the maximum acceleration in mm/s².
    /// Returns null if the ACCEL parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? Accel => GetParameter<decimal>("ACCEL");

    /// <summary>
    /// Gets the acceleration to deceleration ratio.
    /// Returns null if the ACCEL_TO_DECEL parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? AccelToDecel => GetParameter<decimal>("ACCEL_TO_DECEL");

    /// <summary>
    /// Gets the maximum velocity for 90° corners in mm/s.
    /// Returns null if the SQUARE_CORNER_VELOCITY parameter is missing or cannot be parsed.
    /// </summary>
    public decimal? SquareCornerVelocity => GetParameter<decimal>("SQUARE_CORNER_VELOCITY");

    /// <summary>
    /// Creates a SetVelocityLimitCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="command">The base Klipper command to extract parameters from</param>
    public SetVelocityLimitCommand(BaseKlipperCommand command) : base(command.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates a SetVelocityLimitCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public SetVelocityLimitCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        // If no parameters are set, return generic command name
        if (!HasParameter("VELOCITY") && !HasParameter("ACCEL") &&
            !HasParameter("ACCEL_TO_DECEL") && !HasParameter("SQUARE_CORNER_VELOCITY"))
            return "(klipper) SET_VELOCITY_LIMIT";

        // Build list of set parameters
        var limits = new List<string>();

        if (Velocity != null)
            limits.Add($"velocity {Velocity} mm/s");

        if (Accel != null)
            limits.Add($"accel {Accel} mm/s²");

        if (AccelToDecel != null)
            limits.Add($"accel-to-decel {AccelToDecel}");

        if (SquareCornerVelocity != null)
            limits.Add($"corner velocity {SquareCornerVelocity} mm/s");

        var paramString = string.Join(", ", limits);
        return $"(klipper) Set velocity limits: {paramString}";
    }
}
