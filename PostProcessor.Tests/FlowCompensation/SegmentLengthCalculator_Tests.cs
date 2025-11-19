using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.FlowCompensation;

namespace PostProcessor.Tests.FlowCompensation;

[TestFixture]
public class SegmentLengthCalculator_Tests
{
    public class When_calculating_3D_distance : SegmentLengthCalculator_Tests
    {
        [Test]
        public void It_should_calculate_horizontal_distance()
        {
            var length = SegmentLengthCalculator.Calculate3DDistance(
                0, 0, 0, 5, 0, 0);

            length.Should().Be(5.0m);
        }

        [Test]
        public void It_should_calculate_3_4_5_triangle()
        {
            var length = SegmentLengthCalculator.Calculate3DDistance(
                0, 0, 0, 3, 4, 0);

            length.Should().Be(5.0m);
        }

        [Test]
        public void It_should_calculate_3D_diagonal()
        {
            var length = SegmentLengthCalculator.Calculate3DDistance(
                0, 0, 0, 1, 1, 1);

            length.Should().BeApproximately(1.732m, 0.001m); // sqrt(3)
        }
    }

    public class When_calculating_segment_length_absolute_mode : SegmentLengthCalculator_Tests
    {
        [Test]
        public void It_should_calculate_from_current_to_absolute_position()
        {
            var length = SegmentLengthCalculator.CalculateSegmentLength(
                currentX: 10, currentY: 10, currentZ: 0,
                moveX: 13, moveY: 14, moveZ: 0,
                isAbsoluteMode: true);

            length.Should().Be(5.0m); // 3-4-5 triangle
        }

        [Test]
        public void It_should_handle_null_coordinates()
        {
            var length = SegmentLengthCalculator.CalculateSegmentLength(
                currentX: 0, currentY: 0, currentZ: 0,
                moveX: 5, moveY: null, moveZ: null,
                isAbsoluteMode: true);

            length.Should().Be(5.0m); // Only X moves
        }
    }

    public class When_calculating_segment_length_relative_mode : SegmentLengthCalculator_Tests
    {
        [Test]
        public void It_should_calculate_relative_move()
        {
            var length = SegmentLengthCalculator.CalculateSegmentLength(
                currentX: 10, currentY: 10, currentZ: 0,
                moveX: 3, moveY: 4, moveZ: 0,
                isAbsoluteMode: false);

            length.Should().Be(5.0m); // Relative +3, +4
        }
    }
}
