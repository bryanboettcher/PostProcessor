// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

using System;
using System.Collections.Generic;
using System.Linq;

namespace PostProcessor.Core.FlowCompensation;

/// <summary>
/// User-defined compensation curve using linear interpolation between points.
/// Example: [(0, 0), (0.2, 0.25), (0.4, 0.45), ..., (10, 1.0)]
/// </summary>
public class UserDefinedCurve : IFlowCompensationCurve
{
    private readonly List<(decimal length, decimal factor)> _points;

    /// <summary>
    /// Creates a user-defined curve from a list of (length, factor) points.
    /// Points should be sorted by length in ascending order.
    /// </summary>
    public UserDefinedCurve(IEnumerable<(decimal length, decimal factor)> points)
    {
        _points = points.OrderBy(p => p.length).ToList();

        if (_points.Count < 2)
            throw new ArgumentException("Curve must have at least 2 points.");
    }

    /// <summary>
    /// Parse curve from string format: "0,0; 0.2,0.25; 0.4,0.45; ..."
    /// </summary>
    public static UserDefinedCurve Parse(string curveString)
    {
        var points = curveString
            .Split(';')
            .Select(pair => pair.Trim().Split(','))
            .Where(parts => parts.Length == 2)
            .Select(parts => (
                length: decimal.Parse(parts[0]),
                factor: decimal.Parse(parts[1])
            ));

        return new(points);
    }

    public decimal GetCompensationFactor(decimal segmentLength)
    {
        // Clamp to bounds
        if (segmentLength <= _points[0].length)
            return _points[0].factor;
        if (segmentLength >= _points[^1].length)
            return _points[^1].factor;

        // Find bounding points
        for (int i = 0; i < _points.Count - 1; i++)
        {
            if (segmentLength >= _points[i].length &&
                segmentLength <= _points[i + 1].length)
            {
                return LinearInterpolate(
                    _points[i].length, _points[i].factor,
                    _points[i + 1].length, _points[i + 1].factor,
                    segmentLength);
            }
        }

        return 1.0m; // Fallback
    }

    private static decimal LinearInterpolate(
        decimal x1, decimal y1, decimal x2, decimal y2, decimal x)
    {
        var t = (x - x1) / (x2 - x1);
        return y1 + t * (y2 - y1);
    }
}
