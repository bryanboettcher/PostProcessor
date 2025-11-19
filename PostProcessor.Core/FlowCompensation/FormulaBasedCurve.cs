// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

using System;

namespace PostProcessor.Core.FlowCompensation;

/// <summary>
/// OrcaSlicer-style formula-based flow compensation.
/// Formula: compensation = 1 - (1 / sqrt(1 + (length / scale)^power))
/// </summary>
public class FormulaBasedCurve : IFlowCompensationCurve
{
    private readonly decimal _scale;
    private readonly decimal _power;

    /// <summary>
    /// Creates a formula-based curve with OrcaSlicer defaults.
    /// </summary>
    /// <param name="scale">Scale factor (default 0.1mm from OrcaSlicer).</param>
    /// <param name="power">Power exponent (default 2.5 from OrcaSlicer).</param>
    public FormulaBasedCurve(decimal scale = 0.1m, decimal power = 2.5m)
    {
        _scale = scale;
        _power = power;
    }

    public decimal GetCompensationFactor(decimal segmentLength)
    {
        // Formula: 1 - (1 / sqrt(1 + (length / scale)^power))
        var normalized = (double)(segmentLength / _scale);
        var powered = Math.Pow(normalized, (double)_power);
        var compensationReduction = 1.0 - (1.0 / Math.Sqrt(1.0 + powered));

        // Returns value between 0.0 (very short segments) and 1.0 (long segments)
        return (decimal)compensationReduction;
    }
}
