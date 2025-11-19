using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.FlowCompensation;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class SmallAreaFlowCompStreamer_Tests
{
    [TestFixture]
    public class When_processing_short_extrusion_move
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var config = FlowCompensationConfig.Default();
            config.Strength = 1.0m; // Full strength
            config.ApplyToFirstLayer = true; // Allow compensation on first layer for testing

            var streamer = new SmallAreaFlowCompStreamer(config);

            var input = new[]
            {
                new InterpolatedMoveCommand(
                    new("G1 X0.5 Y0 E1.0 F1200"))
            };

            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_interpolated_move()
        {
            _output[0].Should().BeOfType<InterpolatedMoveCommand>();
        }

        [Test]
        public void It_should_reduce_extrusion_value()
        {
            var move = _output[0] as InterpolatedMoveCommand;
            move!.E.Should().BeLessThan(1.0m); // Compensated
        }
    }

    [TestFixture]
    public class When_processing_long_extrusion_move
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var config = FlowCompensationConfig.Default();
            var streamer = new SmallAreaFlowCompStreamer(config);

            var input = new[]
            {
                new InterpolatedMoveCommand(
                    new("G1 X15 Y0 E5.0 F1200"))
            };

            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_not_modify_extrusion()
        {
            var move = _output[0] as InterpolatedMoveCommand;
            move!.E.Should().Be(5.0m); // Unchanged (beyond MaxLength)
        }
    }

    [TestFixture]
    public class When_processing_non_extrusion_move
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var config = FlowCompensationConfig.Default();
            var streamer = new SmallAreaFlowCompStreamer(config);

            var input = new[]
            {
                new InterpolatedMoveCommand(
                    new("G1 X5 Y5 F1200")) // No E
            };

            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            var move = _output[0] as InterpolatedMoveCommand;
            move!.E.Should().BeNull();
        }
    }
}
