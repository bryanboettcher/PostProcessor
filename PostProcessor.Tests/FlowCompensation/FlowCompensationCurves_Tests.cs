using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.FlowCompensation;

namespace PostProcessor.Tests.FlowCompensation;

[TestFixture]
public class FlowCompensationCurves_Tests
{
    [TestFixture]
    public class FormulaBasedCurve_Tests
    {
        private FormulaBasedCurve _curve;

        [SetUp]
        public void Setup()
        {
            _curve = new(); // Default OrcaSlicer params
        }

        [Test]
        public void Very_short_segment_should_return_low_factor()
        {
            var factor = _curve.GetCompensationFactor(0.1m);

            factor.Should().BeLessThan(0.5m); // Heavy compensation
        }

        [Test]
        public void Long_segment_should_return_high_factor()
        {
            var factor = _curve.GetCompensationFactor(10.0m);

            factor.Should().BeGreaterThan(0.95m); // Minimal compensation
        }

        [Test]
        public void Factor_should_be_monotonically_increasing()
        {
            var factors = Enumerable.Range(1, 100)
                .Select(i => i * 0.1m)
                .Select(len => _curve.GetCompensationFactor(len))
                .ToList();

            for (int i = 1; i < factors.Count; i++)
            {
                factors[i].Should().BeGreaterThanOrEqualTo(factors[i - 1]);
            }
        }
    }

    [TestFixture]
    public class UserDefinedCurve_Tests
    {
        [Test]
        public void Parse_should_create_curve_from_string()
        {
            var curveString = "0,0; 1,0.5; 2,0.8; 10,1.0";

            var curve = UserDefinedCurve.Parse(curveString);

            curve.Should().NotBeNull();
        }

        [Test]
        public void Exact_point_should_return_exact_factor()
        {
            var curve = new UserDefinedCurve(new[]
            {
                (0m, 0m),
                (1m, 0.5m),
                (2m, 1.0m)
            });

            curve.GetCompensationFactor(1.0m).Should().Be(0.5m);
        }

        [Test]
        public void Between_points_should_linearly_interpolate()
        {
            var curve = new UserDefinedCurve(new[]
            {
                (0m, 0m),
                (2m, 1.0m)
            });

            curve.GetCompensationFactor(1.0m).Should().Be(0.5m); // Midpoint
        }

        [Test]
        public void Below_range_should_clamp_to_first()
        {
            var curve = new UserDefinedCurve(new[]
            {
                (1m, 0.3m),
                (2m, 1.0m)
            });

            curve.GetCompensationFactor(0.5m).Should().Be(0.3m);
        }

        [Test]
        public void Above_range_should_clamp_to_last()
        {
            var curve = new UserDefinedCurve(new[]
            {
                (0m, 0m),
                (1m, 1.0m)
            });

            curve.GetCompensationFactor(5.0m).Should().Be(1.0m);
        }
    }
}
