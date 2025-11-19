using System;
using System.Collections.Generic;
using System.Linq;

namespace PostProcessor.Core.GCodes.Klipper;

/// <summary>
/// Klipper command to calibrate the bed mesh for automatic bed leveling.
/// Format: BED_MESH_CALIBRATE [ADAPTIVE=1] [ADAPTIVE_MARGIN=5] [PROFILE=default]
///
/// Parameters (all optional):
/// - ADAPTIVE: Enable adaptive meshing (1 or 0). When enabled, only meshes the print area.
/// - ADAPTIVE_MARGIN: Margin around print area for adaptive mesh in mm (decimal).
/// - PROFILE: Profile name to save mesh as (string, defaults to "default").
/// </summary>
public class BedMeshCalibrateCommand : BaseKlipperCommand
{
    /// <summary>
    /// Gets whether adaptive meshing is enabled (1 = true, 0 = false).
    /// Returns null if the ADAPTIVE parameter is not present or cannot be parsed as an integer.
    /// </summary>
    public int? Adaptive => GetParameter<int>("ADAPTIVE");

    /// <summary>
    /// Gets the margin around the print area for adaptive mesh in millimeters.
    /// Returns null if the ADAPTIVE_MARGIN parameter is not present or cannot be parsed as a decimal.
    /// </summary>
    public decimal? AdaptiveMargin => GetParameter<decimal>("ADAPTIVE_MARGIN");

    /// <summary>
    /// Gets the profile name to save the mesh as.
    /// Returns null if the PROFILE parameter is not present.
    /// </summary>
    public string? Profile => GetStringParameter("PROFILE");

    /// <summary>
    /// Creates a BedMeshCalibrateCommand from a parsed Klipper command.
    /// </summary>
    /// <param name="cmd">The base Klipper command to extract parameters from</param>
    public BedMeshCalibrateCommand(BaseKlipperCommand cmd) : base(cmd.OriginalStatement)
    {
    }

    /// <summary>
    /// Creates a BedMeshCalibrateCommand from a raw Klipper command string.
    /// </summary>
    /// <param name="originalStatement">The full Klipper command string</param>
    public BedMeshCalibrateCommand(string originalStatement) : base(originalStatement)
    {
    }

    /// <inheritdoc />
    public override string ToHumanReadableString()
    {
        var parts = new List<string> { "Calibrate Bed Mesh" };

        if (Adaptive == 1)
        {
            parts.Add("(adaptive)");
        }
        else if (Adaptive == 0)
        {
            parts.Add("(full bed)");
        }

        if (AdaptiveMargin.HasValue)
            parts.Add($"margin={AdaptiveMargin}mm");

        if (!string.IsNullOrWhiteSpace(Profile))
            parts.Add($"as '{Profile}'");

        return $"(klipper) {string.Join(" ", parts)}";
    }
}
