using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class AbsoluteToRelativeStreamer_Tests
{
    #region Mode Command Emission Tests

    [TestFixture]
    public class When_processing_first_command
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_three_commands()
        {
            _output.Should().HaveCount(3);
        }

        [Test]
        public void First_should_be_G91_set_relative_motion()
        {
            _output[0].Should().BeOfType<SetRelativeMotionCommand>();
        }

        [Test]
        public void Second_should_be_M83_set_relative_extruder()
        {
            _output[1].Should().BeOfType<SetRelativeExtruderCommand>();
        }

        [Test]
        public void Third_should_be_the_converted_move()
        {
            _output[2].Should().BeOfType<InterpolatedMoveCommand>();
        }
    }

    [TestFixture]
    public class When_processing_multiple_commands
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X15 Y25"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_only_emit_mode_commands_once()
        {
            // G91, M83, first move, second move = 4 total
            _output.Should().HaveCount(4);
            _output[0].Should().BeOfType<SetRelativeMotionCommand>();
            _output[1].Should().BeOfType<SetRelativeExtruderCommand>();
        }
    }

    #endregion

    #region Linear Move Conversion Tests

    [TestFixture]
    public class When_converting_absolute_interpolated_move_to_relative
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 Z0.2 E5"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_convert_to_relative_deltas_from_zero()
        {
            // Skip G91 and M83, get the actual move
            var move = _output[2] as InterpolatedMoveCommand;
            move.Should().NotBeNull();
            move!.X.Should().Be(10);  // Delta from 0 to 10
            move.Y.Should().Be(20);   // Delta from 0 to 20
            move.Z.Should().Be(0.2m); // Delta from 0 to 0.2
            move.E.Should().Be(5);    // Delta from 0 to 5
        }
    }

    [TestFixture]
    public class When_converting_consecutive_absolute_moves
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X15 Y25"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void First_move_should_have_correct_deltas()
        {
            var move = _output[2] as InterpolatedMoveCommand;
            move!.X.Should().Be(10);  // Delta from 0 to 10
            move.Y.Should().Be(20);   // Delta from 0 to 20
        }

        [Test]
        public void Second_move_should_calculate_delta_from_previous_position()
        {
            var move = _output[3] as InterpolatedMoveCommand;
            move!.X.Should().Be(5);   // Delta from 10 to 15
            move.Y.Should().Be(5);    // Delta from 20 to 25
        }
    }

    [TestFixture]
    public class When_converting_move_with_only_some_axes
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 Y30"))  // Only Y, no X
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void Second_move_should_only_have_Y_axis()
        {
            var move = _output[3] as InterpolatedMoveCommand;
            move!.X.Should().BeNull();  // No X in original, so no X in output
            move.Y.Should().Be(10);     // Delta from 20 to 30
        }
    }

    [TestFixture]
    public class When_converting_rapid_move_G0
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new RapidMoveCommand(new StandardCommandGCode("G0 X50 Y60 Z10"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_convert_rapid_move_to_relative()
        {
            var move = _output[2] as RapidMoveCommand;
            move.Should().NotBeNull();
            move!.X.Should().Be(50);
            move.Y.Should().Be(60);
            move.Z.Should().Be(10);
        }
    }

    #endregion

    #region E-Axis Tests

    [TestFixture]
    public class When_converting_E_axis_independently
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 E15")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5"))  // Negative delta (retraction)
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void First_E_move_should_be_delta_from_zero()
        {
            var move = _output[2] as InterpolatedMoveCommand;
            move!.E.Should().Be(10);
        }

        [Test]
        public void Second_E_move_should_be_positive_delta()
        {
            var move = _output[3] as InterpolatedMoveCommand;
            move!.E.Should().Be(5);  // Delta from 10 to 15
        }

        [Test]
        public void Third_E_move_should_be_negative_delta()
        {
            var move = _output[4] as InterpolatedMoveCommand;
            move!.E.Should().Be(-10);  // Delta from 15 to 5 (retraction)
        }
    }

    #endregion

    #region Feedrate Preservation Tests

    [TestFixture]
    public class When_converting_move_with_feedrate
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 F3000"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_preserve_feedrate()
        {
            var move = _output[2] as InterpolatedMoveCommand;
            move!.Velocity.Should().Be(3000);
        }
    }

    #endregion

    #region G92 Position Reset Tests

    [TestFixture]
    public class When_handling_G92_position_reset
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 E5")),
                new SetPositionCommand(new StandardCommandGCode("G92 E0")),  // Reset E to 0
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5"))  // Move E to 5
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_G92_through_unchanged()
        {
            _output[3].Should().BeOfType<SetPositionCommand>();
            var cmd = _output[3] as SetPositionCommand;
            cmd!.E.Should().Be(0);
        }

        [Test]
        public void It_should_update_position_tracking_after_G92()
        {
            // After G92 E0, the next E5 should be a delta of 5 from 0
            var move = _output[4] as InterpolatedMoveCommand;
            move!.E.Should().Be(5);
        }
    }

    [TestFixture]
    public class When_handling_G92_with_multiple_axes
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 Z0.5")),
                new SetPositionCommand(new StandardCommandGCode("G92 X5 Y10")),  // Reset X and Y
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X15 Y25 Z1.0"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_calculate_deltas_from_new_positions()
        {
            var move = _output[4] as InterpolatedMoveCommand;
            move!.X.Should().Be(10);  // Delta from 5 (new origin) to 15
            move!.Y.Should().Be(15);  // Delta from 10 (new origin) to 25
            move.Z.Should().Be(0.5m); // Delta from 0.5 to 1.0 (Z wasn't reset)
        }
    }

    #endregion

    #region Arc Command Tests

    [TestFixture]
    public class When_converting_clockwise_arc_with_center_offset
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 I5 J0 F1000"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_convert_endpoint_to_relative()
        {
            var arc = _output[2] as ClockwiseArcCommand;
            arc.Should().NotBeNull();
            arc!.X.Should().Be(10);  // Delta from 0 to 10
            arc.Y.Should().Be(10);   // Delta from 0 to 10
        }

        [Test]
        public void It_should_NOT_modify_I_J_parameters()
        {
            var arc = _output[2] as ClockwiseArcCommand;
            arc!.I.Should().Be(5);  // Unchanged - I/J are always relative
            arc.J.Should().Be(0);   // Unchanged
        }

        [Test]
        public void It_should_preserve_feedrate()
        {
            var arc = _output[2] as ClockwiseArcCommand;
            arc!.Velocity.Should().Be(1000);
        }
    }

    [TestFixture]
    public class When_converting_counterclockwise_arc_with_radius
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new CounterClockwiseArcCommand(new StandardCommandGCode("G3 X20 Y20 R10"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_convert_endpoint_to_relative()
        {
            var arc = _output[2] as CounterClockwiseArcCommand;
            arc!.X.Should().Be(20);  // Delta from 0 to 20
            arc.Y.Should().Be(20);   // Delta from 0 to 20
        }

        [Test]
        public void It_should_NOT_modify_R_parameter()
        {
            var arc = _output[2] as CounterClockwiseArcCommand;
            arc!.R.Should().Be(10);  // Unchanged - R is always absolute radius
        }
    }

    [TestFixture]
    public class When_converting_arc_with_extrusion
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5")),  // Start E at 5
                new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 I5 J0 E10"))  // E goes to 10
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_convert_E_to_relative_delta()
        {
            var arc = _output[3] as ClockwiseArcCommand;
            arc!.E.Should().Be(5);  // Delta from 5 to 10
        }
    }

    [TestFixture]
    public class When_converting_consecutive_arcs
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 I5 J0")),
                new CounterClockwiseArcCommand(new StandardCommandGCode("G3 X20 Y5 I5 J-5"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void Second_arc_should_calculate_delta_from_first_arc_endpoint()
        {
            var arc = _output[3] as CounterClockwiseArcCommand;
            arc!.X.Should().Be(10);  // Delta from 10 to 20
            arc.Y.Should().Be(-5);   // Delta from 10 to 5
        }
    }

    #endregion

    #region Zero Delta Tests

    [TestFixture]
    public class When_converting_move_to_same_position
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20"))  // Same position
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_zero_deltas()
        {
            var move = _output[3] as InterpolatedMoveCommand;
            move!.X.Should().Be(0);
            move.Y.Should().Be(0);
        }
    }

    #endregion

    #region Negative Delta Tests

    [TestFixture]
    public class When_converting_move_with_negative_deltas
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X100 Y100 Z10")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X50 Y60 Z5"))  // Moving backward
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_calculate_negative_deltas_correctly()
        {
            var move = _output[3] as InterpolatedMoveCommand;
            move!.X.Should().Be(-50);  // Delta from 100 to 50
            move.Y.Should().Be(-40);   // Delta from 100 to 60
            move.Z.Should().Be(-5);    // Delta from 10 to 5
        }
    }

    #endregion

    #region Pass-Through Tests

    [TestFixture]
    public class When_processing_comment
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new GCodeComment("; This is a comment")
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_emit_mode_commands_first()
        {
            _output[0].Should().BeOfType<SetRelativeMotionCommand>();
            _output[1].Should().BeOfType<SetRelativeExtruderCommand>();
        }

        [Test]
        public void It_should_pass_comment_through()
        {
            _output[2].Should().BeOfType<GCodeComment>();
        }
    }

    [TestFixture]
    public class When_processing_blank_line
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new GCodeBlankLine()
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_blank_line_through()
        {
            _output[2].Should().BeOfType<GCodeBlankLine>();
        }
    }

    #endregion

    #region Position Tracking Persistence Tests

    [TestFixture]
    public class When_tracking_position_across_multiple_command_types
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new RapidMoveCommand(new StandardCommandGCode("G0 X10 Y10")),
                new GCodeComment("; Move to layer"),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20 Y20 E5")),
                new GCodeBlankLine(),
                new ClockwiseArcCommand(new StandardCommandGCode("G2 X30 Y30 I5 J0 E10"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void Position_tracking_should_persist_across_comments_and_blank_lines()
        {
            // G91, M83, G0, comment, G1, blank, G2 = 7 items
            _output.Should().HaveCount(7);

            var firstMove = _output[2] as RapidMoveCommand;
            firstMove!.X.Should().Be(10);  // Delta from 0

            var secondMove = _output[4] as InterpolatedMoveCommand;
            secondMove!.X.Should().Be(10);  // Delta from 10 to 20
            secondMove.Y.Should().Be(10);
            secondMove.E.Should().Be(5);

            var arc = _output[6] as ClockwiseArcCommand;
            arc!.X.Should().Be(10);  // Delta from 20 to 30
            arc.Y.Should().Be(10);
            arc.E.Should().Be(5);  // Delta from 5 to 10
        }
    }

    #endregion

    #region Decimal Precision Tests

    [TestFixture]
    public class When_converting_moves_with_decimal_values
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new AbsoluteToRelativeStreamer();
            var input = new GenericGCodeStatement[]
            {
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.5 Y20.25")),
                new InterpolatedMoveCommand(new StandardCommandGCode("G1 X15.75 Y30.5"))
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_handle_decimal_precision_correctly()
        {
            var firstMove = _output[2] as InterpolatedMoveCommand;
            firstMove!.X.Should().Be(10.5m);
            firstMove.Y.Should().Be(20.25m);

            var secondMove = _output[3] as InterpolatedMoveCommand;
            secondMove!.X.Should().Be(5.25m);   // Delta: 15.75 - 10.5
            secondMove.Y.Should().Be(10.25m);  // Delta: 30.5 - 20.25
        }
    }

    #endregion
}
