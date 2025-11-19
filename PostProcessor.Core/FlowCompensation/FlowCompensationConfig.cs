// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

namespace PostProcessor.Core.FlowCompensation;

/// <summary>
/// Configuration for Small Area Flow Compensation.
/// </summary>
public class FlowCompensationConfig
{
    /// <summary>
    /// Strength/intensity of the compensation effect (0.0 to 1.0).
    /// 0.0 = disabled, 1.0 = full compensation.
    /// </summary>
    public decimal Strength { get; set; } = 1.0m;

    /// <summary>
    /// The compensation curve to use.
    /// </summary>
    public IFlowCompensationCurve Curve { get; set; } = new FormulaBasedCurve();

    /// <summary>
    /// Minimum extrusion length to apply compensation (mm).
    /// Segments shorter than this always receive full compensation.
    /// </summary>
    public decimal MinLength { get; set; } = 0.0m;

    /// <summary>
    /// Maximum extrusion length to apply compensation (mm).
    /// Segments longer than this receive no compensation.
    /// Default 10mm (most effects happen &lt; 3mm).
    /// </summary>
    public decimal MaxLength { get; set; } = 10.0m;

    /// <summary>
    /// Whether to apply compensation to the first layer.
    /// Typically disabled to ensure bed adhesion.
    /// </summary>
    public bool ApplyToFirstLayer { get; set; } = false;

    /// <summary>
    /// Creates default configuration with OrcaSlicer-style formula.
    /// </summary>
    public static FlowCompensationConfig Default()
        => new();

    /// <summary>
    /// Creates configuration from user-defined curve string.
    /// </summary>
    public static FlowCompensationConfig FromCurve(string curveString)
        => new()
        {
            Curve = UserDefinedCurve.Parse(curveString)
        };
}
