using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class ExtrusionStreamer_Tests
{
    #region G10 Firmware Retract Tests

    [TestFixture]
    public class When_processing_G10_firmware_retract
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G10") };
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
        public void It_should_have_correct_command_number()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.CommandNumber.Should().Be(10);
        }

        [Test]
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.OriginalStatement.Should().Be("G10");
        }

        [Test]
        public void It_should_generate_human_readable_string()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.ToHumanReadableString().Should().Be("(extrusion) Firmware Retract");
        }
    }

    [TestFixture]
    public class When_processing_G10_with_comment
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G10 ; retract filament") };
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
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.OriginalStatement.Should().Be("G10 ; retract filament");
        }

        [Test]
        public void It_should_have_comment_in_parameters()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.Parameters.Should().HaveCount(2);
            cmd!.Parameters[1].Should().StartWith(";");
        }
    }

    [TestFixture]
    public class When_processing_lowercase_g10
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("g10") };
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
    }

    #endregion

    #region G11 Firmware Unretract Tests

    [TestFixture]
    public class When_processing_G11_firmware_unretract
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G11") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_firmware_unretract_command()
        {
            _output[0].Should().BeOfType<FirmwareUnretractCommand>();
        }

        [Test]
        public void It_should_have_correct_command_number()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.CommandNumber.Should().Be(11);
        }

        [Test]
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.OriginalStatement.Should().Be("G11");
        }

        [Test]
        public void It_should_generate_human_readable_string()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.ToHumanReadableString().Should().Be("(extrusion) Firmware Unretract");
        }
    }

    [TestFixture]
    public class When_processing_G11_with_comment
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G11 ; unretract filament") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_firmware_unretract_command()
        {
            _output[0].Should().BeOfType<FirmwareUnretractCommand>();
        }

        [Test]
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.OriginalStatement.Should().Be("G11 ; unretract filament");
        }

        [Test]
        public void It_should_have_comment_in_parameters()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.Parameters.Should().HaveCount(2);
            cmd!.Parameters[1].Should().StartWith(";");
        }
    }

    [TestFixture]
    public class When_processing_lowercase_g11
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("g11") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_firmware_unretract_command()
        {
            _output[0].Should().BeOfType<FirmwareUnretractCommand>();
        }
    }

    #endregion

    #region Multiple Commands in Sequence Tests

    [TestFixture]
    public class When_processing_multiple_G10_and_G11_commands
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new GenericGCodeStatement[]
            {
                new StandardCommandGCode("G10"),
                new StandardCommandGCode("G11"),
                new StandardCommandGCode("G10"),
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_three_commands()
        {
            _output.Should().HaveCount(3);
        }

        [Test]
        public void It_should_convert_first_to_firmware_retract()
        {
            _output[0].Should().BeOfType<FirmwareRetractCommand>();
        }

        [Test]
        public void It_should_convert_second_to_firmware_unretract()
        {
            _output[1].Should().BeOfType<FirmwareUnretractCommand>();
        }

        [Test]
        public void It_should_convert_third_to_firmware_retract()
        {
            _output[2].Should().BeOfType<FirmwareRetractCommand>();
        }
    }

    [TestFixture]
    public class When_processing_G10_followed_by_multiple_G11
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new GenericGCodeStatement[]
            {
                new StandardCommandGCode("G10"),
                new StandardCommandGCode("G11"),
                new StandardCommandGCode("G11"),
                new StandardCommandGCode("G10"),
                new StandardCommandGCode("G11"),
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_five_commands()
        {
            _output.Should().HaveCount(5);
        }

        [Test]
        public void It_should_alternate_retract_unretract_correctly()
        {
            _output[0].Should().BeOfType<FirmwareRetractCommand>();
            _output[1].Should().BeOfType<FirmwareUnretractCommand>();
            _output[2].Should().BeOfType<FirmwareUnretractCommand>();
            _output[3].Should().BeOfType<FirmwareRetractCommand>();
            _output[4].Should().BeOfType<FirmwareUnretractCommand>();
        }
    }

    #endregion

    #region Mixed Command Pass-Through Tests

    [TestFixture]
    public class When_processing_non_extrusion_command
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G1 X10 Y20") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_remain_standard_command_gcode()
        {
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }

        [Test]
        public void It_should_not_convert_to_specialized_command()
        {
            _output[0].Should().NotBeOfType<FirmwareRetractCommand>();
            _output[0].Should().NotBeOfType<FirmwareUnretractCommand>();
        }
    }

    [TestFixture]
    public class When_processing_G0_rapid_move
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G0 Z10") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    [TestFixture]
    public class When_processing_G28_homing
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G28") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    [TestFixture]
    public class When_processing_mixed_commands_with_extrusion
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new GenericGCodeStatement[]
            {
                new StandardCommandGCode("G0 Z10"),
                new StandardCommandGCode("G10"),
                new StandardCommandGCode("G1 X10 Y20"),
                new StandardCommandGCode("G11"),
                new StandardCommandGCode("G28"),
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_five_commands()
        {
            _output.Should().HaveCount(5);
        }

        [Test]
        public void It_should_convert_only_extrusion_commands()
        {
            _output[0].Should().BeOfType<StandardCommandGCode>();
            _output[1].Should().BeOfType<FirmwareRetractCommand>();
            _output[2].Should().BeOfType<StandardCommandGCode>();
            _output[3].Should().BeOfType<FirmwareUnretractCommand>();
            _output[4].Should().BeOfType<StandardCommandGCode>();
        }

        [Test]
        public void It_should_preserve_non_extrusion_commands()
        {
            var cmd1 = _output[0] as StandardCommandGCode;
            cmd1!.CommandNumber.Should().Be(0);

            var cmd3 = _output[2] as StandardCommandGCode;
            cmd3!.CommandNumber.Should().Be(1);

            var cmd5 = _output[4] as StandardCommandGCode;
            cmd5!.CommandNumber.Should().Be(28);
        }
    }

    #endregion

    #region Comment Preservation Tests

    [TestFixture]
    public class When_processing_G10_with_inline_comment_preserves_original
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G10; pull filament back") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareRetractCommand;
            cmd!.OriginalStatement.Should().Be("G10; pull filament back");
        }
    }

    [TestFixture]
    public class When_processing_G11_with_spaced_comment_preserves_original
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G11 ; push filament forward") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_preserve_original_statement()
        {
            var cmd = _output[0] as FirmwareUnretractCommand;
            cmd!.OriginalStatement.Should().Be("G11 ; push filament forward");
        }
    }

    #endregion

    #region Whitespace Handling Tests


    [TestFixture]
    public class When_processing_G11_with_tabs
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G11\t;comment") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_firmware_unretract_command()
        {
            _output[0].Should().BeOfType<FirmwareUnretractCommand>();
        }
    }

    #endregion

    #region Other Standard Commands Should Pass Through Tests

    [TestFixture]
    public class When_processing_G2_clockwise_arc
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G2 X10 Y10 I5 J5") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    [TestFixture]
    public class When_processing_G3_counterclockwise_arc
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G3 X10 Y10 I5 J5") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    [TestFixture]
    public class When_processing_G90_absolute_positioning
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G90") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
        }

    [TestFixture]
    public class When_processing_G91_relative_positioning
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new StandardCommandGCode("G91") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    #endregion

    #region Extended Commands (M codes) Should Pass Through Tests

    [TestFixture]
    public class When_processing_extended_command_gcode
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new ExtendedCommandGCode("M104 S200") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<ExtendedCommandGCode>();
        }
    }

    #endregion

    #region Comments Pass Through Tests

    [TestFixture]
    public class When_processing_gcode_comment
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new GCodeComment("; this is a comment") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<GCodeComment>();
        }
    }

    [TestFixture]
    public class When_processing_blank_line
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new[] { new GCodeBlankLine() };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            _output.Should().HaveCount(1);
            _output[0].Should().BeOfType<GCodeBlankLine>();
        }
    }

    #endregion

    #region Comprehensive Mixed Sequence Tests

    [TestFixture]
    public class When_processing_comprehensive_command_sequence
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new ExtrusionStreamer();
            var input = new GenericGCodeStatement[]
            {
                new GCodeComment("; Start print"),
                new StandardCommandGCode("G28"),
                new StandardCommandGCode("G90"),
                new GCodeBlankLine(),
                new StandardCommandGCode("G1 X10 Y20 F3000"),
                new StandardCommandGCode("G10"),
                new StandardCommandGCode("G1 X30 Y40"),
                new StandardCommandGCode("G11"),
                new StandardCommandGCode("G1 Z5"),
                new GCodeComment("; End print"),
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_all_commands()
        {
            _output.Should().HaveCount(10);
        }

        [Test]
        public void It_should_convert_G10_to_firmware_retract()
        {
            _output[5].Should().BeOfType<FirmwareRetractCommand>();
        }

        [Test]
        public void It_should_convert_G11_to_firmware_unretract()
        {
            _output[7].Should().BeOfType<FirmwareUnretractCommand>();
        }

        [Test]
        public void It_should_pass_through_comments()
        {
            _output[0].Should().BeOfType<GCodeComment>();
            _output[9].Should().BeOfType<GCodeComment>();
        }

        [Test]
        public void It_should_pass_through_other_commands()
        {
            _output[1].Should().BeOfType<StandardCommandGCode>();
            _output[2].Should().BeOfType<StandardCommandGCode>();
            _output[4].Should().BeOfType<StandardCommandGCode>();
            _output[6].Should().BeOfType<StandardCommandGCode>();
            _output[8].Should().BeOfType<StandardCommandGCode>();
        }
    }

    #endregion
}
