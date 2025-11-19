using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.FanControl;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class FanControlStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;

    protected FanControlStreamer Subject;

    public FanControlStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    // ==================== M106 - Set Fan Speed Tests ====================
    public class When_processing_M106_with_full_speed : FanControlStreamer_Tests
    {
        public When_processing_M106_with_full_speed()
        {
            Input = new ExtendedCommandGCode("M106 S255");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.Null);
    }

    public class When_processing_M106_with_half_speed : FanControlStreamer_Tests
    {
        public When_processing_M106_with_half_speed()
        {
            Input = new ExtendedCommandGCode("M106 S128");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(128));

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.Null);
    }

    public class When_processing_M106_with_speed_zero : FanControlStreamer_Tests
    {
        public When_processing_M106_with_speed_zero()
        {
            Input = new ExtendedCommandGCode("M106 S0");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_zero_speed()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(0));

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.Null);
    }

    public class When_processing_M106_with_no_parameters : FanControlStreamer_Tests
    {
        public When_processing_M106_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M106");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_default_speed_to_255()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.Null);
    }

    // ==================== M106 with P parameter (fan selection) ====================
    public class When_processing_M106_with_specific_fan_and_speed : FanControlStreamer_Tests
    {
        public When_processing_M106_with_specific_fan_and_speed()
        {
            Input = new ExtendedCommandGCode("M106 P1 S200");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(200));

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.EqualTo(1));
    }

    public class When_processing_M106_P0_with_speed : FanControlStreamer_Tests
    {
        public When_processing_M106_P0_with_speed()
        {
            Input = new ExtendedCommandGCode("M106 P0 S180");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(180));

        [Test]
        public void It_should_preserve_fan_index_as_zero()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.EqualTo(0));
    }

    public class When_processing_M106_P1_no_speed : FanControlStreamer_Tests
    {
        public When_processing_M106_P1_no_speed()
        {
            Input = new ExtendedCommandGCode("M106 P1");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_default_speed_to_255()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.EqualTo(1));
    }

    public class When_processing_M106_P2_S100 : FanControlStreamer_Tests
    {
        public When_processing_M106_P2_S100()
        {
            Input = new ExtendedCommandGCode("M106 P2 S100");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(100));

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.EqualTo(2));
    }

    // ==================== M106 variations ====================
    public class When_processing_M106_compact_format : FanControlStreamer_Tests
    {
        public When_processing_M106_compact_format()
        {
            Input = new ExtendedCommandGCode("M106S200");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(200));
    }

    public class When_processing_M106_with_comment : FanControlStreamer_Tests
    {
        public When_processing_M106_with_comment()
        {
            Input = new ExtendedCommandGCode("M106 S255 ; Full fan speed");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));
    }

    // ==================== M107 - Fan Off Tests ====================
    public class When_processing_M107_basic : FanControlStreamer_Tests
    {
        public When_processing_M107_basic()
        {
            Input = new ExtendedCommandGCode("M107");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.Null);
    }

    public class When_processing_M107_P0 : FanControlStreamer_Tests
    {
        public When_processing_M107_P0()
        {
            Input = new ExtendedCommandGCode("M107 P0");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_fan_index_as_zero()
            => Assert.That((Output as FanOffCommand)?.P, Is.EqualTo(0));
    }

    public class When_processing_M107_P1 : FanControlStreamer_Tests
    {
        public When_processing_M107_P1()
        {
            Input = new ExtendedCommandGCode("M107 P1");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.EqualTo(1));
    }

    public class When_processing_M107_P2 : FanControlStreamer_Tests
    {
        public When_processing_M107_P2()
        {
            Input = new ExtendedCommandGCode("M107 P2");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.EqualTo(2));
    }

    // ==================== M107 variations ====================
    public class When_processing_M107_compact_format : FanControlStreamer_Tests
    {
        public When_processing_M107_compact_format()
        {
            Input = new ExtendedCommandGCode("M107P1");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.EqualTo(1));
    }

    public class When_processing_M107_with_comment : FanControlStreamer_Tests
    {
        public When_processing_M107_with_comment()
        {
            Input = new ExtendedCommandGCode("M107 ; Turn off fan");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_not_have_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.Null);
    }

    public class When_processing_M107_P_with_comment : FanControlStreamer_Tests
    {
        public When_processing_M107_P_with_comment()
        {
            Input = new ExtendedCommandGCode("M107 P1 ; Turn off fan 1");
        }

        [Test]
        public void It_should_output_FanOffCommand()
            => Assert.That(Output, Is.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as FanOffCommand)?.P, Is.EqualTo(1));
    }

    // ==================== Non-fan commands pass through ====================
    public class When_processing_M104_temperature_command : FanControlStreamer_Tests
    {
        public When_processing_M104_temperature_command()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(104));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as ExtendedCommandGCode)?.OriginalStatement, Is.EqualTo("M104 S200"));
    }

    public class When_processing_M109_hotend_wait_command : FanControlStreamer_Tests
    {
        public When_processing_M109_hotend_wait_command()
        {
            Input = new ExtendedCommandGCode("M109 S210");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(109));
    }

    public class When_processing_M140_bed_temperature_command : FanControlStreamer_Tests
    {
        public When_processing_M140_bed_temperature_command()
        {
            Input = new ExtendedCommandGCode("M140 S60");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(140));
    }

    public class When_processing_M105_report_temperatures : FanControlStreamer_Tests
    {
        public When_processing_M105_report_temperatures()
        {
            Input = new ExtendedCommandGCode("M105");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<FanOffCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(105));
    }

    // ==================== Other command types pass through ====================
    public class When_processing_G0_rapid_move : FanControlStreamer_Tests
    {
        public When_processing_G0_rapid_move()
        {
            Input = new StandardCommandGCode("G0 X10 Y20");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetFanSpeedCommand>());
    }

    public class When_processing_comment : FanControlStreamer_Tests
    {
        public When_processing_comment()
        {
            Input = new GCodeComment("; This is a comment");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeComment>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetFanSpeedCommand>());
    }

    public class When_processing_blank_line : FanControlStreamer_Tests
    {
        public When_processing_blank_line()
        {
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeBlankLine>());

        [Test]
        public void It_should_not_transform_to_fan_command()
            => Assert.That(Output, Is.Not.InstanceOf<FanOffCommand>());
    }

    // ==================== Edge cases ====================
    public class When_processing_M106_with_maximum_fan_index : FanControlStreamer_Tests
    {
        public When_processing_M106_with_maximum_fan_index()
        {
            Input = new ExtendedCommandGCode("M106 P99 S255");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_fan_index()
            => Assert.That((Output as SetFanSpeedCommand)?.P, Is.EqualTo(99));

        [Test]
        public void It_should_preserve_speed()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(255));
    }

    public class When_processing_M106_with_various_speed_values : FanControlStreamer_Tests
    {
        public When_processing_M106_with_various_speed_values()
        {
            Input = new ExtendedCommandGCode("M106 S50");
        }

        [Test]
        public void It_should_output_SetFanSpeedCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedCommand>());

        [Test]
        public void It_should_preserve_speed()
            => Assert.That((Output as SetFanSpeedCommand)?.S, Is.EqualTo(50));
    }
}
