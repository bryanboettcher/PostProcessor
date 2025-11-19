using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Temperature;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests;

[TestFixture]
public class TemperatureStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;

    protected TemperatureStreamer Subject;

    public TemperatureStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    public class When_processing_M104_command : TemperatureStreamer_Tests
    {
        public When_processing_M104_command()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(200));
    }

    public class When_processing_M104_with_tool : TemperatureStreamer_Tests
    {
        public When_processing_M104_with_tool()
        {
            Input = new ExtendedCommandGCode("M104 S210 T1");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(210));

        [Test]
        public void It_should_preserve_tool_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.T, Is.EqualTo(1));
    }

    public class When_processing_M109_command : TemperatureStreamer_Tests
    {
        public When_processing_M109_command()
        {
            Input = new ExtendedCommandGCode("M109 S210");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.S, Is.EqualTo(210));
    }

    public class When_processing_M140_command : TemperatureStreamer_Tests
    {
        public When_processing_M140_command()
        {
            Input = new ExtendedCommandGCode("M140 S60");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.EqualTo(60));
    }

    public class When_processing_M190_command : TemperatureStreamer_Tests
    {
        public When_processing_M190_command()
        {
            Input = new ExtendedCommandGCode("M190 S65");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.S, Is.EqualTo(65));
    }

    public class When_processing_M105_command : TemperatureStreamer_Tests
    {
        public When_processing_M105_command()
        {
            Input = new ExtendedCommandGCode("M105");
        }

        [Test]
        public void It_should_output_ReportTemperaturesCommand()
            => Assert.That(Output, Is.InstanceOf<ReportTemperaturesCommand>());
    }

    public class When_processing_non_temperature_command : TemperatureStreamer_Tests
    {
        public When_processing_non_temperature_command()
        {
            Input = new ExtendedCommandGCode("M106 S255");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_temperature_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(106));
    }

    public class When_processing_M104_with_zero_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M104_with_zero_temperature()
        {
            Input = new ExtendedCommandGCode("M104 S0");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_zero_temperature()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(0));
    }

    public class When_processing_M140_with_zero_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M140_with_zero_temperature()
        {
            Input = new ExtendedCommandGCode("M140 S0");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_zero_temperature()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.EqualTo(0));
    }

    public class When_processing_M104_with_high_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M104_with_high_temperature()
        {
            Input = new ExtendedCommandGCode("M104 S300");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_high_temperature()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(300));
    }

    public class When_processing_M109_with_high_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M109_with_high_temperature()
        {
            Input = new ExtendedCommandGCode("M109 S280");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_high_temperature()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.S, Is.EqualTo(280));
    }

    public class When_processing_M140_with_high_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M140_with_high_temperature()
        {
            Input = new ExtendedCommandGCode("M140 S110");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_high_temperature()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.EqualTo(110));
    }

    public class When_processing_M190_with_high_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M190_with_high_temperature()
        {
            Input = new ExtendedCommandGCode("M190 S110");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_high_temperature()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.S, Is.EqualTo(110));
    }

    public class When_processing_M104_with_decimal_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M104_with_decimal_temperature()
        {
            Input = new ExtendedCommandGCode("M104 S199.5");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_decimal_temperature()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(199.5m));
    }

    public class When_processing_M109_with_decimal_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M109_with_decimal_temperature()
        {
            Input = new ExtendedCommandGCode("M109 S210.75");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_decimal_temperature()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.S, Is.EqualTo(210.75m));
    }

    public class When_processing_M140_with_decimal_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M140_with_decimal_temperature()
        {
            Input = new ExtendedCommandGCode("M140 S65.5");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_decimal_temperature()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.EqualTo(65.5m));
    }

    public class When_processing_M190_with_decimal_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M190_with_decimal_temperature()
        {
            Input = new ExtendedCommandGCode("M190 S75.25");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_decimal_temperature()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.S, Is.EqualTo(75.25m));
    }

    public class When_processing_M104_compact_format : TemperatureStreamer_Tests
    {
        public When_processing_M104_compact_format()
        {
            Input = new ExtendedCommandGCode("M104S200T1");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.EqualTo(200));

        [Test]
        public void It_should_preserve_tool_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.T, Is.EqualTo(1));
    }

    public class When_processing_M109_compact_format : TemperatureStreamer_Tests
    {
        public When_processing_M109_compact_format()
        {
            Input = new ExtendedCommandGCode("M109S220T2");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.S, Is.EqualTo(220));

        [Test]
        public void It_should_preserve_tool_parameter()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.T, Is.EqualTo(2));
    }

    public class When_processing_M140_compact_format : TemperatureStreamer_Tests
    {
        public When_processing_M140_compact_format()
        {
            Input = new ExtendedCommandGCode("M140S80");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.EqualTo(80));
    }

    public class When_processing_M190_compact_format : TemperatureStreamer_Tests
    {
        public When_processing_M190_compact_format()
        {
            Input = new ExtendedCommandGCode("M190S90");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_temperature_parameter()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.S, Is.EqualTo(90));
    }

    public class When_processing_M104_with_comment : TemperatureStreamer_Tests
    {
        public When_processing_M104_with_comment()
        {
            Input = new ExtendedCommandGCode("M104 S200 ; Heat nozzle");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That((Output as SetHotendTempCommand)?.OriginalStatement,
                Is.EqualTo("M104 S200 ; Heat nozzle"));
    }

    public class When_processing_M109_with_comment : TemperatureStreamer_Tests
    {
        public When_processing_M109_with_comment()
        {
            Input = new ExtendedCommandGCode("M109 S210 ; Wait for heat");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.OriginalStatement,
                Is.EqualTo("M109 S210 ; Wait for heat"));
    }

    public class When_processing_M140_with_comment : TemperatureStreamer_Tests
    {
        public When_processing_M140_with_comment()
        {
            Input = new ExtendedCommandGCode("M140 S60 ; Heat bed");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That((Output as SetBedTempCommand)?.OriginalStatement,
                Is.EqualTo("M140 S60 ; Heat bed"));
    }

    public class When_processing_M190_with_comment : TemperatureStreamer_Tests
    {
        public When_processing_M190_with_comment()
        {
            Input = new ExtendedCommandGCode("M190 S70 ; Wait for bed");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.OriginalStatement,
                Is.EqualTo("M190 S70 ; Wait for bed"));
    }

    public class When_processing_M104_without_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M104_without_temperature()
        {
            Input = new ExtendedCommandGCode("M104");
        }

        [Test]
        public void It_should_output_SetHotendTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_not_have_temperature_parameter()
            => Assert.That((Output as SetHotendTempCommand)?.S, Is.Null);
    }

    public class When_processing_M109_without_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M109_without_temperature()
        {
            Input = new ExtendedCommandGCode("M109");
        }

        [Test]
        public void It_should_output_SetHotendTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_not_have_temperature_parameter()
            => Assert.That((Output as SetHotendTempAndWaitCommand)?.S, Is.Null);
    }

    public class When_processing_M140_without_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M140_without_temperature()
        {
            Input = new ExtendedCommandGCode("M140");
        }

        [Test]
        public void It_should_output_SetBedTempCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_not_have_temperature_parameter()
            => Assert.That((Output as SetBedTempCommand)?.S, Is.Null);
    }

    public class When_processing_M190_without_temperature : TemperatureStreamer_Tests
    {
        public When_processing_M190_without_temperature()
        {
            Input = new ExtendedCommandGCode("M190");
        }

        [Test]
        public void It_should_output_SetBedTempAndWaitCommand()
            => Assert.That(Output, Is.InstanceOf<SetBedTempAndWaitCommand>());

        [Test]
        public void It_should_not_have_temperature_parameter()
            => Assert.That((Output as SetBedTempAndWaitCommand)?.S, Is.Null);
    }

    public class When_processing_multiple_commands_in_sequence : TemperatureStreamer_Tests
    {
        protected List<GenericGCodeStatement> OutputList;

        [SetUp]
        public void BecauseMultiple()
        {
            var inputs = new[]
            {
                new ExtendedCommandGCode("M104 S200"),
                new ExtendedCommandGCode("M140 S60"),
                new ExtendedCommandGCode("M109 S210"),
                new ExtendedCommandGCode("M190 S65")
            };
            OutputList = Subject.Process(inputs).ToList();
        }

        [Test]
        public void It_should_transform_all_temperature_commands()
            => Assert.That(OutputList.Count, Is.EqualTo(4));

        [Test]
        public void It_should_output_M104_as_SetHotendTempCommand()
            => Assert.That(OutputList[0], Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_output_M140_as_SetBedTempCommand()
            => Assert.That(OutputList[1], Is.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_output_M109_as_SetHotendTempAndWaitCommand()
            => Assert.That(OutputList[2], Is.InstanceOf<SetHotendTempAndWaitCommand>());

        [Test]
        public void It_should_output_M190_as_SetBedTempAndWaitCommand()
            => Assert.That(OutputList[3], Is.InstanceOf<SetBedTempAndWaitCommand>());
    }

    public class When_processing_mixed_temperature_and_non_temperature_commands : TemperatureStreamer_Tests
    {
        protected List<GenericGCodeStatement> OutputList;

        [SetUp]
        public void BecauseMixed()
        {
            var inputs = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M104 S200"),
                new ExtendedCommandGCode("M106 S255"),
                new ExtendedCommandGCode("M140 S60")
            };
            OutputList = Subject.Process(inputs).ToList();
        }

        [Test]
        public void It_should_process_all_commands()
            => Assert.That(OutputList.Count, Is.EqualTo(3));

        [Test]
        public void It_should_transform_M104()
            => Assert.That(OutputList[0], Is.InstanceOf<SetHotendTempCommand>());

        [Test]
        public void It_should_pass_through_M106_unchanged()
            => Assert.That(OutputList[1], Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_M106_to_temperature_command()
            => Assert.That(OutputList[1], Is.Not.InstanceOf<SetHotendTempCommand>()
                .And.Not.InstanceOf<SetBedTempCommand>());

        [Test]
        public void It_should_transform_M140()
            => Assert.That(OutputList[2], Is.InstanceOf<SetBedTempCommand>());
    }

    public class When_processing_standard_GCode_commands : TemperatureStreamer_Tests
    {
        public When_processing_standard_GCode_commands()
        {
            Input = new StandardCommandGCode("G1 X10 Y20");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_temperature_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHotendTempCommand>()
                .And.Not.InstanceOf<SetBedTempCommand>()
                .And.Not.InstanceOf<SetHotendTempAndWaitCommand>()
                .And.Not.InstanceOf<SetBedTempAndWaitCommand>());
    }

    public class When_processing_comment_lines : TemperatureStreamer_Tests
    {
        public When_processing_comment_lines()
        {
            Input = new GCodeComment("; This is a comment about temperature");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeComment>());

        [Test]
        public void It_should_not_transform_to_temperature_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHotendTempCommand>()
                .And.Not.InstanceOf<SetBedTempCommand>());
    }

    public class When_processing_blank_lines : TemperatureStreamer_Tests
    {
        public When_processing_blank_lines()
        {
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeBlankLine>());

        [Test]
        public void It_should_not_transform_to_temperature_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHotendTempCommand>()
                .And.Not.InstanceOf<SetBedTempCommand>());
    }

    public class When_processing_unknown_GCode : TemperatureStreamer_Tests
    {
        public When_processing_unknown_GCode()
        {
            Input = new UnknownGCodeStatement("Q100 X10");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<UnknownGCodeStatement>());

        [Test]
        public void It_should_not_transform_to_temperature_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHotendTempCommand>()
                .And.Not.InstanceOf<SetBedTempCommand>());
    }
}
