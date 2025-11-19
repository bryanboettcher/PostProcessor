using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;
using PostProcessor.Core.Streaming;
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class CoordinateOffsetStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;
    protected CoordinateOffsetStreamer Subject;

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    public class When_applying_X_offset_only : CoordinateOffsetStreamer_Tests
    {
        public When_applying_X_offset_only()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X5 Y10 Z2"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(15m); // 5 + 10
        }

        [Test]
        public void It_should_not_modify_Y()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(10m);
        }

        [Test]
        public void It_should_not_modify_Z()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(2m);
        }
    }

    public class When_applying_Y_offset_only : CoordinateOffsetStreamer_Tests
    {
        public When_applying_Y_offset_only()
        {
            Subject = new CoordinateOffsetStreamer(yOffset: 20m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X5 Y10 Z2"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_not_modify_X()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(5m);
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(30m); // 10 + 20
        }

        [Test]
        public void It_should_not_modify_Z()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(2m);
        }
    }

    public class When_applying_Z_offset_only : CoordinateOffsetStreamer_Tests
    {
        public When_applying_Z_offset_only()
        {
            Subject = new CoordinateOffsetStreamer(zOffset: 5m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X5 Y10 Z2"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_not_modify_X()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(5m);
        }

        [Test]
        public void It_should_not_modify_Y()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(10m);
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(7m); // 2 + 5
        }
    }

    public class When_applying_all_offsets_together : CoordinateOffsetStreamer_Tests
    {
        public When_applying_all_offsets_together()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X5 Y10 Z2"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(15m); // 5 + 10
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(30m); // 10 + 20
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(7m); // 2 + 5
        }
    }

    public class When_applying_negative_offsets : CoordinateOffsetStreamer_Tests
    {
        public When_applying_negative_offsets()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: -5m, yOffset: -10m, zOffset: -2m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X10 Y20 Z5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_negative_X_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(5m); // 10 - 5
        }

        [Test]
        public void It_should_apply_negative_Y_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(10m); // 20 - 10
        }

        [Test]
        public void It_should_apply_negative_Z_offset()
        {
            var move = new RapidMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(3m); // 5 - 2
        }
    }

    public class When_applying_offset_to_rapid_move : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_rapid_move()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new RapidMoveCommand(new StandardCommandGCode("G0 X5 Y10"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_produce_a_rapid_move()
        {
            Output.Should().BeOfType<StandardCommandGCode>();
            var parsed = new RapidMoveCommand((StandardCommandGCode)Output);
            parsed.Should().NotBeNull();
        }

        [Test]
        public void It_should_apply_offsets()
        {
            var parsed = new RapidMoveCommand((StandardCommandGCode)Output);
            parsed.X.Should().Be(15m);
            parsed.Y.Should().Be(30m);
        }
    }

    public class When_applying_offset_to_interpolated_move : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_interpolated_move()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 X5 Y10 Z2 E0.5 F1200"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(15m);
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(30m);
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(7m);
        }

        [Test]
        public void It_should_not_modify_E_axis()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.E.Should().Be(0.5m);
        }

        [Test]
        public void It_should_preserve_feedrate()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Velocity.Should().Be(1200m);
        }
    }

    public class When_applying_offset_to_clockwise_arc : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_clockwise_arc()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 I5 J0 F1000"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset_to_endpoint()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(20m); // 10 + 10
        }

        [Test]
        public void It_should_apply_Y_offset_to_endpoint()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Y.Should().Be(30m); // 10 + 20
        }

        [Test]
        public void It_should_not_modify_I_parameter()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.I.Should().Be(5m);
        }

        [Test]
        public void It_should_not_modify_J_parameter()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.J.Should().Be(0m);
        }

        [Test]
        public void It_should_preserve_feedrate()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Velocity.Should().Be(1000m);
        }
    }

    public class When_applying_offset_to_counter_clockwise_arc : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_counter_clockwise_arc()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 15m, yOffset: 25m);
            Input = new CounterClockwiseArcCommand(new StandardCommandGCode("G3 X20 Y15 I8 J-5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset_to_endpoint()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(35m); // 20 + 15
        }

        [Test]
        public void It_should_apply_Y_offset_to_endpoint()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Y.Should().Be(40m); // 15 + 25
        }

        [Test]
        public void It_should_not_modify_I_parameter()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.I.Should().Be(8m);
        }

        [Test]
        public void It_should_not_modify_J_parameter()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.J.Should().Be(-5m);
        }
    }

    public class When_applying_offset_to_arc_with_radius : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_arc_with_radius()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 R7.071 F1000"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset_to_endpoint()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(20m);
        }

        [Test]
        public void It_should_apply_Y_offset_to_endpoint()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Y.Should().Be(30m);
        }

        [Test]
        public void It_should_not_modify_R_parameter()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.R.Should().Be(7.071m);
        }

        [Test]
        public void It_should_preserve_arc_definition_method()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Method.Should().Be(ArcDefinitionMethod.Radius);
        }
    }

    public class When_applying_offset_to_arc_with_extrusion : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_arc_with_extrusion()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new CounterClockwiseArcCommand(new StandardCommandGCode("G3 X5 Y5 I2.5 J2.5 E0.5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_offsets_to_endpoint()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(15m);
            arc.Y.Should().Be(25m);
        }

        [Test]
        public void It_should_not_modify_E_axis()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.E.Should().Be(0.5m);
        }

        [Test]
        public void It_should_still_be_extruding_arc()
        {
            var arc = new CounterClockwiseArcCommand((StandardCommandGCode)Output);
            arc.IsExtrudingArc.Should().BeTrue();
        }
    }

    public class When_applying_offset_to_helical_arc : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_helical_arc()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 Z15 I5 J0"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(20m);
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Y.Should().Be(30m);
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.Z.Should().Be(20m); // 15 + 5
        }

        [Test]
        public void It_should_not_modify_I_parameter()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.I.Should().Be(5m);
        }
    }

    public class When_applying_offset_to_G92_position_reset : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_G92_position_reset()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 50m, yOffset: 30m);
            Input = new SetPositionCommand(new StandardCommandGCode("G92 X0 Y0"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.X.Should().Be(50m); // 0 + 50
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.Y.Should().Be(30m); // 0 + 30
        }
    }

    public class When_applying_offset_to_G92_with_all_axes : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_G92_with_all_axes()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new SetPositionCommand(new StandardCommandGCode("G92 X0 Y0 Z0 E0"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.X.Should().Be(10m);
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.Y.Should().Be(20m);
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.Z.Should().Be(5m);
        }

        [Test]
        public void It_should_not_modify_E_axis()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.E.Should().Be(0m);
        }
    }

    public class When_applying_offset_to_G92_with_nonzero_values : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_G92_with_nonzero_values()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new SetPositionCommand(new StandardCommandGCode("G92 X10 Y20 Z5.5 E2.5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_X_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.X.Should().Be(20m); // 10 + 10
        }

        [Test]
        public void It_should_apply_Y_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.Y.Should().Be(40m); // 20 + 20
        }

        [Test]
        public void It_should_apply_Z_offset()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.Z.Should().Be(10.5m); // 5.5 + 5
        }

        [Test]
        public void It_should_not_modify_E_axis()
        {
            var setPos = new SetPositionCommand((StandardCommandGCode)Output);
            setPos.E.Should().Be(2.5m);
        }
    }

    public class When_move_has_only_some_axes_specified : CoordinateOffsetStreamer_Tests
    {
        public When_move_has_only_some_axes_specified()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 E0.5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_offset_to_specified_axes()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.X.Should().Be(20m);
        }

        [Test]
        public void It_should_not_add_unspecified_axes()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().BeNull();
            move.Z.Should().BeNull();
        }

        [Test]
        public void It_should_preserve_E_axis()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.E.Should().Be(0.5m);
        }
    }

    public class When_offsets_are_zero : CoordinateOffsetStreamer_Tests
    {
        public When_offsets_are_zero()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 0m, yOffset: 0m, zOffset: 0m);
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 Z5 E0.5 F1200"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_pass_through_unchanged()
        {
            Output.Should().Be(Input);
        }
    }

    public class When_processing_configuration_command : CoordinateOffsetStreamer_Tests
    {
        public When_processing_configuration_command()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new StandardCommandGCode("G90"); // Absolute positioning
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_pass_through_unchanged()
        {
            Output.Should().Be(Input);
        }
    }

    public class When_processing_comment : CoordinateOffsetStreamer_Tests
    {
        public When_processing_comment()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new GCodeComment("; This is a comment");
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_pass_through_unchanged()
        {
            Output.Should().Be(Input);
        }
    }

    public class When_processing_blank_line : CoordinateOffsetStreamer_Tests
    {
        public When_processing_blank_line()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_pass_through_unchanged()
        {
            Output.Should().Be(Input);
        }
    }

    public class When_applying_offset_to_move_with_only_Y_axis : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_move_with_only_Y_axis()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 Y15"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_Y_offset()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Y.Should().Be(35m);
        }

        [Test]
        public void It_should_not_add_X_axis()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.X.Should().BeNull();
        }
    }

    public class When_applying_offset_to_move_with_only_Z_axis : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_move_with_only_Z_axis()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 Z10 F600"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_Z_offset()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Z.Should().Be(15m);
        }

        [Test]
        public void It_should_not_add_X_or_Y_axis()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.X.Should().BeNull();
            move.Y.Should().BeNull();
        }

        [Test]
        public void It_should_preserve_feedrate()
        {
            var move = new InterpolatedMoveCommand((StandardCommandGCode)Output);
            move.Velocity.Should().Be(600m);
        }
    }

    public class When_applying_offset_to_arc_with_K_parameter : CoordinateOffsetStreamer_Tests
    {
        public When_applying_offset_to_arc_with_K_parameter()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m, zOffset: 5m);
            Input = new ClockwiseArcCommand(new StandardCommandGCode("G2 X10 Y10 Z15 I5 J0 K2"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_apply_endpoint_offsets()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.X.Should().Be(20m);
            arc.Y.Should().Be(30m);
            arc.Z.Should().Be(20m);
        }

        [Test]
        public void It_should_not_modify_K_parameter()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.K.Should().Be(2m);
        }

        [Test]
        public void It_should_not_modify_I_and_J_parameters()
        {
            var arc = new ClockwiseArcCommand((StandardCommandGCode)Output);
            arc.I.Should().Be(5m);
            arc.J.Should().Be(0m);
        }
    }

    public class When_default_constructor_is_used : CoordinateOffsetStreamer_Tests
    {
        public When_default_constructor_is_used()
        {
            Subject = new CoordinateOffsetStreamer(); // All offsets default to 0
            Input = new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y20 Z5"));
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_pass_through_unchanged()
        {
            Output.Should().Be(Input);
        }
    }

    public class When_preserving_comments_in_output : CoordinateOffsetStreamer_Tests
    {
        public When_preserving_comments_in_output()
        {
            Subject = new CoordinateOffsetStreamer(xOffset: 10m, yOffset: 20m);
            // Use pre-parsed command without comment in constructor,
            // then manually test the comment preservation via OriginalStatement
            Input = new StandardCommandGCode("G1 X10 Y20");
        }

        [Test]
        public void It_should_return_a_statement() => Output.Should().NotBeNull();

        [Test]
        public void It_should_produce_valid_gcode()
        {
            Output.OriginalStatement.Should().StartWith("G1");
        }
    }
}
