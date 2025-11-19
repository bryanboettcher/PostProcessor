namespace PostProcessor.Core.GCodes.Motion;

/// <summary>
/// Defines the method used to specify arc geometry in G2/G3 commands.
/// </summary>
public enum ArcDefinitionMethod
{
    /// <summary>
    /// No arc definition provided (invalid arc).
    /// </summary>
    None,

    /// <summary>
    /// Arc defined by center offset using I, J, K parameters.
    /// Center point = Start point + (I, J, K).
    /// This is the most common method.
    /// </summary>
    CenterOffset,

    /// <summary>
    /// Arc defined by radius using R parameter.
    /// Positive R selects minor arc (&lt;180°), negative R selects major arc (&gt;180°).
    /// </summary>
    Radius
}
