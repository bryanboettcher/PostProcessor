using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;
using PostProcessor.Core.GCodes.Motion;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class RetractConversionStreamer_Tests
{
    #region ToFirmware Mode Tests

    [TestFixture]
    public class ToFirmware_Mode_Tests
    {
        #region E-only moves in relative mode

        [TestFixture]
        public class When_converting_negative_E_only_move_in_relative_mode_to_firmware
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_one_command()
            {
                _output.Should().HaveCount(1);
            }

            [Test]
            public void It_should_be_firmware_retract_command()
            {
                _output[0].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void It_should_have_command_number_10()
            {
                var cmd = _output[0] as FirmwareRetractCommand;
                cmd!.CommandNumber.Should().Be(10);
            }

            [Test]
            public void It_should_generate_valid_G_code()
            {
                var cmd = _output[0] as FirmwareRetractCommand;
                cmd!.CommandNumber.Should().Be(10);
            }
        }

        [TestFixture]
        public class When_converting_positive_E_only_move_in_relative_mode_to_firmware
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")), // Retract first
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0"))   // Then unretract
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_two_commands()
            {
                _output.Should().HaveCount(2);
            }

            [Test]
            public void It_should_be_firmware_unretract_command()
            {
                _output[1].Should().BeOfType<FirmwareUnretractCommand>();
            }

            [Test]
            public void It_should_have_command_number_11()
            {
                var cmd = _output[1] as FirmwareUnretractCommand;
                cmd!.CommandNumber.Should().Be(11);
            }
        }

        [TestFixture]
        public class When_converting_small_negative_E_move_below_threshold_in_relative_mode
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware, retractionThreshold: 0.5m);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-0.2"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void It_should_preserve_original_statement()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.OriginalStatement.Should().Be("G1 E-0.2");
            }
        }

        #endregion

        #region E-only moves in absolute mode

        [TestFixture]
        public class When_converting_decreasing_E_move_in_absolute_mode_to_firmware
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")), // Switch to absolute
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // E at 10 (passes through, normal extrusion)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),  // E back to 5 (retract, -5 change)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0"))  // E back to 10 (unretract, +5 change)
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_four_commands()
            {
                _output.Should().HaveCount(4);
            }

            [Test]
            public void First_should_be_set_absolute_extruder()
            {
                _output[0].Should().BeOfType<SetAbsoluteExtruderCommand>();
            }

            [Test]
            public void Second_should_be_firmware_unretract()
            {
                // After retraction at E5, moving back to E10 is an unretraction (+5 change after being retracted)
                _output[3].Should().BeOfType<FirmwareUnretractCommand>();
            }

            [Test]
            public void Third_should_be_firmware_retract()
            {
                // E5 is -5 change from 10, below -0.5 threshold, converts to G10
                _output[2].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        [TestFixture]
        public class When_converting_increasing_E_move_in_absolute_mode_to_firmware
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new SetPositionCommand(new StandardCommandGCode("G92 E0")), // Reset to 0
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Extrude to 10 (passes through)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),  // Retract to 5 (converts to G10)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E15.0"))  // Unretract to 15 (converts to G11)
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_five_commands()
            {
                _output.Should().HaveCount(5);
            }

            [Test]
            public void Last_should_be_firmware_unretract()
            {
                _output[4].Should().BeOfType<FirmwareUnretractCommand>();
            }
        }

        #endregion

        #region Mode tracking tests

        [TestFixture]
        public class When_tracking_M82_absolute_extrusion_mode
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Extrude to 10 (passes through)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),  // Back to 5 (retract, -5 change)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0"))  // Back to 10 (unretract, +5 change)
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_M82_through()
            {
                _output[0].Should().BeOfType<SetAbsoluteExtruderCommand>();
            }

            [Test]
            public void It_should_handle_absolute_mode_correctly()
            {
                // First E movement (E10) passes through - it's normal extrusion, not unretraction
                _output[1].Should().BeOfType<InterpolatedMoveCommand>();
                // Second E movement (E5): -5 change from 10, converts to G10 (retract)
                _output[2].Should().BeOfType<FirmwareRetractCommand>();
                // Third E movement (E10): +5 change from 5, after retraction, converts to G11 (unretract)
                _output[3].Should().BeOfType<FirmwareUnretractCommand>();
            }
        }

        [TestFixture]
        public class When_tracking_M83_relative_extrusion_mode
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_M83_through()
            {
                _output[0].Should().BeOfType<SetRelativeExtruderCommand>();
            }

            [Test]
            public void It_should_handle_negative_E_as_retraction()
            {
                _output[1].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        [TestFixture]
        public class When_switching_from_M83_to_M82
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")), // Should convert
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")) // Should convert in absolute mode
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_five_commands()
            {
                _output.Should().HaveCount(5);
            }

            [Test]
            public void It_should_convert_relative_move()
            {
                _output[1].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void It_should_convert_absolute_move()
            {
                _output[4].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        #endregion

        #region Position reset tracking

        [TestFixture]
        public class When_tracking_G92_E_position_reset
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")),  // Extrude to 10 (passes through)
                    new SetPositionCommand(new StandardCommandGCode("G92 E5.0")),       // Reset position to 5
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")),  // Extrude to 10 (passes through, +5 normal extrusion)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),   // Retract to 5 (converts to G10, -5 change)
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0"))   // Unretract to 10 (converts to G11, +5 change after retract)
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_G92_through()
            {
                _output[2].Should().BeOfType<SetPositionCommand>();
            }

            [Test]
            public void It_should_track_new_E_position()
            {
                // After G92 E5.0, position tracking continues from new position
                // The last move should be converted to G11 (unretraction after the retraction)
                _output[5].Should().BeOfType<FirmwareUnretractCommand>();
            }
        }

        #endregion

        #region Moves with X/Y/Z should not convert

        [TestFixture]
        public class When_processing_move_with_E_and_X_parameter
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void It_should_preserve_original_statement()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.OriginalStatement.Should().Be("G1 X10.0 E-5.0");
            }
        }

        [TestFixture]
        public class When_processing_move_with_E_and_Y_parameter
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 Y10.0 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_processing_move_with_E_and_Z_parameter
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 Z0.2 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        #endregion

        #region Non-interpolated moves should not convert

        [TestFixture]
        public class When_processing_rapid_move
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new RapidMoveCommand(new StandardCommandGCode("G0 X10.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<RapidMoveCommand>();
            }
        }

        [TestFixture]
        public class When_processing_comment
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; This is a comment")
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<GCodeComment>();
            }
        }

        #endregion

        #region Custom threshold tests

        [TestFixture]
        public class When_using_custom_retractionThreshold
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.ToFirmware,
                    retractionThreshold: 2.0m); // Higher threshold
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-1.0")) // Below threshold
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_not_convert_movement_below_custom_threshold()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_movement_equals_retractionThreshold
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.ToFirmware,
                    retractionThreshold: 1.0m);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-1.0")) // Exactly at threshold
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_convert_movement_at_threshold()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        #endregion

        #region Multiple retractions in sequence

        [TestFixture]
        public class When_processing_multiple_retractions_in_sequence
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 Y10.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0 Y20.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_five_commands()
            {
                _output.Should().HaveCount(5);
            }

            [Test]
            public void First_should_be_firmware_retract()
            {
                _output[0].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void Second_should_pass_through()
            {
                _output[1].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void Third_should_be_firmware_retract()
            {
                _output[2].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void Fifth_should_be_firmware_retract()
            {
                _output[4].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        #endregion
    }

    #endregion

    #region FromFirmware Mode Tests

    [TestFixture]
    public class FromFirmware_Mode_Tests
    {
        #region G10/G11 conversion

        [TestFixture]
        public class When_converting_G10_firmware_retract_to_relative_move
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    retractionDistance: 5.0m,
                    retractionSpeed: 3000m);
                var input = new GenericGCodeStatement[]
                {
                    new FirmwareRetractCommand(new StandardCommandGCode("G10"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_one_command()
            {
                _output.Should().HaveCount(1);
            }

            [Test]
            public void It_should_be_interpolated_move_command()
            {
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void It_should_have_correct_E_value()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.E.Should().Be(-5.0m);
            }

            [Test]
            public void It_should_have_correct_feedrate()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.Velocity.Should().Be(3000m);
            }

            [Test]
            public void It_should_be_valid_interpolated_move()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.E.Should().Be(-5.0m);
            }
        }

        [TestFixture]
        public class When_converting_G11_firmware_unretract_to_relative_move
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    unretractionDistance: 5.0m,
                    unretractionSpeed: 3000m);
                var input = new GenericGCodeStatement[]
                {
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_one_command()
            {
                _output.Should().HaveCount(1);
            }

            [Test]
            public void It_should_be_interpolated_move_command()
            {
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void It_should_have_correct_E_value()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.E.Should().Be(5.0m);
            }

            [Test]
            public void It_should_have_correct_feedrate()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.Velocity.Should().Be(3000m);
            }
        }

        #endregion

        #region Custom distances and speeds

        [TestFixture]
        public class When_using_custom_retractionDistance
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    retractionDistance: 2.5m,
                    retractionSpeed: 2000m);
                var input = new GenericGCodeStatement[]
                {
                    new FirmwareRetractCommand(new StandardCommandGCode("G10"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_use_custom_distance()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.E.Should().Be(-2.5m);
            }

            [Test]
            public void It_should_use_custom_speed()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.Velocity.Should().Be(2000m);
            }
        }

        [TestFixture]
        public class When_using_custom_unretractionDistance
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    unretractionDistance: 6.0m,
                    unretractionSpeed: 4000m);
                var input = new GenericGCodeStatement[]
                {
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_use_custom_distance()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.E.Should().Be(6.0m);
            }

            [Test]
            public void It_should_use_custom_speed()
            {
                var cmd = _output[0] as InterpolatedMoveCommand;
                cmd!.Velocity.Should().Be(4000m);
            }
        }

        #endregion

        #region Non-firmware retractions should pass through

        [TestFixture]
        public class When_processing_interpolated_move_in_FromFirmware_mode
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.FromFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 Y10.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_processing_comment_in_FromFirmware_mode
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.FromFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Move to next layer")
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<GCodeComment>();
            }
        }

        #endregion

        #region Multiple G10/G11 in sequence

        [TestFixture]
        public class When_processing_multiple_G10_G11_in_sequence
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.FromFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new FirmwareRetractCommand(new StandardCommandGCode("G10")),
                    new GCodeBlankLine(),
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11")),
                    new GCodeBlankLine(),
                    new FirmwareRetractCommand(new StandardCommandGCode("G10"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_five_commands()
            {
                _output.Should().HaveCount(5);
            }

            [Test]
            public void First_should_be_interpolated_move()
            {
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void Second_should_be_blank_line()
            {
                _output[1].Should().BeOfType<GCodeBlankLine>();
            }

            [Test]
            public void Third_should_be_interpolated_move()
            {
                _output[2].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void Fifth_should_be_interpolated_move()
            {
                _output[4].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        #endregion
    }

    #endregion

    #region Edge Cases

    [TestFixture]
    public class Edge_Cases
    {
        [TestFixture]
        public class When_processing_zero_E_movement
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E0.0"))
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_pass_through_unchanged()
            {
                _output.Should().HaveCount(1);
                _output[0].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_processing_very_large_E_movement
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")),  // Retract first
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E20.5"))   // Then large unretract
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_convert_as_unretraction()
            {
                _output.Should().HaveCount(2);
                _output[1].Should().BeOfType<FirmwareUnretractCommand>();
            }
        }

        [TestFixture]
        public class When_processing_negative_absolute_E_position
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new SetPositionCommand(new StandardCommandGCode("G92 E-10.0")), // Negative position
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-15.0")) // Further negative
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_track_negative_positions_correctly()
            {
                _output.Should().HaveCount(3);
                // The last move should be detected as a retraction (5mm decrease)
                _output[2].Should().BeOfType<FirmwareRetractCommand>();
            }
        }
    }

    #endregion
}
