using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.MotorControl;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class MotorControlStreamer_Tests
{
    #region M17 - Enable Motors Tests

    [TestFixture]
    public class When_processing_M17_enable_all
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M17") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_enable_motors_command()
        {
            _output[0].Should().BeOfType<EnableMotorsCommand>();
        }

        [Test]
        public void It_should_have_enable_all_true()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.EnableAll.Should().BeTrue();
        }

        [Test]
        public void It_should_not_enable_any_individual_axis()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.X.Should().BeFalse();
            cmd!.Y.Should().BeFalse();
            cmd!.Z.Should().BeFalse();
            cmd!.E.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M17_enable_X_only
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M17 X") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_enable_motors_command()
        {
            _output[0].Should().BeOfType<EnableMotorsCommand>();
        }

        [Test]
        public void It_should_enable_X()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.X.Should().BeTrue();
        }

        [Test]
        public void It_should_not_enable_Y_Z_E()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.Y.Should().BeFalse();
            cmd!.Z.Should().BeFalse();
            cmd!.E.Should().BeFalse();
        }

        [Test]
        public void It_should_not_have_enable_all()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.EnableAll.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M17_enable_X_Y_Z
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M17XY") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_enable_motors_command()
        {
            _output[0].Should().BeOfType<EnableMotorsCommand>();
        }

        [Test]
        public void It_should_enable_X_Y()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.X.Should().BeTrue();
            cmd!.Y.Should().BeTrue();
        }

        [Test]
        public void It_should_not_enable_Z()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.Z.Should().BeFalse();
        }

        [Test]
        public void It_should_not_enable_E()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.E.Should().BeFalse();
        }

        [Test]
        public void It_should_not_have_enable_all()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.EnableAll.Should().BeFalse();
        }
    }

    #endregion

    #region M18 - Disable Motors Tests

    [TestFixture]
    public class When_processing_M18_disable_all
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M18") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_command()
        {
            _output[0].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_have_disable_all_true()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.DisableAll.Should().BeTrue();
        }

        [Test]
        public void It_should_not_disable_any_individual_axis()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.X.Should().BeFalse();
            cmd!.Y.Should().BeFalse();
            cmd!.Z.Should().BeFalse();
            cmd!.E.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M18_disable_X_Y
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M18XY") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_command()
        {
            _output[0].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_disable_X_Y()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.X.Should().BeTrue();
            cmd!.Y.Should().BeTrue();
        }

        [Test]
        public void It_should_not_disable_Z_E()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.Z.Should().BeFalse();
            cmd!.E.Should().BeFalse();
        }

        [Test]
        public void It_should_not_have_disable_all()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.DisableAll.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M18_with_timeout
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M18 S600") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_command()
        {
            _output[0].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_have_timeout_of_600()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.S.Should().Be(600);
        }

        [Test]
        public void It_should_have_disable_all_true()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.DisableAll.Should().BeTrue();
        }
    }

    [TestFixture]
    public class When_processing_M18_X_with_timeout
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M18XS300") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_command()
        {
            _output[0].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_disable_X()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.X.Should().BeTrue();
        }

        [Test]
        public void It_should_have_timeout_of_300()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.S.Should().Be(300);
        }

        [Test]
        public void It_should_not_have_disable_all()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.DisableAll.Should().BeFalse();
        }
    }

    #endregion

    #region M84 - Disable Motors Alt Tests

    [TestFixture]
    public class When_processing_M84_disable_all
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M84") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_alt_command()
        {
            _output[0].Should().BeOfType<DisableMotorsAltCommand>();
        }

        [Test]
        public void It_should_have_disable_all_true()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.DisableAll.Should().BeTrue();
        }

        [Test]
        public void It_should_not_disable_any_individual_axis()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.X.Should().BeFalse();
            cmd!.Y.Should().BeFalse();
            cmd!.Z.Should().BeFalse();
            cmd!.E.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M84_disable_E
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M84 E") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_alt_command()
        {
            _output[0].Should().BeOfType<DisableMotorsAltCommand>();
        }

        [Test]
        public void It_should_disable_E()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.E.Should().BeTrue();
        }

        [Test]
        public void It_should_not_disable_X_Y_Z()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.X.Should().BeFalse();
            cmd!.Y.Should().BeFalse();
            cmd!.Z.Should().BeFalse();
        }

        [Test]
        public void It_should_not_have_disable_all()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.DisableAll.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M84_disable_X_Y_Z_E
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M84XY") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_alt_command()
        {
            _output[0].Should().BeOfType<DisableMotorsAltCommand>();
        }

        [Test]
        public void It_should_disable_X_and_Y()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.X.Should().BeTrue();
            cmd!.Y.Should().BeTrue();
        }

        [Test]
        public void It_should_not_have_disable_all()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.DisableAll.Should().BeFalse();
        }
    }

    [TestFixture]
    public class When_processing_M84_with_timeout
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M84 S300") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_alt_command()
        {
            _output[0].Should().BeOfType<DisableMotorsAltCommand>();
        }

        [Test]
        public void It_should_have_timeout_of_300()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.S.Should().Be(300);
        }

        [Test]
        public void It_should_have_disable_all_true()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.DisableAll.Should().BeTrue();
        }
    }

    #endregion

    #region Non-Motor Command Pass-Through Tests

    [TestFixture]
    public class When_processing_non_motor_command
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M104 S200") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_extended_command_gcode()
        {
            _output[0].Should().BeOfType<ExtendedCommandGCode>();
        }

        [Test]
        public void It_should_pass_through_unchanged()
        {
            var cmd = _output[0] as ExtendedCommandGCode;
            cmd!.CommandNumber.Should().Be(104);
        }
    }

    [TestFixture]
    public class When_processing_multiple_commands_with_motor_commands
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M17"),
                new ExtendedCommandGCode("M104 S200"),
                new ExtendedCommandGCode("M18 X"),
                new ExtendedCommandGCode("M84"),
            };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_four_commands()
        {
            _output.Should().HaveCount(4);
        }

        [Test]
        public void It_should_convert_first_to_enable_motors()
        {
            _output[0].Should().BeOfType<EnableMotorsCommand>();
        }

        [Test]
        public void It_should_pass_through_second_unchanged()
        {
            _output[1].Should().BeOfType<ExtendedCommandGCode>();
        }

        [Test]
        public void It_should_convert_third_to_disable_motors()
        {
            _output[2].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_convert_fourth_to_disable_motors_alt()
        {
            _output[3].Should().BeOfType<DisableMotorsAltCommand>();
        }
    }

    [TestFixture]
    public class When_processing_G_code_passes_through
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new StandardCommandGCode("G1 X10 Y20") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_standard_command_gcode()
        {
            _output[0].Should().BeOfType<StandardCommandGCode>();
        }
    }

    #endregion

    #region Edge Cases

    [TestFixture]
    public class When_processing_M17_with_extra_whitespace
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M17XY") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_enable_motors_command()
        {
            _output[0].Should().BeOfType<EnableMotorsCommand>();
        }

        [Test]
        public void It_should_enable_X_and_Y()
        {
            var cmd = _output[0] as EnableMotorsCommand;
            cmd!.X.Should().BeTrue();
            cmd!.Y.Should().BeTrue();
        }
    }

    [TestFixture]
    public class When_processing_M18_with_comment
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M18 X ; disable X axis") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_command()
        {
            _output[0].Should().BeOfType<DisableMotorsCommand>();
        }

        [Test]
        public void It_should_disable_X()
        {
            var cmd = _output[0] as DisableMotorsCommand;
            cmd!.X.Should().BeTrue();
        }
    }

    [TestFixture]
    public class When_processing_M84_compact_format
    {
        private List<GenericGCodeStatement> _output;

        [SetUp]
        public void Setup()
        {
            var streamer = new MotorControlStreamer();
            var input = new[] { new ExtendedCommandGCode("M84XY") };
            _output = streamer.Process(input).ToList();
        }

        [Test]
        public void It_should_output_one_command()
        {
            _output.Should().HaveCount(1);
        }

        [Test]
        public void It_should_be_disable_motors_alt_command()
        {
            _output[0].Should().BeOfType<DisableMotorsAltCommand>();
        }

        [Test]
        public void It_should_disable_X_and_Y()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.X.Should().BeTrue();
            cmd!.Y.Should().BeTrue();
        }

        [Test]
        public void It_should_not_disable_Z()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.Z.Should().BeFalse();
        }

        [Test]
        public void It_should_not_disable_E()
        {
            var cmd = _output[0] as DisableMotorsAltCommand;
            cmd!.E.Should().BeFalse();
        }
    }

    #endregion
}
