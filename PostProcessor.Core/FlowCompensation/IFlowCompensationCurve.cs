// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

namespace PostProcessor.Core.FlowCompensation;

/// <summary>
/// Interface for flow compensation calculation strategies.
/// </summary>
public interface IFlowCompensationCurve
{
    /// <summary>
    /// Calculate the compensation factor for a given segment length.
    /// </summary>
    /// <param name="segmentLength">3D distance of the move segment in mm.</param>
    /// <returns>Compensation factor (0.0 = full reduction, 1.0 = no compensation).</returns>
    decimal GetCompensationFactor(decimal segmentLength);
}
