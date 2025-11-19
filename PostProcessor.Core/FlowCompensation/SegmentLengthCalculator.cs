// Based on Small Area Flow Compensation by Alexander T. Moss
// Original project: https://github.com/Alexander-T-Moss/Small-Area-Flow-Comp
// Adapted for PostProcessor GCode post-processing pipeline

using System;

namespace PostProcessor.Core.FlowCompensation;

/// <summary>
/// Calculates 3D distance between two points, respecting coordinate modes.
/// </summary>
public static class SegmentLengthCalculator
{
    /// <summary>
    /// Calculate Euclidean distance from start to end point.
    /// </summary>
    public static decimal Calculate3DDistance(
        decimal startX, decimal startY, decimal startZ,
        decimal endX, decimal endY, decimal endZ)
    {
        var dx = endX - startX;
        var dy = endY - startY;
        var dz = endZ - startZ;
        return (decimal)Math.Sqrt((double)(dx*dx + dy*dy + dz*dz));
    }

    /// <summary>
    /// Calculate distance considering nullable endpoints and absolute/relative mode.
    /// </summary>
    public static decimal CalculateSegmentLength(
        decimal currentX, decimal currentY, decimal currentZ,
        decimal? moveX, decimal? moveY, decimal? moveZ,
        bool isAbsoluteMode)
    {
        var endX = CalculateEndPosition(currentX, moveX, isAbsoluteMode);
        var endY = CalculateEndPosition(currentY, moveY, isAbsoluteMode);
        var endZ = CalculateEndPosition(currentZ, moveZ, isAbsoluteMode);

        return Calculate3DDistance(currentX, currentY, currentZ, endX, endY, endZ);
    }

    private static decimal CalculateEndPosition(
        decimal current, decimal? move, bool isAbsoluteMode)
    {
        if (!move.HasValue) return current;
        return isAbsoluteMode ? move.Value : current + move.Value;
    }
}
