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
public class RetractConversion_Integration_Tests
{
    #region ToFirmware Integration Tests

    [TestFixture]
    public class ToFirmware_Integration_Tests
    {
        [TestFixture]
        public class When_converting_simple_print_with_retractions_to_firmware
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.ToFirmware,
                    retractionDistance: 5.0m,
                    retractionSpeed: 3000m);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Start of print"),
                    new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 Y10.0 E5.0 F3000")), // Normal extrusion
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0 Y10.0 E10.0 F3000")), // More extrusion
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0 F3000")), // Retraction
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0 Y20.0 F6000")), // Move without extrusion
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0 F3000")), // Unretraction
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X30.0 Y20.0 E15.0 F3000")), // More extrusion
                    new GCodeComment("; End of print")
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_nine_commands()
            {
                _output.Should().HaveCount(9);
            }

            [Test]
            public void It_should_preserve_comments()
            {
                _output[0].Should().BeOfType<GCodeComment>();
                _output[8].Should().BeOfType<GCodeComment>();
            }

            [Test]
            public void It_should_convert_first_retraction_to_G10()
            {
                _output[4].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void It_should_convert_unretraction_to_G11()
            {
                _output[6].Should().BeOfType<FirmwareUnretractCommand>();
            }

            [Test]
            public void It_should_preserve_moves_with_XYZ_and_E()
            {
                _output[2].Should().BeOfType<InterpolatedMoveCommand>();
                _output[3].Should().BeOfType<InterpolatedMoveCommand>();
                _output[7].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_converting_print_with_multiple_retractions
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.ToFirmware,
                    retractionDistance: 5.0m);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Layer 1"),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X100 Y100")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),
                    new GCodeComment("; Layer 2"),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X200 Y200")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")),
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_eight_commands()
            {
                _output.Should().HaveCount(8);
            }

            [Test]
            public void It_should_convert_both_retractions()
            {
                _output[1].Should().BeOfType<FirmwareRetractCommand>();
                _output[5].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void It_should_convert_both_unretractions()
            {
                _output[3].Should().BeOfType<FirmwareUnretractCommand>();
                _output[7].Should().BeOfType<FirmwareUnretractCommand>();
            }
        }

        [TestFixture]
        public class When_converting_print_with_mode_changes
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Start with relative mode"),
                    new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Extrude
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")), // Retract
                    new GCodeComment("; Switch to absolute mode"),
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new SetPositionCommand(new StandardCommandGCode("G92 E0")), // Reset
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Extrude in absolute
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")), // Retract in absolute
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_nine_commands()
            {
                _output.Should().HaveCount(9);
            }

            [Test]
            public void It_should_convert_retraction_in_relative_mode()
            {
                _output[3].Should().BeOfType<FirmwareRetractCommand>();
            }

            [Test]
            public void It_should_pass_M82_through()
            {
                _output[5].Should().BeOfType<SetAbsoluteExtruderCommand>();
            }

            [Test]
            public void It_should_pass_G92_through()
            {
                _output[6].Should().BeOfType<SetPositionCommand>();
            }

            [Test]
            public void It_should_convert_retraction_in_absolute_mode()
            {
                _output[8].Should().BeOfType<FirmwareRetractCommand>();
            }
        }

        [TestFixture]
        public class When_converting_print_with_position_resets
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);

                var input = new GenericGCodeStatement[]
                {
                    new SetAbsoluteExtruderCommand(new ExtendedCommandGCode("M82")),
                    new SetPositionCommand(new StandardCommandGCode("G92 E0")), // Start at E0
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Move to E10
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E15.0")), // Move to E15
                    new SetPositionCommand(new StandardCommandGCode("G92 E0")), // Reset to E0
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E10.0")), // Move to E10
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")), // Move to E5 (retract)
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_seven_commands()
            {
                _output.Should().HaveCount(7);
            }

            [Test]
            public void First_extrusion_should_pass_through()
            {
                _output[2].Should().BeOfType<InterpolatedMoveCommand>();
            }

            [Test]
            public void Position_reset_should_pass_through()
            {
                _output[4].Should().BeOfType<SetPositionCommand>();
            }

            [Test]
            public void Last_retraction_should_convert()
            {
                _output[6].Should().BeOfType<FirmwareRetractCommand>();
            }
        }
    }

    #endregion

    #region FromFirmware Integration Tests

    [TestFixture]
    public class FromFirmware_Integration_Tests
    {
        [TestFixture]
        public class When_converting_print_with_firmware_retractions_to_relative
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    retractionDistance: 5.0m,
                    retractionSpeed: 3000m,
                    unretractionDistance: 5.0m,
                    unretractionSpeed: 3000m);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Start of print"),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 Y10.0 E5.0 F3000")), // Normal extrusion
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0 Y10.0 E10.0 F3000")), // More extrusion
                    new FirmwareRetractCommand(new StandardCommandGCode("G10")), // Firmware retract
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0 Y20.0 F6000")), // Move without extrusion
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11")), // Firmware unretract
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X30.0 Y20.0 E15.0 F3000")), // More extrusion
                    new GCodeComment("; End of print")
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_eight_commands()
            {
                _output.Should().HaveCount(8);
            }

            [Test]
            public void It_should_preserve_comments()
            {
                _output[0].Should().BeOfType<GCodeComment>();
                _output[7].Should().BeOfType<GCodeComment>();
            }

            [Test]
            public void It_should_convert_G10_to_G1_E_move()
            {
                _output[3].Should().BeOfType<InterpolatedMoveCommand>();
                var move = _output[3] as InterpolatedMoveCommand;
                move!.E.Should().Be(-5.0m);
                move.Velocity.Should().Be(3000m);
            }

            [Test]
            public void It_should_convert_G11_to_G1_E_move()
            {
                _output[5].Should().BeOfType<InterpolatedMoveCommand>();
                var move = _output[5] as InterpolatedMoveCommand;
                move!.E.Should().Be(5.0m);
                move.Velocity.Should().Be(3000m);
            }

            [Test]
            public void It_should_preserve_moves_with_XYZ_and_E()
            {
                _output[1].Should().BeOfType<InterpolatedMoveCommand>();
                _output[2].Should().BeOfType<InterpolatedMoveCommand>();
                _output[6].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }

        [TestFixture]
        public class When_converting_print_with_multiple_firmware_retractions
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(
                    RetractConversionMode.FromFirmware,
                    retractionDistance: 6.0m,
                    retractionSpeed: 2000m,
                    unretractionDistance: 6.0m,
                    unretractionSpeed: 2000m);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Layer 1"),
                    new FirmwareRetractCommand(new StandardCommandGCode("G10")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X100 Y100")),
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11")),
                    new GCodeComment("; Layer 2"),
                    new FirmwareRetractCommand(new StandardCommandGCode("G10")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X200 Y200")),
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11")),
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_eight_commands()
            {
                _output.Should().HaveCount(8);
            }

            [Test]
            public void First_retraction_should_use_custom_distance()
            {
                var move = _output[1] as InterpolatedMoveCommand;
                move!.E.Should().Be(-6.0m);
                move.Velocity.Should().Be(2000m);
            }

            [Test]
            public void Second_retraction_should_use_custom_distance()
            {
                var move = _output[5] as InterpolatedMoveCommand;
                move!.E.Should().Be(-6.0m);
                move.Velocity.Should().Be(2000m);
            }

            [Test]
            public void First_unretraction_should_use_custom_distance()
            {
                var move = _output[3] as InterpolatedMoveCommand;
                move!.E.Should().Be(6.0m);
                move.Velocity.Should().Be(2000m);
            }

            [Test]
            public void Second_unretraction_should_use_custom_distance()
            {
                var move = _output[7] as InterpolatedMoveCommand;
                move!.E.Should().Be(6.0m);
                move.Velocity.Should().Be(2000m);
            }
        }

        [TestFixture]
        public class When_converting_complex_print_with_blank_lines_and_comments
        {
            private List<GenericGCodeStatement> _output;

            [SetUp]
            public void Setup()
            {
                var streamer = new RetractConversionStreamer(RetractConversionMode.FromFirmware);

                var input = new GenericGCodeStatement[]
                {
                    new GCodeComment("; Generated by Slicer"),
                    new GCodeBlankLine(),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10 Y10 F3000")),
                    new FirmwareRetractCommand(new StandardCommandGCode("G10 ; retract")),
                    new GCodeBlankLine(),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 Z0.2 F1000")),
                    new FirmwareUnretractCommand(new StandardCommandGCode("G11 ; unretract")),
                    new GCodeBlankLine(),
                    new GCodeComment("; Print continues")
                };
                _output = streamer.Process(input).ToList();
            }

            [Test]
            public void It_should_output_nine_commands()
            {
                _output.Should().HaveCount(9);
            }

            [Test]
            public void It_should_preserve_all_comments()
            {
                _output[0].Should().BeOfType<GCodeComment>();
                _output[8].Should().BeOfType<GCodeComment>();
            }

            [Test]
            public void It_should_preserve_all_blank_lines()
            {
                _output[1].Should().BeOfType<GCodeBlankLine>();
                _output[4].Should().BeOfType<GCodeBlankLine>();
                _output[7].Should().BeOfType<GCodeBlankLine>();
            }

            [Test]
            public void It_should_convert_firmware_retractions()
            {
                _output[3].Should().BeOfType<InterpolatedMoveCommand>();
                _output[6].Should().BeOfType<InterpolatedMoveCommand>();
            }
        }
    }

    #endregion

    #region Bidirectional Conversion Tests

    [TestFixture]
    public class Bidirectional_Conversion_Tests
    {
        [TestFixture]
        public class When_converting_to_firmware_then_back_from_firmware
        {
            private List<GenericGCodeStatement> _original;
            private List<GenericGCodeStatement> _toFirmware;
            private List<GenericGCodeStatement> _fromFirmware;

            [SetUp]
            public void Setup()
            {
                _original = new GenericGCodeStatement[]
                {
                    new SetRelativeExtruderCommand(new ExtendedCommandGCode("M83")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X10.0 E5.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E-5.0")), // Retract
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 X20.0")),
                    new InterpolatedMoveCommand(new StandardCommandGCode("G1 E5.0")) // Unretract
                }.ToList();

                var toFirmwareStreamer = new RetractConversionStreamer(RetractConversionMode.ToFirmware);
                _toFirmware = toFirmwareStreamer.Process(_original).ToList();

                var fromFirmwareStreamer = new RetractConversionStreamer(RetractConversionMode.FromFirmware);
                _fromFirmware = fromFirmwareStreamer.Process(_toFirmware).ToList();
            }

            [Test]
            public void Original_should_have_five_commands()
            {
                _original.Should().HaveCount(5);
            }

            [Test]
            public void ToFirmware_should_have_five_commands()
            {
                _toFirmware.Should().HaveCount(5);
            }

            [Test]
            public void FromFirmware_should_have_five_commands()
            {
                _fromFirmware.Should().HaveCount(5);
            }

            [Test]
            public void ToFirmware_should_convert_retraction_and_unretraction()
            {
                _toFirmware[2].Should().BeOfType<FirmwareRetractCommand>();
                _toFirmware[4].Should().BeOfType<FirmwareUnretractCommand>();
            }

            [Test]
            public void FromFirmware_should_convert_back_to_E_moves()
            {
                _fromFirmware[2].Should().BeOfType<InterpolatedMoveCommand>();
                var retract = _fromFirmware[2] as InterpolatedMoveCommand;
                retract!.E.Should().Be(-5.0m);

                _fromFirmware[4].Should().BeOfType<InterpolatedMoveCommand>();
                var unretract = _fromFirmware[4] as InterpolatedMoveCommand;
                unretract!.E.Should().Be(5.0m);
            }
        }
    }

    #endregion
}
